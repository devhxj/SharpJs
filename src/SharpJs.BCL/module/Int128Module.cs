using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>Int128 与 UInt128 共用 bigint。只有结果可能超出声明位宽时才截断，checked 运算先检查完整结果。</summary>
[Jazor(Op.Allowed, "System.Int128", Carrier = ValueCarrier.BigInt)]
[Jazor(Op.Allowed, "System.UInt128", Carrier = ValueCarrier.BigInt)]
[Chunk("bcl/Int128Module.js")]
internal static partial class Int128Module
{
    internal const string Probe = "language:arithmetic/WideInteger.cs";

    [Jazor(Op.Import, "System.Int128 System.Int128::get_Zero()", DefaultValueFor = "System.Int128", DifferentialCase = Probe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::get_Zero()", DefaultValueFor = "System.UInt128", DifferentialCase = Probe)]
    public static BigInt Zero() => BigInt.Zero;

    [Jazor(Op.Inline, "System.Int128 System.Int128::get_One()", "1n", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::get_MinValue()", "-170141183460469231731687303715884105728n", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::get_MaxValue()", "170141183460469231731687303715884105727n", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::get_One()", "1n", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::get_MinValue()", "0n", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::get_MaxValue()", "340282366920938463463374607431768211455n", DifferentialCase = Probe)]
    private static void Constants() { }

    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Addition(System.Int128, System.Int128)", "BigInt.asIntN(128, __arg1 + __arg2)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Subtraction(System.Int128, System.Int128)", "BigInt.asIntN(128, __arg1 - __arg2)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Multiply(System.Int128, System.Int128)", "BigInt.asIntN(128, __arg1 * __arg2)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_UnaryPlus(System.Int128)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_UnaryNegation(System.Int128)", "BigInt.asIntN(128, -__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Increment(System.Int128)", "BigInt.asIntN(128, __arg1 + 1n)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Decrement(System.Int128)", "BigInt.asIntN(128, __arg1 - 1n)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_BitwiseAnd(System.Int128, System.Int128)", "__arg1 & __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_BitwiseOr(System.Int128, System.Int128)", "__arg1 | __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_ExclusiveOr(System.Int128, System.Int128)", "__arg1 ^ __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_OnesComplement(System.Int128)", "~__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_LeftShift(System.Int128, int32)", "BigInt.asIntN(128, __arg1 << BigInt(__arg2 & 127))", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_RightShift(System.Int128, int32)", "__arg1 >> BigInt(__arg2 & 127)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_UnsignedRightShift(System.Int128, int32)", "BigInt.asIntN(128, BigInt.asUintN(128, __arg1) >> BigInt(__arg2 & 127))", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Addition(System.UInt128, System.UInt128)", "BigInt.asUintN(128, __arg1 + __arg2)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Subtraction(System.UInt128, System.UInt128)", "BigInt.asUintN(128, __arg1 - __arg2)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Multiply(System.UInt128, System.UInt128)", "BigInt.asUintN(128, __arg1 * __arg2)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_UnaryPlus(System.UInt128)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_UnaryNegation(System.UInt128)", "BigInt.asUintN(128, -__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Increment(System.UInt128)", "BigInt.asUintN(128, __arg1 + 1n)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Decrement(System.UInt128)", "BigInt.asUintN(128, __arg1 - 1n)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_BitwiseAnd(System.UInt128, System.UInt128)", "__arg1 & __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_BitwiseOr(System.UInt128, System.UInt128)", "__arg1 | __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_ExclusiveOr(System.UInt128, System.UInt128)", "__arg1 ^ __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_OnesComplement(System.UInt128)", "BigInt.asUintN(128, ~__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_LeftShift(System.UInt128, int32)", "BigInt.asUintN(128, __arg1 << BigInt(__arg2 & 127))", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_RightShift(System.UInt128, int32)", "__arg1 >> BigInt(__arg2 & 127)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_UnsignedRightShift(System.UInt128, int32)", "__arg1 >> BigInt(__arg2 & 127)", DifferentialCase = Probe)]
    private static void Arithmetic() { }

    [Jazor(Op.Inline, "instance string System.Int128::ToString()", "String(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "instance string System.UInt128::ToString()", "String(__arg1)", DifferentialCase = Probe)]
    private static void Text() { }

    [Jazor(Op.Inline, "bool System.Int128::op_Equality(System.Int128, System.Int128)", "__arg1 === __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.UInt128::op_Equality(System.UInt128, System.UInt128)", "__arg1 === __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.Int128::op_Inequality(System.Int128, System.Int128)", "__arg1 !== __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.UInt128::op_Inequality(System.UInt128, System.UInt128)", "__arg1 !== __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.Int128::op_LessThan(System.Int128, System.Int128)", "__arg1 < __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.UInt128::op_LessThan(System.UInt128, System.UInt128)", "__arg1 < __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.Int128::op_LessThanOrEqual(System.Int128, System.Int128)", "__arg1 <= __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.UInt128::op_LessThanOrEqual(System.UInt128, System.UInt128)", "__arg1 <= __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.Int128::op_GreaterThan(System.Int128, System.Int128)", "__arg1 > __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.UInt128::op_GreaterThan(System.UInt128, System.UInt128)", "__arg1 > __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.Int128::op_GreaterThanOrEqual(System.Int128, System.Int128)", "__arg1 >= __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "bool System.UInt128::op_GreaterThanOrEqual(System.UInt128, System.UInt128)", "__arg1 >= __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "instance bool System.Int128::Equals(System.Int128)", "__arg1 === __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "instance bool System.UInt128::Equals(System.UInt128)", "__arg1 === __arg2", DifferentialCase = Probe)]
    private static void Comparison() { }

    [Jazor(Op.Import, "instance bool System.Int128::Equals(object)", DifferentialCase = Probe)]
    public static bool SignedEqualsObject(object? receiver, object? other) =>
        RuntimeModule.ScalarEqualsObject(receiver, other, "System.Int128");

    [Jazor(Op.Import, "instance bool System.UInt128::Equals(object)", DifferentialCase = Probe)]
    public static bool UnsignedEqualsObject(object? receiver, object? other) =>
        RuntimeModule.ScalarEqualsObject(receiver, other, "System.UInt128");

    private static void CheckDivisor(BigInt value, BigInt divisor)
    {
        if (divisor == BigInt.Zero) throw new DivideByZeroException();
        // 有符号最小值除以 -1 的商不可表示，CLR 在取余时也检查这一点。
        if (divisor == BigInt.MinusOne && value == -(BigInt.One << 127)) throw new OverflowException();
    }

    [Jazor(Op.Import, "System.Int128 System.Int128::op_Division(System.Int128, System.Int128)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "System.Int128 System.Int128::op_CheckedDivision(System.Int128, System.Int128)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_Division(System.UInt128, System.UInt128)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedDivision(System.UInt128, System.UInt128)", DifferentialCase = Probe)]
    public static BigInt Divide(BigInt value, BigInt divisor)
    {
        CheckDivisor(value, divisor);
        return value / divisor;
    }

    [Jazor(Op.Import, "System.Int128 System.Int128::op_Modulus(System.Int128, System.Int128)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_Modulus(System.UInt128, System.UInt128)", DifferentialCase = Probe)]
    public static BigInt Remainder(BigInt value, BigInt divisor)
    {
        CheckDivisor(value, divisor);
        return value % divisor;
    }

    [Jazor(Op.Import, "System.Int128 System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = Probe)]
    public static BigInt CheckSigned(BigInt value) =>
        BigInt.AsIntN(128, value) == value ? value : throw new OverflowException();

    [Jazor(Op.Import, "System.Int128 System.Int128::op_CheckedAddition(System.Int128, System.Int128)", DifferentialCase = Probe)]
    public static BigInt AdditionSigned(BigInt a, BigInt b) => CheckSigned(a + b);

    [Jazor(Op.Import, "System.Int128 System.Int128::op_CheckedSubtraction(System.Int128, System.Int128)", DifferentialCase = Probe)]
    public static BigInt SubtractionSigned(BigInt a, BigInt b) => CheckSigned(a - b);

    [Jazor(Op.Import, "System.Int128 System.Int128::op_CheckedMultiply(System.Int128, System.Int128)", DifferentialCase = Probe)]
    public static BigInt MultiplySigned(BigInt a, BigInt b) => CheckSigned(a * b);

    [Jazor(Op.Import, "System.Int128 System.Int128::op_CheckedUnaryNegation(System.Int128)", DifferentialCase = Probe)]
    public static BigInt UnaryNegationSigned(BigInt a) => CheckSigned(-a);

    [Jazor(Op.Import, "System.Int128 System.Int128::op_CheckedIncrement(System.Int128)", DifferentialCase = Probe)]
    public static BigInt IncrementSigned(BigInt a) => CheckSigned(a + BigInt.One);

    [Jazor(Op.Import, "System.Int128 System.Int128::op_CheckedDecrement(System.Int128)", DifferentialCase = Probe)]
    public static BigInt DecrementSigned(BigInt a) => CheckSigned(a - BigInt.One);

    [Jazor(Op.Import, "System.UInt128 System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedExplicit(int64)", DifferentialCase = ConversionProbe)]
    public static BigInt CheckUnsigned(BigInt value) =>
        BigInt.AsUintN(128, value) == value ? value : throw new OverflowException();

    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedAddition(System.UInt128, System.UInt128)", DifferentialCase = Probe)]
    public static BigInt AdditionUnsigned(BigInt a, BigInt b) => CheckUnsigned(a + b);

    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedSubtraction(System.UInt128, System.UInt128)", DifferentialCase = Probe)]
    public static BigInt SubtractionUnsigned(BigInt a, BigInt b) => CheckUnsigned(a - b);

    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedMultiply(System.UInt128, System.UInt128)", DifferentialCase = Probe)]
    public static BigInt MultiplyUnsigned(BigInt a, BigInt b) => CheckUnsigned(a * b);

    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedUnaryNegation(System.UInt128)", DifferentialCase = Probe)]
    public static BigInt UnaryNegationUnsigned(BigInt a) => CheckUnsigned(-a);

    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedIncrement(System.UInt128)", DifferentialCase = Probe)]
    public static BigInt IncrementUnsigned(BigInt a) => CheckUnsigned(a + BigInt.One);

    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedDecrement(System.UInt128)", DifferentialCase = Probe)]
    public static BigInt DecrementUnsigned(BigInt a) => CheckUnsigned(a - BigInt.One);
}
