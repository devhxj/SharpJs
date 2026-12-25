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
                _ => Int32Value(Binary(Operator.Addition, l, r)),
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
                _ => BigIntAsIntN(64, Binary(Operator.Addition, l, r)),
            },
            StackType.Float64 => b.Op switch
            {
                IrBinaryOp.Add => Float32Result(b.IsFloat32, Binary(Operator.Addition, l, r)),
                IrBinaryOp.Sub => Float32Result(b.IsFloat32, Binary(Operator.Subtraction, l, r)),
                IrBinaryOp.Mul => Float32Result(b.IsFloat32, Binary(Operator.Multiplication, l, r)),
                IrBinaryOp.Div => Float32Result(b.IsFloat32, Binary(Operator.Division, l, r)),
                IrBinaryOp.Rem => Float32Result(b.IsFloat32, Binary(Operator.Remainder, l, r)),
                _ => Binary(Operator.Addition, l, r),
            },
            _ => Binary(Operator.Addition, l, r),
        };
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
            _ => Unary(Operator.UnaryNegation, s),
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
        Expression Saturate(int min, Expression max) => imports.RuntimeCall(RuntimeOp.ConvFloatI4, s, Integer(min), max);
        return cv.Kind switch
        {
            IrConvKind.I1 when fromFloat => Saturate(sbyte.MinValue, Integer(sbyte.MaxValue)),
            IrConvKind.U1 when fromFloat => Saturate(0, Integer(byte.MaxValue)),
            IrConvKind.I2 when fromFloat => Saturate(short.MinValue, Integer(short.MaxValue)),
            IrConvKind.U2 when fromFloat => Saturate(0, Integer(ushort.MaxValue)),
            IrConvKind.I4 when fromFloat => Saturate(int.MinValue, Integer(int.MaxValue)),
            IrConvKind.U4 when fromFloat => Saturate(0, new NumericLiteral(uint.MaxValue, "4294967295")),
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
            IrConvKind.R4 => fromBig ? MathMethod("fround", NumberCall(BigIntAsIntN(64, s))) : MathMethod("fround", s),
            IrConvKind.R8 => fromBig ? NumberCall(BigIntAsIntN(64, s)) : NumberCall(s),
            IrConvKind.RUn => fromBig ? NumberCall(BigIntAsUintN(64, s)) : NumberCall(Uint32Value(s)),
            IrConvKind.OvfI1 => imports.RuntimeCall(RuntimeOp.ConvOvf, s, Integer(-128), Integer(127), ExprBoolean(false)),
            IrConvKind.OvfU1 => imports.RuntimeCall(RuntimeOp.ConvOvf, s, Integer(0), Integer(255), ExprBoolean(false)),
            IrConvKind.OvfI2 => imports.RuntimeCall(RuntimeOp.ConvOvf, s, Integer(-32768), Integer(32767), ExprBoolean(false)),
            IrConvKind.OvfU2 => imports.RuntimeCall(RuntimeOp.ConvOvf, s, Integer(0), Integer(65535), ExprBoolean(false)),
            IrConvKind.OvfI4 => imports.RuntimeCall(RuntimeOp.ConvOvf, s, Integer(-2147483648), Integer(2147483647), ExprBoolean(false)),
            IrConvKind.OvfU4 => imports.RuntimeCall(RuntimeOp.ConvOvf, s, Integer(0), new NumericLiteral(4294967295d, "4294967295"), ExprBoolean(false)),
            IrConvKind.OvfI8 or IrConvKind.OvfI => imports.RuntimeCall(RuntimeOp.ConvOvf, s, BigIntegerValue(long.MinValue), BigIntegerValue(long.MaxValue), ExprBoolean(true)),
            IrConvKind.OvfU8 or IrConvKind.OvfU => imports.RuntimeCall(RuntimeOp.ConvOvf, s, BigIntegerValue(0), BigIntegerValue(ulong.MaxValue), ExprBoolean(true)),
            IrConvKind.OvfI1Un => imports.RuntimeCall(RuntimeOp.ConvOvf, UnsignedSource(s, fromBig), Integer(-128), Integer(127), ExprBoolean(false)),
            IrConvKind.OvfU1Un => imports.RuntimeCall(RuntimeOp.ConvOvf, UnsignedSource(s, fromBig), Integer(0), Integer(255), ExprBoolean(false)),
            IrConvKind.OvfI2Un => imports.RuntimeCall(RuntimeOp.ConvOvf, UnsignedSource(s, fromBig), Integer(-32768), Integer(32767), ExprBoolean(false)),
            IrConvKind.OvfU2Un => imports.RuntimeCall(RuntimeOp.ConvOvf, UnsignedSource(s, fromBig), Integer(0), Integer(65535), ExprBoolean(false)),
            IrConvKind.OvfI4Un => imports.RuntimeCall(RuntimeOp.ConvOvf, UnsignedSource(s, fromBig), Integer(-2147483648), Integer(2147483647), ExprBoolean(false)),
            IrConvKind.OvfU4Un => imports.RuntimeCall(RuntimeOp.ConvOvf, UnsignedSource(s, fromBig), Integer(0), new NumericLiteral(4294967295d, "4294967295"), ExprBoolean(false)),
            IrConvKind.OvfI8Un or IrConvKind.OvfIUn => imports.RuntimeCall(RuntimeOp.ConvOvf,
                fromBig ? BigIntAsUintN(64, s) : Invoke(new Identifier("BigInt"), Uint32Value(s)),
                BigIntegerValue(long.MinValue), BigIntegerValue(long.MaxValue), ExprBoolean(true)),
            IrConvKind.OvfU8Un or IrConvKind.OvfUUn => imports.RuntimeCall(RuntimeOp.ConvOvf,
                fromBig ? BigIntAsUintN(64, s) : Invoke(new Identifier("BigInt"), Uint32Value(s)),
                BigIntegerValue(0), BigIntegerValue(ulong.MaxValue), ExprBoolean(true)),
            _ => numExpr,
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
