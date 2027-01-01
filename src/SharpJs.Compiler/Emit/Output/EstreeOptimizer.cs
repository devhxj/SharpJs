using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

/// <summary>Bottom-up rewrites on generated ESTree. Keep statements and block
/// scopes intact so that lexical bindings, source maps and trivia stay aligned.</summary>
internal sealed class EstreeOptimizer : AstRewriter
{
    public static Module Optimize(Module program) => (Module)new EstreeOptimizer().Visit(program);

    private readonly Stack<Node> scopes = new();

    public override object Visit(Node node)
    {
        var scoped = node is IFunction or BlockStatement;
        if (scoped) scopes.Push(node);
        var updated = (Node)base.Visit(node is LogicalExpression testChain ? Associate(testChain) : node)!;
        if (scoped) scopes.Pop();
        Node result = updated switch
        {
            ConditionalExpression choice => Simplify(choice),
            CallExpression { Optional: false, Callee: Identifier { Name: "BigInt" } name, Arguments: [Expression value] } call
                when Bindings.JsGlobal.IsReference(name) => JsEmitter.BigIntConstant(value) ?? call,
            // && 和 || 返回值。直接取出成员表达式会恢复引用身份，改变后续调用的 this。
            LogicalExpression { Left: BooleanLiteral left, Operator: Operator.LogicalAnd or Operator.LogicalOr } test
                when left.Value != (test.Operator == Operator.LogicalAnd) => left,
            LogicalExpression { Left: BooleanLiteral, Operator: Operator.LogicalAnd or Operator.LogicalOr } test
                when JsEmitter.IsBooleanExpression(test.Right) => test.Right,
            // (x ?? null) ?? f() 的中间 null 仍然会进入回退分支。不能提前计算 f()。
            LogicalExpression { Operator: Operator.NullishCoalescing, Left: LogicalExpression
                { Operator: Operator.NullishCoalescing, Right: NullLiteral } inner } outer =>
                new LogicalExpression(Operator.NullishCoalescing, inner.Left, outer.Right),
            LogicalExpression { Operator: Operator.NullishCoalescing } fallback when NonNull(fallback.Left) => fallback.Left,
            LogicalExpression { Operator: Operator.NullishCoalescing, Left: ConditionalExpression choice }
                fallback when choice.Alternate is NullLiteral && NonNull(choice.Consequent) =>
                new ConditionalExpression(choice.Test, choice.Consequent, fallback.Right),
            LogicalExpression { Operator: Operator.NullishCoalescing, Left: ConditionalExpression choice }
                fallback when choice.Consequent is NullLiteral && NonNull(choice.Alternate) =>
                new ConditionalExpression(choice.Test, fallback.Right, choice.Alternate),
            NonLogicalBinaryExpression { Operator: Operator.StrictEquality or Operator.StrictInequality } comparison =>
                SimplifyComparison(comparison),
            MemberExpression member => SimplifyMember(member),
            NonLogicalBinaryExpression { Operator: Operator.BitwiseOr, Right: NumericLiteral { Value: 0 } } cast
                when SignedInteger(cast.Left) => cast.Left,
            NonUpdateUnaryExpression { Operator: Operator.LogicalNot } negation => Negate(negation.Argument, negation),
            AssignmentExpression { Operator: Operator.Assignment, Left: Identifier slot,
                Right: LogicalExpression { Operator: Operator.NullishCoalescing, Left: Identifier read } fallback }
                when slot.Name == read.Name && IsLocal(slot.Name) =>
                new AssignmentExpression(Operator.NullishCoalescingAssignment, slot, fallback.Right),
            AssignmentExpression { Operator: Operator.Assignment, Left: Identifier target,
                Right: NonLogicalBinaryExpression { Left: Identifier source } binary } when
                target.Name == source.Name && CompoundOperator(binary.Operator) is { } compound && IsLocal(target.Name) =>
                new AssignmentExpression(compound, target, binary.Right),
            _ => updated
        };
        if (result != node && node.UserData != null && result.UserData == null) result.UserData = node.UserData;
        return result;
    }

    /// <summary>相同的短路运算符总是从左向右读取，停在同一操作数并交付原值。</summary>
    /// <remarks>在访问孩子前旋转右链，避免逐层重建已处理的长链。混合 ??、||、&& 必须保留原来的分组。</remarks>
    private static LogicalExpression Associate(LogicalExpression test)
    {
        while (test.Right is LogicalExpression next && next.Operator == test.Operator)
        {
            // 旧右子树的起点仍是其首个操作数。保留更精确的子表达式来源。
            next.Left.UserData ??= next.UserData;
            test = new LogicalExpression(test.Operator,
                new LogicalExpression(test.Operator, test.Left, next.Left), next.Right);
        }
        return test;
    }

