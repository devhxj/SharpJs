// Copyright (c) 2017 Daniel Grunwald
// Copyright (c) 2026 Siegfried Pammer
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


// Adapted from StatementTransform.RequestRerun and ExpandNestedConditionals.
// A successful rerun consumes a definition, so no fixed point limit is needed.
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>从相邻语句的使用点向前消耗单次定义，只重试受影响的后缀。</summary>
internal static class StatementTransform
{
    // Retry the affected suffix after consuming a definition. Scan from the
    // consumer; a removed definition can expose the previous one. The prefix
    // ends at the first barrier, and a loop test is never a consumer here.
    internal static Flow Run(StructuredMethodIr function, Flow flow)
    {
        if (flow is While or For or ForEach or DoWhile or Forever)
            return RewriteChildren(flow, body => ReturnTransform.RemoveRedundantContinue(Run(function, body)));
        flow = RewriteChildren(flow, nested => Run(function, nested));
        if (flow is Choice choice) return ReturnTransform.SimplifyChoice(choice);
        // 末尾的 continue 可被循环恢复消掉。若 try 内已无行为，只执行一次自然退出的 finally。
        if (flow is Protected { Handlers.Length: 0, Fault: false, Search: false, Register: false, Cleanup: { } cleanup } region &&
            ReturnTransform.Empty(region.Body)) return cleanup;
        if (flow is ReturnValue result) return Expand(result.Value);
        return flow is Sequence sequence ? InlineSequence(function, sequence) : flow;
    }

    /// <summary>仅重试当前顺序节点的相邻写读。内联后的表达式仍在原来的控制流路径上执行。</summary>
    internal static Flow InlineSequence(StructuredMethodIr function, Sequence sequence)
    {
        var (before, after) = sequence;
        if (after is Sequence(Choice check, var next) &&
            NullExpressionTransform.TryCoalesceMerge(function, FlowSequence.Last(before), check))
            after = next;
        else if (after is Choice tail && NullExpressionTransform.TryCoalesceMerge(function, FlowSequence.Last(before), tail))
            return before;
        while (true)
        {
            var last = FlowSequence.Last(before);
            if (last is not Operations { Block: { Statements.Count: 0, Exit.End: not MethodReturn } })
            {
                // 测试已被 Choice 或条件表达式接管，原出口不再独立执行。
                var store = last is Operations { Block: { Exit.End: Predicate or Comparison, Statements: [.., var final] } }
                    ? final : FlowSequence.TrailingStore(last);
                if (store?.Variable is not { IsSingleDefinition: true, LoadCount: 1 } variable ||
                    variable.Kind is not (VariableKind.Merge or VariableKind.StackSlot) && !(variable.Kind == VariableKind.Local &&
                        variable.StackType == store.Value.ResultType && !function.Method.Locals[variable.Index].IsByRef &&
                        variable.StackType is not (StackType.ManagedRef or StackType.ValueType)))
                    break;

                // Only consume an actual operand of the next statement. The
                // old branch at the end of Operations may have been folded.
                var first = FlowSequence.First(after);
                ILInstruction? consumer = first switch
                {
                    Operations { Block.Statements: [var statement, ..] } => statement,
                    Operations { Block.Exit: { End: MethodReturn } ret } => ret,
                    AssignValue a => a.Store,
                    ReturnValue r => r.Value,
                    Selection s => s.Test,
                    Choice c => c.Test,
                    _ => null
                };
                if (after is ReturnValue { Value: LdLoc read } && read.Variable == variable)
                    after = Expand(store.Value);
                else if (consumer is null || !ILInlining.TryInline(consumer, variable, store.Value))
                {
                    // 后续表达式可能先读被初始化器修改的值，因而不能推迟求值。
                    // 此时相邻语句消费唯一读点，可以把原先跨分支的合流声明移到唯一写点。
                    if (variable is { Kind: VariableKind.Merge, LambdaScoped: false } && consumer?.Reads(variable) == true)
                        variable.DeclareAtStore = variable.InitializedBeforeUse = true;
                    break;
                }
                else if (after is Operations { Block: { Statements.Count: 0, Exit: { End: MethodReturn, Children: [var value] } } })
                    after = Expand(value);
                variable.StoreCount = variable.LoadCount = 0;
                if (variable.Kind == VariableKind.Merge) function.Merges.Remove(variable);
                function.Rewrites++;
                if (last is Operations operations)
                {
                    operations.Block.Statements.RemoveAt(operations.Block.Statements.Count - 1);
                    function.Revisited++;
                    continue;
                }
            }
            if (DropLast(before) is not { } prefix) return after;
            before = prefix;
        }
        // 原出口的比较已并入条件值，两个语句列表间不再有分支。恢复同一序列后，
        // 局部向量的初始化器可以看到连续的写入。保留后一块的出口及其执行位置。
        if (before is Operations { Block: { Exit.End: Predicate or Comparison, Terminates: false } preceding } &&
            FlowSequence.First(after) is Operations continuation)
        {
            continuation.Block.Statements.InsertRange(0, preceding.Statements);
            preceding.Statements.Clear();
            return after;
        }
        return new Sequence(before, after);

        static Flow? DropLast(Flow node) => node is Sequence s ?
            DropLast(s.Next) is { } tail ? new Sequence(s.First, tail) : s.First : null;
    }

    private static Flow Expand(ILInstruction value)
    {
        if (value is not ConditionalValue c ||
            c.WhenTrue is not ConditionalValue && c.WhenFalse is not ConditionalValue)
            return new ReturnValue(value);
        // Keep a single ternary compact. A returning arm of a nested
        // conditional is a guard and never needs to repeat the other arm.
        var yes = Expand(c.WhenTrue);
        var no = Expand(c.WhenFalse);
        if (c.WhenTrue is not ConditionalValue) return new Sequence(new Choice(c.Test, yes, null), no);
        if (c.WhenFalse is not ConditionalValue) return new Sequence(new Choice(c.Test, null, no), yes);
        return new Choice(c.Test, yes, no);
    }
}
