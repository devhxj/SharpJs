using System.Globalization;
using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class NumericModule
{
    // Number("")、Number("0x10") 和 parseFloat("1px") 均能产生数字。先按 NumberStyles
    // 验证整个输入，再让宿主把合法的十进制文本转换为目标 number。
    private enum ParseTarget { Int32, UInt32, Int64, Single, Double }

    [Jazor(Op.Import, "bool System.Int32::TryParse(string, int32&)", DifferentialCase = "language:bcl/IntParse.cs")]
    public static bool ParseInt32(string? text, object result) =>
        ParseInt32Styled(text, NumberStyles.Integer, null, result);

    [Jazor(Op.Import, "bool System.Int32::TryParse(string, System.Globalization.NumberStyles, System.IFormatProvider, int32&)",
        DifferentialCase = "NumericText.Signed")]
    public static bool ParseInt32Styled(string? text, NumberStyles style, object? provider, object result) =>
        StoreNumber(text, style, provider, result, ParseTarget.Int32);

    [Jazor(Op.Import, "bool System.Int64::TryParse(string, System.Globalization.NumberStyles, System.IFormatProvider, int64&)",
        DifferentialCase = "NumericText.Signed")]
    public static bool ParseInt64(string? text, NumberStyles style, object? provider, object result) =>
        StoreNumber(text, style, provider, result, ParseTarget.Int64);

    [Jazor(Op.Import, "bool System.UInt32::TryParse(System.ReadOnlySpan<char>, System.Globalization.NumberStyles, System.IFormatProvider, uint32&)",
        DifferentialCase = "NumericText.Unsigned")]
    public static bool ParseUInt32(object span, NumberStyles style, object? provider, object result) =>
        StoreNumber(SpanModule.SpanToString(span), style, provider, result, ParseTarget.UInt32);

    [Jazor(Op.Import, "bool System.Double::TryParse(string, System.Globalization.NumberStyles, System.IFormatProvider, float64&)",
        DifferentialCase = "NumericText.Float")]
    public static bool TryParseDouble(string? text, NumberStyles style, object? provider, object result) =>
        StoreNumber(text, style, provider, result, ParseTarget.Double);

    [Jazor(Op.Import, "bool System.Single::TryParse(System.ReadOnlySpan<char>, System.Globalization.NumberStyles, System.IFormatProvider, float32&)",
        DifferentialCase = "NumericText.Float")]
    public static bool TryParseSingle(object span, NumberStyles style, object? provider, object result) =>
        StoreNumber(SpanModule.SpanToString(span), style, provider, result, ParseTarget.Single);

    [Jazor(Op.Import, "float64 System.Double::Parse(System.ReadOnlySpan<char>, System.Globalization.NumberStyles, System.IFormatProvider)",
        DifferentialCase = "NumericText.Parse")]
    public static double ParseDouble(object span, NumberStyles style, object? provider)
    {
        if (!ReadNumber(SpanModule.SpanToString(span), style, provider, ParseTarget.Double, out var value))
            throw new FormatException();
        return value;
    }

    private static bool StoreNumber(string? text, NumberStyles style, object? provider, object result, ParseTarget target)
    {
        bool valid = ReadNumber(text, style, provider, target, out var value);
        // 显式写零，包括失败前已经写过的 out 变量。无效样式在写入前抛出。
        JsRuntime.SetRef(result, JsRuntime.RawNumber(!valid ? 0 : target == ParseTarget.Single ? (float)value : value));
        return valid;
    }

    private static bool ReadNumber(string? text, NumberStyles style, object? provider, ParseTarget target, out double value)
    {
        value = 0;
        bool floating = target == ParseTarget.Double || target == ParseTarget.Single;
        bool hex = (style & NumberStyles.AllowHexSpecifier) != 0;
        bool binary = (style & NumberStyles.AllowBinarySpecifier) != 0;
        var mask = hex ? (floating ? NumberStyles.HexFloat : NumberStyles.HexNumber) :
            binary && !floating ? NumberStyles.BinaryNumber : NumberStyles.Any;
        if ((style & ~mask) != 0) throw new ArgumentException("Invalid number style.", "style");
        if (text == null) return false;
        CultureInfoModule.RequireInvariant(provider);
        if (hex && floating) throw new NotSupportedException("Hexadecimal floating-point parsing is unavailable.");
        if ((style & NumberStyles.AllowCurrencySymbol) != 0)
            throw new NotSupportedException("Currency parsing is unavailable.");

        int start = 0, end = JsRuntime.StringLength(text);
        while (end > 0 && JsRuntime.CharCodeAt(text, end - 1) == 0) end--;
        if ((style & NumberStyles.AllowLeadingWhite) != 0)
            while (start < end && IsNumberSpace(JsRuntime.CharCodeAt(text, start))) start++;
        if ((style & NumberStyles.AllowTrailingWhite) != 0)
            while (end > start && IsNumberSpace(JsRuntime.CharCodeAt(text, end - 1))) end--;
        if (start == end) return false;
        if (hex || binary) return ReadRadix(text, start, end, hex ? 16 : 2, target, out value);
        if (ReadDecimal(text, start, end, style, target, out value)) return true;
        if (!floating) return false;

        // 浮点特殊符号有独立的、不区分大小写的匹配规则，不允许 JS 的十六进制前缀。
        var symbol = JsRuntime.ToLowerCase(StringModule.Trim(text));
        if (symbol == "nan" || symbol == "+nan" || symbol == "-nan") value = double.NaN;
        else if (symbol == "infinity" || symbol == "+infinity") value = double.PositiveInfinity;
        else if (symbol == "-infinity") value = double.NegativeInfinity;
        else return false;
        return true;
    }

    // 数字语法只允许 ASCII 的空格及 U+0009 到 U+000D。String.Trim 接受更多 Unicode 空白。
    private static bool IsNumberSpace(int code) => code == ' ' || code >= 9 && code <= 13;

    private static bool ReadRadix(string text, int start, int end, int radix, ParseTarget target, out double value)
    {
        value = 0;
        int bits = target == ParseTarget.Int64 ? 64 : 32;
        int remaining = bits;
        for (int i = start; i < end; i++)
        {
            int code = JsRuntime.CharCodeAt(text, i);
            int digit = code >= '0' && code <= '9' ? code - '0' :
                code >= 'a' && code <= 'f' ? code - 'a' + 10 : code >= 'A' && code <= 'F' ? code - 'A' + 10 : -1;
            if (digit < 0 || digit >= radix) return false;
            if (digit == 0 && remaining == bits) continue;
            remaining -= radix == 16 ? 4 : 1;
            if (remaining < 0) return false;
            value = value * radix + digit;
        }
        // 十六进制、二进制的最高位是有符号目标的符号位。uint 也按 CIL 的 i4 位模式交付。
        value = bits == 64 ? Signed(value) : (int)(uint)value;
        return true;
    }

    private static bool ReadDecimal(string text, int start, int end, NumberStyles style, ParseTarget target, out double value)
    {
        value = 0;
        int first = JsRuntime.CharCodeAt(text, start);
        int last = JsRuntime.CharCodeAt(text, end - 1);
        bool negative = false;
        if (first == '(' && last == ')' && (style & NumberStyles.AllowParentheses) != 0)
        {
            negative = true;
            start++;
            end--;
        }
        else if ((first == '+' || first == '-') && (style & NumberStyles.AllowLeadingSign) != 0)
        {
            negative = first == '-';
            start++;
        }
        else if ((last == '+' || last == '-') && (style & NumberStyles.AllowTrailingSign) != 0)
        {
            negative = last == '-';
            end--;
        }
        int i = start;
        bool digits = false, point = false, groups = false;
        for (; i < end; i++)
        {
            int code = JsRuntime.CharCodeAt(text, i);
            if (code >= '0' && code <= '9') digits = true;
            else if (code == '.' && !point && (style & NumberStyles.AllowDecimalPoint) != 0) point = true;
            else if (code == ',' && !point && digits && (style & NumberStyles.AllowThousands) != 0) groups = true;
            else break;
        }
        if (!digits) return false;
        if (i < end)
        {
            int marker = JsRuntime.CharCodeAt(text, i++);
            if ((marker != 'e' && marker != 'E') || (style & NumberStyles.AllowExponent) == 0) return false;
            if (i < end && (JsRuntime.CharCodeAt(text, i) == '-' || JsRuntime.CharCodeAt(text, i) == '+')) i++;
            if (i >= end) return false;
            for (; i < end; i++)
            {
                int code = JsRuntime.CharCodeAt(text, i);
                if (code < '0' || code > '9') return false;
            }
        }
        var number = JsRuntime.SliceText(text, start, end - start);
        if (groups) number = JsRuntime.ReplaceAll(number, ",", "");
        value = JsRuntime.ToNumber(number);
        if (negative) value = -value;
        if (target == ParseTarget.Double || target == ParseTarget.Single) return true;
        if (!JsRuntime.IsInteger(value)) return false;
        if (target == ParseTarget.Int64) return value >= long.MinValue && value <= long.MaxValue;
        if (target == ParseTarget.Int32) return value >= int.MinValue && value <= int.MaxValue;
        if (value < 0 || value > uint.MaxValue || negative && point) return false;
        value = (int)(uint)value;
        return true;
    }
}
