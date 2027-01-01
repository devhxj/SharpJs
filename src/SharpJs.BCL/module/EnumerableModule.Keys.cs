using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>LINQ 的查找、去重、分组和建表共用集合的闭合键语义，分别维护各自的求值顺序。</summary>
internal static partial class EnumerableModule
{
    /// <summary>只有未指定比较器的重载可以直接复用集合的 Contains。</summary>
    [Jazor(Op.Import, "generic<1> bool System.Linq.Enumerable::Contains(System.Collections.Generic.IEnumerable<T>, T)",
        ComparisonType = "T", Compare = ComparisonUse.ArrayKey,
        DifferentialCase = "language:linq/LINQContains.cs")]
    public static bool Contains(object? source, object? item, string tag)
    {
        RequireSequence(source);
        if (CollectionModule.IsSequenceCarrier(source) || CollectionModule.IsCollectionView(source) || CollectionModule.IsSetCarrier(source) ||
            CollectionModule.IsDictionaryCarrier(source) || CollectionModule.IsDictionaryView(source))
            return CollectionModule.InterfaceCollectionContains(source, item, tag);
        return ContainsWithComparer(source, item, null, tag, null);
    }

    /// <summary>显式传入 null 时逐项按 T 比较。即使源是使用其他比较器的集合也不会求散列。</summary>
    [Jazor(Op.Import, "generic<1> bool System.Linq.Enumerable::Contains(System.Collections.Generic.IEnumerable<T>, T, System.Collections.Generic.IEqualityComparer<T>)",
        ComparisonType = "T", Compare = ComparisonUse.Equality, Comparer = ComparerUse.Slots, DifferentialCase = ComparerCase)]
    public static bool ContainsWithComparer(object? source, object? item, object? comparer, string tag, string? equals)
    {
        RequireSequence(source);
        var cursor = CollectionModule.GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return false;
                var value = JsRuntime.Get(step, "value");
                if (EqualityComparerT1Module.MatchesElement(value, item, tag, comparer, equals)) return true;
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    private static unsafe object CreateDistinctQuery(object? source, string tag, object? comparer, string? equals, string? hash)
    {
        RequireSequence(source);
        var query = CreateQuery(source, JsRuntime.Function(&NextDistinct));
        JsRuntime.Set(query, "$keyType", tag);
        KeyCollectionModule.AttachKeyComparer(query, comparer, equals, hash);
        return query;
    }

    private static object QueryIndex(object? query)
    {
        var index = JsRuntime.NewObject();
        if (MetadataModule.Read(query).KeyComparison is { } policy) MetadataModule.Define(index).KeyComparison = policy;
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
            var value = RuntimeModule.ValueArgument(JsRuntime.Get(step, "value"));
            if (KeyCollectionModule.KeySlot(index, value, tag, true, false) < 0) return CursorResult(false, value);
        }
    }

