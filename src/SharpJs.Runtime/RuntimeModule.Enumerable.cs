using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    /// <summary>为 Where 或 Select 创建延迟查询，每次枚举都重新打开上游游标。</summary>
    /// <remarks>filter 为真时回调只决定保留与否，否则直接返回映射值。每项只调用一次回调。</remarks>
    public static object CreateQuery(object? source, object? callback, bool filter)
    {
        var query = JsRuntime.NewObject();
        JsRuntime.Set(query, "source", source);
        JsRuntime.Set(query, "callback", callback);
        JsRuntime.SetBoolean(query, "filter", filter);
        JsRuntime.SetIterator(query, JsRuntime.BindReceiver(new Func<object?, object?>(OpenCursor), query));
        return query;
    }

    private static object? OpenCursor(object? query)
    {
        var cursor = JsRuntime.NewObject();
        JsRuntime.Set(cursor, "query", query);
        JsRuntime.Set(cursor, "inner", JsRuntime.Iterator(JsRuntime.Get(query, "source")));
        JsRuntime.Set(cursor, "next", JsRuntime.BindReceiver(new Func<object?, object?>(AdvanceCursor), cursor));
        JsRuntime.Set(cursor, "return", JsRuntime.BindReceiver(new Func<object?, object?>(CloseCursor), cursor));
        return cursor;
    }

    // 单层游标共用 return()。先切断 inner，再调用可能重入或抛错的用户代码。
    private static object? CloseCursor(object? cursor)
    {
        var inner = JsRuntime.Get(cursor, "inner");
        JsRuntime.Set(cursor, "inner", null);
        if (JsRuntime.IsNotNullish(inner)) JsRuntime.CloseIterator(inner);
        return CursorResult(true, JsRuntime.Undefined());
    }

    // 每一步都分配独立的 IteratorResult，调用方可以继续持有上一步的结果。
    private static object? CursorResult(bool done, object? value)
    {
        var result = JsRuntime.NewObject();
        JsRuntime.SetBoolean(result, "done", done);
        JsRuntime.Set(result, "value", value);
        return result;
    }

    private static object? AdvanceCursor(object? cursor)
    {
        var inner = JsRuntime.Get(cursor, "inner");
        if (JsRuntime.IsNullish(inner)) return CursorResult(true, JsRuntime.Undefined());
        var query = JsRuntime.Get(cursor, "query");
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(inner);
                if (JsRuntime.GetBoolean(step, "done")) return CloseCursor(cursor);
                var value = JsRuntime.Get(step, "value");
                var mapped = JsRuntime.Invoke1(JsRuntime.Get(query, "callback"), value);
                if (!JsRuntime.GetBoolean(query, "filter")) return CursorResult(false, mapped);
                if (JsRuntime.Truthy(mapped)) return CursorResult(false, value);
            }
        }
        catch
        {
            CloseCursor(cursor);
            throw;
        }
    }

    /// <summary>创建供集合查询、字典和 HashSet 消费的键规范化策略。</summary>
    /// <remarks>Ordinal 保留原键。忽略大小写时只对字符串调用 JS toLowerCase，Unicode 映射受宿主限制。</remarks>
    public static object CreateStringComparer(bool ignoreCase)
    {
        var comparer = JsRuntime.NewObject();
        JsRuntime.Set(comparer, "$kind", ignoreCase ? "ordinalIgnoreCase" : "ordinal");
        JsRuntime.Set(comparer, JsRuntime.KeyNormalizer, ignoreCase ? new Func<object?, object?>(NormalizeKey) : null);
        return comparer;
    }

    private static object? NormalizeKey(object? key)
        => SharpJs.Web.String.Equal(JsRuntime.TypeOf(key), "string") ? JsRuntime.Lowercase(key) : key;

    public static string ConcatSpan(object? span)
    {
        var s = Deref(span);
        var size = GetSpanLength(s);
        if (size == 0) return "";
        var source = JsRuntime.Get(s, "$arr");
        var start = JsRuntime.GetInt32(s, "$start");
        var result = "";
        for (var i = 0; i < size; i++)
            result = SharpJs.Web.String.Concat2(result, JsRuntime.GetStringAt(source, start + i));
        return result;
    }
}
