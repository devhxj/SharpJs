using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>System.MemoryExtensions 扩展绑定。</summary>
[SharpJs.Web.Chunk("bcl/MemoryExtensionsModule.js")]
internal static class MemoryExtensionsModule
{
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
