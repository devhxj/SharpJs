#nullable enable
// Copyright (c) 2017 Siegfried Pammer
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this
// software and associated documentation files (the "Software"), to deal in the Software
// without restriction, including without limitation the rights to use, copy, modify, merge,
// publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons
// to whom the Software is furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or
// substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED,
// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR
// PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE
// FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
// OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.

// Adapted from HighLevelLoopTransform.MatchWhileLoop, MatchDoWhileLoop,
// MatchForLoop, MatchIncrement and UsingTransform.
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>由内向外恢复循环和资源释放模式，保留跳转目标及异常清理边界。</summary>
internal static partial class LoopRecovery
{
    // Normalize innermost loops first, then match a preceding initializer and a
    // final numeric increment. Never change the lifetime of a captured counter.
    internal static Flow Run(StructuredMethodIr function, Flow flow)
    {
        Flow Visit(Flow node) => Run(function, node);
        switch (flow)
        {
            case Sequence(var first, var next):
                var left = Visit(first);
                var right = Visit(next);
                if (FlowSequence.Last(left) is Operations { Block: var prefix })
                {
                    if (TryFor(prefix, right, out var counted)) right = counted;
                    if (TryUsing(function, prefix, right, out var resource)) right = resource;
                }
                return new Sequence(left, right);
            case While loop:
                return AnnotateEnumeratorIteration(function, loop with { Body = Visit(loop.Body) });
            case Forever forever:
                if (ExtractExit(forever.Body, out var guard, out var rest, out var exit) && rest != null)
                    return new Sequence(new While(guard, Visit(rest)), Visit(exit));
                return new Forever(Visit(forever.Body));
            // 有标签的外层循环仍是 continue 的目标，不能把其首个分支移出标签。
            case Label { Iteration: true, Body: Forever outer } label:
                return label with { Body = new Forever(Visit(outer.Body)) };
            default:
                return RewriteChildren(flow, Visit);
        }

        bool TryFor(ILBlock prefix, Flow following, out Flow result)
        {
            result = following;
            if (following is Sequence seq && TryFor(prefix, seq.First, out var start))
            {
                result = seq with { First = start };
                return true;
            }
            if (following is For translated)
            {
                result = (Flow?)MatchArrayIteration(function, prefix, translated) ?? translated;
                return true;
            }
            if (following is not While loop || ContainsContinue(loop.Body) ||
                FlowSequence.Last(loop.Body) is not Operations { Block: var tail } ||
                CountedLoop(prefix.Statements, loop.Condition, tail.Statements.LastOrDefault(), loop.Body) is not { } counted)
                return false;
            tail.Statements.RemoveAt(tail.Statements.Count - 1);
            result = (Flow?)MatchArrayIteration(function, prefix, counted) ?? counted;
            return true;
        }
    }

    /// <summary>把单一计数器的初始化和步进移入 JS for 头。匹配失败时不改动前置语句。</summary>
    /// <remarks>ILSpy 已标记 For 时步进来自独立的 continue 目标。
    /// 倒序循环也可能保留为 While，调用方须先排除绕过步进的 continue。</remarks>
    internal static For? CountedLoop(List<StLoc>? prefix, Guard guard, StLoc? step, Flow body)
    {
        if (step is not { Variable: { Kind: VariableKind.Local, AddressCount: 0,
                StoreCount: 2, StackType: StackType.Int32 } counter,
                Value: Instruction { Operation: BoundBinary { Op: IrBinaryOp.Add or IrBinaryOp.Sub },
                    Children: [LdLoc read, Instruction { Operation: BoundLoadConst }] } } ||
            read.Variable != counter || !guard.Test.Reads(counter) ||
            prefix?.LastOrDefault() is not { } init || init.Variable != counter || init.Reads(counter))
            return null;
        prefix.RemoveAt(prefix.Count - 1);
        counter.IsCounter = true;
        return new For(init, guard, step, body);
    }

