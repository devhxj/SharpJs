using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class MemoryExtensionsModule
{
    private const string SpanOrderCase = "ArrayOrdering.Span";

    [Jazor(Op.Import, "generic<1> void System.MemoryExtensions::Sort(System.Span<T>, System.Comparison<T>)",
        DifferentialCase = SpanOrderCase)]
    public static void SortComparison(object? span, IInvocationCallback? comparison)
    {
        if (comparison == null) throw new ArgumentNullException("comparison");
        SortSpan(span, comparison, null, null, null);
    }

    [Jazor(Op.Import, "generic<2> void System.MemoryExtensions::Sort(System.Span<T>, C)",
        ComparisonType = "T", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots, DifferentialCase = SpanOrderCase)]
    public static void SortSpan(object? span, object? comparer, string? tag, string? elementSlot, string? compareSlot)
    {
        int length = SpanModule.GetSpanLength(span);
        if (length < 2) return;
        CollectionModule.SortRange(JsRuntime.Get(span, "$arr")!, JsRuntime.GetInt32(span, "$start"), length,
            null, 0, comparer, tag, elementSlot, compareSlot);
    }

    /// <summary>开放签名与 Sort&lt;T, TComparer&gt; 同为两个实参。由第二个 Span 的结构选择键值重载。</summary>
    [Jazor(Op.Import, "generic<2> void System.MemoryExtensions::Sort(System.Span<K>, System.Span<V>)",
        ComparisonType = "K", Compare = ComparisonUse.Ordering, DifferentialCase = SpanOrderCase)]
    public static void SortPairsDefault(object? keys, object? items, string tag, string? elementSlot) =>
        SortPairs(keys, items, null, tag, elementSlot, null);

    /// <summary>两个切片的长度必须相同，存储和起点各自独立。例如 keys[1..] 可以关联 items[..^1]。</summary>
    [Jazor(Op.Import, "generic<3> void System.MemoryExtensions::Sort(System.Span<K>, System.Span<V>, C)",
        ComparisonType = "K", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots, DifferentialCase = SpanOrderCase)]
    public static void SortPairs(object? keys, object? items, object? comparer,
        string tag, string? elementSlot, string? compareSlot)
    {
        int length = SpanModule.GetSpanLength(keys);
        if (length != SpanModule.GetSpanLength(items))
            throw new ArgumentException(FrameworkResources.Argument_SpansMustHaveSameLength);
        if (length < 2) return;
        int start = JsRuntime.GetInt32(keys, "$start");
        CollectionModule.SortRange(JsRuntime.Get(keys, "$arr")!, start, length,
            JsRuntime.Get(items, "$arr"), JsRuntime.GetInt32(items, "$start") - start, comparer, tag, elementSlot, compareSlot);
    }
}
