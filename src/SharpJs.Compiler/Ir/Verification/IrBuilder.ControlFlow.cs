using ICSharpCode.Decompiler.Disassembler;
using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    // 抛出和异常处理结束的副作用由 IrOp 表示。IrReturn(null) 在这里封闭块，阻止产生普通后继。
    private static bool LowerTerminator(ref LowerContext ctx, IlInstruction insn, int? closedTarget, out IrTerminator? terminator)
    {
        terminator = null;
        var m = insn.OpCode.IsBranch() ? insn.OpCode.GetLongBranch() : insn.OpCode;
        switch (m)
        {
            case ILOpCode.Throw:
            {
                var exSlot = ctx.Pop();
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
                var valSlot = ctx.Pop();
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
                var retSlot = ctx.Pop();
                terminator = new IrReturn(retSlot);
                return true;

            case ILOpCode.Br:
                terminator = new IrJump(ctx.BlockIdByOffset[(int)insn.Integer]);
                return true;

            case ILOpCode.Brtrue or ILOpCode.Brfalse:
            {
                var cond = ctx.Pop(out var condState);
                // ILSpy 已删去未选中的块。原 CIL 仍要弹出条件操作数，只连接已证明的后继。
                if (closedTarget is { } selected)
                {
                    terminator = new IrJump(ctx.BlockIdByOffset[selected]);
                    return true;
                }
                var target = ctx.BlockIdByOffset[(int)insn.Integer];
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrBranchIf(cond, m == ILOpCode.Brtrue, target, fallthrough, condState.Type);
                return true;
            }

            case var _ when ComparisonKind(m) is { } comparison:
            {
                var right = ctx.Pop(out var rightState);
                var left = ctx.Pop(out var leftState);
                if (closedTarget is { } selected)
                {
                    terminator = new IrJump(ctx.BlockIdByOffset[selected]);
                    return true;
                }
                var target = ctx.BlockIdByOffset[(int)insn.Integer];
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrBranchCmp(left, right, leftState.Type == rightState.Type ? leftState.Type : StackType.Object, comparison, target, fallthrough);
                return true;
            }

            case ILOpCode.Switch:
            {
                var valueSlot = ctx.Pop();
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
