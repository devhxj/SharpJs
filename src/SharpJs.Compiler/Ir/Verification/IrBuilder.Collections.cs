using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // 由运行时声明的 GetEnumerator 返回类型推导游标集合，避免每个集合都要修改三个消费操作。
    private static readonly Lazy<HashSet<string>> CollectionCursors = new(() =>
    {
        var cursors = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (key, call) in Bindings.WhiteList.Runtime.CilCalls)
        {
            if (call.Operation != RuntimeOp.CollectionGetEnumerator) continue;
            if (!Bindings.SignatureTemplate.TryParse(key, false, out var method)) throw new InvalidDataException(key);
            cursors.Add(method.ReturnType.Base);
        }
        return cursors;
    });

    private static bool IsCollectionCursor(TypeInfo? type)
    {
        type = DereferenceReceiver(type);
        return type != null && FrameworkAssembly.IsFramework(type.DeclaredAssemblyName) &&
            CollectionCursors.Value.Contains(Naming.StripArity(type.DefinitionName));
    }

    private static bool? CollectionCall(ref LowerContext ctx, IlInstruction insn, RawCall call, bool create)
    {
        if (!call.IsFramework || create) return null;
        var type = call.Parent.DefinitionName;
        var signature = call.Signature;
        var parameters = signature.ParameterTypes;
        // 非泛型接口丢失了集合身份。只有接收者能证明它是受支持的游标时才可接管，
        // 否则必须保留用户的 MoveNext 和 Dispose 实现及其副作用。
        bool cursor = signature.Header.IsInstance && signature.GenericParameterCount == 0 && parameters.IsEmpty &&
            (type is "System.IDisposable" or "System.Collections.IEnumerator"
                ? IsCollectionCursor(ReceiverType(ref ctx, true, signature))
                : IsCollectionCursor(call.Parent));

        RuntimeOp? op = (type, call.Name, parameters) switch
        {
            (_, "MoveNext", []) when cursor && signature.ReturnType.Display == "bool" => RuntimeOp.CollectionMoveNext,
            (_, "get_Current", []) when cursor && signature.ReturnType != TypeInfo.Void => RuntimeOp.CollectionCurrent,
            (_, "Dispose", []) when cursor && signature.ReturnType == TypeInfo.Void => RuntimeOp.CollectionDispose,
            _ => null
        };
        return op == null ? null : LowerIntrinsic(ref ctx, insn, call, op.Value, create);
    }

    // List<T>.Find 未命中时返回 default(T)。命中和未命中都按同一闭合 T 处理值复制。
    private static bool LowerResultPolicy(ref LowerContext ctx, IlInstruction insn, RawCall call, RuntimeOp operation)
    {
        var element = call.Signature.ReturnType;
        if (!PushDefault(ref ctx, insn, element) || !TryPopArgs(ref ctx, insn, ArgumentCount(call.Signature) + 1, out var args)) return false;
        bool copy = TypeFacts.IsStructType(ctx.Set, element, ctx.Formatter);
        AddRuntime(ref ctx, operation, [.. args, LiteralArgument(ref ctx, copy ? 1 : 0)],
            copy ? StackType.ValueType : StorageStack(ctx.Set, ctx.Formatter, element), element, copy);
        return true;
    }
}
