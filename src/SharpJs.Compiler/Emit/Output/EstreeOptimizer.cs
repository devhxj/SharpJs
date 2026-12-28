using Acornima;
using Acornima.Ast;

namespace SharpJs.Compiler.Emit;

/// <summary>Bottom-up rewrites on generated ESTree. Keep statements and block
/// scopes intact so that lexical bindings, source maps and trivia stay aligned.</summary>
internal sealed class EstreeOptimizer : AstRewriter
{
    public static Module Optimize(Module program) => (Module)new EstreeOptimizer().Visit(program);

    public override object Visit(Node node)
    {
        var updated = (Node)base.Visit(node)!;
        Node result = updated switch
        {
            ConditionalExpression choice => Simplify(choice),
            LogicalExpression { Operator: Operator.NullishCoalescing, Left: StringLiteral or TemplateLiteral } text => text.Left,
            NonLogicalBinaryExpression { Operator: Operator.BitwiseOr, Right: NumericLiteral { Value: 0 } } cast
                when SignedInteger(cast.Left) => cast.Left,
            NonUpdateUnaryExpression { Operator: Operator.LogicalNot, Argument: BinaryExpression comparison } negation =>
                comparison.Operator switch
                {
                    Operator.StrictEquality => new NonLogicalBinaryExpression(Operator.StrictInequality, comparison.Left, comparison.Right),
                    Operator.StrictInequality => new NonLogicalBinaryExpression(Operator.StrictEquality, comparison.Left, comparison.Right),
                    _ => negation
                },
            AssignmentExpression { Operator: Operator.Assignment, Left: Identifier target,
                Right: NonLogicalBinaryExpression { Left: Identifier source } binary } assignment when
                target.Name == source.Name && binary.Operator is Operator.Addition or Operator.Subtraction =>
                new AssignmentExpression(binary.Operator == Operator.Addition ? Operator.AdditionAssignment :
                    Operator.SubtractionAssignment, target, binary.Right),
            _ => updated
        };
        if (result != node && node.UserData != null && result.UserData == null) result.UserData = node.UserData;
        return result;
    }

    // Only a primitive numeric operand rules out BigInt arithmetic. In
    // particular, removing |0 from an arbitrary a & b could hide a TypeError.
    private static bool SignedInteger(Expression e) => e switch
    {
        NumericLiteral n => n.Value == (int)n.Value && BitConverter.DoubleToInt64Bits(n.Value) != long.MinValue,
        NonLogicalBinaryExpression { Operator: Operator.BitwiseAnd or Operator.BitwiseOr or Operator.BitwiseXor
            or Operator.LeftShift or Operator.RightShift } b => b.Right is NumericLiteral || b.Left is NumericLiteral,
        _ => false
    };

    private static Expression Simplify(ConditionalExpression choice)
    {
        var test = choice.Test;
        var yes = choice.Consequent;
        var no = choice.Alternate;
        // A loose null check guards both undefined and null. Only a lexical
        // identifier may be read again without triggering a property getter.
        if (test is NonLogicalBinaryExpression { Left: Identifier id, Right: NullLiteral,
                Operator: Operator.Inequality or Operator.Equality } guard)
        {
            var present = guard.Operator == Operator.Inequality ? yes : no;
            var missing = guard.Operator == Operator.Inequality ? no : yes;
            if (present is LogicalExpression { Operator: Operator.NullishCoalescing } coalesced)
                present = coalesced.Left;
            if (present is Identifier read && read.Name == id.Name)
                return new LogicalExpression(Operator.NullishCoalescing, id, missing);
        }
        if (yes is BooleanLiteral a && no is BooleanLiteral b && a.Value != b.Value)
        {
            var negated = new NonUpdateUnaryExpression(Operator.LogicalNot, test);
            return !a.Value ? negated : new NonUpdateUnaryExpression(Operator.LogicalNot, negated);
        }
        if (yes is Identifier first && no is Identifier second && first.Name == second.Name)
            return new SequenceExpression(NodeList.From<Expression>(test, first));
        return choice;
    }
}
