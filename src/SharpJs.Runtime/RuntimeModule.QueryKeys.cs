using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>LINQ 的查找、去重、分组和建表共用集合的闭合键语义，分别维护各自的求值顺序。</summary>
public static partial class RuntimeModule
{
    /// <summary>只有未指定比较器的重载可以直接复用集合的 Contains。</summary>
    public static bool ContainsEnumerableValue(object? source, object? item, string tag)
    {
        RequireSequence(source);
        if (IsSequenceCarrier(source) || IsCollectionView(source) || IsSetCarrier(source) ||
            IsDictionaryCarrier(source) || IsDictionaryView(source))
            return InterfaceCollectionContains(source, item, tag);
        return ContainsWithComparer(source, item, null, tag, null);
    }

    /// <summary>显式传入 null 时逐项按 T 比较。即使源是使用其他比较器的集合也不会求散列。</summary>
    public static bool ContainsWithComparer(object? source, object? item, object? comparer, string tag, string? equals)
    {
        RequireSequence(source);
        var cursor = GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return false;
                var value = JsRuntime.Get(step, "value");
                if (MatchesElement(value, item, tag, comparer, equals)) return true;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    public static unsafe object CreateDistinctQuery(object? source, string tag, object? comparer, string? equals, string? hash)
    {
        RequireSequence(source);
        var query = CreateQuery(source, JsRuntime.Function(&NextDistinct));
        JsRuntime.Set(query, "$keyType", tag);
        AttachKeyComparer(query, comparer, equals, hash);
        return query;
    }

    private static object QueryIndex(object? query)
    {
        var index = JsRuntime.NewObject();
        JsRuntime.Set(index, "$keyPolicy", query);
        return index;
    }

    private static object? NextDistinct(object? cursor)
    {
        var query = JsRuntime.Get(cursor, "query");
        var index = JsRuntime.Get(cursor, "$buffer");
        if (JsRuntime.IsNullish(index))
        {
            index = QueryIndex(query);
            JsRuntime.Set(cursor, "$buffer", index);
        }
        var inner = QuerySource(cursor);
        var tag = JsRuntime.GetText(query, "$keyType");
        while (true)
        {
            var step = JsRuntime.Next(inner);
            if (JsRuntime.GetBoolean(step, "done")) return null;
            var value = ValueArgument(JsRuntime.Get(step, "value"));
            if (KeySlot(index, value, tag, true, false) < 0) return CursorResult(false, value);
        }
    }

    // 省略元素选择器由声明显式传入 undefined。显式传入 null 必须在打开源之前报错。
    private static void RequireSelectors(object? source, object? keySelector, object? elementSelector)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(keySelector)) throw new ArgumentNullException("keySelector");
        if (JsRuntime.StrictEquals(elementSelector, null)) throw new ArgumentNullException("elementSelector");
    }

    public static unsafe object CreateGroupByQuery(object? source, object? keySelector, object? elementSelector,
        string tag, object? comparer, string? equals, string? hash)
    {
        RequireSelectors(source, keySelector, elementSelector);
        var query = BufferedQuery(source, JsRuntime.Function(&ReadGroups));
        JsRuntime.Set(query, "$selector", keySelector);
        JsRuntime.Set(query, "$elementSelector", elementSelector);
        JsRuntime.Set(query, "$keyType", tag);
        JsRuntime.SetBoolean(query, "$nonNegativeHash", true);
        AttachKeyComparer(query, comparer, equals, hash);
        return query;
    }

    // 每一步先取键、定位组，再投影元素。选择器异常应立即终止上游。
    private static unsafe object? ReadGroups(object? query)
    {
        var keySelector = JsRuntime.Get(query, "$selector");
        var elementSelector = JsRuntime.Get(query, "$elementSelector");
        var tag = JsRuntime.GetText(query, "$keyType");
        var index = QueryIndex(query);
        var groups = JsRuntime.NewArray();
        var inner = GetIterator(JsRuntime.Get(query, "$source"));
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(inner);
                if (JsRuntime.GetBoolean(step, "done")) return groups;
                var value = ValueArgument(JsRuntime.Get(step, "value"));
                var key = JsRuntime.Invoke1(keySelector, ValueArgument(value));
                var at = KeySlot(index, key, tag, true, false);
                if (at < 0)
                {
                    at = ~at;
                    var group = JsRuntime.NewObject();
                    JsRuntime.Set(group, "$key", key);
                    JsRuntime.Set(group, "$items", JsRuntime.NewArray());
                    JsRuntime.SetIterator(group, JsRuntime.BindReceiver(JsRuntime.Function(&OpenViewCursor), group));
                    JsRuntime.SetIndex(groups, at, group);
                }
                var element = JsRuntime.IsNotNullish(elementSelector) ? JsRuntime.Invoke1(elementSelector, value) : value;
                JsRuntime.Push(JsRuntime.Get(JsRuntime.GetIndex(groups, at), "$items"), element);
            }
        }
        finally { JsRuntime.CloseIterator(inner); }
    }

    public static object? GetGroupingKey(object? group) => JsRuntime.Get(EnsureNotNull(group), "$key");

    /// <summary>字典先算出两个实参再插入。即使键重复或为 null，也要执行本次元素选择器。</summary>
    public static object ToDictionary(object? source, object? keySelector, object? elementSelector,
        object? comparer, string types, object? box, string tag, string? equals, string? hash)
    {
        RequireSelectors(source, keySelector, elementSelector);
        var map = CreateKeyCollection(true, types, box);
        AttachKeyComparer(map, comparer, equals, hash);
        var cursor = GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return map;
                var item = ValueArgument(JsRuntime.Get(step, "value"));
                var key = JsRuntime.Invoke1(keySelector, ValueArgument(item));
                var value = JsRuntime.IsNotNullish(elementSelector) ? JsRuntime.Invoke1(elementSelector, item) : item;
                DictionaryAddValue(map, key, value, tag);
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    public static object ToHashSet(object? source, object? comparer, string types, object? box,
        string tag, string? equals, string? hash, string? defaults)
    {
        RequireSequence(source);
        var set = CreateKeyCollection(false, types, box);
        AttachKeyComparer(set, comparer, equals, hash);
        return PopulateSet(set, source, tag, defaults);
    }
}
