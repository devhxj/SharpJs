using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.Dictionary&lt;K, V&gt; bindings using the runtime key, value and comparer storage.</summary>
[Jazor(Op.Allowed, "System.Collections.Generic.Dictionary<K, V>")]
[SharpJs.Web.ESModule("clr/DictionaryT2Module.js")]
internal static class DictionaryT2Module
{
    private const string CapacityCase = "language:collections/KeyCapacity.cs";

    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(int32)",
        PassSequenceType = true, DifferentialCase = CapacityCase)]
    public static object WithCapacity(int capacity, string types, object? box) =>
        RuntimeModule.ReserveKeys(Create(types, box), capacity);

    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(int32, System.Collections.Generic.IEqualityComparer<K>)",
        PassSequenceType = true, PassComparerSlots = "K", DifferentialCase = CapacityCase)]
    public static object WithCapacityAndComparer(int capacity, object? comparer, string types, object? box, string? equals, string? hash) =>
        RuntimeModule.ReserveKeys(WithComparer(comparer, types, box, equals, hash), capacity);

    [Jazor(Op.Import, "instance System.Collections.Generic.IEqualityComparer<K> System.Collections.Generic.Dictionary<K, V>::get_Comparer()",
        PassResultType = typeof(EqualityComparer<>), DifferentialCase = "language:collections/ComparerIdentity.cs")]
    public static object Comparer(object? map, string types, string element) => RuntimeModule.KeyComparer(map, types, element);

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::.ctor()",
        Note = "Preserves input keys and tracks normalized lookup keys separately.",
        PassSequenceType = true, DifferentialCase = "Collections.DictOps")]
    public static object Create(string types, object? box)
        => RuntimeModule.CreateKeyCollection(true, types, box);

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::.ctor(System.Collections.Generic.IEqualityComparer&lt;K&gt;)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(System.Collections.Generic.IEqualityComparer<K>)",
        PassSequenceType = true, PassComparerSlots = "K", DifferentialCase = "language:collections/CustomComparers.cs")]
    public static object WithComparer(object? comparer, string types, object? box, string? equals, string? hash)
    {
        var dictionary = Create(types, box);
        RuntimeModule.AttachKeyComparer(dictionary, comparer, equals, hash);
        return dictionary;
    }

    /// <summary>instance int32 System.Collections.Generic.Dictionary&lt;K, V&gt;::get_Count()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.Dictionary<K, V>::get_Count()",
        Note = "Returns the number of entries as int32.",
        DifferentialCase = "Collections.DictOps")]
    public static int Count(object? map)
    {
        if (map is null) throw new NullReferenceException();
        return RuntimeModule.GetDictionaryCount(map);
    }

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::set_Item(K, V)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::set_Item(K, V)", PassKeyType = "K",
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictOps")]
    public static void SetItem(object? map, object? key, object? value, string tag)
    {
        RuntimeModule.DictionarySetValue(map, key, value, tag);
    }

    /// <summary>instance V System.Collections.Generic.Dictionary&lt;K, V&gt;::get_Item(K)</summary>
    [Jazor(Op.Import,
        "instance V System.Collections.Generic.Dictionary<K, V>::get_Item(K)", PassKeyType = "K",
        Note = "Throws KeyNotFoundException on missing key; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictMissing")]
    public static object? GetItem(object? map, object? key, string tag)
    {
        return RuntimeModule.DictionaryGetValue(map, key, tag);
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::ContainsKey(K)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::ContainsKey(K)", PassKeyType = "K",
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictOps")]
    public static bool ContainsKey(object? map, object? key, string tag)
    {
        return RuntimeModule.DictionaryContainsKey(map, key, tag);
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::TryGetValue(K, V&amp;)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::TryGetValue(K, V&)", PassKeyType = "K", PassOutDefault = "V",
        DifferentialCase = "Collections.DictTryGet")]
    public static bool TryGetValue(object? map, object? key, out object? value, object? missing, string tag)
        => RuntimeModule.DictionaryTryGetValue(map, key, out value, missing, tag);

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::Remove(K)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::Remove(K)", PassKeyType = "K",
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictExtras")]
    public static bool Remove(object? map, object? key, string tag)
    {
        return RuntimeModule.DictionaryRemoveValue(map, key, tag);
    }

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::Clear()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::Clear()",
        Note = "Clears keys, values and normalized lookup keys.",
        DifferentialCase = "Collections.DictExtras")]
    public static void Clear(object? map)
    {
        RuntimeModule.DictionaryClear(map);
    }

    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::Add(K, V)", PassKeyType = "K",
        DifferentialCase = "language:m13-collections/M13DuplicateKey.cs")]
    public static void Add(object? map, object? key, object? value, string tag)
        => RuntimeModule.DictionaryAddValue(map, key, value, tag);
}
