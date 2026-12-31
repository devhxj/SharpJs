using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class EnumerableModule
{
    private const string PartitionCase = "language:linq/QueryPartitions.cs";

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Skip(System.Collections.Generic.IEnumerable<T>, int32)",
        DifferentialCase = PartitionCase)]
    public static unsafe object Skip(object? source, int count)
    {
        RequireSequence(source);
        var query = CreateQuery(source, JsRuntime.Function(&NextSkip));
        JsRuntime.SetInt32(query, "$count", count);
        return query;
    }

    private static object? NextSkip(object? cursor)
    {
        var inner = QuerySource(cursor);
        if (!JsRuntime.GetBoolean(cursor, "$started"))
        {
            JsRuntime.SetBoolean(cursor, "$started", true);
            int count = JsRuntime.GetInt32(JsRuntime.Get(cursor, "query"), "$count");
            while (count > 0)
            {
                if (JsRuntime.GetBoolean(JsRuntime.Next(inner), "done")) return null;
                count--;
            }
        }
        var step = JsRuntime.Next(inner);
        return JsRuntime.GetBoolean(step, "done") ? null : step;
    }

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::TakeWhile(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        DifferentialCase = IndexedCase)]
    public static object TakeWhile(object? source, IInvocationCallback? predicate) => WhileQuery(source, predicate, true, false);

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::TakeWhile(System.Collections.Generic.IEnumerable<T>, System.Func<T, int32, bool>)",
        DifferentialCase = IndexedCase)]
    public static object TakeWhileIndexed(object? source, IInvocationCallback? predicate) => WhileQuery(source, predicate, true, true);

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::SkipWhile(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        DifferentialCase = IndexedCase)]
    public static object SkipWhile(object? source, IInvocationCallback? predicate) => WhileQuery(source, predicate, false, false);

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::SkipWhile(System.Collections.Generic.IEnumerable<T>, System.Func<T, int32, bool>)",
        DifferentialCase = IndexedCase)]
    public static object SkipWhileIndexed(object? source, IInvocationCallback? predicate) => WhileQuery(source, predicate, false, true);

    private static unsafe object WhileQuery(object? source, object? predicate, bool take, bool indexed)
    {
        RequireSequence(source);
        if (JsRuntime.IsNullish(predicate)) throw new ArgumentNullException("predicate");
        var query = CreateQuery(source, JsRuntime.Function(&NextWhile));
        JsRuntime.Set(query, "$selector", predicate);
        JsRuntime.SetBoolean(query, "$indexed", indexed);
        JsRuntime.SetBoolean(query, "$take", take);
        return query;
    }

    /// <summary>SkipWhile 遇到第一个不匹配的元素后永久停止调用谓词，TakeWhile 在此处关闭上游。</summary>
    private static object? NextWhile(object? cursor)
    {
        var query = JsRuntime.Get(cursor, "query");
        var inner = QuerySource(cursor);
        while (true)
        {
            var step = JsRuntime.Next(inner);
            if (JsRuntime.GetBoolean(step, "done")) return null;
            if (JsRuntime.GetBoolean(cursor, "$started")) return step;
            bool matches = JsRuntime.Truthy(InvokeSelector(query, cursor, JsRuntime.Get(step, "value")));
            if (JsRuntime.GetBoolean(query, "$take")) return matches ? step : null;
            if (matches) continue;
            JsRuntime.SetBoolean(cursor, "$started", true);
            return step;
        }
    }

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::DefaultIfEmpty(System.Collections.Generic.IEnumerable<T>, T)",
        DifferentialCase = PartitionCase)]
    public static unsafe object DefaultIfEmpty(object? source, object? fallback)
    {
        RequireSequence(source);
        var query = CreateQuery(source, JsRuntime.Function(&NextOrDefault));
        JsRuntime.Set(query, "$default", RuntimeModule.ValueArgument(fallback));
        return query;
    }

    private static object? NextOrDefault(object? cursor)
    {
        if (JsRuntime.GetBoolean(cursor, "$finished")) return null;
        var step = JsRuntime.Next(QuerySource(cursor));
        if (!JsRuntime.GetBoolean(step, "done"))
        {
            JsRuntime.SetBoolean(cursor, "$started", true);
            return step;
        }
        if (JsRuntime.GetBoolean(cursor, "$started")) return null;
        JsRuntime.SetBoolean(cursor, "$finished", true);
        return CursorResult(false, RuntimeModule.ValueArgument(JsRuntime.Get(JsRuntime.Get(cursor, "query"), "$default")));
    }

    [Jazor(Op.Import, "generic<1> System.Collections.Generic.IEnumerable<T[]> System.Linq.Enumerable::Chunk(System.Collections.Generic.IEnumerable<T>, int32)",
        Context = ImportContext.GenericVector, DifferentialCase = PartitionCase)]
    public static unsafe object Chunk(object? source, int size, string type, object factory)
    {
        RequireSequence(source);
        if (size < 1) throw new ArgumentOutOfRangeException("size");
        var query = CreateQuery(source, JsRuntime.Function(&NextChunk));
        JsRuntime.SetInt32(query, "$count", size);
        JsRuntime.Set(query, "$vector", type);
        JsRuntime.Set(query, "$factory", factory);
        return query;
    }

    /// <summary>每批单独分配闭合的 T[]，按实际读到的项数增长，不预分配用户给出的最大长度。</summary>
    private static object? NextChunk(object? cursor)
    {
        if (JsRuntime.GetBoolean(cursor, "$finished")) return null;
        var query = JsRuntime.Get(cursor, "query");
        var inner = QuerySource(cursor);
        int size = JsRuntime.GetInt32(query, "$count");
        var values = JsRuntime.NewArray();
        int count = 0;
        while (count < size)
        {
            var step = JsRuntime.Next(inner);
            if (JsRuntime.GetBoolean(step, "done"))
            {
                JsRuntime.SetBoolean(cursor, "$finished", true);
                break;
            }
            JsRuntime.SetIndex(values, count++, RuntimeModule.ValueArgument(JsRuntime.Get(step, "value")));
        }
        if (count == 0) return null;
        return CursorResult(false, ArrayModule.CopyVector(values, 0, count,
            JsRuntime.GetText(query, "$vector"), JsRuntime.Get(query, "$factory")!, true));
    }
}
