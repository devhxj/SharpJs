using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Il;

namespace SharpJs.Compiler.Ir;

public static partial class IrBuilder
{
    /// <summary>枚举终结指令的普通后继。异常处理入口通过异常区域单独加入工作队列。</summary>
    internal static IEnumerable<int> SuccessorsOf(IrTerminator terminator) => terminator switch
    {
        IrJump j => [j.TargetBlockId],
        IrLeave l => [l.TargetBlockId],
        IrBranchIf b => [b.TrueBlockId, b.FalseBlockId],
        IrBranchCmp b => [b.TrueBlockId, b.FalseBlockId],
        IrSwitch sw => [.. sw.TargetBlockIds, sw.FallthroughBlockId],
        _ => [],
    };

    private static bool MergeEntryStack(SlotState[]?[] entryStacks, int targetBlock, List<SlotState> outgoing, string display, int targetOffset, List<Diagnostic> diagnostics)
    {
        if (entryStacks[targetBlock] is null)
        {
            entryStacks[targetBlock] = [.. outgoing];
            return true;
        }
        var existing = entryStacks[targetBlock]!;
        if (existing.Length != outgoing.Count)
        {
            diagnostics.Add(new Diagnostic(
                DiagnosticIds.InvalidIL,
                DiagnosticSeverity.Error,
                $"{display} 在 IL_{targetOffset:X4} 合并点栈深度不一致（已有 {existing.Length}，传入 {outgoing.Count}）。"));
            return false;
        }
        for (var i = 0; i < existing.Length; i++)
        {
            if (existing[i].Type == outgoing[i].Type) continue;
            diagnostics.Add(new Diagnostic(
                DiagnosticIds.InvalidIL,
                DiagnosticSeverity.Error,
                $"{display} 在 IL_{targetOffset:X4} 合并点栈槽 s{i} 类型冲突（已有 {existing[i].Type}，传入 {outgoing[i].Type}）。"));
            return false;
        }
        return true;
    }

