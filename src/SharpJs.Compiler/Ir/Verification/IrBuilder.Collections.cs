using System.Reflection.Metadata;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // 由运行时声明的 GetEnumerator 返回类型推导游标集合，避免每个集合都要修改三个消费操作。
    private static readonly Lazy<HashSet<string>> CollectionCursors = new(() =>
        Bindings.WhiteList.Bcl.CollectionCursors().ToHashSet(StringComparer.Ordinal));

    private static bool IsCollectionCursor(TypeInfo? type)
    {
        type = DereferenceReceiver(type);
        return type != null && FrameworkAssembly.IsFrameworkScope(type) &&
            CollectionCursors.Value.Contains(Naming.StripArity(type.DefinitionName));
    }

    private static bool? CollectionCall(ref LowerContext ctx, IlInstruction insn, RawCall call, bool create)
    {
        if (!call.IsFramework || create) return null;
        var type = call.Parent.DefinitionName;
        var signature = call.Signature;
        var parameters = signature.ParameterTypes;
        // isinst 后接收者只剩 IDisposable。载体协议取决于调用本身，是否另有用户实现由分派闭包判断。
        var receiver = ReceiverType(ref ctx, true, signature);
        bool disposable = type == typeof(IDisposable).FullName && insn.OpCode == ILOpCode.Callvirt && receiver != null &&
            FrameworkTypeInfo.IsCoreIdentity(ctx.Set, ctx.OwnerAssembly, receiver, type);
        bool erased = type == typeof(System.Collections.IEnumerator).FullName;
        // 分支合流时静态类型可能只剩 IEnumerator 或 object。接口声明本身确定了游标协议，
        // DispatchSlot 在有用户实现时优先调用该实现。IDisposable 还可以用于其他对象，需额外核实来源。
        bool cursor = signature.Header.IsInstance && signature.GenericParameterCount == 0 && parameters.IsEmpty &&
            (erased || (type == typeof(IDisposable).FullName
                ? disposable || IsCollectionCursor(receiver)
                : IsCollectionCursor(call.Parent)));

        RuntimeOp? op = (type, call.Name, parameters) switch
        {
            (_, "MoveNext", []) when cursor && PrimitiveStorage.IsBoolean(signature.ReturnType) => RuntimeOp.CollectionMoveNext,
            // 非泛型 IEnumerator.Current 的静态返回类型是 object，值类型元素要到调用点才知道具体类型，
            // 必须包装成登记了实际类型的箱，才能让后续 unbox.any 按标签校验。
            (_, "get_Current", []) when cursor && erased && FrameworkTypeInfo.IsObject(ctx.Set, ctx.OwnerAssembly, signature.ReturnType) => RuntimeOp.CollectionCurrentObject,
            (_, "get_Current", []) when cursor && signature.ReturnType != TypeInfo.Void => RuntimeOp.CollectionCurrent,
            (_, "Dispose", []) when cursor && signature.ReturnType == TypeInfo.Void => RuntimeOp.CollectionDispose,
            _ => null
        };
        return op == null ? null : LowerProtocolCall(ref ctx, call, op.Value, create);
    }
}