    // Early returns can make a pre-test loop look infinite during region
    // reduction. Only a leading test with no preceding work can move to the
    // while header. Its return arm then becomes the loop's continuation.
    private static bool ExtractExit(Flow flow, out Guard guard, out Flow? rest, out Flow exit)
    {
        if (flow is Sequence(Operations { Block.Statements.Count: 0 }, Choice choice) &&
            (choice.Yes is null || choice.No is null) &&
            (choice.Yes ?? choice.No) is Operations { Block.Exit.End: MethodReturn } arm)
        {
            guard = new Guard(choice.Test, choice.Yes is null);
            rest = null;
            exit = arm;
            return true;
        }
        if (flow is Sequence(var first, var next) && ExtractExit(first, out guard, out rest, out exit))
        {
            rest = rest == null ? next : new Sequence(rest, next);
            return true;
        }
        guard = null!;
        rest = exit = null!;
        return false;
    }

    // A successful newobj cannot yield null. Elide only the null guard of a
    // known Dispose call. Every other resource keeps its guard and the exact
    // verified receiver. The protected region, including CLR search policy and
    // every other cleanup statement, remains verbatim.
    private static bool TryUsing(StructuredMethodIr function, ILBlock prefix, Flow following, out Flow result)
    {
        result = following;
        if (following is Sequence sequence)
        {
            if (!TryUsing(function, prefix, sequence.First, out var first)) return false;
            result = sequence with { First = first };
            return true;
        }
        if (following is not Protected { Fault: false, Cleanup: Sequence(
                Operations { Block.Statements.Count: 0 }, Choice choice) } region ||
            prefix.Statements.LastOrDefault() is not { } store ||
            store.Variable is not { AddressCount: 0, StoreCount: 1 } resource ||
            resource.Kind == VariableKind.Merge ||
            !TryGuardedDispose(choice, resource, out var dispose)) return false;

        if (store.Value is Instruction { Operation: BoundNewObj { IsValueType: false } })
        {
            result = region with { Cleanup = dispose };
            function.Rewrites++;
            function.Decisions.Add("using: non-null resource");
            return true;
        }
        return false;
    }

    private static bool TryGuardedDispose(Choice choice, ILVariable resource, out Flow dispose)
    {
        dispose = null!;
        if (choice.Test is not { End: Predicate { ConditionType: StackType.Object } check, Children: [LdLoc tested] } ||
            tested.Variable != resource) return false;

        Flow? present = check.BranchWhenTrue ? choice.Yes : choice.No;
        Flow? absent = check.BranchWhenTrue ? choice.No : choice.Yes;
        if (absent is Operations { Block.Statements.Count: 0, Block.Exit.End: FallThrough }) absent = null;
        if (absent is not null || present is not Operations { Block: {
                Statements: [{ Variable: null, Value: Instruction { Operation: BoundCall call, Children: [LdLoc receiver] } }],
                Exit.End: FallThrough } } ||
            receiver.Variable != resource || !CallTargetFacts.IsDisposeCall(call, out _)) return false;

        dispose = present;
        return true;
    }

    // 只检查本层循环。若 continue 直接返回条件，提取步进会使它多执行一次。
    private static bool ContainsContinue(Flow? flow) => flow switch
    {
        LoopTransfer transfer => transfer.Continue,
        Exit { Continue: true } => true,
        Dispatch dispatch => dispatch.Arms.Any(ContainsContinue),
        Sequence sequence => ContainsContinue(sequence.First) || ContainsContinue(sequence.Next),
        Choice choice => ContainsContinue(choice.Yes) || ContainsContinue(choice.No),
        Selection selection => selection.Arms.Any(arm => ContainsContinue(arm.Body)),
        Label { Iteration: false } label => ContainsContinue(label.Body),
        Protected region => ContainsContinue(region.Body) || ContainsContinue(region.Cleanup) ||
            region.Handlers.Any(h => ContainsContinue(h.Body)),
        _ => false
    };
}
