using SharpJs.Web;
using Text = SharpJs.Web.String;
using JsArray = SharpJs.Web.Array<object?>;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    // Trim、IsNullOrWhiteSpace、Split 和解析共用 CLR 的空白集合。
    private static bool BclIsWhite(int code)
        => code == ' ' || code == '\t' || code == '\n' || code == '\v' || code == '\f' || code == '\r' || code == 0xA0 ||
           code == 0x1680 || (code >= 0x2000 && code <= 0x200A) || code == 0x2028 || code == 0x2029 ||
           code == 0x202F || code == 0x205F || code == 0x3000 || code == 0x85;

    /// <summary>按 CLR 空白字符截取。JS trim 会移除 U+FEFF，却保留 U+0085。</summary>
    public static string BclTrim(string value)
    {
        var len = Text.Length(value);
        var start = 0;
        while (start < len && BclIsWhite(JsRuntime.CharCodeAt(value, start))) start++;
        var end = len;
        while (end > start && BclIsWhite(JsRuntime.CharCodeAt(value, end - 1))) end--;
        return start == 0 && end == len ? value : JsRuntime.SliceText(value, start, end - start);
    }

    private static bool BclIsDigit(int c) => c >= '0' && c <= '9';

    private static string BclFormatInt32(int value)
    {
        if (value == 0) return "0";
        var negative = value < 0;
        var text = "";
        var n = negative ? -(long)value : (long)value;
        while (n > 0)
        {
            text = Text.Concat2(JsRuntime.FromCharCode('0' + (int)(n % 10)), text);
            n /= 10;
        }
        return negative ? Text.Concat2("-", text) : text;
    }

    private static string BclFormatNumber(double value, string? format)
    {
        if (format is null || Text.Length(format) == 0) return JsRuntime.NumberString(value);
        var code = JsRuntime.CharCodeAt(format, 0);
        var upper = code >= 'a' && code <= 'z' ? code - ('a' - 'A') : code;
        var digits = 0;
        var hasDigits = false;
        for (var i = 1; i < Text.Length(format); i++)
        {
            var c = JsRuntime.CharCodeAt(format, i);
            if (!BclIsDigit(c)) break;
            digits = digits * 10 + (c - '0');
            hasDigits = true;
        }
        if (upper == 'D')
        {
            var text = BclFormatInt32(JsRuntime.ToInt32(value));
            var negative = Text.Length(text) > 0 && JsRuntime.CharCodeAt(text, 0) == '-';
            var body = negative ? JsRuntime.SliceText(text, 1, Text.Length(text) - 1) : text;
            var width = hasDigits ? digits : 1;
            while (Text.Length(body) < width) body = Text.Concat2("0", body);
            return negative ? Text.Concat2("-", body) : body;
        }
        if (upper == 'X')
        {
            var u = JsRuntime.ToUInt32(JsRuntime.ToInt32(value));
            var hex = u == 0 ? "0" : "";
            while (u != 0)
            {
                var d = (int)(u & 15u);
                hex = Text.Concat2(JsRuntime.FromCharCode(d < 10 ? '0' + d : ('a' - 10) + d), hex);
                u >>= 4;
            }
            if (hasDigits) while (Text.Length(hex) < digits) hex = Text.Concat2("0", hex);
            return code >= 'A' && code <= 'Z' ? Text.ToUpperCase(hex) : hex;
        }
        if (upper == 'F') return FormatFixed(value, hasDigits ? digits : 2);
        if (upper == 'E') return JsRuntime.ToExponential(value, hasDigits ? digits : 6);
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
    [RuntimeIntrinsic(RuntimeOp.EnsureExecutionStack, CilCall = "void System.Runtime.CompilerServices.RuntimeHelpers::EnsureSufficientExecutionStack()")]
    public static void EnsureExecutionStack() { }

    // 这些非泛型重载的 CIL 已包含 alignment 和 format。省略操作数的调用仍由验证阶段补齐。
    [RuntimeIntrinsic(RuntimeOp.AppendAligned, Defaults = new object?[] { null }, CilCall = "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(!!0, int32)")]
    [RuntimeIntrinsic(RuntimeOp.AppendAligned, CilCall = "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(!!0, int32, string)")]
    [RuntimeIntrinsic(RuntimeOp.AppendAligned, CilCall = "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(System.ReadOnlySpan<char>, int32, string)")]
    [RuntimeIntrinsic(RuntimeOp.AppendAligned, CilCall = "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(string, int32, string)")]
    [RuntimeIntrinsic(RuntimeOp.AppendAligned, CilCall = "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(object, int32, string)")]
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

    /// <summary>为插值处理器分配独立的片段数组，按 UTF-16 码元累计长度。</summary>
    /// <remarks>两个容量提示不影响内容。清空时原地重置，保证引用同一处理器的别名可见。</remarks>
    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedHandlerCreate, CilCall = "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::.ctor(int32, int32)")]
    public static object? CreateInterpolatedStringHandler(int literalLength, int formattedCount)
    {
        var state = JsRuntime.NewObject();
        JsRuntime.Set(state, "$type", "System.Runtime.CompilerServices.DefaultInterpolatedStringHandler");
        JsRuntime.Set(state, "$parts", JsRuntime.NewArray());
        JsRuntime.SetInt32(state, "$len", 0);
        return state;
    }

    private static object InterpolatedState(object? receiver)
    {
        var state = Deref(receiver);
        if (state is null) throw new NullReferenceException();
        return state;
    }

    private static void AppendInterpolatedPart(object state, string value)
    {
        if (Text.Length(value) == 0) return;
        JsRuntime.GetArray(state, "$parts").Push(value);
        JsRuntime.SetInt32(state, "$len", JsRuntime.GetInt32(state, "$len") + Text.Length(value));
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedAppendLiteral, CilCall = "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendLiteral(string)")]
    public static void AppendInterpolatedLiteral(object? receiver, string? value)
    {
        var state = InterpolatedState(receiver);
        if (value is not null) AppendInterpolatedPart(state, value);
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedAppendFormatted, Defaults = new object?[] { null }, CilCall = "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(!!0)")]
    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedAppendFormatted, Defaults = new object?[] { null }, CilCall = "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(string)")]
    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedAppendFormatted, Defaults = new object?[] { null }, CilCall = "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(System.ReadOnlySpan<char>)")]
    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedAppendFormatted, CilCall = "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(!!0, string)")]
    public static void AppendInterpolatedFormatted(object? receiver, object? value, string? format)
    {
        // 格式化可能进入用户的 ToString，先解引用并验证处理器，只读取一次接收者。
        var state = InterpolatedState(receiver);
        AppendInterpolatedPart(state, BclValueText(value, format));
    }

    [RuntimeIntrinsic(RuntimeOp.BclInterpolatedToStringAndClear, CilCall = "instance string System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::ToStringAndClear()")]
    public static string ToStringAndClearInterpolated(object? receiver)
    {
        var state = InterpolatedState(receiver);
        var parts = JsRuntime.GetArray(state, "$parts");
        var result = "";
        for (var i = 0; i < parts.Length; i++) result = Text.Concat2(result, JsRuntime.GetStringAt(parts, i) ?? "");
        parts.Clear();
        JsRuntime.SetInt32(state, "$len", 0);
        return result;
    }

    private const int TrimEntries = (int)StringSplitOptions.TrimEntries;
    private const int RemoveEmptyEntries = (int)StringSplitOptions.RemoveEmptyEntries;

    // null 表示跳过此项，空字符串本身可以是合法结果。先 Trim 再决定是否占用 count。
    private static string? PrepareSplitPart(string value, int options)
    {
        if ((options & TrimEntries) != 0) value = BclTrim(value);
        if ((options & RemoveEmptyEntries) != 0 && Text.Length(value) == 0) return null;
        return value;
    }

    private static void BclCheckOptions(int options)
    {
        if (options < 0 || options > (TrimEntries | RemoveEmptyEntries))
            throw new ArgumentException("Value of 'options' is invalid.");
    }

    private static bool BclSeparatorContains(object? separators, int code)
    {
        if (separators is null || JsRuntime.Length(separators) == 0) return BclIsWhite(code);
        for (var i = 0; i < JsRuntime.Length(separators); i++)
            if (JsRuntime.IntegerValue(JsRuntime.GetIndex(separators, i)) == code) return true;
        return false;
    }

    [RuntimeIntrinsic(RuntimeOp.BclStringSplitChar, InsertAt = 2, Defaults = new object[] { int.MaxValue }, CilCall = "instance string[] System.String::Split(char, System.StringSplitOptions)")]
    [RuntimeIntrinsic(RuntimeOp.BclStringSplitChar, CilCall = "instance string[] System.String::Split(char, int32, System.StringSplitOptions)")]
    public static object? SplitChar(string s, char separator, int count, int options) =>
        SplitCore(s, separator, null, null, count, options);

    [RuntimeIntrinsic(RuntimeOp.BclStringSplitChars, Defaults = new object[] { int.MaxValue, 0 }, CilCall = "instance string[] System.String::Split(char[])")]
    [RuntimeIntrinsic(RuntimeOp.BclStringSplitChars, Defaults = new object[] { 0 }, CilCall = "instance string[] System.String::Split(char[], int32)")]
    [RuntimeIntrinsic(RuntimeOp.BclStringSplitChars, InsertAt = 2, Defaults = new object[] { int.MaxValue }, CilCall = "instance string[] System.String::Split(char[], System.StringSplitOptions)")]
    [RuntimeIntrinsic(RuntimeOp.BclStringSplitChars, CilCall = "instance string[] System.String::Split(char[], int32, System.StringSplitOptions)")]
    public static object? SplitChars(string s, object? separators, int count, int options) =>
        SplitCore(s, -1, separators, null, count, options);

    [RuntimeIntrinsic(RuntimeOp.BclStringSplitString, InsertAt = 2, Defaults = new object[] { int.MaxValue }, CilCall = "instance string[] System.String::Split(string, System.StringSplitOptions)")]
    [RuntimeIntrinsic(RuntimeOp.BclStringSplitString, CilCall = "instance string[] System.String::Split(string, int32, System.StringSplitOptions)")]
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
            var part = PrepareSplitPart(JsRuntime.SliceText(s, start, i - start), options);
            if (part is not null)
            {
                if (result.Length == count - 1) break;
                result.Push(part);
            }
            start = i + width;
            i = start - 1;
        }
        var suffix = PrepareSplitPart(JsRuntime.SliceText(s, start, length - start), options);
        if (suffix is not null) result.Push(suffix);
        return result;
    }
}
