using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Linq.Enumerable bindings composed over the ES2022 iterator protocol.</summary>
[Jazor(Op.Allowed, "System.Linq.Enumerable")]
[SharpJs.Web.Chunk("bcl/EnumerableModule.js")]
internal static partial class EnumerableModule
{
    private const string PositionCase = "language:linq/QueryPosition.cs";

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::ElementAt(System.Collections.Generic.IEnumerable<T>, int32)",
        DifferentialCase = PositionCase)]
    public static object? ElementAt(object? source, int index) =>
        ElementAtPosition(source, index, false, null);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::ElementAt(System.Collections.Generic.IEnumerable<T>, System.Index)",
        DifferentialCase = PositionCase)]
    public static object? ElementAtIndex(object? source, object? index) =>
        ElementAtOffset(source, index, false, null);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::ElementAtOrDefault(System.Collections.Generic.IEnumerable<T>, int32)",
        Context = ImportContext.ResultDefault, DifferentialCase = PositionCase)]
    public static object? ElementAtOrDefault(object? source, int index, object? missing, int copy) =>
        ElementAtPosition(source, index, true, missing);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::ElementAtOrDefault(System.Collections.Generic.IEnumerable<T>, System.Index)",
        Context = ImportContext.ResultDefault, DifferentialCase = PositionCase)]
    public static object? ElementAtIndexOrDefault(object? source, object? index, object? missing, int copy) =>
        ElementAtOffset(source, index, true, missing);

    private const string ComparerCase = "language:linq/QueryComparers.cs";
    private const string MaterializeCase = "language:linq/QueryMaterialization.cs";

    /// <summary>generic&lt;1&gt; System.Collections.Generic.IEnumerable&lt;T&gt; System.Linq.Enumerable::Where(System.Collections.Generic.IEnumerable&lt;T&gt;, System.Func&lt;T, bool&gt;)</summary>
    [Jazor(Op.Import,
        "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Where(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        Note = "Deferred iterable matching CoreCLR lazy evaluation.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static object Where(object source, IInvocationCallback predicate)
        => CreateProjection(source, predicate, true);

    /// <summary>generic&lt;2&gt; System.Collections.Generic.IEnumerable&lt;R&gt; System.Linq.Enumerable::Select(System.Collections.Generic.IEnumerable&lt;T&gt;, System.Func&lt;T, R&gt;)</summary>
    [Jazor(Op.Import,
        "generic<2> System.Collections.Generic.IEnumerable<R> System.Linq.Enumerable::Select(System.Collections.Generic.IEnumerable<T>, System.Func<T, R>)",
        Note = "Deferred iterable matching CoreCLR lazy evaluation.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static object Select(object source, IInvocationCallback selector)
        => CreateProjection(source, selector, false);

    /// <summary>generic&lt;1&gt; int32 System.Linq.Enumerable::Count(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [Jazor(Op.Import,
        "generic<1> int32 System.Linq.Enumerable::Count(System.Collections.Generic.IEnumerable<T>)",
        Note = "O(1) fast path for JS Array; iterates deferred sequences.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static int Count(object source)
    {
        if (source is null) throw new ArgumentNullException("source");
        if (CollectionModule.IsSequenceCarrier(source)) return JsRuntime.Length(source);
        var iterator = CollectionModule.GetIterator(source);
        var count = 0;
        try
        {
            while (!JsRuntime.GetBoolean(JsRuntime.Next(iterator), "done"))
                count = checked(count + 1);
            return count;
        }
        finally
        {
            JsRuntime.CloseIterator(iterator);
        }
    }

    /// <summary>int32 System.Linq.Enumerable::Sum(System.Collections.Generic.IEnumerable&lt;int32&gt;)</summary>
    [Jazor(Op.Import,
        "int32 System.Linq.Enumerable::Sum(System.Collections.Generic.IEnumerable<int32>)",
        Note = "Checked int32 accumulation throwing OverflowException, matching CoreCLR.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static int Sum(object source)
    {
        if (source is null) throw new ArgumentNullException("source");
        var iterator = CollectionModule.GetIterator(source);
        var sum = 0;
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(iterator);
                if (JsRuntime.GetBoolean(step, "done")) return sum;
                sum = checked(sum + JsRuntime.GetInt32(step, "value"));
            }
        }
        finally
        {
            JsRuntime.CloseIterator(iterator);
        }
    }

    /// <summary>generic&lt;1&gt; T System.Linq.Enumerable::First(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [Jazor(Op.Import,
        "generic<1> T System.Linq.Enumerable::First(System.Collections.Generic.IEnumerable<T>)",
        Note = "Returns first element or throws InvalidOperationException on empty sequence.",
        DifferentialCase = "Collections.LinqFirstEmpty")]
    public static object? First(object source)
    {
        if (source is null) throw new ArgumentNullException("source");
        var iterator = CollectionModule.GetIterator(source);
        try
        {
            var step = JsRuntime.Next(iterator);
            if (JsRuntime.GetBoolean(step, "done")) throw new InvalidOperationException(FrameworkResources.NoElements);
            return JsRuntime.Get(step, "value");
        }
        finally
        {
            JsRuntime.CloseIterator(iterator);
        }
    }

    [Jazor(Op.Import, RuntimeOp.SequenceToArray, "generic<1> T[] System.Linq.Enumerable::ToArray(System.Collections.Generic.IEnumerable<T>)",
        Context = ImportContext.Sequence, DifferentialCase = "language:arrays/SequenceArrays.cs")]
    public static object ToArray(object? source, string type, object factory) => ArrayModule.SequenceToArray(source, type, factory);

    /// <summary>generic&lt;1&gt; System.Collections.Generic.List&lt;T&gt; System.Linq.Enumerable::ToList(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [Jazor(Op.Import,
        "generic<1> System.Collections.Generic.List<T> System.Linq.Enumerable::ToList(System.Collections.Generic.IEnumerable<T>)",
        Context = ImportContext.Sequence,
        Note = "Materializes iterable into a new JS Array.",
        DifferentialCase = "Collections.LinqToList")]
    public static SharpJs.Web.Array<object?> ToList(object source, string types, object? box) =>
        CollectionModule.MaterializeList(source, types, box, "source");

    [Jazor(Op.Import, "generic<1> bool System.Linq.Enumerable::Any(System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = "language:linq/LINQAnyZero.cs")]
    public static bool Any(object? source)
        => AnyPredicate(source, JsRuntime.Undefined<IInvocationCallback>());

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Distinct(System.Collections.Generic.IEnumerable<T>)", ComparisonType = "T", Compare = ComparisonUse.Key,
        DifferentialCase = "language:linq/LINQDistinct.cs")]
    public static object? Distinct(object? source, string tag)
        => CreateDistinctQuery(source, tag, null, null, null);

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Distinct(System.Collections.Generic.IEnumerable<T>, System.Collections.Generic.IEqualityComparer<T>)",
        ComparisonType = "T", Compare = ComparisonUse.Key, Comparer = ComparerUse.Slots, DifferentialCase = ComparerCase)]
    public static object DistinctWithComparer(object? source, object? comparer, string tag, string? equals, string? hash)
        => CreateDistinctQuery(source, tag, comparer, equals, hash);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::OrderBy(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Ordering, DifferentialCase = "language:linq/LinqOrderBy.cs")]
    public static object? OrderBy(object? source, IInvocationCallback? keySelector, string tag, string? elementSlot)
        => CreateOrderByQuery(source, keySelector, null, false, tag, elementSlot, null);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::OrderBy(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>, System.Collections.Generic.IComparer<TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots, DifferentialCase = "CollectionFactories.Order")]
    public static object? OrderByWithComparer(object? source, IInvocationCallback? keySelector, object? comparer,
        string tag, string? elementSlot, string? compareSlot)
        => CreateOrderByQuery(source, keySelector, comparer, false, tag, elementSlot, compareSlot);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::OrderByDescending(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Ordering, DifferentialCase = "language:linq/LinqOrderBy.cs")]
    public static object? OrderByDescending(object? source, IInvocationCallback? keySelector, string tag, string? elementSlot)
        => CreateOrderByQuery(source, keySelector, null, true, tag, elementSlot, null);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::OrderByDescending(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>, System.Collections.Generic.IComparer<TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots, DifferentialCase = "CollectionFactories.Order")]
    public static object? OrderByDescendingWithComparer(object? source, IInvocationCallback? keySelector, object? comparer,
        string tag, string? elementSlot, string? compareSlot)
        => CreateOrderByQuery(source, keySelector, comparer, true, tag, elementSlot, compareSlot);

    [Jazor(Op.Import, "generic<2> System.Collections.Generic.IEnumerable<System.Linq.IGrouping<TKey, T>> System.Linq.Enumerable::GroupBy(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>)", ComparisonType = "TKey", Compare = ComparisonUse.Key,
        DifferentialCase = "language:linq/LinqGroupBy.cs")]
    public static object? GroupBy(object? source, IInvocationCallback? keySelector, string tag)
        => CreateGroupByQuery(source, keySelector, JsRuntime.Undefined(), tag, null, null, null);

    [Jazor(Op.Import, "generic<2> System.Collections.Generic.IEnumerable<System.Linq.IGrouping<TKey, T>> System.Linq.Enumerable::GroupBy(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>, System.Collections.Generic.IEqualityComparer<TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Key, Comparer = ComparerUse.Slots, DifferentialCase = ComparerCase)]
    public static object GroupByWithComparer(object? source, IInvocationCallback? keySelector, object? comparer, string tag, string? equals, string? hash)
        => CreateGroupByQuery(source, keySelector, JsRuntime.Undefined(), tag, comparer, equals, hash);

    [Jazor(Op.Import, "generic<3> System.Collections.Generic.IEnumerable<System.Linq.IGrouping<TKey, TElement>> System.Linq.Enumerable::GroupBy(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>, System.Func<T, TElement>)", ComparisonType = "TKey", Compare = ComparisonUse.Key,
        DifferentialCase = "language:m15-collections/M15GroupProjection.cs")]
    public static object? GroupByProjected(object? source, IInvocationCallback? keySelector, IInvocationCallback? elementSelector, string tag)
        => CreateGroupByQuery(source, keySelector, elementSelector, tag, null, null, null);

    [Jazor(Op.Import, "generic<3> System.Collections.Generic.IEnumerable<System.Linq.IGrouping<TKey, TElement>> System.Linq.Enumerable::GroupBy(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>, System.Func<T, TElement>, System.Collections.Generic.IEqualityComparer<TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Key, Comparer = ComparerUse.Slots, DifferentialCase = ComparerCase)]
    public static object GroupByProjectedWithComparer(object? source, IInvocationCallback? keySelector, IInvocationCallback? elementSelector,
        object? comparer, string tag, string? equals, string? hash)
        => CreateGroupByQuery(source, keySelector, elementSelector, tag, comparer, equals, hash);

    [Jazor(Op.Import, "generic<2> System.Collections.Generic.Dictionary<TKey, T> System.Linq.Enumerable::ToDictionary(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Key, Context = ImportContext.Sequence, DifferentialCase = MaterializeCase)]
    public static object ToDictionaryByKey(object? source, IInvocationCallback? keySelector, string types, object? box, string tag)
        => ToDictionaryWithComparer(source, keySelector, JsRuntime.Undefined<IInvocationCallback>(), null, types, box, tag, null, null);

    [Jazor(Op.Import, "generic<2> System.Collections.Generic.Dictionary<TKey, T> System.Linq.Enumerable::ToDictionary(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>, System.Collections.Generic.IEqualityComparer<TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Key, Context = ImportContext.Sequence, Comparer = ComparerUse.Slots, DifferentialCase = MaterializeCase)]
    public static object ToDictionaryByKeyWithComparer(object? source, IInvocationCallback? keySelector, object? comparer,
        string types, object? box, string tag, string? equals, string? hash)
        => ToDictionaryWithComparer(source, keySelector, JsRuntime.Undefined<IInvocationCallback>(), comparer, types, box, tag, equals, hash);

    [Jazor(Op.Import, "generic<3> System.Collections.Generic.Dictionary<TKey, TElement> System.Linq.Enumerable::ToDictionary(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>, System.Func<T, TElement>)", ComparisonType = "TKey", Compare = ComparisonUse.Key,
        Context = ImportContext.Sequence, DifferentialCase = "language:audit/linq/ToDictionary.cs")]
    public static object? ToDictionary(object? source, IInvocationCallback? keySelector, IInvocationCallback? elementSelector, string types, object? box, string tag)
        => ToDictionaryWithComparer(source, keySelector, elementSelector, null, types, box, tag, null, null);

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.HashSet<T> System.Linq.Enumerable::ToHashSet(System.Collections.Generic.IEnumerable<T>)",
        ComparisonType = "T", Compare = ComparisonUse.Key, Context = ImportContext.Sequence, DifferentialCase = MaterializeCase)]
    public static object ToHashSet(object? source, string types, object? box, string tag)
        => ToHashSetWithComparer(source, null, types, box, tag, null, null, null);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::ThenBy(System.Linq.IOrderedEnumerable<T>, System.Func<T, TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Ordering, DifferentialCase = "language:audit/linq/ThenBy.cs")]
    public static object? ThenBy(object? source, IInvocationCallback? keySelector, string tag, string? elementSlot)
        => AppendOrdering(source, keySelector, null, false, tag, elementSlot, null);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::ThenBy(System.Linq.IOrderedEnumerable<T>, System.Func<T, TKey>, System.Collections.Generic.IComparer<TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots, DifferentialCase = "CollectionFactories.Order")]
    public static object? ThenByWithComparer(object? source, IInvocationCallback? keySelector, object? comparer,
        string tag, string? elementSlot, string? compareSlot)
        => AppendOrdering(source, keySelector, comparer, false, tag, elementSlot, compareSlot);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::ThenByDescending(System.Linq.IOrderedEnumerable<T>, System.Func<T, TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Ordering, DifferentialCase = "language:audit/linq/ThenBy.cs")]
    public static object? ThenByDescending(object? source, IInvocationCallback? keySelector, string tag, string? elementSlot)
        => AppendOrdering(source, keySelector, null, true, tag, elementSlot, null);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::ThenByDescending(System.Linq.IOrderedEnumerable<T>, System.Func<T, TKey>, System.Collections.Generic.IComparer<TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots, DifferentialCase = "CollectionFactories.Order")]
    public static object? ThenByDescendingWithComparer(object? source, IInvocationCallback? keySelector, object? comparer,
        string tag, string? elementSlot, string? compareSlot)
        => AppendOrdering(source, keySelector, comparer, true, tag, elementSlot, compareSlot);
}
