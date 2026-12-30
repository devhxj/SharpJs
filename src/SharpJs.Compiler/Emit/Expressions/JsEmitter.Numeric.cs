using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;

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
                IrBinaryOp.Add => Binary(Operator.Addition, l, r),
                IrBinaryOp.Sub => Binary(Operator.Subtraction, l, r),
                IrBinaryOp.Mul => Binary(Operator.Multiplication, l, r),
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


    private static Expression RenderUnary(BoundUnary u, Expression s)
    {
        return (u.Type, u.Op) switch
        {
            (StackType.Int32, IrUnaryOp.Neg) => Int32Value(Unary(Operator.UnaryNegation, s)),
            (StackType.Int32, IrUnaryOp.Not) => Unary(Operator.BitwiseNot, s),
            (StackType.Int64 or StackType.NativeInt, IrUnaryOp.Neg) => Unary(Operator.UnaryNegation, s),
            (StackType.Float64, IrUnaryOp.Neg) => Float32Result(u.IsFloat32, Unary(Operator.UnaryNegation, s)),
            _ => throw new InvalidOperationException($"Unsupported {u.Op} on {u.Type}."),
        };
    }

    private static Expression RenderConv(ModuleScope imports, BoundConv cv, Expression s)
    {
        var fromWide = cv.SourceType is StackType.Int64 or StackType.NativeInt;
        var fromFloat = cv.SourceType == StackType.Float64;
        var numExpr = cv.Kind is IrConvKind.I1 or IrConvKind.I2 or IrConvKind.U1 or IrConvKind.U2 ? s : Int32Value(s);
        var conversion = NumericConversion.For(cv.Kind);
        if (conversion.Overflow)
        {
            bool wide = conversion.Stack is StackType.Int64 or StackType.NativeInt;
            // 等宽整数转换只检查符号位。无符号源的负槽已超出有符号上界，先加 2^64
            // 会使 0x8000000000000000 和有符号最大值舍入到同一个数，误放行该转换。
            if (conversion.UnsignedSource && !(fromWide && wide)) s = UnsignedSource(s, fromWide);
            var minimum = fromWide && wide && conversion.UnsignedSource
                ? conversion.Minimum.IsZero ? long.MinValue : 0
                : (double)conversion.Minimum;
            return imports.RuntimeCall(RuntimeOp.ConvOvf, s, FloatingPoint(minimum),
                FloatingPoint((double)conversion.Maximum), ExprBoolean(wide), ExprBoolean(wide && fromFloat));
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
            IrConvKind.I8 or IrConvKind.I => fromFloat ? imports.RuntimeCall(RuntimeOp.ConvFloatI8, s) : s,
            IrConvKind.U8 or IrConvKind.U => fromFloat ? imports.RuntimeCall(RuntimeOp.ConvFloatU8, s)
                : fromWide ? s : Uint32Value(s),
            _ when cv.RoundToSingle => MathMethod("fround", conversion.UnsignedSource ? UnsignedSource(s, fromWide) : s),
            IrConvKind.R8 => s,
            IrConvKind.RUn => UnsignedSource(s, fromWide),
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

    private sealed partial class StructuredExpressionLowerer
    {
        private static bool IsWideBitOperation(ILInstruction value) => value is Instruction
        {
            Operation: BoundUnary { Type: StackType.Int64 or StackType.NativeInt, Op: IrUnaryOp.Not }
                or BoundBinary { Type: StackType.Int64 or StackType.NativeInt,
                    Op: IrBinaryOp.And or IrBinaryOp.Or or IrBinaryOp.Xor or IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn }
        };

        /// <summary>JS 位运算对 number 只保留 32 位。连续位运算内部以 BigInt 计算，最后一次性转回目标宽度的 number。</summary>
        /// <remarks>右移会观察高位，必须在移位前解释 64 位符号。其余操作只影响输出宽度内的位。
        /// 不跨过局部存储、调用和算术操作，避免改变求值次序和已发生的舍入。</remarks>
        private Expression TranslateWideBits(ILInstruction value)
        {
            if (value is Instruction { Operation: BoundLoadConst { Value: long bits } })
                return BigIntegerValue(bits);
            if (!IsWideBitOperation(value)) return Invoke(Global("BigInt"), Lower(value));
            var left = TranslateWideBits(value.Children[0]);
            if (((Instruction)value).Operation is not BoundBinary binary)
                return Unary(Operator.BitwiseNot, left);
            var right = value.Children[1];
            if (binary.Op is IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn)
            {
                if (binary.Op != IrBinaryOp.Shl)
                    left = BigIntMethod(binary.Op == IrBinaryOp.ShrUn ? "asUintN" : "asIntN", Integer(64), left);
                if (right is Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.And },
                    Children: [var count, Instruction { Operation: BoundLoadConst { Value: 63 } }] })
                    right = count;
                var amount = right is Instruction { Operation: BoundLoadConst { Value: int n } }
                    ? BigIntegerValue(n & 63)
                    : Invoke(Global("BigInt"), Binary(Operator.BitwiseAnd, Lower(right), Integer(63)));
                return Binary(binary.Op == IrBinaryOp.Shl ? Operator.LeftShift : Operator.RightShift, left, amount);
            }
            return Binary(binary.Op switch
            {
                IrBinaryOp.And => Operator.BitwiseAnd,
                IrBinaryOp.Or => Operator.BitwiseOr,
                IrBinaryOp.Xor => Operator.BitwiseXor,
                _ => throw new InvalidOperationException($"Unexpected bitwise operation {binary.Op}.")
            }, left, TranslateWideBits(right));
        }
    }

    private static Expression Float32Result(bool singlePrecision, Expression value) =>
        singlePrecision ? MathMethod("fround", value) : value;

    // CIL 的 i8 槽也承载负常量形式的无符号高位。按需解释符号，避免重复求值。
    private static Expression UnsignedSource(Expression value, bool wide) => wide ? UnsignedWide(value) : Uint32Value(value);

    private static Expression UnsignedWide(Expression value) => value is NumericLiteral ? value : ConvertOnce(value, v =>
        Conditional(Binary(Operator.LessThan, v, Integer(0)), Binary(Operator.Addition, v, FloatingPoint(18446744073709551616d)), v));

    private static Expression SignedWide(Expression value) => ConvertOnce(value, v =>
        Conditional(Binary(Operator.GreaterThanOrEqual, v, FloatingPoint(9223372036854775808d)),
            MathMethod("min", Integer(-1), Binary(Operator.Subtraction, v, FloatingPoint(18446744073709551616d))), v));
}
