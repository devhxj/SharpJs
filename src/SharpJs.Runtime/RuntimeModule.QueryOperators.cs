using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    private static void RequireSequence(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
    }

    [RuntimeIntrinsic(RuntimeOp.EnumerableAggregate, CilCall = "generic<2> !!1 System.Linq.Enumerable::Aggregate(System.Collections.Generic.IEnumerable<!!0>, !!1, System.Func<!!1, !!0, !!1>)")]
    public static object? AggregateSequence(object? source, object? seed, object? combine)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(combine)) throw new ArgumentNullException("func");
        var cursor = GetIterator(source);
        try
        {
            var result = seed;
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return result;
                result = Invoke2(combine, null, result, JsRuntime.Get(step, "value"));
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [RuntimeIntrinsic(RuntimeOp.EnumerableFirstDefault, CilCall = "generic<1> !!0 System.Linq.Enumerable::FirstOrDefault(System.Collections.Generic.IEnumerable<!!0>, System.Func<!!0, bool>, !!0)")]
    public static object? FirstMatching(object? source, object? predicate, object? fallback)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(predicate)) throw new ArgumentNullException("predicate");
        var cursor = GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return fallback;
                var item = JsRuntime.Get(step, "value");
                if (JsRuntime.Truthy(JsRuntime.Invoke1(predicate, item))) return item;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [RuntimeIntrinsic(RuntimeOp.EnumerableLast, CilCall = "generic<1> !!0 System.Linq.Enumerable::Last(System.Collections.Generic.IEnumerable<!!0>)")]
    public static object? LastElement(object? source)
    {
        RequireSequence(source);
        var cursor = GetIterator(source);
        try
        {
            var step = JsRuntime.Next(cursor);
            if (JsRuntime.GetBoolean(step, "done")) throw new InvalidOperationException("Sequence contains no elements");
            while (true)
            {
                var item = JsRuntime.Get(step, "value");
                step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return item;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [RuntimeIntrinsic(RuntimeOp.EnumerableToDictionary, CilCall = "generic<3> System.Collections.Generic.Dictionary<!!1, !!2> System.Linq.Enumerable::ToDictionary(System.Collections.Generic.IEnumerable<!!0>, System.Func<!!0, !!1>, System.Func<!!0, !!2>)")]
    public static object? ToDictionary(object? source, object? keySelector, object? elementSelector)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(keySelector)) throw new ArgumentNullException("keySelector");
        if (JsRuntime.IsNullish(elementSelector)) throw new ArgumentNullException("elementSelector");
        var map = CreateDictionary(null);
        var cursor = GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return map;
                var item = JsRuntime.Get(step, "value");
                var key = JsRuntime.Invoke1(keySelector, item);
                DictionaryAddValue(map, key, JsRuntime.Invoke1(elementSelector, item));
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [RuntimeIntrinsic(RuntimeOp.EnumerableSelectMany, CilCall = "generic<2> System.Collections.Generic.IEnumerable<!!1> System.Linq.Enumerable::SelectMany(System.Collections.Generic.IEnumerable<!!0>, System.Func<!!0, System.Collections.Generic.IEnumerable<!!1>>)")]
    public static object? SelectMany(object? source, object? selector)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(selector)) throw new ArgumentNullException("selector");
        return CreateCollectionQuery(source, selector, null, null, QuerySelectMany, 0, false);
    }

    private static object? NextMany(object? cursor, object? query)
    {
        var outer = JsRuntime.Get(cursor, "inner");
        while (JsRuntime.IsNotNullish(outer))
        {
            var child = JsRuntime.Get(cursor, "$child");
            if (JsRuntime.IsNotNullish(child))
            {
                var item = JsRuntime.Next(child);
                if (!JsRuntime.GetBoolean(item, "done")) return item;
                JsRuntime.Set(cursor, "$child", null);
                JsRuntime.CloseIterator(child);
            }
            var step = JsRuntime.Next(outer);
            if (JsRuntime.GetBoolean(step, "done")) break;
            var selected = JsRuntime.Invoke1(JsRuntime.Get(query, "$selector"), JsRuntime.Get(step, "value"));
            JsRuntime.Set(cursor, "$child", GetIterator(selected));
        }
        return CloseQueryCursor(cursor);
    }

    [RuntimeIntrinsic(RuntimeOp.EnumerableThenBy, Defaults = new object?[] { null, false },
        CilCall = "generic<2> System.Linq.IOrderedEnumerable<!!0> System.Linq.Enumerable::ThenBy(System.Linq.IOrderedEnumerable<!!0>, System.Func<!!0, !!1>)")]
    [RuntimeIntrinsic(RuntimeOp.EnumerableThenBy, Defaults = new object?[] { null, true },
        CilCall = "generic<2> System.Linq.IOrderedEnumerable<!!0> System.Linq.Enumerable::ThenByDescending(System.Linq.IOrderedEnumerable<!!0>, System.Func<!!0, !!1>)")]
    public static object? ThenBy(object? previous, object? selector, object? comparer, bool descending)
    {
        RequireSequence(previous);
        if (JsRuntime.IsNullish(selector)) throw new ArgumentNullException("keySelector");
        var query = CreateOrderByQuery(JsRuntime.Get(previous, "$source"), selector, comparer, descending);
        JsRuntime.Set(query, "$previous", previous);
        return query;
    }

    // Materialize all keys once, in selector order. The original index breaks
    // ties without re-invoking a selector or mutating a shared parent query.
    private static object? OrderedValues(object? query, object? values)
    {
        var levels = JsRuntime.NewArray();
        var keys = JsRuntime.NewArray();
        int count = JsRuntime.Length(values);
        for (var level = query; JsRuntime.IsNotNullish(level); level = JsRuntime.Get(level, "$previous"))
            JsRuntime.SetIndex(levels, JsRuntime.Length(levels), level);
        for (int i = JsRuntime.Length(levels) - 1; i >= 0; --i)
        {
            var selector = JsRuntime.Get(JsRuntime.GetIndex(levels, i), "$selector");
            var column = JsRuntime.NewArray();
            for (int j = 0; j < count; ++j)
            {
                var item = JsRuntime.GetIndex(values, j);
                JsRuntime.SetIndex(column, j, JsRuntime.IsNullish(selector) ? item : JsRuntime.Invoke1(selector, item));
            }
            JsRuntime.SetIndex(keys, i, column);
        }
        var indices = JsRuntime.NewArray();
        for (int i = 0; i < count; ++i)
        {
            int j = i;
            while (j > 0)
            {
                int other = JsRuntime.IntegerValue(JsRuntime.GetIndex(indices, j - 1));
                if (!ComesBefore(levels, keys, i, other)) break;
                JsRuntime.SetIndexInt32(indices, j, other);
                --j;
            }
            JsRuntime.SetIndexInt32(indices, j, i);
        }
        var output = JsRuntime.NewArray();
        for (int i = 0; i < count; ++i)
            JsRuntime.SetIndex(output, i, JsRuntime.GetIndex(values, JsRuntime.IntegerValue(JsRuntime.GetIndex(indices, i))));
        return output;
    }

    private static bool ComesBefore(object? levels, object? keys, int left, int right)
    {
        for (int i = JsRuntime.Length(levels) - 1; i >= 0; --i)
        {
            var level = JsRuntime.GetIndex(levels, i);
            var column = JsRuntime.GetIndex(keys, i);
            int order = Compare(JsRuntime.Get(level, "$comparer"), JsRuntime.GetIndex(column, left), JsRuntime.GetIndex(column, right));
            if (order != 0) return JsRuntime.GetBoolean(level, "$descending") ? order > 0 : order < 0;
        }
        return false;
    }
}
