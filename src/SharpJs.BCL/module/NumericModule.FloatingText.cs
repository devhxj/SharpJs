using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class NumericModule
{
    [Jazor(Op.Import, "instance string System.Single::ToString()", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "FrameworkMessages.Read")]
    [Jazor(Op.Import, "instance string System.Double::ToString()", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "FrameworkMessages.Read")]
    public static string DefaultText(object? value, string tag) => FormatNumber(value, null, tag);

    [Jazor(Op.Import, "instance string System.UInt32::ToString(System.IFormatProvider)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "NumericText.Defaults")]
    [Jazor(Op.Import, "instance string System.Single::ToString(System.IFormatProvider)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "NumericText.Defaults")]
    [Jazor(Op.Import, "instance string System.Double::ToString(System.IFormatProvider)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "NumericText.Defaults")]
    public static string DefaultText(object? value, object? provider, string tag) => FormatWithProvider(value, null, provider, tag);

    [Jazor(Op.Import, "instance string System.Int32::ToString(string, System.IFormatProvider)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "NumericText.Format")]
    [Jazor(Op.Import, "instance string System.Single::ToString(string, System.IFormatProvider)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "NumericText.Format")]
    [Jazor(Op.Import, "instance string System.Double::ToString(string, System.IFormatProvider)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "NumericText.Format")]
    public static string FormatWithProvider(object? value, string? format, object? provider, string tag)
    {
        CultureInfoModule.RequireInvariant(provider);
        return FormatNumber(value, format, tag);
    }

    [Jazor(Op.Import, "instance bool System.Int32::TryFormat(System.Span<char>, int32&, System.ReadOnlySpan<char>, System.IFormatProvider)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "NumericText.Buffer")]
    [Jazor(Op.Import, "instance bool System.Byte::TryFormat(System.Span<char>, int32&, System.ReadOnlySpan<char>, System.IFormatProvider)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "NumericText.Buffer")]
    [Jazor(Op.Import, "instance bool System.UInt16::TryFormat(System.Span<char>, int32&, System.ReadOnlySpan<char>, System.IFormatProvider)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "NumericText.Buffer")]
    public static bool TryFormat(object? value, object destination, object written, object format, object? provider, string tag)
    {
        string text = FormatWithProvider(value, SpanModule.SpanToString(format), provider, tag);
        bool ok = SpanModule.TryCopySpanTo(SpanModule.StringAsSpan(text), destination);
        JsRuntime.SetRef(written, ok ? JsRuntime.StringLength(text) : 0);
        return ok;
    }

    /// <summary>向量通道、插值和显式调用共用基元的固定区域性格式。调用方须传入已解引用的值。</summary>
    [Jazor(Op.Import, "instance string System.Double::ToString(string)", Context = ImportContext.PrimitiveReceiver, DifferentialCase = "NumericText.Format")]
    public static string FormatNumber(object? value, string? format, string tag)
    {
        if (IntegerTextWidth(tag) != 0) return FormatInteger(value, format, tag);
        bool single = JsRuntime.Equal(tag, "System.Single");
        double number = JsRuntime.ToNumber(value);
        if (!JsRuntime.IsFinite(number)) return JsRuntime.NumberString(number);
        if (format == null || JsRuntime.StringLength(format) == 0) format = "G";
        int code = JsRuntime.CharCodeAt(format, 0);
        if (code == '0' || code == '#') return FormatPattern(number, single, format);
        int precision = Precision(format);
        int upper = code >= 'a' && code <= 'z' ? code - 32 : code;
        if (upper == 'F' || upper == 'N' || upper == 'C')
            return FormatFixedText(FormatFixed(number, precision < 0 ? 2 : precision), upper);
        if (upper != 'G' && upper != 'R' && upper != 'E') throw new FormatException("Unsupported floating-point format.");
        if (upper == 'R') precision = -1;
        if (precision > 100) throw new FormatException("Precision exceeds the host limit.");
        bool scientific = upper == 'E';
        string prefix = UnsafeModule.DoubleSign(number) ? "-" : "";
        double magnitude = Math.Abs(number);
        string mantissa = scientific ? JsRuntime.ToExponential(magnitude, precision < 0 ? 6 : precision) :
            precision > 0 ? JsRuntime.ToExponential(magnitude, precision - 1) : Shortest(magnitude, single);
        int e = JsRuntime.StringIndexOf(mantissa, "e");
        int exponent = JsRuntime.IntegerValue(JsRuntime.SliceText(mantissa, e + 1, JsRuntime.StringLength(mantissa)));
        string digits = JsRuntime.ReplaceAll(JsRuntime.SliceText(mantissa, 0, e), ".", "");
        int count = JsRuntime.StringLength(digits);
        if (!scientific)
        {
            while (count > 1 && JsRuntime.CharCodeAt(digits, count - 1) == '0') count--;
            int limit = precision > 0 ? precision : single ? 9 : 17;
            if (exponent >= -4 && exponent < limit)
                return prefix + PlacePoint(digits, count, exponent + 1);
        }
        string marker = code >= 'a' && code <= 'z' ? "e" : "E";
        string sign = exponent < 0 ? "-" : "+";
        // 把尾数和指数分开，避免编译器为五段拼接分配 params string[]。
        string significand = prefix + PlacePoint(digits, count, 1);
        return significand + marker + sign +
            PadDigits(JsRuntime.NumberString(exponent < 0 ? -exponent : exponent), scientific ? 3 : 2);
    }

    [Snippet("(__arg1).toExponential()")]
    private static extern string ShortestDouble(double value);

    // JS 只能求 binary64 的最短串。Single 逐步增加有效位，直到读回相同的 binary32。
    private static string Shortest(double value, bool single)
    {
        if (!single) return ShortestDouble(value);
        for (int i = 0; i < 8; i++)
        {
            string candidate = JsRuntime.ToExponential(value, i);
            if ((float)JsRuntime.ToNumber(candidate) == value) return candidate;
        }
        return JsRuntime.ToExponential(value, 8);
    }

    private static string PlacePoint(string digits, int count, int point)
    {
        if (point <= 0) return "0." + JsRuntime.RepeatText("0", -point) + JsRuntime.SliceText(digits, 0, count);
        if (point >= count) return JsRuntime.SliceText(digits, 0, count) + JsRuntime.RepeatText("0", point - count);
        return JsRuntime.SliceText(digits, 0, point) + "." + JsRuntime.SliceText(digits, point, count - point);
    }

    // 固定小数自定义格式中 0 必须输出，# 可省略。先按 Single/Double 的十进制有效位
    // 取得数字串，再按占位符取舍。不能先调用 toFixed，否则 1.005 会提前向下舍入。
    private static string FormatPattern(double value, bool single, string format)
    {
        int minimum = 0, maximum = 0, whole = 0;
        bool point = false;
        for (int i = 0; i < JsRuntime.StringLength(format); i++)
        {
            int code = JsRuntime.CharCodeAt(format, i);
            if (code == '.' && !point) point = true;
            else if (code == '0' || code == '#')
            {
                if (point)
                {
                    maximum++;
                    if (code == '0') minimum = maximum;
                }
                else if (code == '0') whole++;
            }
            else throw new FormatException("Unsupported custom number pattern.");
        }
        var mantissa = JsRuntime.ToExponential(Math.Abs(value), single ? 6 : 14);
        int e = JsRuntime.StringIndexOf(mantissa, "e");
        int exponent = JsRuntime.IntegerValue(JsRuntime.SliceText(mantissa, e + 1, JsRuntime.StringLength(mantissa)));
        var digits = JsRuntime.ReplaceAll(JsRuntime.SliceText(mantissa, 0, e), ".", "");
        int keep = exponent + 1 + maximum;
        int length = JsRuntime.StringLength(digits);
        string result = keep <= 0 ? "0" : JsRuntime.SliceText(digits, 0, keep);
        if (keep >= 0 && keep < length && JsRuntime.CharCodeAt(digits, keep) >= '5')
            result = JsRuntime.ObjectText(JsRuntime.ToBigInt(result) + BigInt.One);
        if (keep > length) result += JsRuntime.RepeatText("0", keep - length);
        result = PadDigits(result, maximum + whole);
        int index = JsRuntime.StringLength(result) - maximum;
        int end = JsRuntime.StringLength(result);
        while (end > index + minimum && JsRuntime.CharCodeAt(result, end - 1) == '0') end--;
        int start = whole == 0 && index == 1 && JsRuntime.CharCodeAt(result, 0) == '0' ? 1 : 0;
        string output = JsRuntime.SliceText(result, start, index - start);
        if (end > index) output += "." + JsRuntime.SliceText(result, index, end - index);
        return UnsafeModule.DoubleSign(value) && JsRuntime.StringLength(output) != 0 ? JsRuntime.Concat2("-", output) : output;
    }

    // JS toFixed rounds an exact midpoint away from zero. For binary
    // floating point a decimal tie at d places is equivalent to x*2^(d+1)
    // being an odd integer. Scaling by 10^d would create false ties.
    private static string FormatFixed(double value, int digits)
    {
        if (digits < 0 || digits > 100) ExceptionModule.ThrowFormat("Format specifier was invalid.");
        // toFixed 在 1e21 开始改用指数写法。此时所有有限 binary64 都是整数。
        if (JsRuntime.IsFinite(value) && (value >= 1e21 || value <= -1e21))
        {
            string integral = JsRuntime.ObjectText(BigInt.From(value));
            return digits == 0 ? integral : JsRuntime.Concat2(integral, JsRuntime.Concat2(".", JsRuntime.RepeatText("0", digits)));
        }
        string text = JsRuntime.ToFixed(value, digits);
        if (!JsRuntime.IsFinite(value)) return text;
        if (value == 0 && 1d / value < 0) return JsRuntime.Concat2("-", text);
        int last = JsRuntime.StringLength(text) - 1;
        int digit = JsRuntime.StringCharCodeAt(text, last);
        if ((digit & 1) == 0) return text;
        double scaled = value < 0 ? -value : value;
        for (int i = 0; i <= digits; ++i) scaled *= 2;
        if (scaled % 2 != 1) return text;
        return JsRuntime.Concat2(JsRuntime.SliceText(text, 0, last), JsRuntime.FromCharCode(digit - 1));
    }
}
