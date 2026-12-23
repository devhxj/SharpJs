using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Linq.Enumerable bindings composed over the ES2022 iterator protocol.</summary>
internal static class EnumerableModule
{
    [ESImport("runtime.mjs", "__sjs_query")]
    private static extern object Query(object source, object callback, bool filter);

    /// <summary>generic&lt;1&gt; System.Collections.Generic.IEnumerable&lt;T&gt; System.Linq.Enumerable::Where(System.Collections.Generic.IEnumerable&lt;T&gt;, System.Func&lt;T, bool&gt;)</summary>
    [ESBinding(
        "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Where(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        FidelityNote = "Deferred iterable matching CoreCLR lazy evaluation.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static object _628092e4f4b1d083(object source, object predicate)
    {
        if (source is null) throw new ArgumentNullException("source");
        if (predicate is null) throw new ArgumentNullException("predicate");
        return Query(source, predicate, true);
    }

    /// <summary>generic&lt;2&gt; System.Collections.Generic.IEnumerable&lt;R&gt; System.Linq.Enumerable::Select(System.Collections.Generic.IEnumerable&lt;T&gt;, System.Func&lt;T, R&gt;)</summary>
    [ESBinding(
        "generic<2> System.Collections.Generic.IEnumerable<R> System.Linq.Enumerable::Select(System.Collections.Generic.IEnumerable<T>, System.Func<T, R>)",
        FidelityNote = "Deferred iterable matching CoreCLR lazy evaluation.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static object _decac836516a89d1(object source, object selector)
    {
        if (source is null) throw new ArgumentNullException("source");
        if (selector is null) throw new ArgumentNullException("selector");
        return Query(source, selector, false);
    }

    /// <summary>generic&lt;1&gt; int32 System.Linq.Enumerable::Count(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [ESBinding(
        "generic<1> int32 System.Linq.Enumerable::Count(System.Collections.Generic.IEnumerable<T>)",
        FidelityNote = "O(1) fast path for JS Array; iterates deferred sequences.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static int _8a74d26540912628(object source)
    {
        if (source is null) throw new ArgumentNullException("source");
        if (JsRuntime.IsArray(source)) return JsRuntime.Length(source);
        var iterator = JsRuntime.Iterator(source);
        var count = 0;
        try
        {
            while (!JsRuntime.GetBoolean(JsRuntime.Next(iterator), "done"))
                count = checked(count + 1);
            return count;
        }
        finally
        {
            JsRuntime.CloseIterator(iterator);
        }
    }

    /// <summary>int32 System.Linq.Enumerable::Sum(System.Collections.Generic.IEnumerable&lt;int32&gt;)</summary>
    [ESBinding(
        "int32 System.Linq.Enumerable::Sum(System.Collections.Generic.IEnumerable<int32>)",
        FidelityNote = "Checked int32 accumulation throwing OverflowException, matching CoreCLR.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static int _ab4af6687b953815(object source)
    {
        if (source is null) throw new ArgumentNullException("source");
        var iterator = JsRuntime.Iterator(source);
        var sum = 0;
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(iterator);
                if (JsRuntime.GetBoolean(step, "done")) return sum;
                sum = checked(sum + JsRuntime.GetInt32(step, "value"));
            }
        }
        finally
        {
            JsRuntime.CloseIterator(iterator);
        }
    }

    /// <summary>generic&lt;1&gt; T System.Linq.Enumerable::First(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [ESBinding(
        "generic<1> T System.Linq.Enumerable::First(System.Collections.Generic.IEnumerable<T>)",
        FidelityNote = "Returns first element or throws InvalidOperationException on empty sequence.",
        DifferentialCase = "Collections.LinqFirstEmpty")]
    public static object? _b1166f8aa648e20c(object source)
    {
        if (source is null) throw new ArgumentNullException("source");
        var iterator = JsRuntime.Iterator(source);
        try
        {
            var step = JsRuntime.Next(iterator);
            if (JsRuntime.GetBoolean(step, "done")) throw new InvalidOperationException("Sequence contains no elements");
            return JsRuntime.Get(step, "value");
        }
        finally
        {
            JsRuntime.CloseIterator(iterator);
        }
    }

    /// <summary>generic&lt;1&gt; System.Collections.Generic.List&lt;T&gt; System.Linq.Enumerable::ToList(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [ESBinding(
        "generic<1> System.Collections.Generic.List<T> System.Linq.Enumerable::ToList(System.Collections.Generic.IEnumerable<T>)",
        FidelityNote = "Materializes iterable into a new JS Array.",
        DifferentialCase = "Collections.LinqToList")]
    public static SharpJs.Web.Array<object?> _f536c7d7b3e1ce40(object source)
    {
        if (source is null) throw new ArgumentNullException("source");
        var result = new SharpJs.Web.Array<object?>();
        var iterator = JsRuntime.Iterator(source);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(iterator);
                if (JsRuntime.GetBoolean(step, "done")) return result;
                result.Push(JsRuntime.Get(step, "value"));
            }
        }
        finally
        {
            JsRuntime.CloseIterator(iterator);
        }
    }
}
