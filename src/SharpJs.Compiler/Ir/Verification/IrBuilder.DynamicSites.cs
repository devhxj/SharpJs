using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Il;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // 工厂调用只验证栈效果。ILAst 未能整体恢复协议时，在原 IL 偏移报告未绑定调用。
    private static bool? ProtocolFactory(ref LowerContext ctx, IlInstruction insn, RawCall call, string declaration, bool isVirtual)
    {
        var factory = FrameworkCall.Classify(call.Parent, declaration);
        if (factory == FrameworkCall.Factory.None || isVirtual && factory == FrameworkCall.Factory.Dynamic) return null;
        for (int i = ArgumentCount(call.Signature); i > 0; i--)
            if (!ctx.TryPop(insn, out _, out _)) return false;
        ctx.Push(StackType.Object, exactType: call.Signature.ReturnType);
        return true;
    }
}
