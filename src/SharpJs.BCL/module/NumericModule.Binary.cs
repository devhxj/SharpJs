using SharpJs.BCL.Contracts;
using System.Numerics;

namespace SharpJs.BCL;

internal static partial class NumericModule
{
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
