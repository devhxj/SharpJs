using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private static Expression RenderBinary(ModuleScope imports, BoundBinary b, Expression l, Expression r)
    {
        if (b.RequiredHelper is { } helper)
            return imports.RuntimeCall(helper, l, r);

        return b.Type switch
        {
            StackType.Int32 => b.Op switch
            {
                IrBinaryOp.Add => Int32Value(Binary(Operator.Addition, l, r)),
                IrBinaryOp.Sub => Int32Value(Binary(Operator.Subtraction, l, r)),
                IrBinaryOp.Mul => MathMethod("imul", l, r),
                IrBinaryOp.And => Binary(Operator.BitwiseAnd, l, r),
                IrBinaryOp.Or => Binary(Operator.BitwiseOr, l, r),
                IrBinaryOp.Xor => Binary(Operator.BitwiseXor, l, r),
                // Number shifts already use the low five bits of the count.
                IrBinaryOp.Shl => Binary(Operator.LeftShift, l, r),
                IrBinaryOp.Shr => Binary(Operator.RightShift, l, r),
                IrBinaryOp.ShrUn => Int32Value(Binary(Operator.UnsignedRightShift, l, r)),
                _ => throw UnsupportedBinary(b),
            },
            StackType.Int64 or StackType.NativeInt => b.Op switch
            {
                IrBinaryOp.Add => BigIntAsIntN(64, Binary(Operator.Addition, l, r)),
                IrBinaryOp.Sub => BigIntAsIntN(64, Binary(Operator.Subtraction, l, r)),
                IrBinaryOp.Mul => BigIntAsIntN(64, Binary(Operator.Multiplication, l, r)),
                IrBinaryOp.And => BigIntAsIntN(64, Binary(Operator.BitwiseAnd, l, r)),
                IrBinaryOp.Or => BigIntAsIntN(64, Binary(Operator.BitwiseOr, l, r)),
                IrBinaryOp.Xor => BigIntAsIntN(64, Binary(Operator.BitwiseXor, l, r)),
                IrBinaryOp.Shl => BigIntAsIntN(64, Binary(Operator.LeftShift, l, ShiftCount64(r))),
                IrBinaryOp.Shr => BigIntAsIntN(64, Binary(Operator.RightShift, l, ShiftCount64(r))),
                IrBinaryOp.ShrUn => BigIntAsIntN(64, Binary(Operator.RightShift, BigIntAsUintN(64, l), ShiftCount64(r))),
                _ => throw UnsupportedBinary(b),
            },
            StackType.Float64 => b.Op switch
            {
                IrBinaryOp.Add => Float32Result(b.IsFloat32, Binary(Operator.Addition, l, r)),
                IrBinaryOp.Sub => Float32Result(b.IsFloat32, Binary(Operator.Subtraction, l, r)),
                IrBinaryOp.Mul => Float32Result(b.IsFloat32, Binary(Operator.Multiplication, l, r)),
                IrBinaryOp.Div => Float32Result(b.IsFloat32, Binary(Operator.Division, l, r)),
                IrBinaryOp.Rem => Float32Result(b.IsFloat32, Binary(Operator.Remainder, l, r)),
                _ => throw UnsupportedBinary(b),
            },
            _ => throw UnsupportedBinary(b),
        };

        static InvalidOperationException UnsupportedBinary(BoundBinary operation) =>
            new($"Unsupported {operation.Op} on {operation.Type}.");
    }

    private static Expression RenderComparison(Expression l, Expression r, StackType type, IrBinaryOp op) => (type, op) switch
    {
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Ceq) => Binary(Operator.StrictEquality, BigIntAsIntN(64, l), BigIntAsIntN(64, r)),
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Cgt) => Binary(Operator.GreaterThan, BigIntAsIntN(64, l), BigIntAsIntN(64, r)),
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.Clt) => Binary(Operator.LessThan, BigIntAsIntN(64, l), BigIntAsIntN(64, r)),
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.CgtUn) => Binary(Operator.GreaterThan, BigIntAsUintN(64, l), BigIntAsUintN(64, r)),
        (StackType.Int64 or StackType.NativeInt, IrBinaryOp.CltUn) => Binary(Operator.LessThan, BigIntAsUintN(64, l), BigIntAsUintN(64, r)),
        (StackType.Float64, IrBinaryOp.Ceq) => Binary(Operator.StrictEquality, l, r),
        (StackType.Float64, IrBinaryOp.Cgt) => Binary(Operator.GreaterThan, l, r),
        (StackType.Float64, IrBinaryOp.Clt) => Binary(Operator.LessThan, l, r),
        (StackType.Float64, IrBinaryOp.CgtUn) => Unary(Operator.LogicalNot, Binary(Operator.LessThanOrEqual, l, r)),
        (StackType.Float64, IrBinaryOp.CltUn) => Unary(Operator.LogicalNot, Binary(Operator.GreaterThanOrEqual, l, r)),
        (_, IrBinaryOp.Ceq) => Binary(Operator.StrictEquality, l, r),
        (_, IrBinaryOp.CgtUn) => Logical(Operator.LogicalAnd,
            Binary(Operator.StrictInequality, l, Null()),
            Binary(Operator.StrictEquality, r, Null())),
        _ => Binary(Operator.StrictEquality, l, r),
    };

    private static Expression RenderUnary(BoundUnary u, Expression s)
    {
        return (u.Type, u.Op) switch
        {
            (StackType.Int32, IrUnaryOp.Neg) => Int32Value(Unary(Operator.UnaryNegation, s)),
            (StackType.Int32, IrUnaryOp.Not) => Unary(Operator.BitwiseNot, s),
            (StackType.Int64 or StackType.NativeInt, IrUnaryOp.Neg) => BigIntAsIntN(64, Unary(Operator.UnaryNegation, s)),
            (StackType.Int64 or StackType.NativeInt, IrUnaryOp.Not) => BigIntAsIntN(64, Unary(Operator.BitwiseNot, s)),
            (StackType.Float64, IrUnaryOp.Neg) => Float32Result(u.IsFloat32, Unary(Operator.UnaryNegation, s)),
            _ => throw new InvalidOperationException($"Unsupported {u.Op} on {u.Type}."),
        };
    }

    private static Expression RenderConv(ModuleScope imports, BoundConv cv, Expression s)
    {
        // Roslyn commonly encodes small long constants as ldc.i4 followed by conv.i8.
        // Preserve the distinction between sign extension and zero extension.
        if (cv.SourceType == StackType.Int32 && cv.Kind is IrConvKind.I8 or IrConvKind.U8)
        {
            int? literal = s switch
            {
                NumericLiteral number => (int)number.Value,
                UnaryExpression { Operator: Operator.UnaryNegation, Argument: NumericLiteral number } => (int)-number.Value,
                _ => null
            };
            if (literal is int value)
                return BigIntegerValue(cv.Kind == IrConvKind.U8 ? (long)unchecked((uint)value) : value);
        }
        var fromBig = cv.SourceType is StackType.Int64 or StackType.NativeInt;
        var fromFloat = cv.SourceType == StackType.Float64;
        var numExpr = fromBig ? NumberCall(BigIntAsIntN(32, s)) :
            cv.Kind is IrConvKind.I1 or IrConvKind.I2 or IrConvKind.U1 or IrConvKind.U2 ? s : Int32Value(s);
        var conversion = NumericConversion.For(cv.Kind);
        if (conversion.Overflow)
        {
            bool wide = conversion.Stack is StackType.Int64 or StackType.NativeInt;
            if (conversion.UnsignedSource)
            {
                s = UnsignedSource(s, fromBig);
                if (wide && !fromBig) s = Invoke(new Identifier("BigInt"), s);
            }
            return imports.RuntimeCall(RuntimeOp.ConvOvf, s,
                wide ? BigIntegerValue(conversion.Minimum) : FloatingPoint((double)conversion.Minimum),
                wide ? BigIntegerValue(conversion.Maximum) : FloatingPoint((double)conversion.Maximum), ExprBoolean(wide));
        }
        if (fromFloat && conversion.Stack == StackType.Int32)
            return imports.RuntimeCall(RuntimeOp.ConvFloatI4, s,
                FloatingPoint((double)conversion.Minimum), FloatingPoint((double)conversion.Maximum));
        return cv.Kind switch
        {
            IrConvKind.I1 => Binary(Operator.RightShift, Binary(Operator.LeftShift, numExpr, Integer(24)), Integer(24)),
            IrConvKind.U1 => Binary(Operator.BitwiseAnd, numExpr, Integer(255)),
            IrConvKind.I2 => Binary(Operator.RightShift, Binary(Operator.LeftShift, numExpr, Integer(16)), Integer(16)),
            IrConvKind.U2 => Binary(Operator.BitwiseAnd, numExpr, Integer(65535)),
            IrConvKind.I4 or IrConvKind.U4 => numExpr,
            IrConvKind.I8 or IrConvKind.I => fromBig ? BigIntAsIntN(64, s)
                : fromFloat ? imports.RuntimeCall(RuntimeOp.ConvFloatI8, s)
                : Invoke(new Identifier("BigInt"), Int32Value(s)),
            IrConvKind.U8 or IrConvKind.U => fromBig ? BigIntAsIntN(64, BigIntAsUintN(64, s))
                : fromFloat ? imports.RuntimeCall(RuntimeOp.ConvFloatU8, s)
                : Invoke(new Identifier("BigInt"), Uint32Value(s)),
            IrConvKind.R4 => fromBig ? imports.RuntimeCall(RuntimeOp.ConvI8Float32, s) : MathMethod("fround", s),
            IrConvKind.R8 => fromBig ? NumberCall(BigIntAsIntN(64, s)) : NumberCall(s),
            IrConvKind.RUn => fromBig ? NumberCall(BigIntAsUintN(64, s)) : NumberCall(Uint32Value(s)),
            _ => throw new InvalidOperationException($"Unsupported conversion {cv.Kind}."),
        };
    }

    private static Expression Int32Value(Expression value) =>
        value is BinaryExpression { Operator: Operator.BitwiseOr or Operator.BitwiseAnd or Operator.BitwiseXor
                or Operator.LeftShift or Operator.RightShift } or UnaryExpression { Operator: Operator.BitwiseNot }
            || value is NumericLiteral { Value: >= 0 and <= int.MaxValue } number && number.Value == Math.Truncate(number.Value)
            ? value : Binary(Operator.BitwiseOr, value, Integer(0));

    private static Expression Uint32Value(Expression value) =>
        value is NumericLiteral { Value: >= 0 and <= uint.MaxValue } number && number.Value == Math.Truncate(number.Value)
            ? value : Binary(Operator.UnsignedRightShift, value, Integer(0));

    private static Expression ShiftCount64(Expression value) =>
        Binary(Operator.BitwiseAnd, Invoke(new Identifier("BigInt"), value), BigIntegerValue(63));

    private static Expression BigIntAsIntN(int bits, Expression value) => BigIntMethod("asIntN", Integer(bits), value);

    private static Expression BigIntAsUintN(int bits, Expression value) => BigIntMethod("asUintN", Integer(bits), value);

    private static Expression Float32Result(bool singlePrecision, Expression value) =>
        singlePrecision ? MathMethod("fround", value) : value;

    private static Expression UnsignedSource(Expression value, bool fromBig) =>
        fromBig ? BigIntAsUintN(64, value) : Uint32Value(value);
}
