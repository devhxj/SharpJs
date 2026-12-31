using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class EnumerableModule
{
    private const string PairCase = "language:linq/QueryPairs.cs";

    private static void RequirePair(object? first, object? second)
    {
        if (JsRuntime.IsNullish(first)) throw new ArgumentNullException("first");
        if (JsRuntime.IsNullish(second)) throw new ArgumentNullException("second");
    }

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Concat(System.Collections.Generic.IEnumerable<T>, System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = PairCase)]
    public static unsafe object Concat(object? first, object? second)
    {
        RequirePair(first, second);
        var query = CreateQuery(first, JsRuntime.Function(&NextConcat));
        JsRuntime.Set(query, "$second", second);
        return query;
    }

    /// <summary>只有第一段耗尽且释放成功，才打开第二段。游标始终只拥有一个上游。</summary>
    private static object? NextConcat(object? cursor)
    {
        var inner = QuerySource(cursor);
        var step = JsRuntime.Next(inner);
        if (!JsRuntime.GetBoolean(step, "done")) return step;
        if (JsRuntime.GetBoolean(cursor, "$second")) return null;
        JsRuntime.Set(cursor, "inner", null);
        JsRuntime.CloseIterator(inner);
        var next = CollectionModule.GetIterator(JsRuntime.Get(JsRuntime.Get(cursor, "query"), "$second"));
        JsRuntime.Set(cursor, "inner", next);
        JsRuntime.SetBoolean(cursor, "$second", true);
        step = JsRuntime.Next(next);
        return JsRuntime.GetBoolean(step, "done") ? null : step;
    }

    [Jazor(Op.Import, "generic<3> System.Collections.Generic.IEnumerable<R> System.Linq.Enumerable::Zip(System.Collections.Generic.IEnumerable<TFirst>, System.Collections.Generic.IEnumerable<TSecond>, System.Func<TFirst, TSecond, R>)",
        DifferentialCase = PairCase)]
    public static unsafe object Zip(object? first, object? second, IInvocationCallback? resultSelector)
    {
        RequirePair(first, second);
        if (JsRuntime.IsNullish(resultSelector)) throw new ArgumentNullException("resultSelector");
        var query = CreateQuery(first, JsRuntime.Function(&NextZip));
        JsRuntime.Set(query, "$second", second);
        JsRuntime.Set(query, "$result", resultSelector);
        return query;
    }

    /// <summary>首次推进才取得两个游标，随后每步先读左侧。左侧结束时不再推进右侧。</summary>
    private static object? NextZip(object? cursor)
    {
        var query = JsRuntime.Get(cursor, "query");
        var first = QuerySource(cursor);
        var second = JsRuntime.Get(cursor, "$child");
        if (JsRuntime.IsNullish(second))
        {
            second = CollectionModule.GetIterator(JsRuntime.Get(query, "$second"));
            JsRuntime.Set(cursor, "$child", second);
        }
        var left = JsRuntime.Next(first);
        if (JsRuntime.GetBoolean(left, "done")) return null;
        var right = JsRuntime.Next(second);
        if (JsRuntime.GetBoolean(right, "done")) return null;
        return CursorResult(false, JsRuntime.Invoke2(JsRuntime.Get(query, "$result"),
            RuntimeModule.ValueArgument(JsRuntime.Get(left, "value")), RuntimeModule.ValueArgument(JsRuntime.Get(right, "value"))));
    }
}
