using System.Reflection.Metadata;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // 由运行时声明的 GetEnumerator 返回类型推导游标集合，避免每个集合都要修改三个消费操作。
    private static readonly Lazy<HashSet<string>> CollectionCursors = new(() =>
        Bindings.WhiteList.Runtime.CollectionCursors().ToHashSet(StringComparer.Ordinal));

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
        bool cursor = signature.Header.IsInstance && signature.GenericParameterCount == 0 && parameters.IsEmpty &&
            (type is "System.IDisposable" or "System.Collections.IEnumerator"
                ? disposable || IsCollectionCursor(receiver)
                : IsCollectionCursor(call.Parent));

        RuntimeOp? op = (type, call.Name, parameters) switch
        {
            (_, "MoveNext", []) when cursor && signature.ReturnType.Display == "bool" => RuntimeOp.CollectionMoveNext,
            // 非泛型 IEnumerator.Current 的静态返回类型是 object，值类型元素要到调用点才知道具体类型，
            // 必须包装成带 $type 的箱，才能让后续 unbox.any 按标签校验。
            ("System.Collections.IEnumerator", "get_Current", []) when cursor && signature.ReturnType.Display == "object" => RuntimeOp.CollectionCurrentObject,
            (_, "get_Current", []) when cursor && signature.ReturnType != TypeInfo.Void => RuntimeOp.CollectionCurrent,
            (_, "Dispose", []) when cursor && signature.ReturnType == TypeInfo.Void => RuntimeOp.CollectionDispose,
            _ => null
        };
        return op == null ? null : LowerProtocolCall(ref ctx, insn, call, op.Value, create);
    }
}
