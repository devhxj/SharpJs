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
        /// <summary>除数已排除零及有符号 MinValue / -1 时，直接生成算术表达式。</summary>
        /// <remarks>余数也可能触发溢出。结果截断同时消除负零，除法不需要再调用 Math.trunc。
        /// 两个操作数各读取一次，进入除法前必须保留它们自己的 i4 回绕。</remarks>
        private Expression? TryDivide(IrBinaryOp operation, ILInstruction left, ILInstruction right, bool integerStore = false)
        {
            if (!Int32Range.CanDivide(operation, left, right)) return null;
            bool unsigned = operation is IrBinaryOp.DivUn or IrBinaryOp.RemUn;
            var op = operation is IrBinaryOp.Div or IrBinaryOp.DivUn ? Operator.Division : Operator.Remainder;
            Expression Operand(ILInstruction value)
            {
                if (!unsigned) return Signed(value);
                if (Int32Range.Of(value) is { Min: >= 0 }) return Lower(value);
                if (value is Instruction { Operation: BoundLoadElem { Access: ArrayAccess.Direct, CoerceKind: "i4", Storage.IsUInt32: true } })
                {
                    // 仅 Uint32Array 需要先收成 i4 再解释为无符号数。直接取底层无符号值即可。
                    return new MemberExpression(Lower(value.Children[0]), Lower(value.Children[1]), computed: true, optional: false);
                }
                return Uint32Value(Lower(value));
            }
            var result = Binary(op, Operand(left), Operand(right));
            // 非负 i4 求余不可能产生 -0 或超出有符号范围。其他路径仍须恢复 i4 位模式。
            return integerStore || op == Operator.Remainder && Int32Range.Of(left) is { Min: >= 0 }
                ? result : Int32Value(result);
        }

        // C# 生成的掩码可叠在显式掩码上。逐层保留会改变低五位（i8 为六位）的操作。
        private static ILInstruction ShiftCount(BoundBinary binary, ILInstruction operand)
        {
            if (binary.Op is not (IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn)) return operand;
            var required = binary.Type == StackType.Int32 ? 31 : 63;
            while (operand is Instruction { Operation: BoundBinary { Op: IrBinaryOp.And, Type: StackType.Int32 },
                Children: [{ ResultType: StackType.Int32 } count, Instruction { Operation: BoundLoadConst { Value: int mask } }] } &&
                (mask & required) == required)
                operand = count;
            return operand;
        }

        /// <summary>未截断表达式的绝对值上界。仅在消费低 32 位的运算之间传递。</summary>
        /// <remarks>binary64 能精确表示 ±2^53 以内的整数。上界描述实际发射的中间值，
        /// 不能使用已经按 CIL 回绕的结果范围代替。位运算、存储和 imul 自身会截断。</remarks>
        private readonly record struct IntegerBits(Expression Syntax, long Magnitude, bool Signed = false)
        {
            private const long Exact = 1L << 53;
            private const long SignedMagnitude = 1L << 31;

            internal Expression AsInt32() => Signed ? Syntax : Int32Value(Syntax);

            internal static IntegerBits Combine(IrBinaryOp op, IntegerBits left, IntegerBits right)
            {
                if (op == IrBinaryOp.Mul)
                {
                    // 先除后比，避免在编译器里计算上界时溢出。两个任意 i4 的乘积
                    // 可能丢失有效低位，此时普通乘法再 | 0 已经无法恢复它们。
                    if (right.Magnitude != 0 && left.Magnitude > Exact / right.Magnitude)
                        return new(MathMethod("imul", left.Syntax, right.Syntax), SignedMagnitude, Signed: true);
                    return new(Binary(Operator.Multiplication, left.Syntax, right.Syntax), left.Magnitude * right.Magnitude);
                }
                if (left.Magnitude + right.Magnitude > Exact)
                {
                    // 先收窄较大的中间值。另一侧也接近精度上限时，两侧都要恢复 i4。
                    bool both = Math.Min(left.Magnitude, right.Magnitude) > Exact - SignedMagnitude;
                    if (both || left.Magnitude >= right.Magnitude) left = new(left.AsInt32(), SignedMagnitude);
                    if (both || left.Magnitude + right.Magnitude > Exact) right = new(right.AsInt32(), SignedMagnitude);
                }
                return new(Binary(op == IrBinaryOp.Add ? Operator.Addition : Operator.Subtraction, left.Syntax, right.Syntax),
                    left.Magnitude + right.Magnitude);
            }
        }

        private Expression LowInt32Bits(ILInstruction value) => IntegerOperand(value).Syntax;

        // 按原树从左到右只翻译一次。除余、比较、检查运算和调用通过 Lower 设立新的截断边界。
        private IntegerBits IntegerOperand(ILInstruction value)
        {
            if (value is Instruction { Operation: BoundConv { SourceType: StackType.Int32, Kind: IrConvKind.I4 or IrConvKind.U4 } })
                return IntegerOperand(value.Children[0]);
            IntegerBits result;
            if (value is Instruction { Operation: BoundBinary { Type: StackType.Int32,
                    Op: IrBinaryOp.Add or IrBinaryOp.Sub or IrBinaryOp.Mul } binary })
                result = IntegerBits.Combine(binary.Op, IntegerOperand(value.Children[0]), IntegerOperand(value.Children[1]));
            else if (value is Instruction { Operation: BoundUnary { Type: StackType.Int32, Op: IrUnaryOp.Neg } })
            {
                var operand = IntegerOperand(value.Children[0]);
                result = new(Unary(Operator.UnaryNegation, operand.Syntax), operand.Magnitude);
            }
            else if (value is Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.ShrUn } shift })
                result = new(Binary(Operator.UnsignedRightShift, LowInt32Bits(value.Children[0]),
                    LowInt32Bits(ShiftCount(shift, value.Children[1]))), uint.MaxValue);
            else if (value is Instruction { Operation: BoundLoadElem { Access: ArrayAccess.Direct, CoerceKind: "i4", Storage.IsUInt32: true } })
                result = new(new MemberExpression(Lower(value.Children[0]), Lower(value.Children[1]), computed: true, optional: false),
                    uint.MaxValue);
            else if (value is ComparisonValue or Instruction { Operation: BoundBinary { ComparisonKind: not null } })
                return new(LowerBoolean(value), 1);
            else
            {
                long magnitude = Int32Range.Of(value) is { } range
                    ? Math.Max(Math.Abs((long)range.Min), Math.Abs((long)range.Max))
                    : IsSignedValue(value) ? 1L << 31 : uint.MaxValue;
                return new(Lower(value), magnitude);
            }
            result.Syntax.UserData = value.Origin;
            return result;
        }

        private static bool IsWideBitOperation(ILInstruction value) => value is Instruction
        {
            Operation: BoundUnary { Type: StackType.Int64 or StackType.NativeInt, Op: IrUnaryOp.Not }
                or BoundBinary { Type: StackType.Int64 or StackType.NativeInt,
                    Op: IrBinaryOp.And or IrBinaryOp.Or or IrBinaryOp.Xor or IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn }
        };

        /// <summary>按消费方实际读取的位数发射位运算。按位逻辑的每个输出位只依赖输入的同一位。</summary>
        /// <remarks>收窄或非负 i4 掩码允许直接使用 JS 位运算。右移可以引入高位，左移量也可能
        /// 超出 JS 的五位计数范围。无法证明可用 32 位时，整段宽位运算只在出口转回 number。</remarks>
        private Expression WideBitResult(ILInstruction value, int width, bool bitwiseConsumer = false)
        {
            var operation = ((Instruction)value).Operation;
            if (width == 32 && operation is BoundUnary)
                return Unary(Operator.BitwiseNot, LowWord(value.Children[0]));
            if (operation is BoundBinary binary)
            {
                var left = value.Children[0];
                var right = value.Children[1];
                if (binary.Op is IrBinaryOp.And or IrBinaryOp.Or or IrBinaryOp.Xor &&
                    (width == 32 || binary.Op == IrBinaryOp.And && (IsMask(left) || IsMask(right))))
                    return Binary(BitOperator(binary.Op), LowWord(left), LowWord(right));

                if (binary.Op is IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn)
                {
                    int? count = WideConstant(ShiftCount(binary, right)) is { } n ? (int)(n & 63) : null;
                    if (width == 32 && binary.Op == IrBinaryOp.Shl && count is < 32)
                        return Binary(Operator.LeftShift, LowWord(left), Integer(count.Value));
                    if (binary.Op == IrBinaryOp.Shr && count is > 0 && left is Instruction
                        { Operation: BoundConv { SourceType: StackType.Int32, Kind: IrConvKind.I8 or IrConvKind.I or
                            IrConvKind.U8 or IrConvKind.U } extension, Children: [var source] })
                    {
                        // 符号扩展后再右移至多留下符号位。零扩展时移满 32 位仍要执行原操作数。
                        var operand = LowInt32Bits(source);
                        if (extension.Kind is IrConvKind.I or IrConvKind.I8)
                            return Binary(Operator.RightShift, operand, Integer(Math.Min(count.Value, 31)));
                        return count >= 32 ? Binary(Operator.BitwiseAnd, operand, Integer(0))
                            : Binary(Operator.UnsignedRightShift, operand, Integer(count.Value));
                    }
                    // 逻辑右移恰好留下 32 位时，直接返回需要恢复符号位，外层按位运算则会自行截断。
                    // 动态计数可能为零，按移位后仍有 64 位处理。
                    var remaining = 64 - count.GetValueOrDefault();
                    if (binary.Op == IrBinaryOp.Shr && remaining <= width ||
                        binary.Op == IrBinaryOp.ShrUn && (remaining < width || bitwiseConsumer && remaining == width))
                        return NumberCall(TranslateWideBits(value));
                }
            }
            return NumberCall(BigIntMethod("asIntN", Integer(width), TranslateWideBits(value)));

            static bool IsMask(ILInstruction operand) => WideConstant(operand) is >= 0 and <= int.MaxValue;
        }

        // 仅供接下来必定读取低 32 位的 JS 运算使用。保留直接 CIL 常量的低位，
        // 经过算术、调用或存储的 number 则按其已发生的舍入读取。
        private Expression LowWord(ILInstruction value)
        {
            if (WideConstant(value) is { } n) return Integer(unchecked((int)n));
            if (IsWideBitOperation(value)) return WideBitResult(value, 32, bitwiseConsumer: true);
            return value is Instruction { Operation: BoundConv { SourceType: StackType.Int32,
                Kind: IrConvKind.I8 or IrConvKind.U8 or IrConvKind.I or IrConvKind.U }, Children: [var source] }
                ? LowInt32Bits(source) : Lower(value);
        }

        private static long? WideConstant(ILInstruction value) => value switch
        {
            Instruction { Operation: BoundLoadConst { Value: long n } } => n,
            Instruction { Operation: BoundLoadConst { Value: int n } } => n,
            Instruction { Operation: BoundConv { Kind: IrConvKind.I8 or IrConvKind.I or IrConvKind.U8 or IrConvKind.U } c,
                Children: [Instruction { Operation: BoundLoadConst { Value: int n } }] } =>
                c.Kind is IrConvKind.U8 or IrConvKind.U ? (uint)n : n,
            _ => null
        };

        private static Operator BitOperator(IrBinaryOp op) => op switch
        {
            IrBinaryOp.And => Operator.BitwiseAnd,
            IrBinaryOp.Or => Operator.BitwiseOr,
            IrBinaryOp.Xor => Operator.BitwiseXor,
            _ => throw new InvalidOperationException($"Unexpected bitwise operation {op}.")
        };

        /// <summary>需要高位时，连续位运算内部使用 BigInt。</summary>
        /// <remarks>右移会观察高位，必须在移位前解释 64 位符号。其余操作只影响输出宽度内的位。
        /// 不跨过局部存储、调用和算术操作，避免改变求值次序和已发生的舍入。</remarks>
        private Expression TranslateWideBits(ILInstruction value)
        {
            if (WideConstant(value) is { } bits)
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
                right = ShiftCount(binary, right);
                var amount = WideConstant(right) is { } n
                    ? BigIntegerValue(n & 63)
                    : Invoke(Global("BigInt"), Binary(Operator.BitwiseAnd, LowInt32Bits(right), Integer(63)));
                return Binary(binary.Op == IrBinaryOp.Shl ? Operator.LeftShift : Operator.RightShift, left, amount);
            }
            return Binary(BitOperator(binary.Op), left, TranslateWideBits(right));
        }
    }

    private static Expression Float32Result(bool singlePrecision, Expression value) =>
        singlePrecision ? MathMethod("fround", value) : value;

    // CIL 的 i8 槽也承载负常量形式的无符号高位。按需解释符号，避免重复求值。
    private static Expression UnsignedSource(Expression value, bool wide) => wide ? UnsignedWide(value) : Uint32Value(value);

    private static Expression UnsignedWide(Expression value) => value is NumericLiteral ? value : ConvertOnce(value, v =>
        Conditional(Binary(Operator.LessThan, v, Integer(0)), Binary(Operator.Addition, v, FloatingPoint(18446744073709551616d)), v));

    private static Expression SignedWide(Expression value) =>
        value is NumericLiteral { Value: < 9223372036854775808d } ? value : ConvertOnce(value, v =>
            Conditional(Binary(Operator.GreaterThanOrEqual, v, FloatingPoint(9223372036854775808d)),
                MathMethod("min", Integer(-1), Binary(Operator.Subtraction, v, FloatingPoint(18446744073709551616d))), v));
}
