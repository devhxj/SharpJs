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
                if (Last(before) is Operations prefixBlock && after is Selection { Selector: LdLoc selector } sw &&
                    selector.Variable is { Kind: VariableKind.Local, IsSingleDefinition: true, LoadCount: 1 } local &&
                    prefixBlock.Block.Statements.LastOrDefault() is { } definition && definition.Variable == local &&
                    ILInlining.TryInline(sw.Test, local, definition.Value))
                {
                    prefixBlock.Block.Statements.RemoveAt(prefixBlock.Block.Statements.Count - 1);
                    local.StoreCount = local.LoadCount = 0;
                }
                if (Last(before) is Operations head &&
                    (TryCoalescingAssignment(function, head.Block, after) ?? TryCoalesce(function, head.Block, after)
                        ?? TryNullPropagation(function, head.Block, after)) is { } simplified)
                    return new Sequence(before, simplified);
                if (Last(before) is Selection selection && Returned(after) is LdLoc load &&
                    InlineReturns(function, selection, load.Variable))
                    return before;
                return flow;
            case Choice(var test, { } yes, { } no):
                var branch = test;
                if (MergeGuard(branch, yes, no) is { } selectionWithGuard) return selectionWithGuard;
                if (Returned(yes) is { } a && Returned(no) is { } b)
                    return new ReturnValue(Select(branch, a, b));
                if (Assigned(yes) is { Variable: { AddressCount: 0 } variable } l &&
                    Assigned(no) is { } r && r.Variable == variable && variable.Kind is VariableKind.Merge or VariableKind.Local)
                {
                    variable.StoreCount--;
                    return new AssignValue(new StLoc(variable, Select(branch, l.Value, r.Value), branch.Origin));
                }
                return ReduceNesting(test, yes, no);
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
            if (no is Instruction { Operation: BoundLoadConst { Value: 0 } } && IsBoolean(yes))
                return new ShortCircuitValue(test, true, true, yes);
            if (yes is Instruction { Operation: BoundLoadConst { Value: 0 } } && IsBoolean(no))
                return new ShortCircuitValue(test, false, true, no);
            if (yes is Instruction { Operation: BoundLoadConst { Value: 1 } } && IsBoolean(no))
                return new ShortCircuitValue(test, true, false, no);
            if (no is Instruction { Operation: BoundLoadConst { Value: 1 } } && IsBoolean(yes))
                return new ShortCircuitValue(test, false, false, yes);
            return new ConditionalValue(test, yes, no);
        }

        bool IsBoolean(ILInstruction value) => value switch
        {
            ShortCircuitValue or ComparisonValue => true,
            Instruction { Operation: BoundCall { Target: IrModuleCallTarget { ReturnMarshal.Kind: Emit.ValueKind.Boolean } } } => true,
            Instruction { Operation: BoundBinary { Op: IrBinaryOp.Ceq or IrBinaryOp.Cgt or IrBinaryOp.CgtUn or IrBinaryOp.Clt or IrBinaryOp.CltUn } } => true,
            LdLoc { Variable: { Kind: VariableKind.Parameter } v } => function.Method.Parameters[v.Index].Marshal.Kind == Emit.ValueKind.Boolean,
            LdLoc { Variable: { Kind: VariableKind.Local } v } => function.Method.Locals[v.Index].Marshal.Kind == Emit.ValueKind.Boolean,
            _ => false
        };

        static Flow Last(Flow f) => f is Sequence s ? Last(s.Next) : f;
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
