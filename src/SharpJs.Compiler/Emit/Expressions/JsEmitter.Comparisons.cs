using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>引用分支、可空值和宿主可选键共享判空规则。document.all 在宽松相等下也等于 null。</summary>
    private static Expression NullishTest(Expression value, bool present = false)
    {
        var comparison = present ? Operator.StrictInequality : Operator.StrictEquality;
        return Binary(comparison, Logical(Operator.NullishCoalescing, value, Null()), Null());
    }

    private static Operator ComparisonOperator(IrCmpKind kind, bool positive) => kind switch
    {
        IrCmpKind.Eq => positive ? Operator.StrictEquality : Operator.StrictInequality,
        IrCmpKind.NeUn => positive ? Operator.StrictInequality : Operator.StrictEquality,
        IrCmpKind.Ge or IrCmpKind.GeUn => positive ? Operator.GreaterThanOrEqual : Operator.LessThan,
        IrCmpKind.Gt or IrCmpKind.GtUn => positive ? Operator.GreaterThan : Operator.LessThanOrEqual,
        IrCmpKind.Le or IrCmpKind.LeUn => positive ? Operator.LessThanOrEqual : Operator.GreaterThan,
        IrCmpKind.Lt or IrCmpKind.LtUn => positive ? Operator.LessThan : Operator.GreaterThanOrEqual,
        _ => throw new StructuredMethodPipeline.TranslationFailure($"Unknown comparison {kind}.")
    };

    private static bool IsUnsignedOrUnordered(IrCmpKind kind) =>
        kind is IrCmpKind.GeUn or IrCmpKind.GtUn or IrCmpKind.LeUn or IrCmpKind.LtUn;

    private static Expression BranchComparison(Comparison branch, Expression left, Expression right)
    {
        var (type, kind) = branch;
        bool unsigned = IsUnsignedOrUnordered(kind);
        if (type is StackType.Int64 or StackType.NativeInt)
        {
            Expression Normalize(Expression value) => !unsigned ? value :
                type == StackType.Int64 ? UnsignedWide(value) : UnsignedNative(value);
            return Binary(ComparisonOperator(kind, true), Normalize(left), Normalize(right));
        }
        if (type == StackType.Float64)
        {
            // The unordered forms succeed on NaN. Negate the opposite ordered relation,
            // retaining left-to-right evaluation and avoiding a second read of either side.
            var comparison = Binary(ComparisonOperator(kind, !unsigned), left, right);
            return unsigned ? Unary(Operator.LogicalNot, comparison) : comparison;
        }
        if (kind is IrCmpKind.Eq or IrCmpKind.NeUn)
            return Binary(ComparisonOperator(kind, true), left, right);
        if (type is StackType.Object or StackType.ManagedRef && kind is IrCmpKind.GtUn or IrCmpKind.LeUn)
        {
            // 比较两个存在性布尔值时，JS 按 0/1 比较，且总是从左到右各求值一次。
            // 短路 && 会在左侧为空时跳过右侧的调用及异常。
            return Binary(ComparisonOperator(kind, true), NullishTest(left, present: true), NullishTest(right, present: true));
        }
        throw new StructuredMethodPipeline.TranslationFailure($"Unsupported comparison {kind} on {type}.");
    }
}
