using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private static Expression ObjectCondition(Predicate branch, Expression value)
    {
        // 宿主可能返回 undefined。只排除两种空引用，保留 JS 中其他假值的对象语义。
        var comparison = branch.BranchWhenTrue ? Operator.StrictInequality : Operator.StrictEquality;
        return Logical(branch.BranchWhenTrue ? Operator.LogicalAnd : Operator.LogicalOr,
            Binary(comparison, value, Null()), Binary(comparison, value, new Identifier("undefined")));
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
