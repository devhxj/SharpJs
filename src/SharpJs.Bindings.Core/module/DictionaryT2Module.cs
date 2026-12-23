using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.Dictionary&lt;K, V&gt; bindings built over <see cref="SharpJs.Web.Map{TKey, TValue}"/>.</summary>
[ESBindingType("System.Collections.Generic.Dictionary")]
internal static class DictionaryT2Module
{
    [ESInline("(typeof __arg1 === \"bigint\" ? 0n : (typeof __arg1 === \"number\" ? 0 : (typeof __arg1 === \"boolean\" ? false : null)))")]
    private static extern object? DefaultLike(object? current);

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::.ctor()</summary>
    [ESBinding(
        "instance void System.Collections.Generic.Dictionary<K, V>::.ctor()",
        FidelityNote = "Backed by ES Map; reference/primitive equality matches default comparer for primitives and strings.",
        DifferentialCase = "Collections.DictOps")]
    public static SharpJs.Web.Map<object?, object?> _9a7c46b53a340073()
        => new();

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::.ctor(System.Collections.Generic.IEqualityComparer&lt;K&gt;)</summary>
    [ESBinding(
        "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(System.Collections.Generic.IEqualityComparer<K>)",
        FidelityNote = "Supports StringComparer.Ordinal and StringComparer.OrdinalIgnoreCase; other custom comparers not yet mapped.",
        DifferentialCase = "Collections.DictIgnoreCase")]
    public static SharpJs.Web.Map<object?, object?> _20bfe3d8dd3547a3(object? comparer)
    {
        var map = new SharpJs.Web.Map<object?, object?>();
        map.AttachNorm(comparer);
        return map;
    }

    /// <summary>instance int32 System.Collections.Generic.Dictionary&lt;K, V&gt;::get_Count()</summary>
    [ESBinding(
        "instance int32 System.Collections.Generic.Dictionary<K, V>::get_Count()",
        FidelityNote = "Returns Map size as int32.",
        DifferentialCase = "Collections.DictOps")]
    public static int _e192e2389ce3d101(SharpJs.Web.Map<object?, object?> map)
    {
        if (map is null) throw new NullReferenceException();
        return map.Size;
    }

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::set_Item(K, V)</summary>
    [ESBinding(
        "instance void System.Collections.Generic.Dictionary<K, V>::set_Item(K, V)",
        FidelityNote = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictOps")]
    public static void _4782117440ef72b9(SharpJs.Web.Map<object?, object?> map, object? key, object? value)
    {
        if (map is null) throw new NullReferenceException();
        if (key is null) throw new ArgumentNullException("key");
        map.Set(map.NormalizeKey(key), value);
    }

    /// <summary>instance V System.Collections.Generic.Dictionary&lt;K, V&gt;::get_Item(K)</summary>
    [ESBinding(
        "instance V System.Collections.Generic.Dictionary<K, V>::get_Item(K)",
        FidelityNote = "Throws KeyNotFoundException on missing key; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictMissing")]
    public static object? _e34658edc6032aec(SharpJs.Web.Map<object?, object?> map, object? key)
    {
        if (map is null) throw new NullReferenceException();
        if (key is null) throw new ArgumentNullException("key");
        var normalized = map.NormalizeKey(key);
        if (!map.Has(normalized))
            throw new KeyNotFoundException("The given key was not present in the dictionary.");
        return map.Get(normalized);
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::ContainsKey(K)</summary>
    [ESBinding(
        "instance bool System.Collections.Generic.Dictionary<K, V>::ContainsKey(K)",
        FidelityNote = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictOps")]
    public static bool _9dc906f2fcaaecb3(SharpJs.Web.Map<object?, object?> map, object? key)
    {
        if (map is null) throw new NullReferenceException();
        if (key is null) throw new ArgumentNullException("key");
        return map.Has(map.NormalizeKey(key));
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::TryGetValue(K, V&amp;)</summary>
    [ESBinding(
        "instance bool System.Collections.Generic.Dictionary<K, V>::TryGetValue(K, V&)",
        FidelityNote = "Writes through M2 byref cell; resets default on miss; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictTryGet")]
    public static bool _6835c9a31fdb7c74(SharpJs.Web.Map<object?, object?> map, object? key, ref object? outValue)
    {
        if (map is null) throw new NullReferenceException();
        if (key is null) throw new ArgumentNullException("key");
        var normalized = map.NormalizeKey(key);
        if (map.Has(normalized))
        {
            outValue = map.Get(normalized);
            return true;
        }
        outValue = DefaultLike(outValue);
        return false;
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::Remove(K)</summary>
    [ESBinding(
        "instance bool System.Collections.Generic.Dictionary<K, V>::Remove(K)",
        FidelityNote = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictExtras")]
    public static bool _ae1fd75f376453a3(SharpJs.Web.Map<object?, object?> map, object? key)
    {
        if (map is null) throw new NullReferenceException();
        if (key is null) throw new ArgumentNullException("key");
        return map.Delete(map.NormalizeKey(key));
    }

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::Clear()</summary>
    [ESBinding(
        "instance void System.Collections.Generic.Dictionary<K, V>::Clear()",
        FidelityNote = "Clears backing ES Map.",
        DifferentialCase = "Collections.DictExtras")]
    public static void _3ad350097ad5e164(SharpJs.Web.Map<object?, object?> map)
    {
        if (map is null) throw new NullReferenceException();
        map.Clear();
    }
}
