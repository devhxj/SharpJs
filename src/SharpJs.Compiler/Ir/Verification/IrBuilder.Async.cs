using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>配置包装器转发到实际异步枚举器。按闭合元素类型选择接口槽，保留显式实现。</summary>
    private static bool? ConfiguredAsyncCall(ref LowerContext ctx, IlInstruction instruction, RawCall call)
    {
        if (MethodDispatch.ConfiguredOperation(call.Parent, call.Name, call.Signature) is not { } op) return null;

        if (!TryPopArgs(ref ctx, instruction, 1, out var args)) return false;
        int slot = LiteralArgument(ref ctx, MethodDispatch.AsyncSlot(ctx.Set, call.Parent.Args[0], call.Name));
        var result = call.Signature.ReturnType;
        AddRuntime(ref ctx, op, [.. args, slot], StorageStack(ctx.Formatter, result), result);
        return true;
    }
}
