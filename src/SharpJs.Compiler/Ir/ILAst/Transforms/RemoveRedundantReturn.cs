// Copyright (c) Daniel Grunwald
// Copyright (c) 2018 Siegfried Pammer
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


// Adapted from ILSpy RemoveRedundantReturn.ConvertReturnToFallthrough.
// Only descend into positions whose continuation is the method exit.
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在已确定的返回路径上缩减嵌套、内联返回值和消除末尾的空返回。</summary>
internal static partial class ReturnTransform
{
    // ILSpy ReduceNesting extracts a larger branch behind a terminating
    // guard. No exit needs to be cloned when the small arm already returns.
    internal static Flow ReduceNesting(Transfer test, Flow yes, Flow no)
    {
        if (IsGuard(yes) && NeedsLessNesting(no)) return new Sequence(new Choice(test, yes, null), no);
        if (IsGuard(no) && NeedsLessNesting(yes)) return new Sequence(new Choice(test, null, no), yes);
        return new Choice(test, yes, no);

        static bool IsGuard(Flow arm) => arm is Operations { Block: { Statements.Count: 0, Exit.End: MethodReturn } };
        static bool NeedsLessNesting(Flow arm) => arm is Sequence or Selection or
            Operations { Block.Statements.Count: > 1 };
    }

    internal static Flow RemoveRedundantReturn(Flow flow) => TrimTail(flow, iteration: false);

    /// <summary>只删除自然落到本轮末尾的 continue。循环步进和 do 的后置条件仍由循环自身执行。</summary>
    internal static Flow RemoveRedundantContinue(Flow body) => TrimTail(body, iteration: true);

    private static Flow TrimTail(Flow flow, bool iteration)
    {
        switch (flow)
        {
            case Operations { Block: { Exit.End: MethodReturn { HasValue: false }, Terminates: false } } tail when !iteration:
                return tail with { FallThrough = true };
            case LoopTransfer(true) when iteration:
                return new Operations(new ILBlock([], new Transfer(new FallThrough(), [], null)));
            case Sequence(var first, var next):
                var last = TrimTail(next, iteration);
                return Empty(last) ? TrimTail(first, iteration) : new Sequence(first, last);
            case Choice choice:
                var yes = choice.Yes is null ? null : TrimTail(choice.Yes, iteration);
                var no = choice.No is null ? null : TrimTail(choice.No, iteration);
                return SimplifyChoice(choice with { Yes = yes, No = no });
            case Protected region when iteration:
                // try 或 catch 正常完成与尾部 continue 经过同一 finally，不可改变过滤器、
                // 清理体或命名跳转。switch 的分支仍可能顺序落入下一段，也不能递归。
                return region with
                {
                    Body = RemoveRedundantContinue(region.Body),
                    Handlers = [.. region.Handlers.Select(h => h with { Body = RemoveRedundantContinue(h.Body) })]
                };
            default:
                return flow;
        }
    }

    /// <summary>删除自然落到同一后继的空分支。若条件可能抛错或写入，保留它的唯一一次求值。</summary>
    internal static Flow SimplifyChoice(Choice choice)
    {
        // 两个单臂条件的失败路径相同时合并为短路测试。保留两个 Transfer 的极性及各自的来源，
        // 让非空证明也能覆盖右侧操作数与内层主体。
        if (Empty(choice.No) && choice.Yes is Choice inner && Empty(inner.No) && !Empty(inner.Yes))
        {
            var both = new LogicalTest(choice.Test, inner.Test, true, true);
            return new Choice(new Transfer(new Predicate(true), [both], choice.Test.Origin), inner.Yes, null);
        }
        if (!Empty(choice.Yes)) return Empty(choice.No) ? choice with { No = null } : choice;
        if (!Empty(choice.No)) return choice with { Yes = null };
        if ((choice.Yes ?? choice.No) is not { } empty) return choice;
        return choice.Test.Children.All(static operand => SemanticHelper.IsPure(operand.Flags))
            ? empty : choice with { Yes = empty, No = null };
    }

    internal static bool Empty(Flow? flow) => flow switch
    {
        null => true,
        Operations { Block.Statements.Count: 0 } ops => ops.FallThrough || ops.Block.Exit.End is not MethodReturn,
        Sequence sequence => Empty(sequence.First) && Empty(sequence.Next),
        _ => false
    };
}
