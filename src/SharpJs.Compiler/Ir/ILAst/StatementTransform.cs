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
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    internal static Flow RewriteChildren(Flow flow, Func<Flow, Flow> visit) => flow switch
    {
        Sequence s => new Sequence(visit(s.First), visit(s.Next)),
        Choice c => c with { Yes = c.Yes is null ? null : visit(c.Yes), No = c.No is null ? null : visit(c.No) },
        DoWhile l => l with { Body = visit(l.Body) },
        Forever l => new Forever(visit(l.Body)),
        While l => l with { Body = visit(l.Body) },
        For l => l with { Body = visit(l.Body) },
        ForEach l => l with { Body = visit(l.Body) },
        Label l => l with { Body = visit(l.Body) },
        Dispatch d => d with { Arms = [.. d.Arms.Select(visit)] },
        FilterResult or Exit or Resume => flow,
        Protected p => p with
        {
            Body = visit(p.Body),
            Handlers = [.. p.Handlers.Select(h => h with
            {
                Body = visit(h.Body), Filter = h.Filter == null ? null : visit(h.Filter)
            })],
            Cleanup = p.Cleanup == null ? null : visit(p.Cleanup)
        },
        Selection s => s with { Arms = [.. s.Arms.Select(a => a with { Body = visit(a.Body) })] },
        Operations or ReturnValue or AssignValue or LoopTransfer => flow,
        _ => throw new InvalidOperationException($"Missing flow traversal for {flow.GetType().Name}.")
    };

    // Retry the affected suffix after consuming a definition. Scan from the
    // consumer; a removed definition can expose the previous one. The prefix
    // ends at the first barrier, and a loop test is never a consumer here.
    private static Flow SimplifyStatements(StructuredMethodIr function, Flow flow)
    {
        flow = RewriteChildren(flow, nested => SimplifyStatements(function, nested));
        if (flow is ReturnValue result) return Expand(result.Value);
        if (flow is not Sequence(var before, var after)) return flow;
        while (true)
        {
            var last = before;
            while (last is Sequence left) last = left.Next;
            if (last is not Operations { Block: { Statements.Count: 0, Exit.End: not MethodReturn } })
            {
                var store = last switch
                {
                    AssignValue assignment => assignment.Store,
                    Operations { Block: { Exit.End: FallThrough, Statements: [.., var tail] } } => tail,
                    _ => null
                };
                if (store?.Variable is not { IsSingleDefinition: true, LoadCount: 1 } variable ||
                    variable.Kind != VariableKind.Merge && !(variable.Kind == VariableKind.Local &&
                        variable.StackType == store.Value.ResultType && !function.Method.Locals[variable.Index].IsByRef &&
                        variable.StackType is not (StackType.ManagedRef or StackType.ValueType)))
                    break;

                // Only consume an actual operand of the next statement. The
                // old branch at the end of Operations may have been folded.
                var first = after;
                while (first is Sequence right) first = right.First;
                ILInstruction? consumer = first switch
                {
                    Operations { Block.Statements: [var statement, ..] } => statement,
                    Operations { Block.Exit: { End: MethodReturn } ret } => ret,
                    AssignValue a => a.Store,
                    Selection s => s.Test,
                    Choice c => c.Test,
                    _ => null
                };
                if (after is ReturnValue { Value: LdLoc read } && read.Variable == variable)
                    after = Expand(store.Value);
                else if (consumer is null || !ILInlining.TryInline(consumer, variable, store.Value)) break;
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
        return new Sequence(before, after);

        static Flow? DropLast(Flow node) => node is Sequence s ?
            DropLast(s.Next) is { } tail ? new Sequence(s.First, tail) : s.First : null;

        static Flow Expand(ILInstruction value)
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
}
