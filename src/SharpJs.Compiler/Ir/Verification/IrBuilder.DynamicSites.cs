using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;
using System.Runtime.CompilerServices;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // 动态调用点由 ILSpy 整体恢复。Target 只是 binder 协议的中间值，不在 JS 上读取 CLR 的委托字段。
    private static bool? DynamicTarget(ref LowerContext ctx, IlInstruction instruction, TypeInfo parent,
        string name, TypeInfo field)
    {
        if (instruction.OpCode != ILOpCode.Ldfld || parent.DefinitionName != typeof(CallSite<>).FullName ||
            name != nameof(CallSite<Action>.Target) || parent.Args is not [var target] ||
            !FrameworkAssembly.IsFramework(ctx.Set, parent) ||
            !FrameworkTypeInfo.SameType(ctx.Set, ctx.OwnerAssembly, field, target)) return null;
        if (!ctx.TryPop(instruction, out _, out _)) return false;
        ctx.Push(StackType.Object, exactType: target);
        return true;
    }

    // 工厂调用只验证栈效果。ILAst 未能整体恢复协议时，在原 IL 偏移报告未绑定调用。
    private static bool? ProtocolFactory(ref LowerContext ctx, IlInstruction insn, RawCall call, WhiteListLookup.Factory factory, bool isVirtual)
    {
        if (factory == WhiteListLookup.Factory.None || isVirtual && factory == WhiteListLookup.Factory.Dynamic) return null;
        for (int i = ArgumentCount(call.Signature); i > 0; i--)
            if (!ctx.TryPop(insn, out _, out _)) return false;
        ctx.Push(StackType.Object, exactType: call.Signature.ReturnType);
        return true;
    }
}
