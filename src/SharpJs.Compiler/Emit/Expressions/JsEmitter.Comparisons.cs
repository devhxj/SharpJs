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

    private static Expression BranchComparison(Comparison branch, Expression left, Expression right)
    {
        // With NaN, ordered >= is not the complement of ordered < (likewise for <=).
        if (branch.OperandType == StackType.Float64)
        {
            switch (branch.Kind)
            {
                case IrCmpKind.Ge: return Binary(Operator.GreaterThanOrEqual, left, right);
                case IrCmpKind.Le: return Binary(Operator.LessThanOrEqual, left, right);
                case IrCmpKind.GeUn: return Unary(Operator.LogicalNot, Binary(Operator.LessThan, left, right));
                case IrCmpKind.LeUn: return Unary(Operator.LogicalNot, Binary(Operator.GreaterThan, left, right));
            }
        }
        var (op, invert) = branch.Kind switch
        {
            IrCmpKind.Eq => (IrBinaryOp.Ceq, false),
            IrCmpKind.NeUn => (IrBinaryOp.Ceq, true),
            IrCmpKind.Ge => (IrBinaryOp.Clt, true),
            IrCmpKind.GeUn => (IrBinaryOp.CltUn, true),
            IrCmpKind.Gt => (IrBinaryOp.Cgt, false),
            IrCmpKind.GtUn => (IrBinaryOp.CgtUn, false),
            IrCmpKind.Le => (IrBinaryOp.Cgt, true),
            IrCmpKind.LeUn => (IrBinaryOp.CgtUn, true),
            IrCmpKind.Lt => (IrBinaryOp.Clt, false),
            _ => (IrBinaryOp.CltUn, false),
        };
        var comparison = RenderComparison(left, right, branch.OperandType, op);
        return invert ? Unary(Operator.LogicalNot, comparison) : comparison;
    }
}
