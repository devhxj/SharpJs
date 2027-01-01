using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class StringModule
{
    // Trim、IsNullOrWhiteSpace 和 Split 共用 CLR 的空白集合。
    internal static bool IsWhite(int code)
        => code == ' ' || code == '\t' || code == '\n' || code == '\v' || code == '\f' || code == '\r' || code == 0xA0 ||
           code == 0x1680 || (code >= 0x2000 && code <= 0x200A) || code == 0x2028 || code == 0x2029 ||
           code == 0x202F || code == 0x205F || code == 0x3000 || code == 0x85;

    /// <summary>按 CLR 空白字符截取。JS trim 会移除 U+FEFF，却保留 U+0085。</summary>
    internal static string Trim(string value) => TrimEdges(value, null, -1, true);

    [Jazor(Op.Import, "instance string System.String::Trim(char[])", DifferentialCase = "TextWindows.Trim")]
    public static string TrimSet(string text, object? chars) => TrimEdges(text, chars, -1, true);

    [Jazor(Op.Import, "instance string System.String::TrimStart()", DifferentialCase = "TextEditing.Window")]
    public static string TrimStart(string text) => TrimEdges(text, null, -1, true, false);

    [Jazor(Op.Import, "instance string System.String::TrimStart(char)", DifferentialCase = "TextEditing.Window")]
    public static string TrimStartChar(string text, char value) => TrimEdges(text, null, value, true, false);

    [Jazor(Op.Import, "instance string System.String::TrimEnd(char[])", DifferentialCase = "TextWindows.Trim")]
    public static string TrimEndSet(string text, object? chars) => TrimEdges(text, chars, -1, false);

    [Jazor(Op.Import, "instance string System.String::TrimEnd()", DifferentialCase = "TextWindows.Trim")]
    public static string TrimEnd(string text) => TrimEdges(text, null, -1, false);

    [Jazor(Op.Import, "instance string System.String::TrimEnd(char)", DifferentialCase = "TextWindows.Trim")]
    public static string TrimEndChar(string text, char value) => TrimEdges(text, null, value, false);

    private static string TrimEdges(string value, object? separators, int single, bool leading, bool trailing = true)
    {
        if (value == null) throw new NullReferenceException();
        var len = JsRuntime.StringLength(value);
        var start = 0;
        while (leading && start < len)
        {
            int code = JsRuntime.CharCodeAt(value, start);
            if (single >= 0 ? single != code : !SeparatorContains(separators, code)) break;
            start++;
        }
        var end = len;
        while (trailing && end > start)
        {
            int code = JsRuntime.CharCodeAt(value, end - 1);
            if (single >= 0 ? single != code : !SeparatorContains(separators, code)) break;
            end--;
        }
        return start == 0 && end == len ? value : JsRuntime.SliceText(value, start, end - start);
    }

    private const int TrimEntries = (int)StringSplitOptions.TrimEntries;

    private const int RemoveEmptyEntries = (int)StringSplitOptions.RemoveEmptyEntries;

    // null 表示跳过此项，空字符串本身可以是合法结果。先 Trim 再决定是否占用 count。
    private static string? PrepareSplitPart(string value, int options)
    {
        if ((options & TrimEntries) != 0) value = Trim(value);
        if ((options & RemoveEmptyEntries) != 0 && JsRuntime.StringLength(value) == 0) return null;
        return value;
    }

    private static void CheckOptions(int options)
    {
        if (options < 0 || options > (TrimEntries | RemoveEmptyEntries))
            throw new ArgumentException("Value of 'options' is invalid.");
    }

    private static bool SeparatorContains(object? separators, int code)
    {
        if (separators is null || JsRuntime.Length(separators) == 0) return IsWhite(code);
        for (var i = 0; i < JsRuntime.Length(separators); i++)
            if (JsRuntime.IntegerValue(JsRuntime.GetIndex(separators, i)) == code) return true;
        return false;
    }

    [Jazor(Op.Import, "instance string[] System.String::Split(char, int32, System.StringSplitOptions)",
        DifferentialCase = "language:audit/text/SplitTrim.cs")]
    public static object? SplitCharCountOptions(string s, char separator, int count, int options) =>
        SplitCore(s, separator, null, null, count, options);

    [Jazor(Op.Import, "instance string[] System.String::Split(char[], int32, System.StringSplitOptions)",
        DifferentialCase = "language:audit/text/SplitTrim.cs")]
    public static object? SplitCharsCountOptions(string s, object? separators, int count, int options) =>
        SplitCore(s, -1, separators, null, count, options);

    [Jazor(Op.Import, "instance string[] System.String::Split(string, int32, System.StringSplitOptions)",
        DifferentialCase = "language:m16-contracts/M16SplitArguments.cs")]
    public static object? SplitStringCountOptions(string s, string? separator, int count, int options) =>
        SplitCore(s, -1, null, separator ?? "", count, options);

    [Jazor(Op.Import, "instance string[] System.String::Split(System.ReadOnlySpan<char>)", DifferentialCase = "TextEditing.Fields")]
    public static string[] SplitSpan(string text, ReadOnlySpan<char> separators) =>
        SplitCore(text, -1, separators.ToArray(), null, int.MaxValue, 0);

    [Jazor(Op.Import, "instance string[] System.String::Split(string[], System.StringSplitOptions)", DifferentialCase = "TextEditing.Fields")]
    public static string[] SplitStrings(string text, string?[]? separators, int options) =>
        SplitCore(text, -1, null, null, int.MaxValue, options, separators);

    private static string[] SplitCore(string s, int single, object? separators, string? delimiter, int count, int options,
        string?[]? delimiters = null)
    {
        if (s is null) throw new NullReferenceException();
        if (count < 0) throw new ArgumentOutOfRangeException("count");
        CheckOptions(options);
        // 在交付结果前独占这个缓冲区。由 newarr 建立 string[] 的协变信息，只写入已验证的字符串。
        var result = new string[0];
        if (count == 0) return result;
        var length = JsRuntime.StringLength(s);
        var start = 0;
        // The limit counts retained entries. Skip empty fields even after the
        // penultimate entry, then return the entire remaining suffix.
        for (int i = 0; count > 1 && i < length; i++)
        {
            int width = 1;
            if (delimiters is { Length: > 0 })
            {
                // 同一位置按传入顺序选择第一个非空匹配项。只有整个数组为空时才按空白分隔。
                width = 0;
                foreach (var item in delimiters)
                    if (item != null && (width = DelimiterWidth(s, i, item)) != 0) break;
                if (width == 0) continue;
            }
            else if (delimiter != null)
            {
                width = DelimiterWidth(s, i, delimiter);
                if (width == 0) continue;
            }
            else
            {
                int code = JsRuntime.CharCodeAt(s, i);
                if (single >= 0 ? code != single : !SeparatorContains(separators, code)) continue;
            }
            var part = PrepareSplitPart(JsRuntime.SliceText(s, start, i - start), options);
            if (part is not null)
            {
                if (JsRuntime.Length(result) == count - 1) break;
                JsRuntime.Push(result, part);
            }
            start = i + width;
            i = start - 1;
        }
        var suffix = PrepareSplitPart(JsRuntime.SliceText(s, start, length - start), options);
        if (suffix is not null) JsRuntime.Push(result, suffix);
        return result;
    }

    private static int DelimiterWidth(string text, int offset, string separator)
    {
        int width = JsRuntime.StringLength(separator);
        if (width > JsRuntime.StringLength(text) - offset) return 0;
        for (int i = 0; i < width; i++)
            if (JsRuntime.CharCodeAt(text, offset + i) != JsRuntime.CharCodeAt(separator, i)) return 0;
        return width;
    }
}
