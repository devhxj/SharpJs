using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>Int128 和 UInt128 在 JS 中以 number 传值。运算遵循同一精度范围，不分解为两个整数槽。</summary>
[Jazor(Op.Allowed, "System.Int128", Carrier = ValueCarrier.Number)]
[Jazor(Op.Allowed, "System.UInt128", Carrier = ValueCarrier.Number)]
[Chunk("bcl/Int128Module.js")]
internal static class Int128Module
{
    private const string Probe = "language:arithmetic/WideInteger.cs";

    [Jazor(Op.Import, "System.Int128 System.Int128::get_Zero()", DefaultValueFor = "System.Int128", DifferentialCase = Probe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::get_Zero()", DefaultValueFor = "System.UInt128", DifferentialCase = Probe)]
    public static double Zero() => 0;

    [Jazor(Op.Inline, "System.Int128 System.Int128::get_One()", "1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::get_One()", "1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::get_MinValue()", "-(2 ** 127)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::get_MaxValue()", "2 ** 127", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::get_MinValue()", "0", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::get_MaxValue()", "2 ** 128", DifferentialCase = Probe)]
    private static void Constants() { }

    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(int8)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(uint8)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Implicit(uint8)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(int16)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(uint16)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Implicit(uint16)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(int32)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(int64)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Explicit(int32)", "__arg1 < 0 ? 2 ** 128 + __arg1 : __arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Explicit(int64)", "__arg1 < 0 ? 2 ** 128 + __arg1 : __arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(uint32)", "__arg1 >>> 0", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Implicit(uint32)", "__arg1 >>> 0", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Explicit(float64)", "Math.trunc(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Explicit(float64)", "Math.trunc(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "int32 System.Int128::op_Explicit(System.Int128)", "__arg1 | 0", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "int32 System.UInt128::op_Explicit(System.UInt128)", "__arg1 | 0", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "uint32 System.Int128::op_Explicit(System.Int128)", "__arg1 | 0", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "uint32 System.UInt128::op_Explicit(System.UInt128)", "__arg1 | 0", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "int64 System.Int128::op_Explicit(System.Int128)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "int64 System.UInt128::op_Explicit(System.UInt128)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "float64 System.Int128::op_Explicit(System.Int128)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "float64 System.UInt128::op_Explicit(System.UInt128)", "__arg1", DifferentialCase = Probe)]
    private static void Conversions() { }

    [Jazor(Op.Import, "System.Int128 System.Int128::op_Implicit(uint64)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_Implicit(uint64)", DifferentialCase = Probe)]
    public static double FromUnsigned(double value) => NumericModule.Unsigned(value);

    [Jazor(Op.Import, "uint64 System.Int128::op_Explicit(System.Int128)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "uint64 System.UInt128::op_Explicit(System.UInt128)", DifferentialCase = Probe)]
    public static double ToUnsigned(double value) => NumericModule.Signed(value);

    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Addition(System.Int128, System.Int128)", "__arg1 + __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Addition(System.UInt128, System.UInt128)", "__arg1 + __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Subtraction(System.Int128, System.Int128)", "__arg1 - __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Subtraction(System.UInt128, System.UInt128)", "__arg1 - __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Multiply(System.Int128, System.Int128)", "__arg1 * __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Multiply(System.UInt128, System.UInt128)", "__arg1 * __arg2", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_UnaryNegation(System.Int128)", "-__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Increment(System.Int128)", "__arg1 + 1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Increment(System.UInt128)", "__arg1 + 1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Decrement(System.Int128)", "__arg1 - 1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Decrement(System.UInt128)", "__arg1 - 1", DifferentialCase = Probe)]
    private static void Arithmetic() { }

    [Jazor(Op.Import, "instance string System.Int128::ToString()", DifferentialCase = Probe)]
    [Jazor(Op.Import, "instance string System.UInt128::ToString()", DifferentialCase = Probe)]
    public static string Text(object? receiver) => JsRuntime.ObjectText(JsRuntime.ToBigInt(RuntimeModule.Deref(receiver)));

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
    private static void Comparison() { }

    [Jazor(Op.Import, "System.Int128 System.Int128::op_Division(System.Int128, System.Int128)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_Division(System.UInt128, System.UInt128)", DifferentialCase = Probe)]
    public static double Divide(double value, double divisor)
    {
        if (divisor == 0) throw new DivideByZeroException();
        return JsRuntime.Trunc(value / divisor);
    }

    [Jazor(Op.Import, "System.Int128 System.Int128::op_Modulus(System.Int128, System.Int128)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_Modulus(System.UInt128, System.UInt128)", DifferentialCase = Probe)]
    public static double Remainder(double value, double divisor)
    {
        if (divisor == 0) throw new DivideByZeroException();
        return value % divisor;
    }
}
