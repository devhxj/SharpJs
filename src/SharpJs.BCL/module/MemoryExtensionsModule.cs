using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>System.MemoryExtensions 扩展绑定。</summary>
[SharpJs.Web.Chunk("bcl/MemoryExtensionsModule.js")]
internal static partial class MemoryExtensionsModule
{
    // 字符跨度先按切片提取 UTF-16 内容，复用 string 已有的序号比较和非法模式诊断。
    [Jazor(Op.Import, "bool System.MemoryExtensions::Equals(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.StringComparison)",
        DifferentialCase = "TextWindows.Compare")]
    public static bool TextEquals(object? span, object? other, int comparison) =>
        StringModule.StaticEqualsComparison(SpanModule.SpanToString(span), SpanModule.SpanToString(other), comparison);

    [Jazor(Op.Import, "bool System.MemoryExtensions::StartsWith(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.StringComparison)",
        DifferentialCase = "TextWindows.Compare")]
    public static bool StartsWith(object? span, object? other, int comparison) =>
        StringModule.StartsWithComparison(SpanModule.SpanToString(span), SpanModule.SpanToString(other), comparison);

    [Jazor(Op.Import, "bool System.MemoryExtensions::EndsWith(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.StringComparison)",
        DifferentialCase = "TextWindows.Compare")]
    public static bool EndsWith(object? span, object? other, int comparison) =>
        StringModule.EndsWithComparison(SpanModule.SpanToString(span), SpanModule.SpanToString(other), comparison);

    [Jazor(Op.Import, "int32 System.MemoryExtensions::IndexOf(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.StringComparison)",
        DifferentialCase = "TextWindows.Compare")]
    public static int IndexOf(object? span, object? other, int comparison) =>
        StringModule.IndexOfComparison(SpanModule.SpanToString(span), SpanModule.SpanToString(other), comparison);

    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::Contains(System.Span<T>, T)", ComparisonType = "T", Compare = ComparisonUse.Equality,
        DifferentialCase = "language:arrays/ArraySpan.cs")]
    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::Contains(System.ReadOnlySpan<T>, T)", ComparisonType = "T", Compare = ComparisonUse.Equality,
        DifferentialCase = "language:arrays/ArraySpan.cs")]
    public static bool Contains(object? span, object? value, string tag)
        => SpanModule.ContainsSpanValue(span, value, tag, null, null);

    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::Contains(System.Span<T>, T, System.Collections.Generic.IEqualityComparer<T>)",
        ComparisonType = "T", Compare = ComparisonUse.Equality, Comparer = ComparerUse.Slots, DifferentialCase = "language:linq/QueryComparers.cs")]
    [Jazor(Op.Import, "generic<1> bool System.MemoryExtensions::Contains(System.ReadOnlySpan<T>, T, System.Collections.Generic.IEqualityComparer<T>)",
        ComparisonType = "T", Compare = ComparisonUse.Equality, Comparer = ComparerUse.Slots, DifferentialCase = "language:linq/QueryComparers.cs")]
    public static bool ContainsWithComparer(object? span, object? value, object? comparer, string tag, string? equals)
        => SpanModule.ContainsSpanValue(span, value, tag, comparer, equals);
}
