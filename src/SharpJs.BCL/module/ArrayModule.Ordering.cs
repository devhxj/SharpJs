using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class ArrayModule
{
    private const string OrderCase = "ArrayOrdering.Sort";

    [Jazor(Op.Import, "generic<1> void System.Array::Reverse(T[], int32, int32)", DifferentialCase = "ArrayOrdering.Flip")]
    public static void Reverse(object? array, int index, int length)
    {
        if (array == null) throw new ArgumentNullException("array");
        RequireRange(array, null, index, length);
        ReverseWindow(array, index, length);
    }

    /// <summary>原位写回结构体会改变原位置上的值，交换前须先保存左侧副本。引用元素保留身份。</summary>
    internal static void ReverseWindow(object? array, int index, int length)
    {
        if (length < 2) return;
        bool copy = MetadataModule.Read(array).CopyElements;
        for (int left = index, right = index + length - 1; left < right; left++, right--)
        {
            var saved = RuntimeModule.ValueArgument(ReadElement(array, left, false));
            WriteElement(array, left, copy, ReadElement(array, right, false));
            WriteElement(array, right, copy, saved);
        }
    }

    [Jazor(Op.Import, "generic<1> void System.Array::Sort(T[])", ComparisonType = "T",
        Compare = ComparisonUse.Ordering, DifferentialCase = "language:arrays/ArraysSort.cs")]
    public static void Sort(object? array, string? tag, string? elementSlot)
    {
        if (array == null) throw new ArgumentNullException("array");
        CollectionModule.SortRange(array, 0, JsRuntime.Length(array), null, 0, null, tag, elementSlot, null);
    }

    [Jazor(Op.Import, "generic<1> void System.Array::Sort(T[], System.Comparison<T>)", DifferentialCase = OrderCase)]
    public static void SortComparison(object? array, IInvocationCallback? comparison)
    {
        if (array == null) throw new ArgumentNullException("array");
        if (comparison == null) throw new ArgumentNullException("comparison");
        CollectionModule.SortRange(array, 0, JsRuntime.Length(array), null, 0, comparison, null, null, null);
    }

    [Jazor(Op.Import, "generic<1> void System.Array::Sort(T[], int32, int32, System.Collections.Generic.IComparer<T>)",
        ComparisonType = "T", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots, DifferentialCase = OrderCase)]
    public static void SortRange(object? array, int index, int length, object? comparer,
        string tag, string? elementSlot, string? compareSlot)
    {
        if (array == null) throw new ArgumentNullException("array");
        RequireRange(array, null, index, length);
        CollectionModule.SortRange(array, index, length, null, 0, comparer, tag, elementSlot, compareSlot);
    }

    /// <summary>外层重载继续由 CoreLib 补齐区间和比较器。items 为 null 时只移动键。</summary>
    [Jazor(Op.Import, "generic<2> void System.Array::Sort(K[], V[], int32, int32, System.Collections.Generic.IComparer<K>)",
        ComparisonType = "K", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots, DifferentialCase = OrderCase)]
    public static void SortPairs(object? keys, object? items, int index, int length, object? comparer,
        string tag, string? elementSlot, string? compareSlot)
    {
        if (keys == null) throw new ArgumentNullException("keys");
        RequireRange(keys, items, index, length);
        CollectionModule.SortRange(keys, index, length, items, 0, comparer, tag, elementSlot, compareSlot);
    }

    private static void RequireRange(object keys, object? items, int index, int length)
    {
        if (index < 0) throw new ArgumentOutOfRangeException("index");
        if (length < 0) throw new ArgumentOutOfRangeException("length");
        if (JsRuntime.Length(keys) - index < length || items != null && JsRuntime.Length(items) - index < length)
            throw new ArgumentException(FrameworkResources.Argument_InvalidOffLen);
    }

    [Jazor(Op.Import, "generic<1> int32 System.Array::BinarySearch(T[], int32, int32, T, System.Collections.Generic.IComparer<T>)",
        ComparisonType = "T", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots, DifferentialCase = "ArrayOrdering.Search")]
    public static int BinarySearch(object? array, int index, int length, object? value, object? comparer,
        string tag, string? elementSlot, string? compareSlot)
    {
        if (array == null) throw new ArgumentNullException("array");
        RequireRange(array, null, index, length);
        int low = index, high = index + length - 1;
        try
        {
            while (low <= high)
            {
                int middle = low + ((high - low) >> 1);
                int order = CollectionModule.Compare(comparer, ReadElement(array, middle, false), value, tag, elementSlot, compareSlot);
                if (order == 0) return middle;
                if (order < 0) low = middle + 1;
                else high = middle - 1;
            }
            return ~low;
        }
        catch (Exception error) { throw new InvalidOperationException(FrameworkResources.InvalidOperation_IComparerFailed, error); }
    }

    [Jazor(Op.Import, "generic<1> int32 System.Array::IndexOf(T[], T, int32, int32)", ComparisonType = "T",
        Compare = ComparisonUse.ArrayEquality, DifferentialCase = "ArrayOrdering.Search")]
    public static int IndexOf(object? array, object? value, int startIndex, int count, string tag)
    {
        if (array == null) throw new ArgumentNullException("array");
        if (startIndex < 0 || startIndex > JsRuntime.Length(array)) throw new ArgumentOutOfRangeException("startIndex");
        if (count < 0 || count > JsRuntime.Length(array) - startIndex) throw new ArgumentOutOfRangeException("count");
        return CollectionModule.IndexOfRange(array, value, tag, startIndex, count, false);
    }
}
