using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class EnumerableModule
{
    /// <summary>查询保存源和操作，游标保存进度。方法引用使依赖分析只保留实际用到的算子。</summary>
    /// <remarks>推进函数只返回有效的 IteratorResult。用 null 表示结束，统一由外层关闭游标。
    /// 一次也没推进的查询不应触发源的 GetEnumerator，例如 Take(0) 或取得游标后立即释放。</remarks>
    private static unsafe object CreateQuery(object? source, object advance)
    {
        var query = JsRuntime.NewObject();
        JsRuntime.Set(query, "$source", source);
        JsRuntime.Set(query, "$advance", advance);
        JsRuntime.SetIterator(query, JsRuntime.BindReceiver(JsRuntime.Function(&OpenQueryCursor), query));
        return query;
    }

    private static unsafe object OpenQueryCursor(object? query)
    {
        var cursor = JsRuntime.NewObject();
        JsRuntime.Set(cursor, "query", query);
        JsRuntime.SetInt32(cursor, "$index", 0);
        JsRuntime.Set(cursor, "next", JsRuntime.BindReceiver(JsRuntime.Function(&AdvanceQueryCursor), cursor));
        JsRuntime.Set(cursor, "return", JsRuntime.BindReceiver(JsRuntime.Function(&CloseQueryCursor), cursor));
        return cursor;
    }

    private static object? QuerySource(object? cursor)
    {
        var inner = JsRuntime.Get(cursor, "inner");
        if (JsRuntime.IsNotNullish(inner)) return inner;
        inner = CollectionModule.GetIterator(JsRuntime.Get(JsRuntime.Get(cursor, "query"), "$source"));
        JsRuntime.Set(cursor, "inner", inner);
        return inner;
    }

    private static object? AdvanceQueryCursor(object? cursor)
    {
        var query = JsRuntime.Get(cursor, "query");
        if (JsRuntime.IsNullish(query)) return CursorResult(true, JsRuntime.Undefined());
        try
        {
            var result = JsRuntime.InvokeMethod1(query, "$advance", cursor);
            if (JsRuntime.IsNotNullish(result)) return result;
        }
        catch
        {
            CloseQueryCursor(cursor);
            throw;
        }
        return CloseQueryCursor(cursor);
    }

    private static object? CloseQueryCursor(object? cursor)
    {
        // SelectMany 的 Dispose 依次关闭子游标和上游。前者抛错时，外层仍归本游标所有，
        // 再次 Dispose 才能继续释放。每个 return() 前先摘除对应引用，避免重复执行用户清理。
        JsRuntime.Set(cursor, "query", null);
        JsRuntime.Set(cursor, "$buffer", null);
        var child = JsRuntime.Get(cursor, "$child");
        JsRuntime.Set(cursor, "$child", null);
        if (JsRuntime.IsNotNullish(child)) JsRuntime.CloseIterator(child);
        var inner = JsRuntime.Get(cursor, "inner");
        JsRuntime.Set(cursor, "inner", null);
        if (JsRuntime.IsNotNullish(inner)) JsRuntime.CloseIterator(inner);
        return CursorResult(true, JsRuntime.Undefined());
    }

    // 每一步都分配独立的 IteratorResult，调用方可以继续持有上一步的结果。
    internal static object? CursorResult(bool done, object? value)
    {
        var result = JsRuntime.NewObject();
        JsRuntime.SetBoolean(result, "done", done);
        JsRuntime.Set(result, "value", value);
        return result;
    }

    /// <summary>Where 保留原元素，Select 返回回调的结果。两者对每项只调用一次回调。</summary>
    private static unsafe object CreateProjection(object? source, object? callback, bool filter)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(callback)) throw new ArgumentNullException(filter ? "predicate" : "selector");
        var query = CreateQuery(source, JsRuntime.Function(&NextProjection));
        JsRuntime.Set(query, "$selector", callback);
        JsRuntime.SetBoolean(query, "$filter", filter);
        return query;
    }

    private static object? NextProjection(object? cursor)
    {
        var query = JsRuntime.Get(cursor, "query");
        var inner = QuerySource(cursor);
        while (true)
        {
            var step = JsRuntime.Next(inner);
            if (JsRuntime.GetBoolean(step, "done")) return null;
            var value = JsRuntime.Get(step, "value");
            var mapped = JsRuntime.Invoke1(JsRuntime.Get(query, "$selector"), RuntimeModule.ValueArgument(value));
            if (!JsRuntime.GetBoolean(query, "$filter")) return CursorResult(false, mapped);
            if (JsRuntime.Truthy(mapped)) return CursorResult(false, value);
        }
    }

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Take(System.Collections.Generic.IEnumerable<T>, int32)",
        DifferentialCase = "language:linq/LINQTake.cs")]
    public static unsafe object Take(object? source, int count)
    {
        RequireSequence(source);
        var query = CreateQuery(source, JsRuntime.Function(&NextTake));
        JsRuntime.SetInt32(query, "$count", count);
        return query;
    }

    private static object? NextTake(object? cursor)
    {
        int index = JsRuntime.GetInt32(cursor, "$index");
        if (index >= JsRuntime.GetInt32(JsRuntime.Get(cursor, "query"), "$count")) return null;
        var step = JsRuntime.Next(QuerySource(cursor));
        if (JsRuntime.GetBoolean(step, "done")) return null;
        JsRuntime.SetInt32(cursor, "$index", index + 1);
        return CursorResult(false, JsRuntime.Get(step, "value"));
    }

    // 缓冲算子自行取得和释放上游，首次推进后只保留本次枚举的结果。
    private static unsafe object BufferedQuery(object? source, object materialize)
    {
        var query = CreateQuery(source, JsRuntime.Function(&NextBuffered));
        JsRuntime.Set(query, "$materialize", materialize);
        return query;
    }

    private static object? NextBuffered(object? cursor)
    {
        var query = JsRuntime.Get(cursor, "query");
        var values = JsRuntime.Get(cursor, "$buffer");
        if (JsRuntime.IsNullish(values))
        {
            values = JsRuntime.InvokeMethod1(query, "$materialize", query);
            JsRuntime.Set(cursor, "$buffer", values);
        }
        int index = JsRuntime.GetInt32(cursor, "$index");
        if (index >= JsRuntime.Length(values)) return null;
        JsRuntime.SetInt32(cursor, "$index", index + 1);
        return CursorResult(false, JsRuntime.GetIndex(values, index));
    }

    /// <summary>在托管边界按值收集，保留引用和已有箱的身份。绕开宿主 API 对 object 的基元投影。</summary>
    internal static Array<object?> ReadValues(object? source)
    {
        RequireSequence(source);
        var values = new Array<object?>();
        var inner = CollectionModule.GetIterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(inner);
                if (JsRuntime.GetBoolean(step, "done")) return values;
                JsRuntime.Push(values, RuntimeModule.ValueArgument(JsRuntime.Get(step, "value")));
            }
        }
        finally { JsRuntime.CloseIterator(inner); }
    }

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Reverse(System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = "language:linq/LINQReverse.cs")]
    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Reverse(T[])",
        DifferentialCase = "language:m15-collections/M15CollectionOverloads.cs")]
    public static unsafe object Reverse(object? source)
    {
        RequireSequence(source);
        return BufferedQuery(source, JsRuntime.Function(&ReversedValues));
    }

    private static object? ReversedValues(object? query) => ReadValues(JsRuntime.Get(query, "$source")).Reverse();
}