    // 省略元素选择器由声明显式传入 undefined。显式传入 null 必须在打开源之前报错。
    private static void RequireSelectors(object? source, object? keySelector, object? elementSelector)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(keySelector)) throw new ArgumentNullException("keySelector");
        if (JsRuntime.StrictEquals(elementSelector, null)) throw new ArgumentNullException("elementSelector");
    }

    private static unsafe object CreateGroupByQuery(object? source, object? keySelector, object? elementSelector,
        string tag, object? comparer, string? equals, string? hash)
    {
        RequireSelectors(source, keySelector, elementSelector);
        var query = BufferedQuery(source, JsRuntime.Function(&ReadGroups));
        JsRuntime.Set(query, "$selector", keySelector);
        JsRuntime.Set(query, "$elementSelector", elementSelector);
        JsRuntime.Set(query, "$keyType", tag);
        KeyCollectionModule.AttachKeyComparer(query, comparer, equals, hash, nonNegativeHash: true);
        return query;
    }

    // 每一步先取键、定位组，再投影元素。选择器异常应立即终止上游。
    private static object? ReadGroups(object? query) =>
        BuildGroups(query, JsRuntime.Get(query, "$source"), QueryIndex(query), false);

    /// <summary>GroupBy 保留空键。Join 和 GroupJoin 共用按内序列建立的索引，跳过空键。</summary>
    private static object? BuildGroups(object? query, object? source, object index, bool excludeNull)
    {
        var keySelector = JsRuntime.Get(query, "$selector");
        var elementSelector = JsRuntime.Get(query, "$elementSelector");
        var tag = JsRuntime.GetText(query, "$keyType");
        var groups = JsRuntime.NewArray();
        var inner = CollectionModule.GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(inner);
                if (JsRuntime.GetBoolean(step, "done")) return groups;
                var value = RuntimeModule.ValueArgument(JsRuntime.Get(step, "value"));
                var key = JsRuntime.Invoke1(keySelector, RuntimeModule.ValueArgument(value));
                if (excludeNull && JsRuntime.IsNullish(key)) continue;
                var at = KeyCollectionModule.KeySlot(index, key, tag, true, false);
                if (at < 0)
                {
                    at = ~at;
                    var group = JsRuntime.NewObject();
                    JsRuntime.Set(group, "$key", key);
                    CollectionModule.BindView(group, JsRuntime.NewArray());
                    JsRuntime.SetIndex(groups, at, group);
                }
                var element = JsRuntime.IsNotNullish(elementSelector) ? JsRuntime.Invoke1(elementSelector, value) : value;
                JsRuntime.Push(CollectionModule.ViewSource(JsRuntime.GetIndex(groups, at)), element);
            }
        }
        finally { JsRuntime.CloseIterator(inner); }
    }

    [Jazor(Op.Import, "instance TKey System.Linq.IGrouping<TKey, TElement>::get_Key()",
        DifferentialCase = "language:linq/LinqGroupBy.cs")]
    public static object? GetGroupingKey(object? group) => JsRuntime.Get(RuntimeModule.EnsureNotNull(group), "$key");

    /// <summary>字典先算出两个实参再插入。即使键重复或为 null，也要执行本次元素选择器。</summary>
    [Jazor(Op.Import, "generic<3> System.Collections.Generic.Dictionary<TKey, TElement> System.Linq.Enumerable::ToDictionary(System.Collections.Generic.IEnumerable<T>, System.Func<T, TKey>, System.Func<T, TElement>, System.Collections.Generic.IEqualityComparer<TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Key, Context = ImportContext.Sequence, Comparer = ComparerUse.Slots, DifferentialCase = MaterializeCase)]
    public static object ToDictionaryWithComparer(object? source, IInvocationCallback? keySelector, IInvocationCallback? elementSelector,
        object? comparer, string types, object? box, string tag, string? equals, string? hash)
    {
        RequireSelectors(source, keySelector, elementSelector);
        var map = KeyCollectionModule.CreateKeyCollection(true, types, box);
        KeyCollectionModule.AttachKeyComparer(map, comparer, equals, hash);
        var cursor = CollectionModule.GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return map;
                var item = RuntimeModule.ValueArgument(JsRuntime.Get(step, "value"));
                var key = JsRuntime.Invoke1(keySelector, RuntimeModule.ValueArgument(item));
                var value = JsRuntime.IsNotNullish(elementSelector) ? JsRuntime.Invoke1(elementSelector, item) : item;
                DictionaryT2Module.Add(map, key, value, tag);
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.HashSet<T> System.Linq.Enumerable::ToHashSet(System.Collections.Generic.IEnumerable<T>, System.Collections.Generic.IEqualityComparer<T>)",
        ComparisonType = "T", Compare = ComparisonUse.Key, Context = ImportContext.Sequence, Comparer = ComparerUse.WithDefault, DifferentialCase = MaterializeCase)]
    public static object ToHashSetWithComparer(object? source, object? comparer, string types, object? box,
        string tag, string? equals, string? hash, string? defaults)
    {
        RequireSequence(source);
        var set = KeyCollectionModule.CreateKeyCollection(false, types, box);
        KeyCollectionModule.AttachKeyComparer(set, comparer, equals, hash);
        return KeyCollectionModule.PopulateSet(set, source, tag, defaults);
    }
}
