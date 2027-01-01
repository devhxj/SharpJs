using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class MathModule
{
    private const string DecimalRounding = "ApplicationState.Rounding";

    // Math 和 MathF 仍由 CoreLib 验证参数、处理零位数和非有限值。两个入口只对正位数调用。
    // JS 的 number 不能保存整数快速路径的 128 位乘积。两条路径共用同一个精确的商余运算。
    [Jazor(Op.Import, "bool System.Number::TryRoundToDecimalDigitsFast(float64, int32, System.MidpointRounding, float64&)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = DecimalRounding)]
    public static bool RoundBinary64(double value, int digits, MidpointRounding mode, out double result)
    {
        result = RoundDigits(value, digits, mode);
        return true;
    }

    [Jazor(Op.Import, "bool System.Number::TryRoundToDecimalDigitsFast(float32, int32, System.MidpointRounding, float32&)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = DecimalRounding)]
    public static bool RoundBinary32(float value, int digits, MidpointRounding mode, out float result)
    {
        result = RoundSingle(value, digits, mode);
        return true;
    }

    [Jazor(Op.Import, "generic<1> float32 System.Number::RoundToDecimalDigits(float32, int32, System.MidpointRounding)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = DecimalRounding)]
    public static float RoundSingle(float value, int digits, MidpointRounding mode) =>
        (float)RoundDigits(value, digits, mode);

    /// <summary>分解 binary64，按十进制位数一次舍入。乘以 10 的浮点近似会把 2.675 等值误判为中点。</summary>
    [Jazor(Op.Import, "generic<1> float64 System.Number::RoundToDecimalDigits(float64, int32, System.MidpointRounding)",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = DecimalRounding)]
    public static double RoundDigits(double value, int digits, MidpointRounding mode)
    {
        if (value == 0 || digits >= 1074) return value;
        var bits = UnsafeModule.Binary64Bits(Math.Abs(value));
        var width = BigInt.From(52);
        var leading = BigInt.One << width;
        int exponent = (int)BigInt.ToNumber(bits >> width);
        var fraction = bits & (leading - BigInt.One);
        if (exponent != 0) fraction |= leading;
        // 非规格数没有隐含的首位 1，其最低有效位与最小正规数相同。
        int shift = 1075 - (exponent == 0 ? 1 : exponent);
        if (digits >= shift) return value;
        var numerator = fraction * BigInt.Pow(BigInt.From(5), BigInt.From(digits));
        var denominator = BigInt.One << BigInt.From(shift - digits);
        var whole = numerator / denominator;
        var remainder = numerator % denominator;
        if (remainder == BigInt.Zero) return value;
        var twice = remainder + remainder;
        bool up = mode switch
        {
            MidpointRounding.ToEven => twice > denominator ||
                (twice == denominator && (whole & BigInt.One) != BigInt.Zero),
            MidpointRounding.AwayFromZero => twice >= denominator,
            MidpointRounding.ToNegativeInfinity => value < 0,
            MidpointRounding.ToPositiveInfinity => value > 0,
            _ => false
        };
        if (up) whole += BigInt.One;
        // 先组成十进制文本再由宿主读回，避免大商转 number 后除以 10^digits 造成二次舍入。
        var magnitude = JsRuntime.ToNumber(JsRuntime.ObjectText(whole) + "e-" + JsRuntime.NumberString(digits));
        return value < 0 ? -magnitude : magnitude;
    }
}
