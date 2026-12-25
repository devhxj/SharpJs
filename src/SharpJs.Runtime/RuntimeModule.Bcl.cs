using SharpJs.Web;
using Text = SharpJs.Web.String;
using JsArray = SharpJs.Web.Array<object?>;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    private static object? BclDeref(object? value)
        => value is not null && JsRuntime.GetBoolean(value, "$isRef") ? JsRuntime.GetRef(value) : value;

    private static bool BclIsWhite(int code)
        => code == 32 || code == 9 || code == 10 || code == 11 || code == 12 || code == 13 || code == 160 ||
           code == 0x1680 || (code >= 0x2000 && code <= 0x200A) || code == 0x2028 || code == 0x2029 ||
           code == 0x202F || code == 0x205F || code == 0x3000 || code == 0x85;

    private static string BclTrim(string value)
    {
        var len = Text.Length(value);
        var start = 0;
        while (start < len && BclIsWhite(JsRuntime.CharCodeAt(value, start))) start++;
        var end = len;
        while (end > start && BclIsWhite(JsRuntime.CharCodeAt(value, end - 1))) end--;
        return start == 0 && end == len ? value : JsRuntime.SliceText(value, start, end - start);
    }

    private static bool BclIsDigit(int c) => c >= 48 && c <= 57;
    private static string BclFormatInt32(int value)
    {
        if (value == 0) return "0";
        var negative = value < 0;
        var text = "";
        var n = negative ? -(long)value : (long)value;
        while (n > 0)
        {
            text = Text.Concat2(JsRuntime.FromCharCode(48 + (int)(n % 10)), text);
            n /= 10;
        }
        return negative ? Text.Concat2("-", text) : text;
    }

    private static string BclFormatNumber(double value, string? format)
    {
        if (format is null || Text.Length(format) == 0) return JsRuntime.NumberString(value);
        var code = JsRuntime.CharCodeAt(format, 0);
        var upper = code >= 97 && code <= 122 ? code - 32 : code;
        var digits = 0;
        var hasDigits = false;
        for (var i = 1; i < Text.Length(format); i++)
        {
            var c = JsRuntime.CharCodeAt(format, i);
            if (!BclIsDigit(c)) break;
            digits = digits * 10 + (c - 48);
            hasDigits = true;
        }
        if (upper == 68)
        {
            var text = BclFormatInt32(JsRuntime.ToInt32(value));
            var negative = Text.Length(text) > 0 && JsRuntime.CharCodeAt(text, 0) == 45;
            var body = negative ? JsRuntime.SliceText(text, 1, Text.Length(text) - 1) : text;
            var width = hasDigits ? digits : 1;
            while (Text.Length(body) < width) body = Text.Concat2("0", body);
            return negative ? Text.Concat2("-", body) : body;
        }
        if (upper == 88)
        {
            var u = JsRuntime.ToUInt32(JsRuntime.ToInt32(value));
            var hex = u == 0 ? "0" : "";
            while (u != 0)
            {
                var d = (int)(u & 15u);
                hex = Text.Concat2(JsRuntime.FromCharCode(d < 10 ? 48 + d : 87 + d), hex);
                u >>= 4;
            }
            if (hasDigits) while (Text.Length(hex) < digits) hex = Text.Concat2("0", hex);
            return code >= 65 && code <= 90 ? Text.ToUpperCase(hex) : hex;
        }
        if (upper == 70) return FormatFixed(value, hasDigits ? digits : 2);
        if (upper == 69) return JsRuntime.ToExponential(value, hasDigits ? digits : 6);
        return JsRuntime.NumberString(value);
    }

    // JS toFixed rounds an exact midpoint away from zero. For binary
    // floating point a decimal tie at d places is equivalent to x*2^(d+1)
    // being an odd integer. Scaling by 10^d would create false ties.
    private static string FormatFixed(double value, int digits)
    {
        if (digits < 0 || digits > 100) ThrowFormat("Format specifier was invalid.");
        string text = JsRuntime.ToFixed(value, digits);
        if (!JsRuntime.IsFinite(value)) return text;
        if (value == 0 && 1d / value < 0) return Text.Concat2("-", text);
        int last = Text.Length(text) - 1;
        int digit = Text.CharCodeAt(text, last);
        if ((digit & 1) == 0) return text;
        double scaled = value < 0 ? -value : value;
        for (int i = 0; i <= digits; ++i) scaled *= 2;
        if (scaled % 2 != 1) return text;
        return Text.Concat2(Text.Slice(text, 0, last), Text.FromCharCode(digit - 1));
    }

    [RuntimeIntrinsic(RuntimeOp.PrimitiveString)]
    public static string PrimitiveString(object? value, string type) => ValueToString(value, type);

    // The JS host has no managed stack reservation API. Recursive entry
    // into the generated method is subject to the host's stack limit.
    [RuntimeIntrinsic(RuntimeOp.EnsureExecutionStack)]
    public static void EnsureExecutionStack() { }

    [RuntimeIntrinsic(RuntimeOp.AppendAligned)]
    public static void AppendAligned(object? receiver, object? value, int alignment, string? format)
    {
        var text = BclValueText(value, format);
        int width = alignment < 0 ? -alignment : alignment;
        int length = Text.Length(text);
        if (width > length)
        {
            string spaces = JsRuntime.Spaces(width - length);
            text = alignment < 0 ? Text.Concat2(text, spaces) : Text.Concat2(spaces, text);
        }
        AppendInterpolatedLiteral(receiver, text);
    }

    private static string BclValueText(object? value, string? format)
    {
        if (value is null) return "";
        value = JsRuntime.Payload(value);
        var type = JsRuntime.TypeOf(value);
        if (Text.Equal(type, "string")) return JsRuntime.ObjectText(value);
        if (Text.Equal(type, "boolean")) return JsRuntime.Truthy(value) ? "True" : "False";
        if (Text.Equal(type, "number")) return BclFormatNumber(JsRuntime.ToNumber(value), format);
        if (JsRuntime.IsNotNullish(JsRuntime.Get(value, "ToString__")))
            return JsRuntime.ObjectText(JsRuntime.InvokeMethod0(value, "ToString__"));
        return JsRuntime.ObjectText(value);
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedHandlerCreate)]
    public static object? CreateInterpolatedStringHandler(int literalLength, int formattedCount)
    {
        var state = JsRuntime.NewObject();
        JsRuntime.Set(state, "$type", "System.Runtime.CompilerServices.DefaultInterpolatedStringHandler");
        JsRuntime.Set(state, "$parts", JsRuntime.NewArray());
        JsRuntime.SetInt32(state, "$len", 0);
        return state;
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedAppendLiteral)]
    public static void AppendInterpolatedLiteral(object? receiver, string? value)
    {
        var state = BclDeref(receiver);
        if (state is null) throw new NullReferenceException();
        if (value is null || Text.Length(value) == 0) return;
        JsRuntime.GetArray(state, "$parts").Push(value);
        JsRuntime.SetInt32(state, "$len", JsRuntime.GetInt32(state, "$len") + Text.Length(value));
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedAppendFormatted)]
    public static void AppendInterpolatedFormatted(object? receiver, object? value, string? format)
    {
        var state = BclDeref(receiver);
        if (state is null) throw new NullReferenceException();
        var text = BclValueText(value, format);
        if (Text.Length(text) == 0) return;
        JsRuntime.GetArray(state, "$parts").Push(text);
        JsRuntime.SetInt32(state, "$len", JsRuntime.GetInt32(state, "$len") + Text.Length(text));
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedToStringAndClear)]
    public static string ToStringAndClearInterpolated(object? receiver)
    {
        var state = BclDeref(receiver);
        if (state is null) throw new NullReferenceException();
        var parts = JsRuntime.GetArray(state, "$parts");
        var result = "";
        for (var i = 0; i < parts.Length; i++) result = Text.Concat2(result, JsRuntime.GetStringAt(parts, i) ?? "");
        parts.Clear();
        JsRuntime.SetInt32(state, "$len", 0);
        return result;
    }

    private static void BclAddPart(JsArray result, string value, int options)
    {
        if ((options & 2) != 0) value = BclTrim(value);
        if ((options & 1) != 0 && Text.Length(value) == 0) return;
        result.Push(value);
    }

    private static void BclCheckOptions(int options)
    {
        if (options < 0 || options > 3) throw new ArgumentException("Value of 'options' is invalid.");
    }

    private static bool BclSeparatorContains(object? separators, int code)
    {
        if (separators is null || JsRuntime.Length(separators) == 0) return BclIsWhite(code);
        for (var i = 0; i < JsRuntime.Length(separators); i++)
            if (JsRuntime.IntegerValue(JsRuntime.GetIndex(separators, i)) == code) return true;
        return false;
    }

    [RuntimeIntrinsic(RuntimeOp.BclStringSplitChar)]
    public static object? SplitChar(string s, char separator, int count, int options) =>
        SplitCore(s, separator, null, null, count, options);

    [RuntimeIntrinsic(RuntimeOp.BclStringSplitChars)]
    public static object? SplitChars(string s, object? separators, int count, int options) =>
        SplitCore(s, -1, separators, null, count, options);

    [RuntimeIntrinsic(RuntimeOp.BclStringSplitString)]
    public static object? SplitString(string s, string? separator, int count, int options) =>
        SplitCore(s, -1, null, separator ?? "", count, options);

    private static JsArray SplitCore(string s, int single, object? separators, string? delimiter, int count, int options)
    {
        if (s is null) throw new NullReferenceException();
        if (count < 0) throw new ArgumentOutOfRangeException("count");
        BclCheckOptions(options);
        var result = new JsArray();
        if (count == 0) return result;
        var length = Text.Length(s);
        var width = delimiter == null ? 1 : Text.Length(delimiter);
        var start = 0;
        // The limit counts retained entries. Skip empty fields even after the
        // penultimate entry, then return the entire remaining suffix.
        for (int i = 0; count > 1 && width > 0 && i + width <= length; i++)
        {
            if (delimiter != null)
            {
                int j = 0;
                while (j < width && JsRuntime.CharCodeAt(s, i + j) == JsRuntime.CharCodeAt(delimiter, j)) j++;
                if (j != width) continue;
            }
            else
            {
                int code = JsRuntime.CharCodeAt(s, i);
                if (single >= 0 ? code != single : !BclSeparatorContains(separators, code)) continue;
            }
            var part = JsRuntime.SliceText(s, start, i - start);
            if ((options & 2) != 0) part = BclTrim(part);
            if ((options & 1) == 0 || Text.Length(part) != 0)
            {
                if (result.Length == count - 1) break;
                result.Push(part);
            }
            start = i + width;
            i = start - 1;
        }
        BclAddPart(result, JsRuntime.SliceText(s, start, length - start), options);
        return result;
    }
}
