using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    private static void RequireSequence(object? source)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException("source");
    }

    public static bool AnyEnumerable(object? source, object? predicate)
    {
        RequireSequence(source);
        // 只有省略谓词的重载传入 undefined。显式 null 在开始枚举前抛出。
        if (JsRuntime.StrictEquals(predicate, null)) throw new ArgumentNullException("predicate");
        var cursor = GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return false;
                if (JsRuntime.IsNullish(predicate) ||
                    JsRuntime.Truthy(JsRuntime.Invoke1(predicate, ValueArgument(JsRuntime.Get(step, "value"))))) return true;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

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
                result = JsRuntime.Invoke2(combine, ValueArgument(result), ValueArgument(JsRuntime.Get(step, "value")));
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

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
                if (JsRuntime.Truthy(JsRuntime.Invoke1(predicate, ValueArgument(item)))) return item;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    /// <summary>正向索引到达目标立即释放上游。显式传入的默认值只在越界时使用，合法的 null 需原样返回。</summary>
    public static object? ElementAtPosition(object? source, int index, bool allowMissing, object? missing)
    {
        RequireSequence(source);
        var items = UnwrapCollectionView(source);
        if (IsSequenceCarrier(items))
        {
            if (index >= 0 && index < JsRuntime.Length(items)) return CarrierGetItem(items, index);
        }
        else if (index >= 0)
        {
            var cursor = GetIterator(source);
            try
            {
                while (true)
                {
                    var step = JsRuntime.Next(cursor);
                    if (JsRuntime.GetBoolean(step, "done")) break;
                    if (index-- == 0) return ValueArgument(JsRuntime.Get(step, "value"));
                }
            }
            finally { JsRuntime.CloseIterator(cursor); }
        }
        if (allowMissing) return missing;
        throw new ArgumentOutOfRangeException("index");
    }

    /// <summary>未知长度的序列只保存距末尾指定距离的元素。大索引配短序列时按实际读到的长度分配。</summary>
    public static object? ElementAtIndex(object? source, object? index, bool allowMissing, object? missing)
    {
        RequireSequence(source);
        int offset = GetIndexValue(index);
        if (!IsIndexFromEnd(index)) return ElementAtPosition(source, offset, allowMissing, missing);
        var items = UnwrapView(source);
        if (IsSequenceCarrier(items) || IsDictionaryCarrier(items) || IsSetCarrier(items))
            return ElementAtPosition(source, CarrierCount(items) - offset, allowMissing, missing);
        if (offset > 0)
        {
            var cursor = GetIterator(source);
            try
            {
                var tail = JsRuntime.NewArray();
                int at = 0;
                while (true)
                {
                    var step = JsRuntime.Next(cursor);
                    if (JsRuntime.GetBoolean(step, "done")) break;
                    JsRuntime.SetIndex(tail, at, ValueArgument(JsRuntime.Get(step, "value")));
                    if (++at == offset) at = 0;
                }
                if (JsRuntime.Length(tail) == offset) return JsRuntime.GetIndex(tail, at);
            }
            finally { JsRuntime.CloseIterator(cursor); }
        }
        if (allowMissing) return missing;
        throw new ArgumentOutOfRangeException("index");
    }

    public static object? LastElement(object? source)
    {
        RequireSequence(source);
        var cursor = GetIterator(source);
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

    private const string NestedQuery = "selectMany";

    public static unsafe object? SelectMany(object? source, object? selector)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(selector)) throw new ArgumentNullException("selector");
        var query = CreateQuery(source, JsRuntime.Function(&NextMany));
        JsRuntime.SetIdentity(_carriers ??= new WeakMap<object, string>(), query, NestedQuery);
        JsRuntime.Set(query, "$selector", selector);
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
                if (!JsRuntime.GetBoolean(item, "done")) return item;
                JsRuntime.Set(cursor, "$child", null);
                JsRuntime.CloseIterator(child);
            }
            var step = JsRuntime.Next(outer);
            if (JsRuntime.GetBoolean(step, "done")) return null;
            var selected = JsRuntime.Invoke1(JsRuntime.Get(query, "$selector"), ValueArgument(JsRuntime.Get(step, "value")));
            JsRuntime.Set(cursor, "$child", GetIterator(selected));
        }
    }

    public static unsafe object CreateOrderByQuery(object? source, object? selector, object? comparer, bool descending)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(selector)) throw new ArgumentNullException("keySelector");
        var query = BufferedQuery(source, JsRuntime.Function(&OrderedValues));
        JsRuntime.Set(query, "$selector", selector);
        JsRuntime.Set(query, "$comparer", comparer);
        JsRuntime.SetBoolean(query, "$descending", descending);
        return query;
    }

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
                JsRuntime.SetIndex(column, j, JsRuntime.Invoke1(selector, ValueArgument(item)));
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
