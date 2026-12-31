using SharpJs.BCL.Contracts;
using System.Numerics;

namespace SharpJs.BCL;

internal static partial class NumericModule
{
    // clz32 按低 32 位工作，能直接消费 CIL 的有符号槽。Log2(0) 定义为 0，
    // 因此只补最低位。x & -x 隔离最低置位，零则没有置位，要单独返回位宽。
    private const string TrailingBits = "__arg1 ? 31 - Math.clz32(__arg1 & -__arg1) : 32";

    [Jazor(Op.Inline, "int32 System.Numerics.BitOperations::LeadingZeroCount(uint32)",
        "Math.clz32(__arg1)", DifferentialCase = "MathOps.LeadingZeros32")]
    [Jazor(Op.Inline, "int32 System.Numerics.BitOperations::Log2(uint32)",
        "31 - Math.clz32(__arg1 | 1)", DifferentialCase = "MathOps.Log2Bits32")]
    [Jazor(Op.Inline, "int32 System.Numerics.BitOperations::TrailingZeroCount(uint32)",
        TrailingBits, DifferentialCase = "language:audit/boundary/TrailingBits.cs")]
    [Jazor(Op.Inline, "int32 System.Numerics.BitOperations::TrailingZeroCount(int32)",
        TrailingBits, DifferentialCase = "language:audit/boundary/TrailingBits.cs")]
    private static void BitCounts() { }

    // CoreLib 使用大掩码和 64 位乘法。拆分后每个半字的计算都能由现有 i4 运算精确完成。
    [Jazor(Op.Import, "int32 System.Numerics.BitOperations::PopCount(uint64)", DifferentialCase = "MathOps.PopCount64")]
    public static int PopulationCount(ulong value) =>
        BitOperations.PopCount((uint)value) + BitOperations.PopCount((uint)(value >> 32));

    [Jazor(Op.Inline, "bool System.Double::IsFinite(float64)", "Number.isFinite(__arg1)", DifferentialCase = "MathOps.DoubleFlags")]
    public static extern bool Finite(double value);

    [Jazor(Op.Inline, "bool System.Double::IsInfinity(float64)", "Math.abs(__arg1) === Infinity", DifferentialCase = "MathOps.DoubleFlags")]
    public static extern bool Infinite(double value);

    // binary64 的最小正规数是 2^-1022。正负零、NaN 和无穷都不属于这两类。
    private const double SmallestNormal = 2.2250738585072014e-308;

    [Jazor(Op.Import, "bool System.Double::IsNormal(float64)", DifferentialCase = "MathOps.ClassifyDouble")]
    public static bool Normal(double value) => JsRuntime.IsFinite(value) && Math.Abs(value) >= SmallestNormal;

    [Jazor(Op.Import, "bool System.Double::IsSubnormal(float64)", DifferentialCase = "MathOps.ClassifyDouble")]
    public static bool Subnormal(double value) => value != 0 && Math.Abs(value) < SmallestNormal;
}
