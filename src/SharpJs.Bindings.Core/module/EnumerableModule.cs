using SharpJs.Bindings;
using SharpJs.Runtime;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Linq.Enumerable bindings composed over the ES2022 iterator protocol.</summary>
[Jazor(Op.Allowed, "System.Linq.Enumerable")]
[SharpJs.Web.ESModule("clr/EnumerableModule.js")]
internal static class EnumerableModule
{
    /// <summary>generic&lt;1&gt; System.Collections.Generic.IEnumerable&lt;T&gt; System.Linq.Enumerable::Where(System.Collections.Generic.IEnumerable&lt;T&gt;, System.Func&lt;T, bool&gt;)</summary>
    [Jazor(Op.Import,
        "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Where(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        Note = "Deferred iterable matching CoreCLR lazy evaluation.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static object _628092e4f4b1d083(object source, object predicate)
    {
        if (source is null) throw new ArgumentNullException("source");
        if (predicate is null) throw new ArgumentNullException("predicate");
        return RuntimeModule.CreateQuery(source, predicate, true);
    }

    /// <summary>generic&lt;2&gt; System.Collections.Generic.IEnumerable&lt;R&gt; System.Linq.Enumerable::Select(System.Collections.Generic.IEnumerable&lt;T&gt;, System.Func&lt;T, R&gt;)</summary>
    [Jazor(Op.Import,
        "generic<2> System.Collections.Generic.IEnumerable<R> System.Linq.Enumerable::Select(System.Collections.Generic.IEnumerable<T>, System.Func<T, R>)",
        Note = "Deferred iterable matching CoreCLR lazy evaluation.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static object _decac836516a89d1(object source, object selector)
    {
        if (source is null) throw new ArgumentNullException("source");
        if (selector is null) throw new ArgumentNullException("selector");
        return RuntimeModule.CreateQuery(source, selector, false);
    }

    /// <summary>generic&lt;1&gt; int32 System.Linq.Enumerable::Count(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [Jazor(Op.Import,
        "generic<1> int32 System.Linq.Enumerable::Count(System.Collections.Generic.IEnumerable<T>)",
        Note = "O(1) fast path for JS Array; iterates deferred sequences.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static int _8a74d26540912628(object source)
    {
        if (source is null) throw new ArgumentNullException("source");
        if (JsRuntime.IsArray(source)) return JsRuntime.Length(source);
        var iterator = JsRuntime.Iterator(source);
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
    public static int _ab4af6687b953815(object source)
    {
        if (source is null) throw new ArgumentNullException("source");
        var iterator = JsRuntime.Iterator(source);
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
    public static object? _b1166f8aa648e20c(object source)
    {
        if (source is null) throw new ArgumentNullException("source");
        var iterator = JsRuntime.Iterator(source);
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

    /// <summary>generic&lt;1&gt; System.Collections.Generic.List&lt;T&gt; System.Linq.Enumerable::ToList(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [Jazor(Op.Import,
        "generic<1> System.Collections.Generic.List<T> System.Linq.Enumerable::ToList(System.Collections.Generic.IEnumerable<T>)",
        PassSequenceType = true,
        Note = "Materializes iterable into a new JS Array.",
        DifferentialCase = "Collections.LinqToList")]
    public static SharpJs.Web.Array<object?> _f536c7d7b3e1ce40(object source, string type, string elements)
    {
        if (source is null) throw new ArgumentNullException("source");
        var result = new SharpJs.Web.Array<object?>();
        var iterator = JsRuntime.Iterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(iterator);
                if (JsRuntime.GetBoolean(step, "done"))
                {
                    RuntimeModule.RegisterListCarrier(result, type, elements);
                    return result;
                }
                result.Push(JsRuntime.Get(step, "value"));
            }
        }
        finally
        {
            JsRuntime.CloseIterator(iterator);
        }
    }

    [Jazor(Op.Import, "generic<1> bool System.Linq.Enumerable::Contains(System.Collections.Generic.IEnumerable<T>, T)",
        PassKeyType = "T", ReferenceArrayEquality = true,
        DifferentialCase = "language:linq/LINQContains.cs")]
    public static bool Contains(object? source, object? value, string tag)
        => RuntimeModule.ContainsEnumerableValue(source, value, tag);

    [Jazor(Op.Import, "generic<1> bool System.Linq.Enumerable::Any(System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = "language:linq/LINQAnyZero.cs")]
    public static bool Any(object? source)
        => RuntimeModule.AnyEnumerable(source, JsRuntime.Undefined());

    [Jazor(Op.Import, "generic<1> bool System.Linq.Enumerable::Any(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        DifferentialCase = "language:linq/LinqAny.cs")]
    public static bool AnyPredicate(object? source, object? predicate)
        => RuntimeModule.AnyEnumerable(source, predicate);

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Distinct(System.Collections.Generic.IEnumerable<T>)", PassKeyType = "T",
        DifferentialCase = "language:linq/LINQDistinct.cs")]
    public static object? Distinct(object? source, string tag)
        => RuntimeModule.CreateDistinctQuery(source, tag);

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Take(System.Collections.Generic.IEnumerable<T>, int32)",
        DifferentialCase = "language:linq/LINQTake.cs")]
    public static object? Take(object? source, int count)
        => RuntimeModule.CreateTakeQuery(source, count);

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Reverse(System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = "language:linq/LINQReverse.cs")]
    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Reverse(T[])",
        DifferentialCase = "language:m15-collections/M15CollectionOverloads.cs")]
    public static object? Reverse(object? source)
        => RuntimeModule.CreateReverseQuery(source);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::OrderBy(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>)",
        DifferentialCase = "language:linq/LinqOrderBy.cs")]
    public static object? OrderBy(object? source, object? keySelector)
        => RuntimeModule.CreateOrderByQuery(source, keySelector, null, false);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::OrderByDescending(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>)",
        DifferentialCase = "language:linq/LinqOrderBy.cs")]
    public static object? OrderByDescending(object? source, object? keySelector)
        => RuntimeModule.CreateOrderByQuery(source, keySelector, null, true);

    [Jazor(Op.Import, "generic<2> System.Collections.Generic.IEnumerable<System.Linq.IGrouping<TKey, T>> System.Linq.Enumerable::GroupBy(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>)", PassKeyType = "TKey",
        DifferentialCase = "language:linq/LinqGroupBy.cs")]
    public static object? GroupBy(object? source, object? keySelector, string tag)
        => RuntimeModule.CreateGroupByQuery(source, keySelector, JsRuntime.Undefined(), tag);

    [Jazor(Op.Import, "generic<3> System.Collections.Generic.IEnumerable<System.Linq.IGrouping<TKey, TElement>> System.Linq.Enumerable::GroupBy(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>, System.Func<T, TElement>)", PassKeyType = "TKey",
        DifferentialCase = "language:m15-collections/M15GroupProjection.cs")]
    public static object? GroupByProjected(object? source, object? keySelector, object? elementSelector, string tag)
        => RuntimeModule.CreateGroupByQuery(source, keySelector, elementSelector, tag);

    [Jazor(Op.Import, "instance TKey System.Linq.IGrouping<TKey, TElement>::get_Key()",
        DifferentialCase = "language:linq/LinqGroupBy.cs")]
    public static object? GetGroupingKey(object? group)
        => RuntimeModule.GetGroupingKey(group);

    [Jazor(Op.Import, "generic<2> TAccumulate System.Linq.Enumerable::Aggregate(System.Collections.Generic.IEnumerable<T>, TAccumulate, System.Func<TAccumulate, T, TAccumulate>)",
        DifferentialCase = "language:audit/linq/Aggregate.cs")]
    public static object? Aggregate(object? source, object? seed, object? func)
        => RuntimeModule.AggregateSequence(source, seed, func);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::FirstOrDefault(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>, T)",
        DifferentialCase = "language:audit/linq/FirstDefault.cs")]
    public static object? FirstOrDefault(object? source, object? predicate, object? defaultValue)
        => RuntimeModule.FirstMatching(source, predicate, defaultValue);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::Last(System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = "language:m15-collections/M15CollectionOverloads.cs")]
    public static object? Last(object? source)
        => RuntimeModule.LastElement(source);

    [Jazor(Op.Import, "generic<3> System.Collections.Generic.Dictionary<TKey, TElement> System.Linq.Enumerable::ToDictionary(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>, System.Func<T, TElement>)", PassKeyType = "TKey",
        DifferentialCase = "language:audit/linq/ToDictionary.cs")]
    public static object? ToDictionary(object? source, object? keySelector, object? elementSelector, string tag)
        => RuntimeModule.ToDictionary(source, keySelector, elementSelector, tag);

    [Jazor(Op.Import, "generic<2> System.Collections.Generic.IEnumerable<TResult> System.Linq.Enumerable::SelectMany(System.Collections.Generic.IEnumerable<T>, System.Func<T, System.Collections.Generic.IEnumerable<TResult>>)",
        DifferentialCase = "language:audit/linq/SelectMany.cs")]
    public static object? SelectMany(object? source, object? selector)
        => RuntimeModule.SelectMany(source, selector);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::ThenBy(System.Linq.IOrderedEnumerable<T>, System.Func<T, TKey>)",
        DifferentialCase = "language:audit/linq/ThenBy.cs")]
    public static object? ThenBy(object? source, object? keySelector)
        => RuntimeModule.ThenBy(source, keySelector, null, false);

    [Jazor(Op.Import, "generic<2> System.Linq.IOrderedEnumerable<T> System.Linq.Enumerable::ThenByDescending(System.Linq.IOrderedEnumerable<T>, System.Func<T, TKey>)",
        DifferentialCase = "language:audit/linq/ThenBy.cs")]
    public static object? ThenByDescending(object? source, object? keySelector)
        => RuntimeModule.ThenBy(source, keySelector, null, true);
}