    private static HashSet<int>? ComputeLeaders(ImmutableArray<IlInstruction> instructions, ImmutableArray<IlExceptionRegion> regions, Dictionary<int, int> offsetToIndex, string display, List<Diagnostic> diagnostics)
    {
        var leaders = new HashSet<int> { instructions[0].Offset };
        foreach (var region in regions)
        {
            if (offsetToIndex.ContainsKey(region.TryOffset)) leaders.Add(region.TryOffset);
            var tryEnd = region.TryOffset + region.TryLength;
            if (offsetToIndex.ContainsKey(tryEnd)) leaders.Add(tryEnd);
            if (!offsetToIndex.ContainsKey(region.HandlerOffset))
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 异常处理器入口 IL_{region.HandlerOffset:X4} 不存在。"));
                return null;
            }
            leaders.Add(region.HandlerOffset);
            var handlerEnd = region.HandlerOffset + region.HandlerLength;
            if (offsetToIndex.ContainsKey(handlerEnd)) leaders.Add(handlerEnd);
            if (region.Kind == ExceptionRegionKind.Filter)
            {
                if (!offsetToIndex.ContainsKey(region.FilterOffset))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} filter 入口 IL_{region.FilterOffset:X4} 不存在。"));
                    return null;
                }
                leaders.Add(region.FilterOffset);
            }
        }
        for (var i = 0; i < instructions.Length; i++)
        {
            var insn = instructions[i];
            var m = insn.OpCode.Mnemonic;
            if (IsBranchMnemonic(m) || m is "leave" or "leave.s")
            {
                var target = (int)insn.Operand.Integer;
                if (!offsetToIndex.ContainsKey(target))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} 分支目标 IL_{target:X4} 不存在。"));
                    return null;
                }
                leaders.Add(target);
                if (i + 1 < instructions.Length) leaders.Add(instructions[i + 1].Offset);
            }
            else if (m == "switch")
            {
                foreach (var target in insn.Operand.Targets)
                {
                    if (!offsetToIndex.ContainsKey(target))
                    {
                        diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidIL, DiagnosticSeverity.Error, $"{display} switch 目标 IL_{target:X4} 不存在。"));
                        return null;
                    }
                    leaders.Add(target);
                }
                if (i + 1 < instructions.Length) leaders.Add(instructions[i + 1].Offset);
            }
            else if (m is "ret" or "throw" or "rethrow" or "endfinally" or "endfilter")
            {
                if (i + 1 < instructions.Length) leaders.Add(instructions[i + 1].Offset);
            }
        }
        return leaders;
    }

    private static bool IsBranchMnemonic(string m) => m is
        "br" or "br.s" or "brtrue" or "brtrue.s" or "brfalse" or "brfalse.s" or
        "beq" or "beq.s" or "bne.un" or "bne.un.s" or
        "bge" or "bge.s" or "bge.un" or "bge.un.s" or
        "bgt" or "bgt.s" or "bgt.un" or "bgt.un.s" or
        "ble" or "ble.s" or "ble.un" or "ble.un.s" or
        "blt" or "blt.s" or "blt.un" or "blt.un.s";

    // 抛出和异常处理结束的副作用由 IrOp 表示。IrReturn(null) 在这里封闭块，阻止产生普通后继。
    private static bool LowerTerminator(ref LowerContext ctx, IlInstruction insn, out IrTerminator? terminator)
    {
        terminator = null;
        var m = insn.OpCode.Mnemonic;
        switch (m)
        {
            case "throw":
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

            case "rethrow":
                ctx.Ops.Add(new IrRethrow());
                terminator = new IrReturn(null);
                return true;

            case "endfinally":
                ctx.Stack.Clear();
                ctx.Ops.Add(new IrEndFinally());
                terminator = new IrReturn(null);
                return true;

            case "endfilter":
            {
                if (!ctx.TryPop(insn, out var valSlot, out _)) return false;
                ctx.Stack.Clear();
                ctx.Ops.Add(new IrEndFilter(valSlot));
                terminator = new IrReturn(null);
                return true;
            }

            case "leave" or "leave.s":
                ctx.Stack.Clear();
                terminator = new IrLeave(ctx.BlockIdByOffset[(int)insn.Operand.Integer], insn.Offset);
                return true;

            case "ret":
                if (ctx.Stack.Count == 0)
                {
                    terminator = new IrReturn(null);
                    return true;
                }
                if (!ctx.TryPop(insn, out var retSlot, out _)) return false;
                terminator = new IrReturn(retSlot);
                return true;

            case "br" or "br.s":
                terminator = new IrJump(ctx.BlockIdByOffset[(int)insn.Operand.Integer]);
                return true;

            case "brtrue" or "brtrue.s" or "brfalse" or "brfalse.s":
            {
                if (!ctx.TryPop(insn, out var cond, out var condState)) return false;
                var target = ctx.BlockIdByOffset[(int)insn.Operand.Integer];
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrBranchIf(cond, m.StartsWith("brtrue", StringComparison.Ordinal), target, fallthrough, condState.Type);
                return true;
            }

            case "beq" or "beq.s" or "bne.un" or "bne.un.s" or
                 "bge" or "bge.s" or "bge.un" or "bge.un.s" or
                 "bgt" or "bgt.s" or "bgt.un" or "bgt.un.s" or
                 "ble" or "ble.s" or "ble.un" or "ble.un.s" or
                 "blt" or "blt.s" or "blt.un" or "blt.un.s":
            {
                if (!ctx.TryPop(insn, out var right, out var rightState) || !ctx.TryPop(insn, out var left, out var leftState)) return false;
                var target = ctx.BlockIdByOffset[(int)insn.Operand.Integer];
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrBranchCmp(left, right, leftState.Type == rightState.Type ? leftState.Type : StackType.Object, ParseCmpKind(m), target, fallthrough);
                return true;
            }

            case "switch":
            {
                if (!ctx.TryPop(insn, out var valueSlot, out _)) return false;
                var targetIds = ImmutableArray.CreateBuilder<int>(insn.Operand.Targets.Length);
                foreach (var targetOffset in insn.Operand.Targets)
                    targetIds.Add(ctx.BlockIdByOffset[targetOffset]);
                var fallthrough = ctx.BlockIdByOffset[insn.NextOffset];
                terminator = new IrSwitch(valueSlot, targetIds.MoveToImmutable(), fallthrough);
                return true;
            }

            default:
                return ctx.Error(DiagnosticIds.UnsupportedIL, $"{ctx.Display} 在 IL_{insn.Offset:X4} 使用了尚未支持的指令：{m}。");
        }
    }

    private static IrCmpKind ParseCmpKind(string m) => m switch
    {
        "beq" or "beq.s" => IrCmpKind.Eq,
        "bne.un" or "bne.un.s" => IrCmpKind.NeUn,
        "bge" or "bge.s" => IrCmpKind.Ge,
        "bge.un" or "bge.un.s" => IrCmpKind.GeUn,
        "bgt" or "bgt.s" => IrCmpKind.Gt,
        "bgt.un" or "bgt.un.s" => IrCmpKind.GtUn,
        "ble" or "ble.s" => IrCmpKind.Le,
        "ble.un" or "ble.un.s" => IrCmpKind.LeUn,
        "blt" or "blt.s" => IrCmpKind.Lt,
        _ => IrCmpKind.LtUn,
    };
}
