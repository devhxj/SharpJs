using SharpJs.Bindings;
using SharpJs.Runtime;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.Dictionary&lt;K, V&gt; bindings using the runtime key, value and comparer storage.</summary>
[Jazor(Op.Alias, "System.Collections.Generic.Dictionary<K, V>", "Map")]
[SharpJs.Web.ESModule("clr/DictionaryT2Module.js")]
internal static class DictionaryT2Module
{
    // 泛型擦除后只能从引用槽的当前表示区分数字、BigInt 和布尔值。其他表示沿用 null。
    [ESInline("(typeof __arg1 === \"bigint\" ? 0n : (typeof __arg1 === \"number\" ? 0 : (typeof __arg1 === \"boolean\" ? false : null)))")]
    private static extern object? DefaultLike(object? current);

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
        "instance void System.Collections.Generic.Dictionary<K, V>::set_Item(K, V)",
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictOps")]
    public static void _4782117440ef72b9(object? map, object? key, object? value)
    {
        RuntimeModule.DictionarySetValue(map, key, value);
    }

    /// <summary>instance V System.Collections.Generic.Dictionary&lt;K, V&gt;::get_Item(K)</summary>
    [Jazor(Op.Import,
        "instance V System.Collections.Generic.Dictionary<K, V>::get_Item(K)",
        Note = "Throws KeyNotFoundException on missing key; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictMissing")]
    public static object? _e34658edc6032aec(object? map, object? key)
    {
        return RuntimeModule.DictionaryGetValue(map, key);
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::ContainsKey(K)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::ContainsKey(K)",
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictOps")]
    public static bool _9dc906f2fcaaecb3(object? map, object? key)
    {
        return RuntimeModule.DictionaryContainsKey(map, key);
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::TryGetValue(K, V&amp;)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::TryGetValue(K, V&)",
        Note = "Writes through M2 byref cell; resets default on miss; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictTryGet")]
    public static bool _6835c9a31fdb7c74(object? map, object? key, ref object? outValue)
    {
        // 已存在的键也可以映射到 null，必须单独判断命中。两条路径各写回一次引用槽。
        if (RuntimeModule.DictionaryContainsKey(map, key))
        {
            outValue = RuntimeModule.DictionaryGetValue(map, key);
            return true;
        }
        outValue = DefaultLike(outValue);
        return false;
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::Remove(K)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::Remove(K)",
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictExtras")]
    public static bool _ae1fd75f376453a3(object? map, object? key)
    {
        return RuntimeModule.DictionaryRemoveValue(map, key);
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

    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::Add(K, V)",
        DifferentialCase = "language:m13-collections/M13DuplicateKey.cs")]
    public static void Add(object? map, object? key, object? value)
        => RuntimeModule.DictionaryAddValue(map, key, value);
}
