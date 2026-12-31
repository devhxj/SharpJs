using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class EnumerableModule
{
    private const string JoinCase = "language:linq/QueryJoins.cs";

    [Jazor(Op.Import, "generic<4> System.Collections.Generic.IEnumerable<TResult> System.Linq.Enumerable::Join(System.Collections.Generic.IEnumerable<TOuter>, System.Collections.Generic.IEnumerable<TInner>, System.Func<TOuter, TKey>, System.Func<TInner, TKey>, System.Func<TOuter, TInner, TResult>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Key, DifferentialCase = JoinCase)]
    public static object Join(object? outer, object? inner, IInvocationCallback? outerKey, IInvocationCallback? innerKey, IInvocationCallback? result, string tag)
        => JoinQuery(outer, inner, outerKey, innerKey, result, false, tag, null, null, null);

    [Jazor(Op.Import, "generic<4> System.Collections.Generic.IEnumerable<TResult> System.Linq.Enumerable::GroupJoin(System.Collections.Generic.IEnumerable<TOuter>, System.Collections.Generic.IEnumerable<TInner>, System.Func<TOuter, TKey>, System.Func<TInner, TKey>, System.Func<TOuter, System.Collections.Generic.IEnumerable<TInner>, TResult>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Key, DifferentialCase = JoinCase)]
    public static object GroupJoin(object? outer, object? inner, IInvocationCallback? outerKey, IInvocationCallback? innerKey, IInvocationCallback? result, string tag)
        => JoinQuery(outer, inner, outerKey, innerKey, result, true, tag, null, null, null);

    [Jazor(Op.Import, "generic<4> System.Collections.Generic.IEnumerable<TResult> System.Linq.Enumerable::Join(System.Collections.Generic.IEnumerable<TOuter>, System.Collections.Generic.IEnumerable<TInner>, System.Func<TOuter, TKey>, System.Func<TInner, TKey>, System.Func<TOuter, TInner, TResult>, System.Collections.Generic.IEqualityComparer<TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Key, Comparer = ComparerUse.Slots, DifferentialCase = JoinCase)]
    public static object JoinWithComparer(object? outer, object? inner, IInvocationCallback? outerKey, IInvocationCallback? innerKey,
        IInvocationCallback? result, object? comparer, string tag, string? equals, string? hash)
        => JoinQuery(outer, inner, outerKey, innerKey, result, false, tag, comparer, equals, hash);

    [Jazor(Op.Import, "generic<4> System.Collections.Generic.IEnumerable<TResult> System.Linq.Enumerable::GroupJoin(System.Collections.Generic.IEnumerable<TOuter>, System.Collections.Generic.IEnumerable<TInner>, System.Func<TOuter, TKey>, System.Func<TInner, TKey>, System.Func<TOuter, System.Collections.Generic.IEnumerable<TInner>, TResult>, System.Collections.Generic.IEqualityComparer<TKey>)",
        ComparisonType = "TKey", Compare = ComparisonUse.Key, Comparer = ComparerUse.Slots, DifferentialCase = JoinCase)]
    public static object GroupJoinWithComparer(object? outer, object? inner, IInvocationCallback? outerKey, IInvocationCallback? innerKey,
        IInvocationCallback? result, object? comparer, string tag, string? equals, string? hash)
        => JoinQuery(outer, inner, outerKey, innerKey, result, true, tag, comparer, equals, hash);

    private static unsafe object JoinQuery(object? outer, object? inner, object? outerKey, object? innerKey,
        object? result, bool grouped, string tag, object? comparer, string? equals, string? hash)
    {
        if (JsRuntime.IsNullish(outer)) throw new ArgumentNullException("outer");
        if (JsRuntime.IsNullish(inner)) throw new ArgumentNullException("inner");
        if (JsRuntime.IsNullish(outerKey)) throw new ArgumentNullException("outerKeySelector");
        if (JsRuntime.IsNullish(innerKey)) throw new ArgumentNullException("innerKeySelector");
        if (JsRuntime.IsNullish(result)) throw new ArgumentNullException("resultSelector");
        var query = CreateQuery(outer, JsRuntime.Function(&NextJoin));
        JsRuntime.Set(query, "$second", inner);
        JsRuntime.Set(query, "$outerKey", outerKey);
        JsRuntime.Set(query, "$selector", innerKey);
        JsRuntime.Set(query, "$result", result);
        JsRuntime.Set(query, "$keyType", tag);
        JsRuntime.SetBoolean(query, "$grouped", grouped);
        JsRuntime.SetBoolean(query, "$nonNegativeHash", true);
        KeyCollectionModule.AttachKeyComparer(query, comparer, equals, hash);
        return query;
    }

    /// <summary>先确认外序列非空，再为本次枚举建立内序列索引。每个外项只取一次键。</summary>
    /// <remarks>Join 依次返回同键的内项，GroupJoin 交出可独立重复枚举的组。外层释放后组仍然有效。</remarks>
    private static object? NextJoin(object? cursor)
    {
        var query = JsRuntime.Get(cursor, "query");
        var outer = QuerySource(cursor);
        var result = JsRuntime.Get(query, "$result");
        var grouped = JsRuntime.GetBoolean(query, "$grouped");
        var lookup = JsRuntime.Get(cursor, "$buffer");
        while (true)
        {
            var matches = JsRuntime.Get(cursor, "$matches");
            if (JsRuntime.IsNotNullish(matches))
            {
                int pos = JsRuntime.GetInt32(cursor, "$index");
                if (pos < JsRuntime.Length(matches))
                {
                    JsRuntime.SetInt32(cursor, "$index", pos + 1);
                    return CursorResult(false, JsRuntime.Invoke2(result, RuntimeModule.ValueArgument(JsRuntime.Get(cursor, "$outer")),
                        RuntimeModule.ValueArgument(JsRuntime.GetIndex(matches, pos))));
                }
                JsRuntime.Set(cursor, "$matches", null);
            }
            var step = JsRuntime.Next(outer);
            if (JsRuntime.GetBoolean(step, "done")) return null;
            if (JsRuntime.IsNullish(lookup))
            {
                var index = QueryIndex(query);
                var groups = BuildGroups(query, JsRuntime.Get(query, "$second"), index, true);
                if (!grouped && JsRuntime.Length(groups) == 0) return null;
                JsRuntime.Set(index, "$groups", groups);
                lookup = index;
                JsRuntime.Set(cursor, "$buffer", index);
            }
            var value = RuntimeModule.ValueArgument(JsRuntime.Get(step, "value"));
            var key = JsRuntime.Invoke1(JsRuntime.Get(query, "$outerKey"), RuntimeModule.ValueArgument(value));
            int slot = KeyCollectionModule.KeySlot(lookup, key, JsRuntime.GetText(query, "$keyType"), false, false);
            if (slot < 0 && !grouped) continue;
            var group = slot < 0 ? JsRuntime.NewArray() : JsRuntime.GetIndex(JsRuntime.Get(lookup, "$groups"), slot);
            if (grouped) return CursorResult(false, JsRuntime.Invoke2(result, value, group));
            JsRuntime.Set(cursor, "$outer", value);
            JsRuntime.Set(cursor, "$matches", CollectionModule.ViewSource(group));
            JsRuntime.SetInt32(cursor, "$index", 0);
        }
    }
}
