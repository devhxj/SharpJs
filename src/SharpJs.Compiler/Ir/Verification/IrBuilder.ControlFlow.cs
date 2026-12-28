using ICSharpCode.Decompiler.Disassembler;
using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // 抛出和异常处理结束的副作用由 IrOp 表示。IrReturn(null) 在这里封闭块，阻止产生普通后继。
    private static bool LowerTerminator(ref LowerContext ctx, IlInstruction insn, out IrTerminator? terminator)
    {
        terminator = null;
        var m = insn.OpCode.IsBranch() ? insn.OpCode.GetLongBranch() : insn.OpCode;
        switch (m)
        {
            case ILOpCode.Throw:
            {
                if (!ctx.TryPop(insn, out var exSlot, out _)) return false;
                // CIL throw null raises NullReferenceException before handler search.
                // A freshly constructed exception is already known to be non-null.
                if (ctx.Ops.Count == 0 || ctx.Ops[^1] is not IrNewException created || created.Slot != exSlot)
                    ctx.Ops.Add(new IrRuntimeCall(exSlot, StackType.Object, RuntimeOp.NullCheck, [exSlot]));
                ctx.Ops.Add(new IrThrow(exSlot));
                terminator = new IrReturn(null);
                return true;
            }

            case ILOpCode.Rethrow:
                ctx.Ops.Add(new IrRethrow());
                terminator = new IrReturn(null);
                return true;

            case ILOpCode.Endfinally:
                ctx.Ops.Add(new IrEndFinally());
                terminator = new IrReturn(null);
                return true;

            case ILOpCode.Endfilter:
            {
                if (!ctx.TryPop(insn, out var valSlot, out _)) return false;
                ctx.Ops.Add(new IrEndFilter(valSlot));
                terminator = new IrReturn(null);
                return true;
            }

            case ILOpCode.Leave:
                terminator = new IrLeave(ctx.BlockIdByOffset[(int)insn.Integer], insn.Offset);
                return true;

            case ILOpCode.Ret:
                if (!ctx.ReturnsValue)
                {
                    terminator = new IrReturn(null);
                    return true;
                }
                if (!ctx.TryPop(insn, out var retSlot, out _)) return false;
                terminator = new IrReturn(retSlot);
                return true;

            case ILOpCode.Br:
                terminator = new IrJump(ctx.BlockIdByOffset[(int)insn.Integer]);
                return true;

            case ILOpCode.Brtrue or ILOpCode.Brfalse:
            {
                if (!ctx.TryPop(insn, out var cond, out var condState)) return false;
                var target = ctx.BlockIdByOffset[(int)insn.Integer];
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrBranchIf(cond, m == ILOpCode.Brtrue, target, fallthrough, condState.Type);
                return true;
            }

            case var _ when ComparisonKind(m) is { } comparison:
            {
                if (!ctx.TryPop(insn, out var right, out var rightState) || !ctx.TryPop(insn, out var left, out var leftState)) return false;
                var target = ctx.BlockIdByOffset[(int)insn.Integer];
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrBranchCmp(left, right, leftState.Type == rightState.Type ? leftState.Type : StackType.Object, comparison, target, fallthrough);
                return true;
            }

            case ILOpCode.Switch:
            {
                if (!ctx.TryPop(insn, out var valueSlot, out _)) return false;
                var targetIds = ImmutableArray.CreateBuilder<int>(insn.Targets.Length);
                foreach (var targetOffset in insn.Targets)
                    targetIds.Add(ctx.BlockIdByOffset[targetOffset]);
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrSwitch(valueSlot, targetIds.MoveToImmutable(), fallthrough);
                return true;
            }

            default:
                return ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 使用了尚未支持的指令：{insn.Mnemonic}。");
        }
    }

    private static IrCmpKind? ComparisonKind(ILOpCode m) => m switch
    {
        ILOpCode.Beq => IrCmpKind.Eq,
        ILOpCode.Bne_un => IrCmpKind.NeUn,
        ILOpCode.Bge => IrCmpKind.Ge,
        ILOpCode.Bge_un => IrCmpKind.GeUn,
        ILOpCode.Bgt => IrCmpKind.Gt,
        ILOpCode.Bgt_un => IrCmpKind.GtUn,
        ILOpCode.Ble => IrCmpKind.Le,
        ILOpCode.Ble_un => IrCmpKind.LeUn,
        ILOpCode.Blt => IrCmpKind.Lt,
        ILOpCode.Blt_un => IrCmpKind.LtUn,
        _ => null,
    };
}
