using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    // Each enumeration gets a fresh cursor, including nested Where/Select pipelines.
    [ESName("__sjs_query")]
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

    private static object? CloseCursor(object? cursor)
    {
        var inner = JsRuntime.Get(cursor, "inner");
        JsRuntime.Set(cursor, "inner", null);
        if (JsRuntime.IsNotNullish(inner)) JsRuntime.CloseIterator(inner);
        return CursorResult(true, JsRuntime.Undefined());
    }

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
            // Detach before invoking return(), even if the iterator itself throws.
            CloseCursor(cursor);
            throw;
        }
    }

    [ESName("__sjs_stringComparer")]
    public static object CreateStringComparer(bool ignoreCase)
    {
        var comparer = JsRuntime.NewObject();
        JsRuntime.Set(comparer, "$kind", ignoreCase ? "ordinalIgnoreCase" : "ordinal");
        JsRuntime.Set(comparer, "$norm", ignoreCase ? new Func<object?, object?>(NormalizeKey) : null);
        return comparer;
    }

    private static object? NormalizeKey(object? key)
        => SharpJs.Web.String.Equal(JsRuntime.TypeOf(key), "string") ? JsRuntime.Lowercase(key) : key;

    [ESName("__sjs_concatSpan")]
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