    private static MemberExpression SimplifyMember(MemberExpression member)
    {
        // 可选成员访问对 null 和 undefined 同样短路，计算属性键仍只在接收者存在时求值。
        // 不对可选调用的 callee 做同样替换，(obj.f ?? null)?.() 不应绑定 obj 作为 this。
        var receiver = member is { Optional: true, Object: LogicalExpression
            { Operator: Operator.NullishCoalescing, Left: var value, Right: NullLiteral } } ? value : member.Object;
        // (a?.b)?.c 的第二个访问也接受缺值。普通的 (a?.b).c 仍需保留链边界并在缺值时抛出。
        if (member.Optional && receiver is ChainExpression chain) receiver = chain.Expression;
        if (member is { Computed: true, Property: StringLiteral key } &&
            receiver is not NumericLiteral && JsIdentifier.IsIdentifierName(key.Value))
            return new MemberExpression(receiver, new Identifier(key.Value), computed: false, optional: member.Optional);
        return receiver == member.Object ? member : new MemberExpression(receiver, member.Property, member.Computed, member.Optional);
    }

    // 仅合并同一局部绑定的读取和写回。成员访问、计算下标和全局访问可能再次触发用户代码。
    internal static Operator? CompoundOperator(Operator op) => op switch
    {
        Operator.Addition => Operator.AdditionAssignment,
        Operator.Subtraction => Operator.SubtractionAssignment,
        Operator.Multiplication => Operator.MultiplicationAssignment,
        Operator.Division => Operator.DivisionAssignment,
        Operator.Remainder => Operator.RemainderAssignment,
        Operator.BitwiseOr => Operator.BitwiseOrAssignment,
        Operator.BitwiseAnd => Operator.BitwiseAndAssignment,
        Operator.BitwiseXor => Operator.BitwiseXorAssignment,
        Operator.LeftShift => Operator.LeftShiftAssignment,
        Operator.RightShift => Operator.RightShiftAssignment,
        Operator.UnsignedRightShift => Operator.UnsignedRightShiftAssignment,
        _ => null
    };

    // 成功求值的非短路二元运算只产生非空原始值。保留原操作数及其可能抛出的异常。
    private static bool NonNull(Expression expression) => expression is
        StringLiteral or TemplateLiteral or BooleanLiteral or NumericLiteral or BigIntLiteral or
        NonLogicalBinaryExpression or NonUpdateUnaryExpression { Operator: not Operator.Void } ||
        // 只信任由发射器或模板标记的内建转换。同名的用户函数可以返回空值。
        Bindings.JsGlobal.ConvertsToPrimitive(expression) ||
        expression is LogicalExpression { Operator: Operator.NullishCoalescing } coalesced && NonNull(coalesced.Right);

    // 严格比较另一侧必定有值时，null 和 undefined 均不相等。只移除无副作用的 null 默认值，
    // 相互比较两个未知值时仍要保留两侧的空值归一化。
    private static Expression SimplifyComparison(NonLogicalBinaryExpression comparison)
    {
        if (comparison.Left is NumericLiteral l && comparison.Right is NumericLiteral r)
            return JsEmitter.ExprBoolean((comparison.Operator == Operator.StrictEquality) == (l.Value == r.Value));
        // 只在 0/1 已由比较或条件的两臂证明时移除转换。任意 i4 的 2 也为真，但并不等于 1。
        if (comparison.Right is NumericLiteral { Value: 0 or 1 } number && BooleanSource(comparison.Left) is { } source)
            return (comparison.Operator == Operator.StrictEquality) == (number.Value == 1) ? source : Negate(source);
        if (comparison.Left is NumericLiteral { Value: 0 or 1 } leftNumber && BooleanSource(comparison.Right) is { } rightSource)
            return (comparison.Operator == Operator.StrictEquality) == (leftNumber.Value == 1) ? rightSource : Negate(rightSource);
        if (NonNull(comparison.Right) && comparison.Left is
            LogicalExpression { Operator: Operator.NullishCoalescing, Right: NullLiteral } left)
            return new NonLogicalBinaryExpression(comparison.Operator, left.Left, comparison.Right);
        if (NonNull(comparison.Left) && comparison.Right is
            LogicalExpression { Operator: Operator.NullishCoalescing, Right: NullLiteral } right)
            return new NonLogicalBinaryExpression(comparison.Operator, comparison.Left, right.Left);
        return comparison;
    }

