using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using System.Numerics;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private static Expression RenderBinary(ModuleScope imports, BoundBinary b, Expression l, Expression r)
    {
        if (b.RequiredHelper is { } helper)
            return b.Type == StackType.NativeInt
                ? NumberCall(imports.RuntimeCall(helper, ToBigInt(l), ToBigInt(r)))
                : imports.RuntimeCall(helper, l, r);

        if (b.Type == StackType.Int64) return WideBinary(b.Op, l, r);
        // 指针和数组长度仍为 number。只有按位解释原生整数时需要临时恢复完整位宽。
        if (IsNativeBitOperation(b))
            return NumberCall(NativeBits(b.Op, l, r));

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
            StackType.NativeInt => b.Op switch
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

    private static bool IsNativeBitOperation(BoundBinary binary) => binary.Type == StackType.NativeInt &&
        binary.Op is IrBinaryOp.And or IrBinaryOp.Or or IrBinaryOp.Xor or IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn;

    private static Expression NativeBits(IrBinaryOp op, Expression left, Expression right) =>
        WideBinary(op, ToBigInt(left), op is IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn ? right : ToBigInt(right));

    private static Expression RenderUnary(BoundUnary u, Expression s)
    {
        return (u.Type, u.Op) switch
        {
            (StackType.Int32, IrUnaryOp.Neg) => Int32Value(Unary(Operator.UnaryNegation, s)),
            (StackType.Int32, IrUnaryOp.Not) => Unary(Operator.BitwiseNot, s),
            (StackType.Int64, IrUnaryOp.Neg) => SignedWide(Unary(Operator.UnaryNegation, LowBits(s, 64))),
            (StackType.Int64, IrUnaryOp.Not) => Unary(Operator.BitwiseNot, s),
            (StackType.NativeInt, IrUnaryOp.Neg) => Unary(Operator.UnaryNegation, s),
            (StackType.NativeInt, IrUnaryOp.Not) => NumberCall(Unary(Operator.BitwiseNot, ToBigInt(s))),
            (StackType.Float64, IrUnaryOp.Neg) => Float32Result(u.IsFloat32, Unary(Operator.UnaryNegation, s)),
            _ => throw new InvalidOperationException($"Unsupported {u.Op} on {u.Type}."),
        };
    }

    private static Expression RenderConv(ModuleScope imports, BoundConv cv, Expression s)
    {
        var conversion = NumericConversion.For(cv.Kind);
        bool fromBig = cv.SourceType == StackType.Int64;
        bool fromFloat = cv.SourceType == StackType.Float64;
        if (conversion.UnsignedSource)
            s = cv.SourceType switch
            {
                StackType.Int64 => UnsignedWide(s),
                StackType.NativeInt => UnsignedNative(s),
                _ => Uint32Value(s)
            };
        if (conversion.Overflow)
        {
            // 检查前保留全部有效位。窄化时先验证目标值域，再恢复栈上有符号位模式。
            if (cv.RequiredHelper == RuntimeOp.ConvOvf)
                return imports.RuntimeCall(RuntimeOp.ConvOvf, s,
                    FloatingPoint((double)conversion.Minimum), FloatingPoint((double)conversion.Maximum));
            var result = imports.RuntimeCall(cv.RequiredHelper!.Value, fromBig || fromFloat ? s : ToBigInt(s),
                BigIntegerValue(conversion.Minimum), BigIntegerValue(conversion.Maximum));
            return conversion.Stack switch
            {
                StackType.Int64 => result,
                StackType.NativeInt => NumberCall(result),
                _ => Int32Value(NumberCall(result))
            };
        }
        if (conversion.Stack == StackType.Float64)
        {
            if (fromBig && cv.RoundToSingle) return imports.RuntimeCall(RuntimeOp.ConvI8Float32, s);
            return Float32Result(cv.RoundToSingle, fromBig ? NumberCall(s) : s);
        }
        if (conversion.Stack is StackType.Int64 or StackType.NativeInt)
        {
            if (fromFloat)
            {
                var result = imports.RuntimeCall(cv.RequiredHelper!.Value, s);
                return conversion.Stack == StackType.NativeInt ? NumberCall(result) : result;
            }
            // conv.u8 对 i4 零扩展。对 i8 只改变解释，不能把高位为 1 的值改为正数存储。
            if (cv.SourceType == StackType.Int32 && cv.Kind is IrConvKind.U8 or IrConvKind.U)
                s = Uint32Value(s);
            if (conversion.Stack == StackType.NativeInt) return fromBig ? NumberCall(s) : s;
            return fromBig ? s : ToBigInt(s);
        }
        if (fromFloat)
            return imports.RuntimeCall(RuntimeOp.ConvFloatI4, s,
                FloatingPoint((double)conversion.Minimum), FloatingPoint((double)conversion.Maximum));
        if (fromBig)
        {
            int width = cv.Kind is IrConvKind.I1 or IrConvKind.U1 ? 8 : cv.Kind is IrConvKind.I2 or IrConvKind.U2 ? 16 : 32;
            return NumberCall(TruncateBigInt(width, s, cv.Kind is IrConvKind.U1 or IrConvKind.U2));
        }
        return cv.Kind switch
        {
            IrConvKind.I1 => Binary(Operator.RightShift, Binary(Operator.LeftShift, s, Integer(24)), Integer(24)),
            IrConvKind.U1 => Binary(Operator.BitwiseAnd, s, Integer(255)),
            IrConvKind.I2 => Binary(Operator.RightShift, Binary(Operator.LeftShift, s, Integer(16)), Integer(16)),
            IrConvKind.U2 => Binary(Operator.BitwiseAnd, s, Integer(65535)),
            IrConvKind.I4 or IrConvKind.U4 => Int32Value(s),
            _ => throw new InvalidOperationException($"Unsupported conversion {cv.Kind}."),
        };
    }

    private static Expression Int32Value(Expression value) =>
        value is BinaryExpression { Operator: Operator.BitwiseOr or Operator.BitwiseAnd or Operator.BitwiseXor
                or Operator.LeftShift or Operator.RightShift } or UnaryExpression { Operator: Operator.BitwiseNot }
            || value is BinaryExpression { Operator: Operator.UnsignedRightShift, Right: NumericLiteral { Value: >= 1 and <= 31 } }
            || value is NumericLiteral { Value: >= 0 and <= int.MaxValue } number && number.Value == Math.Truncate(number.Value)
            ? value : Binary(Operator.BitwiseOr, value, Integer(0));

    private static Expression Uint32Value(Expression value) => value switch
    {
        NumericLiteral { Value: >= 0 and <= uint.MaxValue } number when double.IsInteger(number.Value) => value,
        UnaryExpression { Operator: Operator.UnaryNegation, Argument: NumericLiteral { Value: <= -(double)int.MinValue } magnitude }
            when double.IsInteger(magnitude.Value) => FloatingPoint(unchecked((uint)-(long)magnitude.Value)),
        BinaryExpression { Operator: Operator.UnsignedRightShift } => value,
        _ => Binary(Operator.UnsignedRightShift, value, Integer(0))
    };

    private sealed partial class StructuredExpressionLowerer
    {
        /// <summary>仅读低字时，Int32Array 和 Uint32Array 的符号解释不影响结果。
        /// 无符号除余则必须有实际视图的证明，不能仅凭 ldelema 的声明类型。</summary>
        private Expression? ArrayWord(ILInstruction value, bool unsigned) => value switch
        {
            LdLoc { IsAddress: false, Variable.IterationCoercion: "i4" } item => Variable(item.Variable),
            Instruction { Operation: BoundLoadElem { Access: ArrayAccess.Direct, CoerceKind: "i4" } element,
                Children: [var array, var index] } when !unsigned || element.Storage is { IsUInt32: true } =>
                VectorPosition(array, index),
            _ => null
        };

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
                return ArrayWord(value, unsigned: true) ?? Uint32Value(Lower(value));
            }
            var result = Binary(op, Operand(left), Operand(right));
            // 非负 i4 求余不可能产生 -0 或超出有符号范围。其他路径仍须恢复 i4 位模式。
            return integerStore || op == Operator.Remainder && Int32Range.Of(left) is { Min: >= 0 }
                ? result : Int32Value(result);
        }

        /// <summary>正除数排除了零除和 MinValue / -1。其余情况保留能抛托管异常的运行时调用。</summary>
        private Expression? TryDivideWide(BoundBinary binary, ILInstruction left, ILInstruction right, bool narrow = false)
        {
            var divisor = IntegerWidth.Constant(right);
            bool divide = binary.Op is IrBinaryOp.Div or IrBinaryOp.DivUn;
            bool unsigned = binary.Op is IrBinaryOp.DivUn or IrBinaryOp.RemUn;
            var op = divide ? Operator.Division : Operator.Remainder;
            if (divide && divisor == 1) return Lower(left);
            if (binary.Type == StackType.NativeInt)
            {
                // 指针差以字节计数。除以二的幂不会产生跨越整数边界的浮点舍入。
                // 后继 i4 截断已经去掉小数及负零，其他消费者须先恢复整数。
                if (unsigned || divisor is not { } width || !long.IsPow2(width)) return null;
                var result = Binary(op, Lower(left), FloatingPoint(width));
                if (narrow) return result;
                return Logical(Operator.LogicalOr, divide ? MathMethod("trunc", result) : result, Integer(0));
            }
            var positive = right is Instruction { Operation: BoundConv { SourceType: StackType.Int32,
                Kind: IrConvKind.I8 or IrConvKind.U8 }, Children: [var input] } ? Int32Range.Of(input) : null;
            if (divisor is not > 0 && positive is not { Min: > 0 }) return null;
            var dividend = Lower(left);
            var quotient = Binary(op, unsigned ? UnsignedWide(dividend) : dividend, Lower(right));
            // 正除数的余数和除数至少为 2 的商都在有符号 i8 范围内。
            return unsigned && divide && divisor is not >= 2 && positive is not { Min: >= 2 }
                ? SignedWide(quotient) : quotient;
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
            else if (ArrayWord(value, unsigned: false) is { } word)
                result = new(word, uint.MaxValue);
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

        private Expression WideShiftCount(BoundBinary binary, ILInstruction operand)
        {
            var count = ShiftCount(binary, operand);
            return count is Instruction { Operation: BoundLoadConst { Value: int n } }
                ? BigIntegerValue(n & 63)
                : ToBigInt(Binary(Operator.BitwiseAnd, LowInt32Bits(count), Integer(63)));
        }
    }

    /// <summary>i8 的内部载体是有符号 64 位 bigint。算术回绕只发生在会溢出的边界。</summary>
    private static Expression WideBinary(IrBinaryOp op, Expression left, Expression right) => op switch
    {
        // 低 64 位只依赖操作数的低 64 位。合并连续算术时不跨过右移、除法和检查转换。
        IrBinaryOp.Add => SignedWide(Binary(Operator.Addition, LowBits(left, 64), LowBits(right, 64))),
        IrBinaryOp.Sub => SignedWide(Binary(Operator.Subtraction, LowBits(left, 64), LowBits(right, 64))),
        IrBinaryOp.Mul => SignedWide(Binary(Operator.Multiplication, LowBits(left, 64), LowBits(right, 64))),
        IrBinaryOp.Shl => SignedWide(Binary(Operator.LeftShift, LowBits(left, 64), right)),
        IrBinaryOp.Shr => Binary(Operator.RightShift, left, right),
        // 右移至少一位后最高位已清零。动态移位可能为 0，此时需要重新解释符号位。
        IrBinaryOp.ShrUn => right is BigIntLiteral count && count.Value > 0
            ? Binary(Operator.RightShift, UnsignedWide(left), right)
            : SignedWide(Binary(Operator.RightShift, UnsignedWide(left), right)),
        IrBinaryOp.And => Binary(Operator.BitwiseAnd, left, right),
        IrBinaryOp.Or => Binary(Operator.BitwiseOr, left, right),
        IrBinaryOp.Xor => Binary(Operator.BitwiseXor, left, right),
        _ => throw new InvalidOperationException($"Unsupported i8 operation {op}.")
    };

    private static Expression ToBigInt(Expression value) => BigIntConstant(value) ?? Invoke(Global("BigInt"), value);

    /// <summary>仅折叠精确的整数转换。非整数必须让 JS 在原位置抛出 RangeError。</summary>
    internal static Expression? BigIntConstant(Expression value) => value switch
    {
        NumericLiteral number when double.IsInteger(number.Value) => BigIntegerValue(new BigInteger(number.Value)),
        UnaryExpression { Operator: Operator.UnaryNegation, Argument: NumericLiteral number }
            when double.IsInteger(number.Value) =>
            BigIntegerValue(new BigInteger(-number.Value)),
        _ => null
    };

    // 只有本阶段生成的截断才保证输入已经是 bigint。模板里的同名调用还可能负责
    // ToBigInt 转换，例如先把字符串 "3" 转成 3n 再加 1n，不能改成字符串拼接。
    // 标记挂在被调用的成员上，调用节点仍可承载 Source Map 位置。
    private static readonly object IntegerTruncation = new();

    private static Expression LowBits(Expression value, int width)
    {
        if (value is CallExpression { Callee.UserData: var marker, Arguments: [NumericLiteral bits, Expression operand] }
            && marker == IntegerTruncation && bits.Value >= width) return operand;
        // 按位运算的低位仅由相同位置的输入位决定。只在外层已经截断时移除内层扩展，
        // 右移、比较、除余和检查算术都必须看到原来的符号和宽度。
        Expression result;
        if (value is NonLogicalBinaryExpression { Operator: Operator.BitwiseAnd or Operator.BitwiseOr or Operator.BitwiseXor } binary)
        {
            var left = LowBits(binary.Left, width);
            var right = LowBits(binary.Right, width);
            if (left == binary.Left && right == binary.Right) return value;
            result = Binary(binary.Operator, left, right);
        }
        else if (value is NonUpdateUnaryExpression { Operator: Operator.BitwiseNot } not)
        {
            var input = LowBits(not.Argument, width);
            if (input == not.Argument) return value;
            result = Unary(not.Operator, input);
        }
        else return value;
        result.UserData = value.UserData;
        return result;
    }

    private static Expression TruncateBigInt(int width, Expression value, bool unsigned, bool combineOnly = false)
    {
        var bitsValue = LowBits(value, width);
        if (combineOnly && bitsValue == value) return value;
        value = bitsValue;
        BigInteger? constant = value switch
        {
            BigIntLiteral literal => literal.Value,
            UnaryExpression { Operator: Operator.UnaryNegation, Argument: BigIntLiteral literal } => -literal.Value,
            _ => null
        };
        if (constant is not { } number)
        {
            var call = BigIntMethod(unsigned ? "asUintN" : "asIntN", Integer(width), value);
            call.Callee.UserData = IntegerTruncation;
            return call;
        }
        var modulus = BigInteger.One << width;
        var bits = number & (modulus - 1);
        return BigIntegerValue(!unsigned && bits >= (modulus >> 1) ? bits - modulus : bits);
    }

    private static Expression SignedWide(Expression value) => TruncateBigInt(64, value, unsigned: false);
    private static Expression UnsignedWide(Expression value) => TruncateBigInt(64, value, unsigned: true);

    private static Expression Float32Result(bool singlePrecision, Expression value) =>
        singlePrecision ? MathMethod("fround", value) : value;

    private static Expression UnsignedNative(Expression value) => value is NumericLiteral ? value : ConvertOnce(value, v =>
        Conditional(Binary(Operator.LessThan, v, Integer(0)), Binary(Operator.Addition, v, FloatingPoint(18446744073709551616d)), v));

    private static Expression SignedNative(Expression value) =>
        value is NumericLiteral { Value: < 9223372036854775808d } ? value : ConvertOnce(value, v =>
            Conditional(Binary(Operator.GreaterThanOrEqual, v, FloatingPoint(9223372036854775808d)),
                MathMethod("min", Integer(-1), Binary(Operator.Subtraction, v, FloatingPoint(18446744073709551616d))), v));
}
