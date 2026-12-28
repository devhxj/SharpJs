using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.Dictionary&lt;K, V&gt; bindings using the runtime key, value and comparer storage.</summary>
[Jazor(Op.Alias, "System.Collections.Generic.Dictionary<K, V>", "Map")]
[SharpJs.Web.ESModule("clr/DictionaryT2Module.js")]
internal static class DictionaryT2Module
{
    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::.ctor()",
        Note = "Preserves input keys and tracks normalized lookup keys separately.",
        DifferentialCase = "Collections.DictOps")]
    public static object? _9a7c46b53a340073()
        => RuntimeModule.CreateDictionary(null);

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::.ctor(System.Collections.Generic.IEqualityComparer&lt;K&gt;)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(System.Collections.Generic.IEqualityComparer<K>)",
        Note = "Supports StringComparer.Ordinal and StringComparer.OrdinalIgnoreCase; other custom comparers not yet mapped.",
        DifferentialCase = "Collections.DictIgnoreCase")]
    public static object? _20bfe3d8dd3547a3(object? comparer)
        => RuntimeModule.CreateDictionary(comparer);

    /// <summary>instance int32 System.Collections.Generic.Dictionary&lt;K, V&gt;::get_Count()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.Dictionary<K, V>::get_Count()",
        Note = "Returns the number of entries as int32.",
        DifferentialCase = "Collections.DictOps")]
    public static int _e192e2389ce3d101(object? map)
    {
        if (map is null) throw new NullReferenceException();
        return RuntimeModule.GetDictionaryCount(map);
    }

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::set_Item(K, V)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::set_Item(K, V)", PassKeyType = "K",
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictOps")]
    public static void _4782117440ef72b9(object? map, object? key, object? value, string tag)
    {
        RuntimeModule.DictionarySetValue(map, key, value, tag);
    }

    /// <summary>instance V System.Collections.Generic.Dictionary&lt;K, V&gt;::get_Item(K)</summary>
    [Jazor(Op.Import,
        "instance V System.Collections.Generic.Dictionary<K, V>::get_Item(K)", PassKeyType = "K",
        Note = "Throws KeyNotFoundException on missing key; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictMissing")]
    public static object? _e34658edc6032aec(object? map, object? key, string tag)
    {
        return RuntimeModule.DictionaryGetValue(map, key, tag);
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::ContainsKey(K)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::ContainsKey(K)", PassKeyType = "K",
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictOps")]
    public static bool _9dc906f2fcaaecb3(object? map, object? key, string tag)
    {
        return RuntimeModule.DictionaryContainsKey(map, key, tag);
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::TryGetValue(K, V&amp;)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::TryGetValue(K, V&)", PassKeyType = "K", PassOutDefault = "V",
        DifferentialCase = "Collections.DictTryGet")]
    public static bool _6835c9a31fdb7c74(object? map, object? key, out object? value, object? missing, string tag)
        => RuntimeModule.DictionaryTryGetValue(map, key, out value, missing, tag);

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::Remove(K)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::Remove(K)", PassKeyType = "K",
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictExtras")]
    public static bool _ae1fd75f376453a3(object? map, object? key, string tag)
    {
        return RuntimeModule.DictionaryRemoveValue(map, key, tag);
    }

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::Clear()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::Clear()",
        Note = "Clears keys, values and normalized lookup keys.",
        DifferentialCase = "Collections.DictExtras")]
    public static void _3ad350097ad5e164(object? map)
    {
        RuntimeModule.DictionaryClear(map);
    }

    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::Add(K, V)", PassKeyType = "K",
        DifferentialCase = "language:m13-collections/M13DuplicateKey.cs")]
    public static void Add(object? map, object? key, object? value, string tag)
        => RuntimeModule.DictionaryAddValue(map, key, value, tag);
}
