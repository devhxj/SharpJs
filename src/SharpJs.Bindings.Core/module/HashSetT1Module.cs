using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.HashSet&lt;T&gt; bindings built over <see cref="SharpJs.Web.Set{T}"/>.</summary>
[Jazor(Op.Alias, "System.Collections.Generic.HashSet<T>", "Set")]
internal static class HashSetT1Module
{
    /// <summary>instance void System.Collections.Generic.HashSet&lt;T&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.HashSet<T>::.ctor()",
        Note = "Backed by ES Set; matches default equality for primitives, strings, and references.",
        DifferentialCase = "Collections.HashSetOps")]
    public static SharpJs.Web.Set<object?> _62af320d83f2c4c0()
        => new();

    /// <summary>instance void System.Collections.Generic.HashSet&lt;T&gt;::.ctor(System.Collections.Generic.IEqualityComparer&lt;T&gt;)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.HashSet<T>::.ctor(System.Collections.Generic.IEqualityComparer<T>)",
        Note = "Supports StringComparer.Ordinal and StringComparer.OrdinalIgnoreCase.",
        DifferentialCase = "Collections.HashSetIgnoreCase")]
    public static SharpJs.Web.Set<object?> _c2a9d0d843aea77a(object? comparer)
    {
        var set = new SharpJs.Web.Set<object?>();
        set.AttachNorm(comparer);
        return set;
    }

    /// <summary>instance bool System.Collections.Generic.HashSet&lt;T&gt;::Add(T)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.HashSet<T>::Add(T)",
        Note = "Returns true if newly added, false if already present; applies optional comparer normalization.",
        DifferentialCase = "Collections.HashSetOps")]
    public static bool _79caa12b50b2ba91(SharpJs.Web.Set<object?> set, object? item)
    {
        if (set is null) throw new NullReferenceException();
        var normalized = set.NormalizeKey(item);
        if (set.Has(normalized)) return false;
        set.Add(normalized);
        return true;
    }

    /// <summary>instance bool System.Collections.Generic.HashSet&lt;T&gt;::Contains(T)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.HashSet<T>::Contains(T)",
        Note = "Applies optional comparer normalization.",
        DifferentialCase = "Collections.HashSetOps")]
    public static bool _e9fa7013265f575e(SharpJs.Web.Set<object?> set, object? item)
    {
        if (set is null) throw new NullReferenceException();
        return set.Has(set.NormalizeKey(item));
    }

    /// <summary>instance bool System.Collections.Generic.HashSet&lt;T&gt;::Remove(T)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.HashSet<T>::Remove(T)",
        Note = "Returns true if element existed and was removed.",
        DifferentialCase = "Collections.HashSetOps")]
    public static bool _60bf8eb5146bb24e(SharpJs.Web.Set<object?> set, object? item)
    {
        if (set is null) throw new NullReferenceException();
        return set.Delete(set.NormalizeKey(item));
    }

    /// <summary>instance int32 System.Collections.Generic.HashSet&lt;T&gt;::get_Count()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.HashSet<T>::get_Count()",
        Note = "Returns ES Set size as int32.",
        DifferentialCase = "Collections.HashSetOps")]
    public static int _44249377b784f354(SharpJs.Web.Set<object?> set)
    {
        if (set is null) throw new NullReferenceException();
        return set.Size;
    }

    /// <summary>instance void System.Collections.Generic.HashSet&lt;T&gt;::Clear()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.HashSet<T>::Clear()",
        Note = "Clears all elements from backing ES Set.",
        DifferentialCase = "Collections.HashSetOps")]
    public static void _7d221389a6e31cf2(SharpJs.Web.Set<object?> set)
    {
        if (set is null) throw new NullReferenceException();
        set.Clear();
    }
}