    private static Expression? BooleanSource(Expression value) => value switch
    {
        NonLogicalBinaryExpression { Operator: Operator.BitwiseOr, Left: var test, Right: NumericLiteral { Value: 0 } }
            when JsEmitter.IsBooleanExpression(test) => test,
        ConditionalExpression { Consequent: NumericLiteral { Value: 1 }, Alternate: NumericLiteral { Value: 0 } } choice
            when JsEmitter.IsBooleanExpression(choice.Test) => choice.Test,
        _ => null
    };

    private static Expression Negate(Expression value, NonUpdateUnaryExpression? original = null) => value switch
    {
        BooleanLiteral literal => JsEmitter.ExprBoolean(!literal.Value),
        NumericLiteral number => JsEmitter.ExprBoolean(number.Value == 0 || double.IsNaN(number.Value)),
        NonLogicalBinaryExpression { Operator: Operator.StrictEquality } eq =>
            new NonLogicalBinaryExpression(Operator.StrictInequality, eq.Left, eq.Right),
        NonLogicalBinaryExpression { Operator: Operator.StrictInequality } ne =>
            new NonLogicalBinaryExpression(Operator.StrictEquality, ne.Left, ne.Right),
        // 不反转大小比较，NaN 会使两个方向都为假。!!x 也只有在 x 已是布尔值时才能消失。
        NonUpdateUnaryExpression { Operator: Operator.LogicalNot } not when JsEmitter.IsBooleanExpression(not.Argument) =>
            not.Argument,
        ConditionalExpression { Consequent: NumericLiteral { Value: 1 }, Alternate: NumericLiteral { Value: 0 } } choice =>
            Negate(choice.Test),
        _ => original ?? new NonUpdateUnaryExpression(Operator.LogicalNot, value)
    };

    // Only a primitive numeric operand rules out BigInt arithmetic. In
    // particular, removing |0 from an arbitrary a & b could hide a TypeError.
    private static bool SignedInteger(Expression e) => e switch
    {
        NumericLiteral n => n.Value == (int)n.Value && BitConverter.DoubleToInt64Bits(n.Value) != long.MinValue,
        NonUpdateUnaryExpression { Operator: Operator.UnaryNegation, Argument: NumericLiteral { Value: > 0 } n } =>
            -n.Value == (int)-n.Value,
        ConditionalExpression { Consequent: NumericLiteral { Value: 1 }, Alternate: NumericLiteral { Value: 0 } } => true,
        NonLogicalBinaryExpression { Operator: Operator.BitwiseAnd or Operator.BitwiseOr or Operator.BitwiseXor
            or Operator.LeftShift or Operator.RightShift } b => b.Right is NumericLiteral || b.Left is NumericLiteral,
        _ => false
    };

    private bool IsLocal(string name)
    {
        foreach (var scope in scopes)
        {
            if (scope is IFunction function)
                return function.Params.Any(p => p is Identifier parameter && parameter.Name == name);
            foreach (var statement in ((BlockStatement)scope).Body)
                if (statement is VariableDeclaration declaration &&
                    declaration.Declarations.Any(d => d.Id is Identifier local && local.Name == name)) return true;
        }
        return false;
    }

    private Expression Simplify(ConditionalExpression choice)
    {
        var test = choice.Test;
        var yes = choice.Consequent;
        var no = choice.Alternate;
        // 仅合并本函数形参或局部的重复读取。内联模板中的全局标识符可能触发 getter，
        // 明确写出的宽松相等还必须保留 document.all 的特殊行为。
        if (test is NonLogicalBinaryExpression { Left: LogicalExpression
                { Operator: Operator.NullishCoalescing, Left: Identifier id, Right: NullLiteral }, Right: NullLiteral,
                Operator: Operator.StrictInequality or Operator.StrictEquality } guard)
        {
            var present = guard.Operator == Operator.StrictInequality ? yes : no;
            var missing = guard.Operator == Operator.StrictInequality ? no : yes;
            if (present is LogicalExpression { Operator: Operator.NullishCoalescing } coalesced)
                present = coalesced.Left;
            if (present is Identifier read && read.Name == id.Name && IsLocal(id.Name))
                return new LogicalExpression(Operator.NullishCoalescing, id, missing);
        }
        if (yes is BooleanLiteral a && no is BooleanLiteral b && a.Value != b.Value)
        {
            if (!a.Value) return Negate(test);
            return JsEmitter.IsBooleanExpression(test) ? test : new NonUpdateUnaryExpression(Operator.LogicalNot, Negate(test));
        }
        if (yes is Identifier first && no is Identifier second && first.Name == second.Name)
            return new SequenceExpression(NodeList.From<Expression>(test, first));
        return choice;
    }
}
