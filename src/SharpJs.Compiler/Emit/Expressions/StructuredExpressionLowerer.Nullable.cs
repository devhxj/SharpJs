using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class StructuredExpressionLowerer
    {
        private Expression Coalesce(ILInstruction value, ILInstruction fallback)
        {
            if (value is Instruction operation && NullableFacts.Unboxed(operation) is { } unboxed) value = unboxed;
            if (ReferenceFacts.NonNull(value)) return Lower(value);
            if (NullableFacts.SubstituteMissing(value, fallback) is { } conditional) return Lower(conditional);
            return Logical(Operator.NullishCoalescing, Lower(value), Lower(fallback));
        }

        /// <summary>可空整数的相等要求两个状态相同且值相等。仅当两边只能是 null 或规范的 i4 时，
        /// JS 的严格相等才同时覆盖两项。关系比较则先判空，保留原有有符号或无符号比较。</summary>
        private Expression? LiftedComparison(ILInstruction values, ILInstruction states)
        {
            // CIL 的 <= 和 >= 会保留为相反关系与 0 比较。先取出真实操作数，极性交给同一比较器。
            bool positive = true;
            if (values is ComparisonValue { Children: [Transfer { End: Comparison { OperandType: StackType.Int32,
                Kind: IrCmpKind.Eq }, Children: [ComparisonValue inner, Instruction { Operation: BoundLoadConst { Value: 0 } }] }] })
            {
                values = inner;
                positive = false;
            }
            if (values is not ComparisonValue { Children: [Transfer { End: Comparison { OperandType: StackType.Int32 } comparison,
                Children: [var first, var second] }] }) return null;
            if (comparison.Kind == IrCmpKind.Eq && states is ComparisonValue
                { Children: [Transfer { End: Comparison { OperandType: StackType.Int32, Kind: IrCmpKind.Eq },
                    Children: [var firstTest, var secondTest] }] } &&
                NullableFacts.GuardedInteger(firstTest, first) is { } left &&
                NullableFacts.GuardedInteger(secondTest, second) is { } right &&
                SignedOrNull(left) && SignedOrNull(right))
                return Binary(positive ? Operator.StrictEquality : Operator.StrictInequality, Lower(left), Lower(right));

            // 原来的按位与总会求出两个操作数。若有调用或可能抛出的运算，不能让判空跳过其求值。
            if (NullableFacts.Both(states) &&
                NullableFacts.GuardedInteger(states.Children[0], first) is { } a &&
                NullableFacts.GuardedInteger(states.Children[1], second) is { } b)
                return Logical(Operator.LogicalAnd,
                    Logical(Operator.LogicalAnd, ReferenceTest(a, true), ReferenceTest(b, true)),
                    ComparePresent(a, b));
            if (NullableFacts.GuardedInteger(states, first) is { } single &&
                second is Instruction { Operation: BoundLoadConst { Value: int } })
                return Logical(Operator.LogicalAnd, ReferenceTest(single, true), ComparePresent(single, second));
            return null;

            Expression ComparePresent(ILInstruction x, ILInstruction y) =>
                !IsUnsignedOrUnordered(comparison.Kind) && SignedOrNull(x) && SignedOrNull(y)
                    ? Binary(ComparisonOperator(comparison.Kind, positive), Lower(x), Lower(y))
                    : CompareInt32(comparison.Kind, x, y, positive);
        }

        private bool SignedOrNull(ILInstruction value, int depth = 0) => depth < 8 && value switch
        {
            Instruction { Operation: BoundLoadConst { Value: null } } => true,
            ConditionalValue c => SignedOrNull(c.WhenTrue, depth + 1) && SignedOrNull(c.WhenFalse, depth + 1),
            LdLoc { IsAddress: false, Variable: { StackType: StackType.Object, DeclareAtStore: true,
                IsSingleDefinition: true, Definitions: [var store] } } => SignedOrNull(store.Value, depth + 1),
            _ => IsSignedValue(value)
        };
    }
}
