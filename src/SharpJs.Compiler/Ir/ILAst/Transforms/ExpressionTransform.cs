using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Ir;

internal static partial class MethodStructurer
{
    // Reduce diamonds only when both arms exclusively produce a value. Keep
    // joins with multiple readers as a single assignment at the original site.
    private static Flow RecoverExpressions(StructuredMethodIr function, Flow flow)
    {
        flow = RewriteChildren(flow, nested => RecoverExpressions(function, nested));
        switch (flow)
        {
            case Sequence(var before, var after):
                var tail = FlowSequence.Last(before);
                if (tail is Operations prefixBlock && after is Selection { Selector: LdLoc selector } sw &&
                    selector.Variable is { Kind: VariableKind.Local, IsSingleDefinition: true, LoadCount: 1 } local &&
                    prefixBlock.Block.Statements.LastOrDefault() is { } definition && definition.Variable == local &&
                    ILInlining.TryInline(sw.Test, local, definition.Value))
                {
                    prefixBlock.Block.Statements.RemoveAt(prefixBlock.Block.Statements.Count - 1);
                    local.StoreCount = local.LoadCount = 0;
                }
                if (tail is Operations head &&
                    NullExpressionTransform.TryRewrite(function, head.Block, after) is { } simplified)
                    return new Sequence(before, simplified);
                if (tail is Selection selection && Returned(after) is LdLoc load &&
                    ReturnTransform.InlineReturns(function, selection, load.Variable))
                    return before;
                return flow;
            case Choice(var test, { } yes, { } no):
                if (MergeGuard(test, yes, no) is { } selectionWithGuard) return selectionWithGuard;
                if (Returned(yes) is { } a && Returned(no) is { } b)
                    return new ReturnValue(Select(test, a, b));
                if (Assigned(yes) is { Variable: { AddressCount: 0 } variable } l &&
                    Assigned(no) is { } r && r.Variable == variable && variable.Kind is VariableKind.Merge or VariableKind.Local)
                {
                    variable.StoreCount--;
                    return new AssignValue(new StLoc(variable, Select(test, l.Value, r.Value), test.Origin));
                }
                return ReturnTransform.ReduceNesting(test, yes, no);
            default: return flow;
        }

        ILInstruction Select(Transfer test, ILInstruction yes, ILInstruction no)
        {
            if (test is { End: Predicate { ConditionType: StackType.Object } branch, Children: [LdLoc load] } &&
                (branch.BranchWhenTrue ? yes : no) is LdLoc kept && load.Variable == kept.Variable &&
                load.Variable is { StackType: StackType.Object, AddressCount: 0 } &&
                (branch.BranchWhenTrue ? no : yes).ResultType == StackType.Object)
            {
                load.Variable.LoadCount--;
                return new NullCoalescingValue(load, branch.BranchWhenTrue ? no : yes, test.Origin);
            }
            return BooleanFacts.Conditional(function, test, yes, no);
        }

        static ILInstruction? Returned(Flow f) => f switch
        {
            Operations { Block: { Statements.Count: 0, Exit: { End: MethodReturn, Children: [var value] } } } => value,
            ReturnValue r => r.Value,
            Sequence(Operations { Block.Statements.Count: 0 }, var tail) => Returned(tail),
            _ => null
        };
        static StLoc? Assigned(Flow f) => f switch
        {
            Operations { Block: { Statements: [var store], Exit.End: FallThrough } } => store,
            AssignValue a => a.Store,
            _ => null
        };
    }
}
