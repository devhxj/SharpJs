using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class DecimalModule
{
    private const string RoundingCase = "language:bcl/DecimalRounding.cs";

    /// <summary>余数按较大的标度计算。商为零时原样返回被除数，整除时保留被除数的符号。</summary>
    [Jazor(Op.Import, "System.Decimal System.Decimal::op_Modulus(System.Decimal, System.Decimal)", DifferentialCase = RoundingCase)]
    [Jazor(Op.Import, "System.Decimal System.Decimal::Remainder(System.Decimal, System.Decimal)", DifferentialCase = RoundingCase)]
    public static object? Remainder(object? a, object? b)
    {
        var right = JsRuntime.GetBigInt(b, DecimalLayout.Coefficient);
        if (BigInt.Equal(right, BigInt.Zero)) throw new DivideByZeroException();
        var left = JsRuntime.GetBigInt(a, DecimalLayout.Coefficient);
        int sa = Scale(a), sb = Scale(b);
        if (sa < sb) left *= BigInt.Pow(BigInt.From(10), BigInt.From(sb - sa));
        if (sb < sa) right *= BigInt.Pow(BigInt.From(10), BigInt.From(sa - sb));
        var rest = left % right;
        if (BigInt.Equal(rest, left)) return a;
        return CreateDecimal(rest, sa > sb ? sa : sb, IsNegative(a));
    }

    [Jazor(Op.Import, "System.Decimal System.Decimal::Ceiling(System.Decimal)", DifferentialCase = RoundingCase)]
    public static object? Ceiling(object? value) => Round(value, 0, MidpointRounding.ToPositiveInfinity);

    [Jazor(Op.Import, "System.Decimal System.Decimal::Floor(System.Decimal)", DifferentialCase = RoundingCase)]
    public static object? Floor(object? value) => Round(value, 0, MidpointRounding.ToNegativeInfinity);

    [Jazor(Op.Import, "System.Decimal System.Decimal::Truncate(System.Decimal)", DifferentialCase = RoundingCase)]
    public static object? Truncate(object? value) => Round(value, 0, MidpointRounding.ToZero);

    [Jazor(Op.Import, "System.Decimal System.Decimal::Round(System.Decimal)", DifferentialCase = RoundingCase)]
    public static object? RoundInteger(object? value) => Round(value, 0, MidpointRounding.ToEven);

    [Jazor(Op.Import, "System.Decimal System.Decimal::Round(System.Decimal, int32)", DifferentialCase = RoundingCase)]
    public static object? RoundDigits(object? value, int decimals) => Round(value, decimals, MidpointRounding.ToEven);

    [Jazor(Op.Import, "System.Decimal System.Decimal::Round(System.Decimal, System.MidpointRounding)", DifferentialCase = RoundingCase)]
    public static object? RoundIntegerMode(object? value, MidpointRounding mode) => Round(value, 0, mode);

    /// <summary>显式舍入与算术结果复用同一个缩位操作。保留尾随零，要求更多小数位时不补零。</summary>
    [Jazor(Op.Import, "System.Decimal System.Decimal::Round(System.Decimal, int32, System.MidpointRounding)", DifferentialCase = RoundingCase)]
    public static object? Round(object? value, int decimals, MidpointRounding mode)
    {
        if ((uint)decimals > DecimalLayout.MaxScale)
            throw new ArgumentOutOfRangeException("decimals", "Decimal can only round to between 0 and 28 digits of precision.");
        if ((uint)mode > (uint)MidpointRounding.ToPositiveInfinity)
            throw new ArgumentException("Invalid midpoint rounding mode.", "mode");
        int drop = Scale(value) - decimals;
        if (drop <= 0) return value;
        var coefficient = JsRuntime.GetBigInt(value, DecimalLayout.Coefficient);
        return CreateDecimal(RoundDecimalDigits(coefficient, drop, mode), decimals, IsNegative(value));
    }
}
