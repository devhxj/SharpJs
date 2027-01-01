using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>128 位整数在 JS 中没有 CLR 的高低字段。转换直接消费完整 bigint，再恢复目标栈槽的位模式。</summary>
internal static partial class Int128Module
{
    internal const string ConversionProbe = "language:arithmetic/WideConversions.cs";

    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(int8)", "BigInt(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(uint8)", "BigInt(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(int16)", "BigInt(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(uint16)", "BigInt(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(char)", "BigInt(__arg1)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(int32)", "BigInt(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(uint32)", "BigInt(__arg1 >>> 0)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(int64)", "__arg1", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(uint64)", "BigInt.asUintN(64, __arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(native int)", "BigInt(__arg1)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "System.Int128 System.Int128::op_Implicit(native uint)", "BigInt.asUintN(64, BigInt(__arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Explicit(int8)", "BigInt.asUintN(128, BigInt(__arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Implicit(uint8)", "BigInt(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Explicit(int16)", "BigInt.asUintN(128, BigInt(__arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Implicit(uint16)", "BigInt(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Implicit(char)", "BigInt(__arg1)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Explicit(int32)", "BigInt.asUintN(128, BigInt(__arg1))", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Implicit(uint32)", "BigInt(__arg1 >>> 0)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Explicit(int64)", "BigInt.asUintN(128, __arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Implicit(uint64)", "BigInt.asUintN(64, __arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Explicit(native int)", "BigInt.asUintN(128, BigInt(__arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "System.UInt128 System.UInt128::op_Implicit(native uint)", "BigInt.asUintN(64, BigInt(__arg1))", DifferentialCase = ConversionProbe)]
    private static void Widen() { }

    // uint 和 ulong 的 CIL 槽按有符号字存储。char 和较窄的无符号数在 i4 上零扩展。
    [Jazor(Op.Inline, "int8 System.Int128::op_Explicit(System.Int128)", "Number(BigInt.asIntN(8, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "int8 System.UInt128::op_Explicit(System.UInt128)", "Number(BigInt.asIntN(8, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "uint8 System.Int128::op_Explicit(System.Int128)", "Number(BigInt.asUintN(8, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "uint8 System.UInt128::op_Explicit(System.UInt128)", "Number(BigInt.asUintN(8, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "int16 System.Int128::op_Explicit(System.Int128)", "Number(BigInt.asIntN(16, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "int16 System.UInt128::op_Explicit(System.UInt128)", "Number(BigInt.asIntN(16, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "uint16 System.Int128::op_Explicit(System.Int128)", "Number(BigInt.asUintN(16, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "uint16 System.UInt128::op_Explicit(System.UInt128)", "Number(BigInt.asUintN(16, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "char System.Int128::op_Explicit(System.Int128)", "Number(BigInt.asUintN(16, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "char System.UInt128::op_Explicit(System.UInt128)", "Number(BigInt.asUintN(16, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "int32 System.Int128::op_Explicit(System.Int128)", "Number(BigInt.asIntN(32, __arg1))", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "int32 System.UInt128::op_Explicit(System.UInt128)", "Number(BigInt.asIntN(32, __arg1))", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "uint32 System.Int128::op_Explicit(System.Int128)", "Number(BigInt.asIntN(32, __arg1))", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "uint32 System.UInt128::op_Explicit(System.UInt128)", "Number(BigInt.asIntN(32, __arg1))", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "int64 System.Int128::op_Explicit(System.Int128)", "BigInt.asIntN(64, __arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "int64 System.UInt128::op_Explicit(System.UInt128)", "BigInt.asIntN(64, __arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "uint64 System.Int128::op_Explicit(System.Int128)", "BigInt.asIntN(64, __arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "uint64 System.UInt128::op_Explicit(System.UInt128)", "BigInt.asIntN(64, __arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "native int System.Int128::op_Explicit(System.Int128)", "Number(BigInt.asIntN(64, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "native int System.UInt128::op_Explicit(System.UInt128)", "Number(BigInt.asIntN(64, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "native uint System.Int128::op_Explicit(System.Int128)", "Number(BigInt.asIntN(64, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "native uint System.UInt128::op_Explicit(System.UInt128)", "Number(BigInt.asIntN(64, __arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "float32 System.Int128::op_Explicit(System.Int128)", "Math.fround(Number(__arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "float32 System.UInt128::op_Explicit(System.UInt128)", "Math.fround(Number(__arg1))", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Inline, "System.Int128 System.UInt128::op_Explicit(System.UInt128)", "BigInt.asIntN(128, __arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "float64 System.Int128::op_Explicit(System.Int128)", "Number(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "instance void System.Int128::.ctor(uint64, uint64)", "(__arg1 << 64n) | BigInt.asUintN(64, __arg2)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "System.UInt128 System.Int128::op_Explicit(System.Int128)", "BigInt.asUintN(128, __arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "float64 System.UInt128::op_Explicit(System.UInt128)", "Number(__arg1)", DifferentialCase = Probe)]
    [Jazor(Op.Inline, "instance void System.UInt128::.ctor(uint64, uint64)", "(BigInt.asUintN(64, __arg1) << 64n) | BigInt.asUintN(64, __arg2)", DifferentialCase = Probe)]
    private static void Narrow() { }

    // 用 bigint 验证完整整数，检查成功后才允许向 number 转换或截断至低字。
    private static int CheckedWord(BigInt value, int width, bool unsigned)
    {
        var narrowed = unsigned ? BigInt.AsUintN(width, value) : BigInt.AsIntN(width, value);
        if (narrowed != value) throw new OverflowException();
        return JsRuntime.IntegerValue(narrowed);
    }

    [Jazor(Op.Import, "int8 System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "int8 System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = ConversionProbe)]
    public static int CheckedInt8(BigInt value) => CheckedWord(value, 8, false);

    [Jazor(Op.Import, "uint8 System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "uint8 System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = ConversionProbe)]
    public static int CheckedUInt8(BigInt value) => CheckedWord(value, 8, true);

    [Jazor(Op.Import, "int16 System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "int16 System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = ConversionProbe)]
    public static int CheckedInt16(BigInt value) => CheckedWord(value, 16, false);

    [Jazor(Op.Import, "uint16 System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "uint16 System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "char System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "char System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = ConversionProbe)]
    public static int CheckedUInt16(BigInt value) => CheckedWord(value, 16, true);

    [Jazor(Op.Import, "int32 System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "int32 System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = ConversionProbe)]
    public static int CheckedInt32(BigInt value) => CheckedWord(value, 32, false);

    [Jazor(Op.Import, "uint32 System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "uint32 System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = ConversionProbe)]
    public static int CheckedUInt32(BigInt value) => CheckedWord(value, 32, true);

    [Jazor(Op.Import, "native int System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "native int System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = ConversionProbe)]
    public static double CheckedIntPtr(BigInt value) => BigInt.ToNumber(NumericModule.CheckedInt64(value));

    [Jazor(Op.Import, "native uint System.Int128::op_CheckedExplicit(System.Int128)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "native uint System.UInt128::op_CheckedExplicit(System.UInt128)", DifferentialCase = ConversionProbe)]
    public static double CheckedUIntPtr(BigInt value) => BigInt.ToNumber(NumericModule.CheckedUInt64(value));

    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedExplicit(int8)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedExplicit(int16)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedExplicit(int32)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedExplicit(native int)", DifferentialCase = ConversionProbe)]
    public static BigInt CheckedPositive(double value) => value < 0 ? throw new OverflowException() : BigInt.From(value);

    [Jazor(Op.Import, "System.Int128 System.Int128::op_Explicit(float32)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "System.Int128 System.Int128::op_Explicit(float64)", DifferentialCase = Probe)]
    public static BigInt FromDouble(double value)
    {
        if (SharpJs.Web.Number.IsNaN(value)) return BigInt.Zero;
        var limit = BigInt.One << 127;
        if (value <= -limit) return -limit;
        if (value >= limit) return limit - BigInt.One;
        return BigInt.From(JsRuntime.Trunc(value));
    }

    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_Explicit(float32)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_Explicit(float64)", DifferentialCase = Probe)]
    public static BigInt FromPositiveDouble(double value)
    {
        if (SharpJs.Web.Number.IsNaN(value) || value <= 0) return BigInt.Zero;
        var limit = BigInt.One << 128;
        if (value >= limit) return limit - BigInt.One;
        return BigInt.From(JsRuntime.Trunc(value));
    }

    private static BigInt TruncateFinite(double value)
    {
        if (!JsRuntime.IsFinite(value)) throw new OverflowException();
        return BigInt.From(JsRuntime.Trunc(value));
    }

    [Jazor(Op.Import, "System.Int128 System.Int128::op_CheckedExplicit(float32)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "System.Int128 System.Int128::op_CheckedExplicit(float64)", DifferentialCase = ConversionProbe)]
    public static BigInt CheckedSignedFloat(double value) => CheckSigned(TruncateFinite(value));

    // CLR 在截去小数前检查无符号浮点输入。-0.5 浮点转换会抛出，十进制转换则得到 0。
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedExplicit(float32)", DifferentialCase = ConversionProbe)]
    [Jazor(Op.Import, "System.UInt128 System.UInt128::op_CheckedExplicit(float64)", DifferentialCase = ConversionProbe)]
    public static BigInt CheckedUnsignedFloat(double value) =>
        value < 0 ? throw new OverflowException() : CheckUnsigned(TruncateFinite(value));
}
