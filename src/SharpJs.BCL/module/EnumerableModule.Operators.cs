using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class EnumerableModule
{
    internal static void RequireSequence(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
    }

    private const string SingleCase = "language:linq/QuerySingle.cs";

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::Single(System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = SingleCase)]
    public static object? Single(object? source) => ReadSingle(source, JsRuntime.Undefined(), false, null);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::Single(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        DifferentialCase = SingleCase)]
    public static object? SinglePredicate(object? source, IInvocationCallback? predicate) =>
        ReadSingle(source, predicate, false, null);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::SingleOrDefault(System.Collections.Generic.IEnumerable<T>)",
        Context = ImportContext.ResultDefault, DifferentialCase = SingleCase)]
    public static object? SingleOrDefault(object? source, object? missing, int copy) =>
        ReadSingle(source, JsRuntime.Undefined(), true, missing);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::SingleOrDefault(System.Collections.Generic.IEnumerable<T>, T)",
        DifferentialCase = SingleCase)]
    public static object? SingleOrFallback(object? source, object? fallback) =>
        ReadSingle(source, JsRuntime.Undefined(), true, fallback);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::SingleOrDefault(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        Context = ImportContext.ResultDefault, DifferentialCase = SingleCase)]
    public static object? SingleOrDefaultPredicate(object? source, IInvocationCallback? predicate, object? missing, int copy) =>
        ReadSingle(source, predicate, true, missing);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::SingleOrDefault(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>, T)",
        DifferentialCase = SingleCase)]
    public static object? SingleOrFallbackPredicate(object? source, IInvocationCallback? predicate, object? fallback) =>
        ReadSingle(source, predicate, true, fallback);

    /// <summary>首个命中可能就是 null。只在确实没有命中时返回调用方提供的默认值。</summary>
    private static object? ReadSingle(object? source, object? predicate, bool allowMissing, object? missing)
    {
        RequireSequence(source);
        if (JsRuntime.StrictEquals(predicate, null)) throw new ArgumentNullException("predicate");
        var filtered = JsRuntime.IsNotNullish(predicate);
        var cursor = CollectionModule.GetIterator(source);
        try
        {
            var found = false;
            object? result = null;
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) break;
                // 无谓词时第二次 MoveNext 成功就必须抛出，不能再读取可能有副作用的 Current。
                if (found && !filtered) throw new InvalidOperationException(FrameworkResources.MoreThanOneElement);
                var item = JsRuntime.Get(step, "value");
                if (filtered && !JsRuntime.Truthy(JsRuntime.Invoke1(predicate, RuntimeModule.ValueArgument(item)))) continue;
                if (found) throw new InvalidOperationException(FrameworkResources.MoreThanOneMatch);
                found = true;
                result = RuntimeModule.ValueArgument(item);
            }
            if (found) return result;
            if (allowMissing) return missing;
            throw new InvalidOperationException(filtered ? FrameworkResources.NoMatch : FrameworkResources.NoElements);
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [Jazor(Op.Import, "generic<1> bool System.Linq.Enumerable::Any(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        DifferentialCase = "language:linq/LinqAny.cs")]
    public static bool AnyPredicate(object? source, IInvocationCallback? predicate)
    {
        RequireSequence(source);
        // 只有省略谓词的重载传入 undefined。显式 null 在开始枚举前抛出。
        if (JsRuntime.StrictEquals(predicate, null)) throw new ArgumentNullException("predicate");
        var cursor = CollectionModule.GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return false;
                if (JsRuntime.IsNullish(predicate) ||
                    JsRuntime.Truthy(JsRuntime.Invoke1(predicate, RuntimeModule.ValueArgument(JsRuntime.Get(step, "value"))))) return true;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [Jazor(Op.Import, "generic<2> TAccumulate System.Linq.Enumerable::Aggregate(System.Collections.Generic.IEnumerable<T>, TAccumulate, System.Func<TAccumulate, T, TAccumulate>)",
        DifferentialCase = "language:audit/linq/Aggregate.cs")]
    public static object? Aggregate(object? source, object? seed, IInvocationCallback? combine)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(combine)) throw new ArgumentNullException("func");
        var cursor = CollectionModule.GetIterator(source);
        try
        {
            var result = seed;
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return result;
                result = JsRuntime.Invoke2(combine, RuntimeModule.ValueArgument(result), RuntimeModule.ValueArgument(JsRuntime.Get(step, "value")));
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::FirstOrDefault(System.Collections.Generic.IEnumerable<T>)",
        Context = ImportContext.ResultDefault, DifferentialCase = "CollectionFactories.First")]
    public static object? FirstDefault(object? source, object? missing, int copy) =>
        ElementAtPosition(source, 0, true, missing);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::FirstOrDefault(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        Context = ImportContext.ResultDefault, DifferentialCase = "CollectionFactories.First")]
    public static object? FirstMatching(object? source, IInvocationCallback? predicate, object? missing, int copy) =>
        FirstOrDefault(source, predicate, missing);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::FirstOrDefault(System.Collections.Generic.IEnumerable<T>, T)",
        DifferentialCase = IndexedCase)]
    public static object? FirstOrFallback(object? source, object? fallback) =>
        ElementAtPosition(source, 0, true, fallback);

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::FirstOrDefault(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>, T)",
        DifferentialCase = "language:audit/linq/FirstDefault.cs")]
    public static object? FirstOrDefault(object? source, IInvocationCallback? predicate, object? fallback)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(predicate)) throw new ArgumentNullException("predicate");
        var cursor = CollectionModule.GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return fallback;
                var item = JsRuntime.Get(step, "value");
                if (JsRuntime.Truthy(JsRuntime.Invoke1(predicate, RuntimeModule.ValueArgument(item)))) return item;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    /// <summary>正向索引到达目标立即释放上游。显式传入的默认值只在越界时使用，合法的 null 需原样返回。</summary>
    private static object? ElementAtPosition(object? source, int index, bool allowMissing, object? missing)
    {
        RequireSequence(source);
        var items = CollectionModule.UnwrapCollectionView(source);
        if (CollectionModule.IsSequenceCarrier(items))
        {
            if (index >= 0 && index < JsRuntime.Length(items)) return CollectionModule.CarrierGetItem(items, index);
        }
        else if (index >= 0)
        {
            var cursor = CollectionModule.GetIterator(source);
            try
            {
                while (true)
                {
                    var step = JsRuntime.Next(cursor);
                    if (JsRuntime.GetBoolean(step, "done")) break;
                    if (index-- == 0) return RuntimeModule.ValueArgument(JsRuntime.Get(step, "value"));
                }
            }
            finally { JsRuntime.CloseIterator(cursor); }
        }
        if (allowMissing) return missing;
        throw new ArgumentOutOfRangeException("index");
    }

    /// <summary>未知长度的序列只保存距末尾指定距离的元素。大索引配短序列时按实际读到的长度分配。</summary>
    private static object? ElementAtOffset(object? source, object? index, bool allowMissing, object? missing)
    {
        RequireSequence(source);
        int offset = IndexModule.Value(index);
        if (!IndexModule.IsFromEnd(index)) return ElementAtPosition(source, offset, allowMissing, missing);
        var items = CollectionModule.UnwrapView(source);
        if (CollectionModule.IsSequenceCarrier(items) || CollectionModule.IsDictionaryCarrier(items) || CollectionModule.IsSetCarrier(items))
            return ElementAtPosition(source, CollectionModule.CarrierCount(items) - offset, allowMissing, missing);
        if (offset > 0)
        {
            var tail = ReadTail(source, offset, out _, out int at);
            if (JsRuntime.Length(tail) == offset) return JsRuntime.GetIndex(tail, at);
        }
        if (allowMissing) return missing;
        throw new ArgumentOutOfRangeException("index");
    }

    [Jazor(Op.Import, "generic<1> T System.Linq.Enumerable::Last(System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = "language:m15-collections/M15CollectionOverloads.cs")]
    public static object? Last(object? source)
    {
        RequireSequence(source);
        var cursor = CollectionModule.GetIterator(source);
        try
        {
            var step = JsRuntime.Next(cursor);
            if (JsRuntime.GetBoolean(step, "done")) throw new InvalidOperationException(FrameworkResources.NoElements);
            while (true)
            {
                var item = JsRuntime.Get(step, "value");
                step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return item;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    internal const string NestedQuery = "selectMany";

    [Jazor(Op.Import, "generic<2> System.Collections.Generic.IEnumerable<TResult> System.Linq.Enumerable::SelectMany(System.Collections.Generic.IEnumerable<T>, System.Func<T, System.Collections.Generic.IEnumerable<TResult>>)",
        DifferentialCase = "language:audit/linq/SelectMany.cs")]
    public static object SelectMany(object? source, IInvocationCallback? selector)
        => CreateMany(source, selector, JsRuntime.Undefined());

    [Jazor(Op.Import, "generic<3> System.Collections.Generic.IEnumerable<TResult> System.Linq.Enumerable::SelectMany(System.Collections.Generic.IEnumerable<T>, System.Func<T, System.Collections.Generic.IEnumerable<TCollection>>, System.Func<T, TCollection, TResult>)",
        DifferentialCase = PairCase)]
    public static object SelectManyProjected(object? source, IInvocationCallback? collectionSelector, IInvocationCallback? resultSelector)
        => CreateMany(source, collectionSelector, resultSelector);

    private static unsafe object CreateMany(object? source, object? selector, object? resultSelector)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(selector))
            throw new ArgumentNullException(JsRuntime.StrictEquals(resultSelector, JsRuntime.Undefined()) ? "selector" : "collectionSelector");
        if (JsRuntime.StrictEquals(resultSelector, null)) throw new ArgumentNullException("resultSelector");
        var query = CreateQuery(source, JsRuntime.Function(&NextMany));
        if (JsRuntime.IsNullish(resultSelector)) CollectionModule.RegisterCarrier(query, NestedQuery);
        JsRuntime.Set(query, "$selector", selector);
        JsRuntime.Set(query, "$result", resultSelector);
        return query;
    }

    private static object? NextMany(object? cursor)
    {
        var query = JsRuntime.Get(cursor, "query");
        var outer = QuerySource(cursor);
        while (true)
        {
            var child = JsRuntime.Get(cursor, "$child");
            if (JsRuntime.IsNotNullish(child))
            {
                var item = JsRuntime.Next(child);
                if (!JsRuntime.GetBoolean(item, "done"))
                {
                    var result = JsRuntime.Get(query, "$result");
                    if (JsRuntime.IsNullish(result)) return item;
                    return CursorResult(false, JsRuntime.Invoke2(result, RuntimeModule.ValueArgument(JsRuntime.Get(cursor, "$outer")),
                        RuntimeModule.ValueArgument(JsRuntime.Get(item, "value"))));
                }
                JsRuntime.Set(cursor, "$child", null);
                JsRuntime.CloseIterator(child);
            }
            var step = JsRuntime.Next(outer);
            if (JsRuntime.GetBoolean(step, "done")) return null;
            var value = JsRuntime.Get(step, "value");
            if (JsRuntime.IsNotNullish(JsRuntime.Get(query, "$result")))
                JsRuntime.Set(cursor, "$outer", RuntimeModule.ValueArgument(value));
            var selected = JsRuntime.Invoke1(JsRuntime.Get(query, "$selector"), RuntimeModule.ValueArgument(value));
            JsRuntime.Set(cursor, "$child", CollectionModule.GetIterator(selected));
        }
    }

    private static unsafe object CreateOrderByQuery(object? source, object? selector, object? comparer, bool descending,
        string tag, string? elementSlot, string? compareSlot)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(selector)) throw new ArgumentNullException("keySelector");
        var query = BufferedQuery(source, JsRuntime.Function(&OrderedValues));
        JsRuntime.Set(query, "$selector", selector);
        JsRuntime.Set(query, "$comparer", comparer);
        // 每层选择器的结果类型可以不同。保留该层的槽，在延迟枚举时调用对应的显式接口实现。
        JsRuntime.Set(query, "$keyType", tag);
        JsRuntime.Set(query, "$elementSlot", elementSlot);
        JsRuntime.Set(query, "$compareSlot", compareSlot);
        JsRuntime.SetBoolean(query, "$descending", descending);
        return query;
    }

    private static object? AppendOrdering(object? previous, object? selector, object? comparer, bool descending,
        string tag, string? elementSlot, string? compareSlot)
    {
        RequireSequence(previous);
        if (JsRuntime.IsNullish(selector)) throw new ArgumentNullException("keySelector");
        var query = CreateOrderByQuery(JsRuntime.Get(previous, "$source"), selector, comparer, descending, tag, elementSlot, compareSlot);
        JsRuntime.Set(query, "$previous", previous);
        return query;
    }

    // Materialize all keys once, in selector order. The original index breaks
    // ties without re-invoking a selector or mutating a shared parent query.
    private static object? OrderedValues(object? query)
    {
        // 读完并释放源之后再按层计算排序键，选择器不能改变缓冲区中的值类型。
        var values = ReadValues(JsRuntime.Get(query, "$source"));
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
                JsRuntime.SetIndex(column, j, JsRuntime.Invoke1(selector, RuntimeModule.ValueArgument(item)));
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
            int order = CollectionModule.Compare(JsRuntime.Get(level, "$comparer"),
                JsRuntime.GetIndex(column, left), JsRuntime.GetIndex(column, right),
                JsRuntime.GetText(level, "$keyType"), JsRuntime.GetText(level, "$elementSlot"), JsRuntime.GetText(level, "$compareSlot"));
            if (order != 0) return JsRuntime.GetBoolean(level, "$descending") ? order > 0 : order < 0;
        }
        return false;
    }
}
