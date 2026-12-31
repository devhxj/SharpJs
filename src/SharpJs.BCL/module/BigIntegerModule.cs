using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>显式的任意精度整数用原生 bigint。移位计数保持有符号，不套用 CIL 固定宽度的掩码。</summary>
/// <remarks>从普通整数构造时只能保留输入自身的精度。大常量可从 One 移位构造，避免先经过 number。</remarks>
[Jazor(Op.Allowed, "System.Numerics.BigInteger", Carrier = ValueCarrier.BigInt)]
[Chunk("bcl/BigIntegerModule.js")]
internal static class BigIntegerModule
{
    private const string Probe = "language:arithmetic/ExactInteger.cs";
    private const string Type = "System.Numerics.BigInteger";
    private const string Binary = Type + " " + Type + "::op_";
    private const string Compare = "bool " + Type + "::op_";
    private const string Pair = "(" + Type + ", " + Type + ")";

    [Jazor(Op.Import, Type + " " + Type + "::get_Zero()", DefaultValueFor = Type, DifferentialCase = Probe)]
    public static BigInt Zero() => BigInt.Zero;

    [Jazor(Op.Inline, Type + " " + Type + "::get_One()", "1n", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Type + " " + Type + "::get_MinusOne()", "-1n", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "Implicit(int32)", "BigInt(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "Implicit(uint32)", "BigInt(__arg1 >>> 0)", DifferentialCase = Probe)]
    private static void Constants() { }

    [Jazor(Op.Import, Binary + "Implicit(int64)", DifferentialCase = Probe)]
    public static BigInt FromSigned(double value) => NumericModule.SignedBits(value);

    [Jazor(Op.Import, Binary + "Implicit(uint64)", DifferentialCase = Probe)]
    public static BigInt FromUnsigned(double value) => NumericModule.UnsignedBits(value);

    [Jazor(Op.Inline, Binary + "Addition" + Pair, "__arg1 + __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "Subtraction" + Pair, "__arg1 - __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "Multiply" + Pair, "__arg1 * __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "UnaryNegation(" + Type + ")", "-__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "BitwiseAnd" + Pair, "__arg1 & __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "BitwiseOr" + Pair, "__arg1 | __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "ExclusiveOr" + Pair, "__arg1 ^ __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "OnesComplement(" + Type + ")", "~__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "LeftShift(" + Type + ", int32)", "__arg1 << BigInt(__arg2)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Binary + "RightShift(" + Type + ", int32)", "__arg1 >> BigInt(__arg2)", DifferentialCase = Probe)]
    private static void Arithmetic() { }

    [Jazor(Op.Inline, Compare + "Equality" + Pair, "__arg1 === __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Compare + "Inequality" + Pair, "__arg1 !== __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Compare + "LessThan" + Pair, "__arg1 < __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Compare + "GreaterThan" + Pair, "__arg1 > __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Compare + "LessThanOrEqual" + Pair, "__arg1 <= __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, Compare + "GreaterThanOrEqual" + Pair, "__arg1 >= __arg2", DifferentialCase = Probe)]
    private static void Comparison() { }

    [Jazor(Op.Import, Binary + "Division" + Pair, DifferentialCase = Probe)]
    public static BigInt Divide(BigInt value, BigInt divisor)
    {
        if (divisor == BigInt.Zero) throw new DivideByZeroException();
        return value / divisor;
    }

    [Jazor(Op.Import, Binary + "Modulus" + Pair, DifferentialCase = Probe)]
    public static BigInt Remainder(BigInt value, BigInt divisor)
    {
        if (divisor == BigInt.Zero) throw new DivideByZeroException();
        return value % divisor;
    }

    [Jazor(Op.Import, "instance string " + Type + "::ToString()", DifferentialCase = Probe)]
    public static string Text(object? receiver) => JsRuntime.ObjectText(RuntimeModule.Deref(receiver));
}
