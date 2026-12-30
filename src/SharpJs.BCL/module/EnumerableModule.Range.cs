using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class EnumerableModule
{
    /// <summary>正向窗口复用 Skip 和 Take。只有起点相对末尾时才必须在第一次产出前读完上游。</summary>
    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Take(System.Collections.Generic.IEnumerable<T>, System.Range)",
        DifferentialCase = "language:linq/QueryWindows.cs")]
    public static unsafe object TakeRange(object? source, object? range)
    {
        RequireSequence(source);
        var start = RangeModule.Start(range);
        var end = RangeModule.End(range);
        int first = IndexModule.Value(start);
        int last = IndexModule.Value(end);
        bool endRelative = IndexModule.IsFromEnd(end);
        if (IndexModule.IsFromEnd(start))
        {
            if (first == 0 || endRelative && first <= last) return Take(source, 0);
            var suffix = CreateQuery(source, JsRuntime.Function(&NextSuffix));
            JsRuntime.SetInt32(suffix, "$count", first);
            JsRuntime.Set(suffix, "$end", end);
            return suffix;
        }
        if (!endRelative && last <= first) return Take(source, 0);
        if (endRelative && last == 0) return Skip(source, first);
        var rest = first > 0 ? Skip(source, first) : source;
        if (!endRelative) return Take(rest, last - first);
        var window = CreateQuery(rest, JsRuntime.Function(&NextBeforeTail));
        JsRuntime.SetInt32(window, "$count", last);
        return window;
    }

    /// <summary>保留最后 k 项的环形缓冲。只有读到下一项才能确认最老的一项在范围内。</summary>
    private static object? NextBeforeTail(object? cursor)
    {
        var inner = QuerySource(cursor);
        int keep = JsRuntime.GetInt32(JsRuntime.Get(cursor, "query"), "$count");
        var buffer = JsRuntime.Get(cursor, "$buffer");
        if (JsRuntime.IsNullish(buffer))
        {
            buffer = JsRuntime.NewArray();
            JsRuntime.Set(cursor, "$buffer", buffer);
            for (int i = 0; i < keep; i++)
            {
                var initial = JsRuntime.Next(inner);
                if (JsRuntime.GetBoolean(initial, "done")) return null;
                JsRuntime.SetIndex(buffer, i, RuntimeModule.ValueArgument(JsRuntime.Get(initial, "value")));
            }
        }
        var step = JsRuntime.Next(inner);
        if (JsRuntime.GetBoolean(step, "done")) return null;
        int at = JsRuntime.GetInt32(cursor, "$index");
        var value = JsRuntime.GetIndex(buffer, at);
        JsRuntime.SetIndex(buffer, at, RuntimeModule.ValueArgument(JsRuntime.Get(step, "value")));
        JsRuntime.SetInt32(cursor, "$index", at + 1 == keep ? 0 : at + 1);
        return CursorResult(false, value);
    }

    /// <summary>源长度未知时只保留所需的后缀。释放源后按实际读到的长度裁剪正向或反向终点。</summary>
    private static object? NextSuffix(object? cursor)
    {
        var buffer = JsRuntime.Get(cursor, "$buffer");
        if (JsRuntime.IsNullish(buffer))
        {
            var query = JsRuntime.Get(cursor, "query");
            int keep = JsRuntime.GetInt32(query, "$count");
            buffer = ReadTail(JsRuntime.Get(query, "$source"), keep, out int length, out int head);
            int count = JsRuntime.Length(buffer);
            int end = IndexModule.GetOffset(JsRuntime.Get(query, "$end"), length);
            JsRuntime.Set(cursor, "$buffer", buffer);
            JsRuntime.SetInt32(cursor, "$index", count == keep ? head : 0);
            int begin = length - count;
            JsRuntime.SetInt32(cursor, "$remaining", end <= begin ? 0 : end >= length ? count : end - begin);
        }
        int remaining = JsRuntime.GetInt32(cursor, "$remaining");
        if (remaining <= 0) return null;
        int at = JsRuntime.GetInt32(cursor, "$index");
        JsRuntime.SetInt32(cursor, "$remaining", remaining - 1);
        JsRuntime.SetInt32(cursor, "$index", at + 1 == JsRuntime.Length(buffer) ? 0 : at + 1);
        return CursorResult(false, JsRuntime.GetIndex(buffer, at));
    }

    /// <summary>在元素数量达到 keep 后，head 既是下一写入位置也是最早保留的位置。</summary>
    private static object? ReadTail(object? source, int keep, out int length, out int head)
    {
        var inner = CollectionModule.GetIterator(source);
        var values = JsRuntime.NewArray();
        length = head = 0;
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(inner);
                if (JsRuntime.GetBoolean(step, "done")) return values;
                JsRuntime.SetIndex(values, head, RuntimeModule.ValueArgument(JsRuntime.Get(step, "value")));
                if (++head == keep) head = 0;
                length = checked(length + 1);
            }
        }
        finally { JsRuntime.CloseIterator(inner); }
    }
}
