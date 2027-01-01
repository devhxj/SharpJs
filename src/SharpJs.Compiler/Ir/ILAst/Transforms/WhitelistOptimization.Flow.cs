using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class WhitelistOptimization
{
    private sealed partial class Visitor
    {
        private Dictionary<ReturnValue, ReturnValue>? returns;
        private bool hasGuardedRead, hasGuard;
        private bool inlineReceivers;

        internal void Run()
        {
            Visit(function.Body, Root);
            entryChecks?.Apply(function);
            if (returns != null) function.Body = RewriteReturns(function.Body!);
            if (!inlineReceivers && !(hasGuard && hasGuardedRead)) return;
            var variables = new VariableAnalysis(function);
            variables.Recount();
            var before = function.Rewrites;
            function.Body = FoldFlow(function.Body!);
            if (function.Rewrites != before) variables.Recount();
            if (inlineReceivers)
            {
                // 块内定义不经过顺序节点。仍按原来的求值顺序和快照约束消耗单读临时量。
                new ILInlining.Neighbors(function, _ => false).Run();
                variables.Recount();
            }
            if (function.Rewrites != before) AssignVariableNames.NameMerges(function);
        }

        protected override void Visit(Flow? flow, Scope scope)
        {
            if (!VisitGuardedTail(flow, scope)) base.Visit(flow, scope);
            if (flow is Choice { Test.End: Predicate { ConditionType: StackType.Object } }) hasGuard = true;
            // 恢复后的直接返回值不再挂在 MethodReturn 的操作数上。延后替换叶节点，
            // 确保后续分支仍能读取原来的控制流与循环身份。
            if (flow is ReturnValue result && FoldValue(result.Value) is { } replacement)
                (returns ??= new(ReferenceEqualityComparer.Instance))[result] = new ReturnValue(replacement);
        }

        private Flow RewriteReturns(Flow flow)
        {
            if (flow is ReturnValue result && returns!.TryGetValue(result, out var replacement))
            {
                function.Rewrites++;
                return replacement;
            }
            return RewriteChildren(flow, RewriteReturns);
        }

        private ILInstruction? FoldValue(ILInstruction value)
        {
            if (value is LogicalTest or ShortCircuitValue) return FoldTextTest(value);
            return value is ConditionalValue choice ? FoldAccess(choice.Test, choice.WhenTrue, choice.WhenFalse) : null;
        }

        private ILInstruction? FoldAccess(Transfer test, ILInstruction yes, ILInstruction no)
        {
            if (NullableFacts.GuardedAccess(test, yes, no) is not { } access) return null;
            var input = ((LdLoc)test.Children[0]).Variable;
            input.LoadCount--;
            if (input.Kind is VariableKind.StackSlot or VariableKind.Merge) inlineReceivers = true;
            return access;
        }

        /// <summary>长度访问与普通成员访问均已解析，从最内层重建可选链。只合并返回值或同一变量的单次写入。</summary>
        private Flow FoldFlow(Flow flow)
        {
            flow = RewriteChildren(flow, FoldFlow);
            if (flow is Choice { Test.End: Predicate { ConditionType: StackType.Object }, Yes: { } yes, No: { } no } choice &&
                FlowSequence.JoinValues(choice.Test, yes, no, FoldAccess) is { } joined)
            {
                function.Rewrites++;
                if (joined is AssignValue { Store.Variable.Kind: VariableKind.Merge }) inlineReceivers = true;
                return joined;
            }
            if (flow is not Sequence sequence) return flow;
            if (FlowSequence.Last(sequence.First) is Choice { Test: { End: Predicate { ConditionType: StackType.Object } branch,
                Children: [LdLoc { IsAddress: false } input] } test } guard &&
                (guard.Yes == null || guard.No == null) && (guard.Yes ?? guard.No) is { } arm &&
                FlowSequence.Returned(arm) is { } returned)
            {
                if (FlowSequence.Returned(sequence.Next) is { } tail &&
                    (guard.Yes == null ? FoldAccess(test, tail, returned) : FoldAccess(test, returned, tail)) is { } result)
                {
                    function.Rewrites++;
                    return ReplaceGuard(sequence.First, result);
                }
                // s?.Length == null 在非空分支会先丢弃长度。只允许删除已通过同一变量判空的直接读取。
                if (branch.BranchWhenTrue == (guard.Yes == null) &&
                    sequence.Next is Operations { Block: { Statements: [{ Variable: null, Value: var unused }],
                        Exit: { End: MethodReturn, Children: [var fallback] } } } &&
                    LengthFacts.Receiver(unused)?.Variable == input.Variable)
                {
                    input.Variable.LoadCount--;
                    function.Rewrites++;
                    return ReplaceGuard(sequence.First, guard.Yes == null ? BooleanFacts.Conditional(function, test, fallback, returned) :
                        BooleanFacts.Conditional(function, test, returned, fallback));
                }

                // 前缀中可能还有接收者快照或其它副作用。只替换末尾的守卫，既有内联器判断能否移动快照。
                Flow ReplaceGuard(Flow node, ILInstruction value) => node is Sequence(var prefix, var rest)
                    ? StatementTransform.InlineSequence(function, new Sequence(prefix, ReplaceGuard(rest, value)))
                    : new ReturnValue(value);
            }
            return inlineReceivers ? StatementTransform.InlineSequence(function, sequence) : sequence;
        }
    }
}
