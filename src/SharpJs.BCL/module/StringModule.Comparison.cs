using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class StringModule
{
    internal static string OrdinalUpper(string text) => ChangeCase(text, upper: true, ordinal: true);

    [Jazor(Op.Import, "int32 System.String::CompareOrdinal(string, string)", DifferentialCase = "TextEditing.Window")]
    public static int CompareOrdinal(string? left, string? right)
    {
        if (left == null || right == null) return left != null ? 1 : right != null ? -1 : 0;
        // CoreLib 首先比较两个码元（包括短字符串的终止零）。例如 "a" 与 "ab" 返回 -98，
        // 两个码元已经相同的 "ab" 与 "abc" 则返回长度差 -1。
        for (int i = 0; i < 2; i++)
        {
            int x = i < JsRuntime.StringLength(left) ? JsRuntime.CharCodeAt(left, i) : 0;
            int y = i < JsRuntime.StringLength(right) ? JsRuntime.CharCodeAt(right, i) : 0;
            if (x != y) return x - y;
        }
        return CompareOrdinalRange(left, 0, right, 0, int.MaxValue);
    }

    [Jazor(Op.Import, "instance string System.String::Replace(string, string, System.StringComparison)",
        DifferentialCase = "TextEditing.Replace")]
    public static string ReplaceComparison(string text, string before, string? after, int comparison)
    {
        if (text is null) throw new NullReferenceException();
        if (comparison < 0 || comparison > (int)StringComparison.OrdinalIgnoreCase)
            throw new ArgumentException(FrameworkResources.Argument_InvalidArgumentForComparison, "comparisonType");
        if (before is null) throw new ArgumentNullException("oldValue");
        if (JsRuntime.StringLength(before) == 0) throw new ArgumentException(FrameworkResources.Argument_EmptyString, "oldValue");
        if (!IgnoreCase(comparison)) return ReplaceLiteral(text, before, after);
        // OrdinalUpper 保持 UTF-16 长度。用折叠后的索引截取原文，保留未命中部分的大小写。
        var folded = OrdinalUpper(text);
        var pattern = OrdinalUpper(before);
        int start = 0;
        var result = "";
        while (true)
        {
            int index = SearchFrom(folded, pattern, start);
            if (index < 0) return result + JsRuntime.SliceText(text, start, JsRuntime.StringLength(text) - start);
            result += JsRuntime.SliceText(text, start, index - start) + after;
            start = index + JsRuntime.StringLength(before);
        }
    }

    [Jazor(Op.Import, "char System.Char::ToUpperInvariant(char)", DifferentialCase = "TextWindows.CharCase")]
    public static char UpperChar(char value) =>
        (char)JsRuntime.CharCodeAt(ChangeCase(JsRuntime.FromCharCode(value), upper: true, ordinal: false), 0);

    [Jazor(Op.Import, "char System.Char::ToLowerInvariant(char)", DifferentialCase = "TextWindows.CharCase")]
    public static char LowerChar(char value) =>
        (char)JsRuntime.CharCodeAt(ChangeCase(JsRuntime.FromCharCode(value), upper: false, ordinal: false), 0);

    [Jazor(Op.Import, "int32 System.String::CompareOrdinal(string, int32, string, int32, int32)",
        DifferentialCase = "TextWindows.SliceComparison")]
    public static int CompareOrdinalRange(string? left, int a, string? right, int b, int length) =>
        CompareRange(left, a, right, b, length, (int)StringComparison.Ordinal);

    [Snippet("__arg1.codePointAt(__arg2)")]
    private static extern int CodePoint(string value, int offset);

    /// <summary>截断到两侧的实际剩余长度。按序号比较时保留第一个不同码元的差，不能只返回正负号。</summary>
    [Jazor(Op.Import, "int32 System.String::Compare(string, int32, string, int32, int32, System.StringComparison)",
        DifferentialCase = "TextWindows.SliceComparison")]
    public static int CompareRange(string? left, int a, string? right, int b, int length, int comparison)
    {
        if (comparison < 0 || comparison > (int)StringComparison.OrdinalIgnoreCase)
            throw new ArgumentException(FrameworkResources.Argument_InvalidArgumentForComparison);
        if (left == null || right == null) return left != null ? 1 : right != null ? -1 : 0;
        if (length < 0) throw new ArgumentOutOfRangeException("length");
        if (a < 0 || b < 0) throw new ArgumentOutOfRangeException(a < 0 ? "indexA" : "indexB");
        int countA = Math.Min(length, JsRuntime.StringLength(left) - a);
        int countB = Math.Min(length, JsRuntime.StringLength(right) - b);
        if (countA < 0 || countB < 0) throw new ArgumentOutOfRangeException(countA < 0 ? "indexA" : "indexB");
        if (length == 0 || a == b && JsRuntime.Equal(left, right)) return 0;
        int limit = Math.Min(countA, countB);
        if (IgnoreCase(comparison))
        {
            // 切片后再折叠，防止借用窗口之外的代理项。成对代理项按标量比较，
            // 单个码元和一对代理项之间的比较只返回 -1 或 1。
            var x = OrdinalUpper(JsRuntime.SliceText(left, a, countA));
            var y = OrdinalUpper(JsRuntime.SliceText(right, b, countB));
            for (int i = 0; i < limit;)
            {
                int u = CodePoint(x, i), v = CodePoint(y, i);
                if ((u > 0xffff) != (v > 0xffff)) return u > 0xffff ? 1 : -1;
                if (u != v) return u - v;
                i += u > 0xffff ? 2 : 1;
            }
        }
        else
        {
            for (int i = 0; i < limit; i++)
            {
                int difference = JsRuntime.CharCodeAt(left, a + i) - JsRuntime.CharCodeAt(right, b + i);
                if (difference != 0) return difference;
            }
        }
        return countA - countB;
    }

    /// <summary>跨度转换即使完全原地也不允许重叠。先检查重叠，再判断容量，失败时不写任何字符。</summary>
    [Jazor(Op.Import, "int32 System.MemoryExtensions::ToLowerInvariant(System.ReadOnlySpan<char>, System.Span<char>)",
        DifferentialCase = "TextWindows.Lower")]
    public static int LowerSpan(object? source, object? destination)
    {
        int count = SpanModule.GetSpanLength(source);
        int capacity = SpanModule.GetSpanLength(destination);
        if (SpanModule.Overlaps(source, count, destination, capacity, sizeof(char), allowSameStart: false))
            throw new InvalidOperationException("This operation is invalid on overlapping buffers.");
        if (count > capacity) return -1;
        var text = ChangeCase(SpanModule.SpanToString(source), upper: false, ordinal: false);
        SpanModule.CopySpanTo(SpanModule.StringAsSpan(text), destination);
        return count;
    }

    [Jazor(Op.Import, "instance int32 System.String::GetHashCode(System.StringComparison)", DifferentialCase = "TextWindows.Hash")]
    public static int Hash(string text, int comparison)
    {
        if (text == null) throw new NullReferenceException();
        return HashCodeModule.TextHash(IgnoreCase(comparison) ? OrdinalUpper(text) : text);
    }

    /// <summary>与相同内容的字符串共用序号散列，不能读取窗口两端之外的字符。</summary>
    [Jazor(Op.Import, "int32 System.String::GetHashCode(System.ReadOnlySpan<char>)", DifferentialCase = "TextWindows.SpanHash")]
    public static int HashSpan(object? span) => HashCodeModule.TextHash(SpanModule.SpanToString(span));

    [Jazor(Op.Import, "int32 System.String::GetHashCode(System.ReadOnlySpan<char>, System.StringComparison)", DifferentialCase = "TextWindows.SpanHash")]
    public static int HashSpanWithComparison(object? span, int comparison) => Hash(SpanModule.SpanToString(span), comparison);

    [Snippet(@"/^[\x00-\x7f]*$/.test(__arg1)")]
    private static extern bool IsAscii(string text);

    /// <summary>Invariant 与 OrdinalIgnoreCase 共享简单大小写映射，后者还排除非 ASCII 到 ASCII 的折叠。</summary>
    /// <remarks>JS 对整个字符串使用完整映射，可能展开 ß、连字和带点 I，还会按上下文选取词尾 sigma。
    /// 非 ASCII 按 Unicode 标量读取，保留代理对和未配对码元。纯 ASCII 直接由宿主处理。</remarks>
    private static string ChangeCase(string text, bool upper, bool ordinal)
    {
        if (IsAscii(text)) return upper ? JsRuntime.ToUpperCase(text) : JsRuntime.ToLowerCase(text);
        var result = "";
        for (int i = 0; i < JsRuntime.StringLength(text);)
        {
            string scalar = JsRuntime.ScalarAt(text, i);
            int code = JsRuntime.StringCharCodeAt(scalar, 0);
            string mapped = upper ? JsRuntime.ToUpperCase(scalar) : JsRuntime.ToLowerCase(scalar);
            if (JsRuntime.StringLength(mapped) != JsRuntime.StringLength(scalar))
                mapped = upper ? SimpleUpper(scalar, code) : scalar;
            // InvariantCulture 保留无点 ı。长 s (ſ) 在 Invariant 下映射到 S，序号比较则保留。
            else if (upper && (code == 0x0131 || ordinal && code >= 128 && JsRuntime.StringCharCodeAt(mapped, 0) < 128))
                mapped = scalar;
            result = JsRuntime.Concat2(result, mapped);
            i += JsRuntime.StringLength(scalar);
        }
        return result;
    }

    // Unicode 希腊扩展区的下标 iota 有单码元大写形式。JS 的完整映射会将 iota 拆开。
    // 连续三组各有八对大小写，另外三个无重音字母与对应大写相隔九个码位。
    private static string SimpleUpper(string scalar, int code)
    {
        if (code >= 0x1f80 && code <= 0x1faf) return JsRuntime.FromCharCode(code | 8);
        if (code == 0x1fb3 || code == 0x1fc3 || code == 0x1ff3) return JsRuntime.FromCharCode(code + 9);
        return scalar;
    }

    [Jazor(Op.Import, "instance bool System.String::Contains(string, System.StringComparison)",
        DifferentialCase = "language:audit/text/StringOrdinal.cs")]
    public static bool ContainsComparison(string text, string value, int comparison)
    {
        CheckSearch(text, value);
        return IgnoreCase(comparison) ? JsRuntime.Includes(OrdinalUpper(text), OrdinalUpper(value)) : JsRuntime.Includes(text, value);
    }

    private static void CheckSearch(string text, string value)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(value)) throw new ArgumentNullException("value");
    }

    // JS 的 localeCompare 不能指定与 .NET 相同的排序表，也不能用它推算子串长度。
    private static bool IgnoreCase(int comparison)
    {
        if (comparison == (int)StringComparison.Ordinal) return false;
        if (comparison == (int)StringComparison.OrdinalIgnoreCase) return true;
        if (comparison < 0 || comparison > (int)StringComparison.OrdinalIgnoreCase)
            throw new ArgumentException("Invalid comparison type.");
        throw new NotSupportedException("Culture-sensitive string search.");
    }

    [Jazor(Op.Import, "instance bool System.String::Equals(string)", DifferentialCase = "OrdinalText.Equal")]
    public static bool Equal(string text, string? other)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        return JsRuntime.Equal(text, other);
    }

    [Jazor(Op.Import, "instance bool System.String::Equals(string, System.StringComparison)",
        DifferentialCase = "OrdinalText.EqualsWithMode")]
    public static bool EqualsComparison(string text, string? value, int comparison)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        return StaticEqualsComparison(text, value, comparison);
    }

    [Jazor(Op.Import, "bool System.String::Equals(string, string, System.StringComparison)",
        DifferentialCase = "OrdinalText.StaticEquals")]
    public static bool StaticEqualsComparison(string? text, string? value, int comparison)
    {
        if (comparison == (int)StringComparison.InvariantCultureIgnoreCase)
            return JsRuntime.Equal(text, value) || text != null && value != null &&
                StringComparerModule.CompareInvariant(text, value) == 0;
        var fold = IgnoreCase(comparison);
        if (JsRuntime.Equal(text, value)) return true;
        if (!fold || JsRuntime.IsNullish(text) || JsRuntime.IsNullish(value)) return false;
        return JsRuntime.Equal(OrdinalUpper(text!), OrdinalUpper(value!));
    }

    [Jazor(Op.Import, "instance bool System.String::StartsWith(string, System.StringComparison)",
        DifferentialCase = "OrdinalText.Edges")]
    public static bool StartsWithComparison(string text, string value, int comparison)
    {
        CheckSearch(text, value);
        return IgnoreCase(comparison) ? JsRuntime.StartsWith(OrdinalUpper(text), OrdinalUpper(value)) : JsRuntime.StartsWith(text, value);
    }

    [Jazor(Op.Import, "instance bool System.String::EndsWith(string, System.StringComparison)",
        DifferentialCase = "OrdinalText.Edges")]
    public static bool EndsWithComparison(string text, string value, int comparison)
    {
        CheckSearch(text, value);
        return IgnoreCase(comparison) ? JsRuntime.EndsWith(OrdinalUpper(text), OrdinalUpper(value)) : JsRuntime.EndsWith(text, value);
    }

    [Jazor(Op.Import, "instance int32 System.String::IndexOf(string, System.StringComparison)",
        DifferentialCase = "OrdinalText.Find")]
    public static int IndexOfComparison(string text, string value, int comparison)
    {
        CheckSearch(text, value);
        return IndexOfCore(text, value, comparison);
    }

    [Jazor(Op.Import, "instance int32 System.String::IndexOf(string, int32, System.StringComparison)",
        DifferentialCase = "OrdinalText.FindFrom")]
    public static int IndexOfFrom(string text, string value, int start, int comparison)
    {
        CheckSearch(text, value);
        return IndexOfRange(text, value, start, JsRuntime.StringLength(text) - start, comparison);
    }

    [Jazor(Op.Import, "instance int32 System.String::IndexOf(string, int32, int32, System.StringComparison)",
        DifferentialCase = "OrdinalText.FindInRange")]
    public static int IndexOfWithin(string text, string value, int start, int count, int comparison)
    {
        CheckSearch(text, value);
        return IndexOfRange(text, value, start, count, comparison);
    }

    private static int IndexOfRange(string text, string value, int start, int count, int comparison)
    {
        CheckRange(text, start, count);
        // 先切片，再做大小写变换。边界可能恰好在代理对中间。
        var relative = IndexOfCore(JsRuntime.SliceText(text, start, count), value, comparison);
        return relative < 0 ? -1 : start + relative;
    }

    private static int IndexOfCore(string text, string value, int comparison)
        => IgnoreCase(comparison) ? JsRuntime.StringIndexOf(OrdinalUpper(text), OrdinalUpper(value)) : JsRuntime.StringIndexOf(text, value);
}
