using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Linq.Enumerable bindings composed over inline ES2022 iterator/generator helpers.</summary>
internal static class EnumerableModule
{
    [ESInline("((s, p) => ({ *[Symbol.iterator]() { for (const x of s) if (p(x)) yield x; } }))(__arg1, __arg2)")]
    private static extern object WhereGen(object source, object predicate);

    [ESInline("((s, f) => ({ *[Symbol.iterator]() { for (const x of s) yield f(x); } }))(__arg1, __arg2)")]
    private static extern object SelectGen(object source, object selector);

    [ESInline("((s) => { if (Array.isArray(s)) return s.length | 0; let n = 0; for (const _ of s) n = (n + 1) | 0; return n; })(__arg1)")]
    private static extern int CountIter(object source);

    [ESInline("((s) => { let sum = 0; for (const x of s) { const next = sum + (x | 0); if (next < -2147483648 || next > 2147483647) return { ok: false, value: 0 }; sum = next | 0; } return { ok: true, value: sum }; })(__arg1)")]
    private static extern object TrySumI32(object source);

    [ESInline("((s) => { for (const x of s) return { ok: true, value: x }; return { ok: false, value: null }; })(__arg1)")]
    private static extern object TryFirst(object source);

    [ESInline("((__arg1).ok)")]
    private static extern bool ResultOk(object r);

    [ESInline("((__arg1).value | 0)")]
    private static extern int ResultInt(object r);

    [ESInline("((__arg1).value)")]
    private static extern object? ResultValue(object r);

    [ESInline("Array.from(__arg1)")]
    private static extern SharpJs.Web.Array<object?> ToArrayIter(object source);

    /// <summary>generic&lt;1&gt; System.Collections.Generic.IEnumerable&lt;T&gt; System.Linq.Enumerable::Where(System.Collections.Generic.IEnumerable&lt;T&gt;, System.Func&lt;T, bool&gt;)</summary>
    [ESBinding(
        "generic<1> System.Collections.Generic.IEnumerable<T> System.Linq.Enumerable::Where(System.Collections.Generic.IEnumerable<T>, System.Func<T, bool>)",
        FidelityNote = "Deferred generator iterable matching CoreCLR lazy evaluation.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static object _628092e4f4b1d083(object source, object predicate)
    {
        if (source is null) throw new NullReferenceException();
        if (predicate is null) throw new NullReferenceException();
        return WhereGen(source, predicate);
    }

    /// <summary>generic&lt;2&gt; System.Collections.Generic.IEnumerable&lt;R&gt; System.Linq.Enumerable::Select(System.Collections.Generic.IEnumerable&lt;T&gt;, System.Func&lt;T, R&gt;)</summary>
    [ESBinding(
        "generic<2> System.Collections.Generic.IEnumerable<R> System.Linq.Enumerable::Select(System.Collections.Generic.IEnumerable<T>, System.Func<T, R>)",
        FidelityNote = "Deferred generator iterable matching CoreCLR lazy evaluation.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static object _decac836516a89d1(object source, object selector)
    {
        if (source is null) throw new NullReferenceException();
        if (selector is null) throw new NullReferenceException();
        return SelectGen(source, selector);
    }

    /// <summary>generic&lt;1&gt; int32 System.Linq.Enumerable::Count(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [ESBinding(
        "generic<1> int32 System.Linq.Enumerable::Count(System.Collections.Generic.IEnumerable<T>)",
        FidelityNote = "O(1) fast path for JS Array; iterates deferred sequences.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static int _8a74d26540912628(object source)
    {
        if (source is null) throw new NullReferenceException();
        return CountIter(source);
    }

    /// <summary>int32 System.Linq.Enumerable::Sum(System.Collections.Generic.IEnumerable&lt;int32&gt;)</summary>
    [ESBinding(
        "int32 System.Linq.Enumerable::Sum(System.Collections.Generic.IEnumerable<int32>)",
        FidelityNote = "Checked int32 accumulation throwing OverflowException, matching CoreCLR.",
        DifferentialCase = "Collections.LinqPipeline")]
    public static int _ab4af6687b953815(object source)
    {
        if (source is null) throw new NullReferenceException();
        var res = TrySumI32(source);
        if (!ResultOk(res)) throw new OverflowException("Arithmetic operation resulted in an overflow.");
        return ResultInt(res);
    }

    /// <summary>generic&lt;1&gt; T System.Linq.Enumerable::First(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [ESBinding(
        "generic<1> T System.Linq.Enumerable::First(System.Collections.Generic.IEnumerable<T>)",
        FidelityNote = "Returns first element or throws InvalidOperationException on empty sequence.",
        DifferentialCase = "Collections.LinqFirstEmpty")]
    public static object? _b1166f8aa648e20c(object source)
    {
        if (source is null) throw new NullReferenceException();
        var res = TryFirst(source);
        if (!ResultOk(res)) throw new InvalidOperationException("Sequence contains no elements");
        return ResultValue(res);
    }

    /// <summary>generic&lt;1&gt; System.Collections.Generic.List&lt;T&gt; System.Linq.Enumerable::ToList(System.Collections.Generic.IEnumerable&lt;T&gt;)</summary>
    [ESBinding(
        "generic<1> System.Collections.Generic.List<T> System.Linq.Enumerable::ToList(System.Collections.Generic.IEnumerable<T>)",
        FidelityNote = "Materializes iterable into a new JS Array.",
        DifferentialCase = "Collections.LinqToList")]
    public static SharpJs.Web.Array<object?> _f536c7d7b3e1ce40(object source)
    {
        if (source is null) throw new NullReferenceException();
        return ToArrayIter(source);
    }
}
