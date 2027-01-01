using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class DecimalModule
{
    /// <summary>装箱转换按实际源类型解释符号和小数位。用户实现由 IConvertible 接口槽分派。</summary>
    [Jazor(Op.Import, "instance System.Decimal System.IConvertible::ToDecimal(System.IFormatProvider)",
        DifferentialCase = "BoxedConversions.Number")]
    public static object ConvertibleDecimal(object? receiver, object? provider)
    {
        var value = RuntimeModule.EnsureNotNull(receiver);
        if (value is string text)
        {
            CultureInfoModule.RequireInvariant(provider);
            return ReadNumber(text);
        }
        var layout = MetadataModule.Read(value);
        var item = RuntimeModule.ReadBox(value);
        var tag = layout.TypeName;
        if (JsRuntime.Equal(tag, DecimalLayout.TypeName)) return item!;
        if (layout.EnumMap is { } map) return CreateDecimal(EnumModule.UnderlyingValue(item, map), 0);
        if (JsRuntime.Equal(tag, "System.Boolean")) return CreateDecimal(JsRuntime.Truthy(item) ? BigInt.One : BigInt.Zero, 0);
        if (NumericModule.IntegerWidth(tag) != 0) return CreateDecimal(JsRuntime.ToBigInt(RuntimeModule.IntegerPayload(item, tag)), 0);
        if (NumericModule.IsFloatingPoint(tag)) return FromFloating(JsRuntime.ToNumber(item));
        throw new InvalidCastException();
    }

    private static RegExp? _number;

    // NumberStyles.Number 允许小数点、组分隔符和位于任一端的符号，不允许指数。
    private static object ReadNumber(string text)
    {
        var match = (_number ??= new RegExp(@"^([+-]?)(\d[\d,]*)?(?:\.(\d*))?\s*([+-]?)$")).Exec(StringModule.Trim(text));
        if (match == null) throw new FormatException();
        var leading = match[1] ?? "";
        var trailing = match[4] ?? "";
        string digits = (match[2] ?? "").Replace(",", "");
        string fraction = match[3] ?? "";
        if (digits.Length + fraction.Length == 0 || leading.Length + trailing.Length > 1) throw new FormatException();
        bool negative = leading == "-" || trailing == "-";
        var coefficient = JsRuntime.ToBigInt(digits + fraction);
        return CreateDecimal(negative ? -coefficient : coefficient, fraction.Length, negative);
    }

    /// <summary>把实际的二进制有效位转为十进制系数，最后由四字载体统一舍入。</summary>
    /// <remarks>Single 进入此处时已完成单精度舍入。不能经最短字符串还原，0.1 与 0.1m 有不同的值。</remarks>
    private static object FromFloating(double value)
    {
        var bits = UnsafeModule.Binary64Bits(Math.Abs(value));
        var width = BigInt.From(52);
        int exponent = (int)BigInt.ToNumber(bits >> width) - 1023;
        if (exponent < -95) return CreateDecimal(BigInt.Zero, 0);
        if (exponent >= 96) throw new OverflowException(DecimalLayout.OverflowMessage);
        var leading = BigInt.One << width;
        var coefficient = leading | (bits & (leading - BigInt.One));
        int scale = 52 - exponent;
        // 约去精确的二进制尾零后，n / 2^k = (n * 5^k) / 10^k。舍入产生的零仍属于结果标度。
        while (scale > 0 && (coefficient & BigInt.One) == BigInt.Zero)
        {
            coefficient >>= BigInt.One;
            scale--;
        }
        if (scale < 0)
        {
            coefficient <<= BigInt.From(-scale);
            scale = 0;
        }
        else coefficient *= BigInt.Pow(BigInt.From(5), BigInt.From(scale));
        if (scale > DecimalLayout.MaxScale && RoundDecimalDigits(coefficient, scale - DecimalLayout.MaxScale) == BigInt.Zero)
            return CreateDecimal(BigInt.Zero, 0);
        return CreateDecimal(value < 0 ? -coefficient : coefficient, scale);
    }
}
