using SharpJs.Compiler.Bindings;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class WhitelistOptimization
{
    private sealed partial class Visitor
    {
        /// <summary>不可变字符串在当前控制流路径上的最小长度和已检查下标。只追踪不可重新绑定的接收者。</summary>
        private sealed record TextBound(ILVariable Text, int Minimum, ILVariable? Index, bool Strict, TextBound? Outer);

        private TextBound? bound;
        private LoopEntryChecks? entryChecks;

        /// <summary>两个平台都按 UTF-16 码元索引。JS 越界读取返回 NaN，必须先证明范围才能内联。</summary>
        private bool InlineTextAccess(Instruction node, BoundCall call, ScalarRewrite operation)
        {
            if (operation == ScalarRewrite.StringSlice) return InlineSlice(node, call);
            if (node.ResultType != StackType.Int32) return false;
            if (operation == ScalarRewrite.StringNullOrEmpty)
            {
                if (node.Children is not [{ ResultType: StackType.Object }]) return false;
                // 参数的验证签名限定为 string。空串、null 和宿主缺参都是假值，非空字符串都是真值。
                node.InlineCall(Expressions.EmptyText);
                return true;
            }
            if (operation == ScalarRewrite.StringLength)
            {
                if (node.Children is not [var receiver]) return false;
                node.NonNullResult = true;
                if (ReadSliceLength(node, call, receiver)) return true;
                hasGuardedRead = true;
                if (StableText(receiver) is { } input && HasBound(input.Variable)) input.NonNull = true;
                // null.length 会抛出原生 TypeError。保留统一的 CLR 判空，且只求一次接收者。
                if (!ReferenceFacts.NonNull(receiver)) node.Children[0] = LoopEntryChecks.Check(receiver);
                node.Rewrite(NativeLength(call));
                return true;
            }
            if (operation != ScalarRewrite.StringCharacter ||
                node.Children is not [var text, var offset] || !InRange(text, offset)) return false;
            node.Rewrite(call with { Target = new IrInlineCallTarget(Expressions.Character),
                IntegerRange = new(char.MinValue, char.MaxValue) });
            return true;
        }

        private static BoundCall NativeLength(BoundCall call) => call with
            { Target = new IrInlineCallTarget(LengthFacts.Text), IntegerRange = new(0, int.MaxValue) };

        private bool HasBound(ILVariable slot)
        {
            for (var fact = bound; fact != null; fact = fact.Outer)
                if (fact.Text == slot) return true;
            return false;
        }

        private static LdLoc? StableText(ILInstruction value) =>
            value is LdLoc { IsAddress: false, Variable: { StableObject: true } slot } input &&
            (slot.Kind == VariableKind.Parameter || slot.DeclareAtStore) ? input : null;

        // 只复用当前阶段核准的模板实例，宿主自定义的相似表达式不能引入长度证明。
        private static ILInstruction? InputOf(ILInstruction value, InlineTemplate operation) =>
            value is Instruction { Operation: BoundCall { Target: IrInlineCallTarget target }, Children: [var input] }
            && target.Template == operation ? input : null;

        private static LdLoc? LengthReceiver(ILInstruction value) => InputOf(value, LengthFacts.Text) switch
        {
            Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.NullCheck }, Children: [var receiver] } =>
                StableText(receiver),
            { } input => StableText(input),
            _ => null
        };

        private int MinimumLength(ILInstruction text)
        {
            int minimum = ReferenceFacts.Source(text) switch
            {
                Instruction { Operation: BoundLoadConst { Value: string literal } } => literal.Length,
                InterpolatedStringValue interpolation => interpolation.Literals.Sum(part => part.Length),
                _ => 0
            };
            if (text is LdLoc { IsAddress: false } input)
                for (var fact = bound; fact != null; fact = fact.Outer)
                    if (fact.Text == input.Variable) minimum = Math.Max(minimum, fact.Minimum);
            return minimum;
        }

        private bool InRange(ILInstruction text, ILInstruction offset, bool allowEnd = false)
        {
            int minimum = MinimumLength(text);
            if (text is LdLoc { IsAddress: false } input)
            {
                for (var fact = bound; fact != null; fact = fact.Outer)
                {
                    if (fact.Text != input.Variable) continue;
                    if ((fact.Strict || allowEnd) && offset is LdLoc { IsAddress: false } index &&
                        index.Variable == fact.Index) return true;
                }
                // ^0 恰好越界。不能把另一个字符串的 Length 当作当前接收者的上界。
                if (DistanceFromEnd(input.Variable, offset, minimum) != null) return true;
            }
            return Int32Range.Of(offset) is { Min: >= 0 } indexRange &&
                (indexRange.Max < minimum || allowEnd && minimum > 0 && indexRange.Max == minimum);
        }

        private static ILInstruction? DistanceFromEnd(ILVariable input, ILInstruction offset, int minimum) =>
            LengthFacts.FromEnd(offset, minimum) is { } end && LengthReceiver(end.Length)?.Variable == input
                ? end.Distance : null;

        protected override void VisitForBody(For loop, Scope scope)
        {
            if (LoopRecovery.IndexLimit(loop) is not Instruction length || LengthReceiver(length) is not { } input)
            {
                base.VisitForBody(loop, scope);
                return;
            }
            if (loop.Start.Variable!.LoopScoped && !ReferenceFacts.NonNull(input))
                (entryChecks ??= new()).Add(loop, input, length);
            GuardText(input, 1, loop.Start.Variable, () => Visit(loop.Body, scope));
        }

        protected override void WithFact(Transfer test, bool positive, Action visit)
        {
            if (test is { End: Predicate predicate, Children: [var value] })
            {
                bool truth = predicate.BranchWhenTrue == positive;
                if (!truth && InputOf(value, Expressions.EmptyText) is { } tested && StableText(tested) is { } nonEmpty)
                {
                    GuardText(nonEmpty, 1, null, visit);
                    return;
                }
                if (truth && predicate.ConditionType == StackType.Object && StableText(value) is { } present)
                {
                    GuardText(present, 0, null, visit);
                    return;
                }
            }
            if (Int32Range.CheckedIndex(test, positive) is (var index, var limit, var strict) && LengthReceiver(limit) is { } text)
            {
                GuardText(text, strict ? 1 : 0, index, visit, strict);
                return;
            }
            if (LengthTest(test, positive) is { } length)
            {
                GuardText(length.Text, length.Minimum, null, visit);
                return;
            }
            visit();
        }

        private static (LdLoc Text, int Minimum, bool NonEmptyTest)? LengthTest(Transfer test, bool positive) =>
            LengthFacts.Minimum(test, positive) is { } bound && LengthReceiver(bound.Value) is { } text
                ? (text, bound.Minimum, bound.NonEmptyTest) : null;

        /// <summary>将同一只读字符串的判空和正长度测试合并。仅检查 null 不能排除空串。</summary>
        private static ILInstruction? FoldTextTest(ILInstruction value)
        {
            if (value is LogicalTest logical)
            {
                var right = logical.Right;
                bool required = logical.And == logical.RightPositive;
                // 列表模式还要继续匹配元素。只合并最左侧两个测试，保留后面的短路顺序。
                if (right.Children is [LogicalTest tail] && tail.And == required &&
                    Combined(logical.Left, logical.And, tail.Left, required, logical.And) is { } first)
                    return new LogicalTest(first, tail.Right, logical.And,
                        tail.RightPositive == logical.RightPositive);
                if (Combined(logical.Left, logical.And, right, required, logical.And) is { } test)
                    return new ComparisonValue(test);
            }
            if (value is ShortCircuitValue { Right: ComparisonValue { Children: [Transfer comparison] } } shortCircuit &&
                Combined(shortCircuit.Test, shortCircuit.And == shortCircuit.Positive, comparison,
                    shortCircuit.And, shortCircuit.And) is { } combined)
                return new ComparisonValue(combined);
            return null;

            static Transfer? Combined(Transfer left, bool present, Transfer right, bool positive, bool and)
            {
                (left, present) = left.UnderlyingCondition(present);
                if (left is not { End: Predicate { ConditionType: StackType.Object } predicate, Children: [var input] } ||
                    predicate.BranchWhenTrue != present || StableText(input) is not { } receiver ||
                    LengthTest(right, positive) is not { NonEmptyTest: true } length ||
                    receiver.Variable != length.Text.Variable) return null;
                var empty = new Instruction(new BoundCall(StackType.Int32, new IrInlineCallTarget(Expressions.EmptyText), 1, false),
                    StackType.Int32, [input], left.Origin);
                return new Transfer(new Predicate(!and), [empty], left.Origin);
            }
        }

        private void GuardText(LdLoc text, int minimum, ILVariable? index, Action visit, bool strict = true)
        {
            var previous = bound;
            bound = new(text.Variable, minimum, index, strict, previous);
            visit();
            bound = previous;
        }
    }
}
