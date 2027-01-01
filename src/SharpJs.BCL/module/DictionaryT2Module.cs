using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Collections.Generic.Dictionary&lt;K, V&gt; bindings using the runtime key, value and comparer storage.</summary>
[Jazor(Op.Allowed, "System.Collections.Generic.Dictionary<K, V>", Carrier = ValueCarrier.Entries)]
[Jazor(Op.Allowed, "System.Collections.Concurrent.ConcurrentDictionary<K, V>", Carrier = ValueCarrier.Entries)]
[SharpJs.Web.Chunk("bcl/DictionaryT2Module.js")]
internal static class DictionaryT2Module
{
    private const string CapacityCase = "language:collections/KeyCapacity.cs";

    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(System.Collections.Generic.IDictionary<K, V>)",
        Context = ImportContext.Sequence, ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "CollectionFactories.Snapshot")]
    public static object Copy(object? source, string types, object? box, string tag) =>
        FromDictionary(source, null, types, box, tag, null, null);

    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(System.Collections.Generic.IDictionary<K, V>, System.Collections.Generic.IEqualityComparer<K>)",
        Context = ImportContext.Sequence, ComparisonType = "K", Compare = ComparisonUse.Key, Comparer = ComparerUse.Slots,
        DifferentialCase = "KeyOperations.Copy")]
    public static object FromDictionary(object? source, object? comparer, string types, object? box, string tag,
        string? equals, string? hash)
    {
        if (source is null) throw new ArgumentNullException("dictionary");
        return Populate(WithComparer(comparer, types, box, equals, hash), source, tag, true);
    }

    /// <summary>建立独立的键和值快照。字典构造在新比较器下遇到重复键抛错，冻结序列则保留最后一个值。</summary>
    internal static object Populate(object map, object? source, string tag, bool addOnly)
    {
        var cursor = CollectionModule.GetIterator(source);
        try
        {
            while (true)
            {
                var next = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(next, "done")) return map;
                var pair = JsRuntime.Get(next, "value");
                var key = RuntimeModule.ValueArgument(KeyValuePairT2Module.GetKey(pair));
                var value = RuntimeModule.ValueArgument(KeyValuePairT2Module.GetValue(pair));
                StoreDictionaryEntry(map, key, value, tag, addOnly);
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [Jazor(Op.Import, "instance System.Collections.Generic.Dictionary`2/KeyCollection<K, V> System.Collections.Generic.Dictionary<K, V>::get_Keys()",
        Context = ImportContext.Sequence, DifferentialCase = "DictionaryViews.Inspect")]
    public static object? Keys(object? map, string types, object? box) =>
        KeyCollectionModule.Project(map, true, types, box);

    [Jazor(Op.Import, "instance System.Collections.Generic.Dictionary`2/ValueCollection<K, V> System.Collections.Generic.Dictionary<K, V>::get_Values()",
        Context = ImportContext.Sequence, DifferentialCase = "DictionaryViews.Inspect")]
    public static object? Values(object? map, string types, object? box) =>
        KeyCollectionModule.Project(map, false, types, box);

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.Dictionary`2/KeyCollection<K, V>::get_Count()",
        DifferentialCase = "DictionaryViews.Inspect")]
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.Dictionary`2/ValueCollection<K, V>::get_Count()",
        DifferentialCase = "DictionaryViews.Inspect")]
    public static int ProjectedCount(object? view) => GetDictionaryCount(CollectionModule.ViewSource(view));

    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(int32)",
        Context = ImportContext.Sequence, DifferentialCase = CapacityCase)]
    public static object WithCapacity(int capacity, string types, object? box) =>
        KeyCollectionModule.ReserveKeys(Create(types, box), capacity);

    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(int32, System.Collections.Generic.IEqualityComparer<K>)",
        Context = ImportContext.Sequence, ComparisonType = "K", Comparer = ComparerUse.Slots, DifferentialCase = CapacityCase)]
    public static object WithCapacityAndComparer(int capacity, object? comparer, string types, object? box, string? equals, string? hash) =>
        KeyCollectionModule.ReserveKeys(WithComparer(comparer, types, box, equals, hash), capacity);

    [Jazor(Op.Import, "instance System.Collections.Generic.IEqualityComparer<K> System.Collections.Generic.Dictionary<K, V>::get_Comparer()",
        FactoryType = typeof(EqualityComparer<>), DifferentialCase = "language:collections/ComparerIdentity.cs")]
    public static object Comparer(object? map, string types, string element) => KeyCollectionModule.KeyComparer(map, types, element);

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::.ctor()",
        Note = "Preserves input keys and tracks normalized lookup keys separately.",
        Context = ImportContext.Sequence, DifferentialCase = "Collections.DictOps")]
    public static object Create(string types, object? box)
        => KeyCollectionModule.CreateKeyCollection(true, types, box);

    /// <summary>一个 JS 执行环境内共享键索引，单次调用同步完成。普通托管对象不会跨 Worker 共享。</summary>
    [Jazor(Op.Import, "instance void System.Collections.Concurrent.ConcurrentDictionary<K, V>::.ctor()",
        Context = ImportContext.Sequence, DifferentialCase = "ConcurrentKeys.Map")]
    public static object CreateConcurrent(string types, object? box) => CollectionModule.Concurrent(Create(types, box));

    [Jazor(Op.Import, "instance void System.Collections.Concurrent.ConcurrentDictionary<K, V>::.ctor(System.Collections.Generic.IEqualityComparer<K>)",
        Context = ImportContext.Sequence, ComparisonType = "K", Comparer = ComparerUse.Slots, DifferentialCase = "CollectionFactories.Factory")]
    public static object ConcurrentWithComparer(object? comparer, string types, object? box, string? equals, string? hash) =>
        CollectionModule.Concurrent(WithComparer(comparer, types, box, equals, hash));

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::.ctor(System.Collections.Generic.IEqualityComparer&lt;K&gt;)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::.ctor(System.Collections.Generic.IEqualityComparer<K>)",
        Context = ImportContext.Sequence, ComparisonType = "K", Comparer = ComparerUse.Slots, DifferentialCase = "language:collections/CustomComparers.cs")]
    public static object WithComparer(object? comparer, string types, object? box, string? equals, string? hash)
    {
        var dictionary = Create(types, box);
        KeyCollectionModule.AttachKeyComparer(dictionary, comparer, equals, hash);
        return dictionary;
    }

    /// <summary>instance int32 System.Collections.Generic.Dictionary&lt;K, V&gt;::get_Count()</summary>
    [Jazor(Op.Import, "instance int32 System.Collections.Concurrent.ConcurrentDictionary<K, V>::get_Count()",
        DifferentialCase = "CollectionFactories.Factory")]
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.Dictionary<K, V>::get_Count()",
        Note = "Returns the number of entries as int32.",
        DifferentialCase = "Collections.DictOps")]
    public static int Count(object? map)
    {
        if (map is null) throw new NullReferenceException();
        return GetDictionaryCount(map);
    }

    private static int FindDictionaryKey(object? map, object? key, string tag)
        => DictionarySlot(map, key, tag, false, false);

    internal static int DictionarySlot(object? map, object? key, string tag, bool insert, bool remove)
    {
        // 所有按键操作都先检查接收者，再检查键，最后才允许调用比较器。
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(key)) throw new ArgumentNullException("key");
        return KeyCollectionModule.KeySlot(map, key, tag, insert, remove);
    }

    private static int GetDictionaryCount(object? map)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        return JsRuntime.GetInt32(map, "$count");
    }

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::set_Item(K, V)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::set_Item(K, V)", ComparisonType = "K", Compare = ComparisonUse.Key,
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictOps")]
    public static void SetItem(object? map, object? key, object? value, string tag)
        => StoreDictionaryEntry(map, key, value, tag, false);

    [Jazor(Op.Import, "instance void System.Collections.Generic.Dictionary<K, V>::Add(K, V)", ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "language:m13-collections/M13DuplicateKey.cs")]
    public static void Add(object? map, object? key, object? value, string tag)
        => StoreDictionaryEntry(map, key, value, tag, true);

    private static void StoreDictionaryEntry(object? map, object? key, object? value, string tag, bool addOnly)
    {
        var index = DictionarySlot(map, key, tag, true, false);
        if (index < 0) index = ~index;
        else if (addOnly) throw new ArgumentException("An item with the same key has already been added.");
        JsRuntime.SetIndex(JsRuntime.Get(map, "$values"), index, value);
    }

    private static object? DictionaryValueAt(object? map, int index) => JsRuntime.GetIndex(JsRuntime.Get(map, "$values"), index);

    /// <summary>工厂在索引之外调用。回调可能重入同一个字典，已写入的值优先，回调抛错时不预留空槽。</summary>
    [Jazor(Op.Import, "instance V System.Collections.Concurrent.ConcurrentDictionary<K, V>::GetOrAdd(K, System.Func<K, V>)",
        ComparisonType = "K", Compare = ComparisonUse.Key, DifferentialCase = "CollectionFactories.Factory")]
    public static object? GetOrAdd(object? map, object? key, IInvocationCallback? factory, string tag)
    {
        RuntimeModule.EnsureNotNull(map);
        if (key is null) throw new ArgumentNullException("key");
        if (factory is null) throw new ArgumentNullException("valueFactory");
        int index = FindDictionaryKey(map, key, tag);
        if (index < 0)
        {
            var candidate = JsRuntime.Invoke1(factory, RuntimeModule.ValueArgument(key));
            index = DictionarySlot(map, key, tag, true, false);
            if (index < 0)
            {
                index = ~index;
                JsRuntime.SetIndex(JsRuntime.Get(map, "$values"), index, RuntimeModule.ValueArgument(candidate));
            }
        }
        return RuntimeModule.ValueArgument(DictionaryValueAt(map, index));
    }

    [Jazor(Op.Import, "instance bool System.Collections.Concurrent.ConcurrentDictionary<K, V>::TryAdd(K, V)",
        ComparisonType = "K", Compare = ComparisonUse.Key, DifferentialCase = "ConcurrentKeys.Map")]
    [Jazor(Op.Import, "instance bool System.Collections.Generic.Dictionary<K, V>::TryAdd(K, V)",
        ComparisonType = "K", Compare = ComparisonUse.Key, DifferentialCase = "KeyOperations.Copy")]
    public static bool TryAdd(object? map, object? key, object? value, string tag)
    {
        var index = DictionarySlot(map, key, tag, true, false);
        if (index >= 0) return false;
        JsRuntime.SetIndex(JsRuntime.Get(map, "$values"), ~index, value);
        return true;
    }

    /// <summary>按闭合类型提供的默认值写回未命中的输出槽。命中 null 仍返回 true。</summary>
    /// <remarks>查找可以执行用户代码或抛错。先完成唯一一次查找，再写入槽，值复制由槽的类型决定。</remarks>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::TryGetValue(K, V&)", ComparisonType = "K", Compare = ComparisonUse.Key, OutDefault = "V",
        DifferentialCase = "Collections.DictTryGet")]
    [Jazor(Op.Import, "instance bool System.Collections.Concurrent.ConcurrentDictionary<K, V>::TryGetValue(K, V&)",
        ComparisonType = "K", Compare = ComparisonUse.Key, OutDefault = "V", DifferentialCase = "ConcurrentKeys.Map")]
    public static bool TryGetValue(object? map, object? key, out object? value, object? missing, string tag)
    {
        var index = FindDictionaryKey(map, key, tag);
        value = index >= 0 ? DictionaryValueAt(map, index) : missing;
        return index >= 0;
    }

    /// <summary>instance V System.Collections.Generic.Dictionary&lt;K, V&gt;::get_Item(K)</summary>
    [Jazor(Op.Import,
        "instance V System.Collections.Generic.Dictionary<K, V>::get_Item(K)", ComparisonType = "K", Compare = ComparisonUse.Key,
        Note = "Throws KeyNotFoundException on missing key; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictMissing")]
    public static object? GetItem(object? map, object? key, string tag)
    {
        var index = FindDictionaryKey(map, key, tag);
        if (index < 0) throw new KeyNotFoundException("The given key was not present in the dictionary.");
        return DictionaryValueAt(map, index);
    }

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::ContainsKey(K)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::ContainsKey(K)", ComparisonType = "K", Compare = ComparisonUse.Key,
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictOps")]
    public static bool ContainsKey(object? map, object? key, string tag) => FindDictionaryKey(map, key, tag) >= 0;

    /// <summary>instance bool System.Collections.Generic.Dictionary&lt;K, V&gt;::Remove(K)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.Dictionary<K, V>::Remove(K)", ComparisonType = "K", Compare = ComparisonUse.Key,
        Note = "Rejects null keys with ArgumentNullException; applies optional comparer normalization.",
        DifferentialCase = "Collections.DictExtras")]
    public static bool Remove(object? map, object? key, string tag)
    {
        var index = DictionarySlot(map, key, tag, false, true);
        if (index < 0) return false;
        JsRuntime.SetIndex(JsRuntime.Get(map, "$values"), index, null);
        return true;
    }

    [Jazor(Op.Import, "instance bool System.Collections.Generic.Dictionary<K, V>::Remove(K, V&)",
        ComparisonType = "K", Compare = ComparisonUse.Key, OutDefault = "V", DifferentialCase = "KeyOperations.Remove")]
    [Jazor(Op.Import, "instance bool System.Collections.Concurrent.ConcurrentDictionary<K, V>::TryRemove(K, V&)",
        ComparisonType = "K", Compare = ComparisonUse.Key, OutDefault = "V", DifferentialCase = "ConcurrentKeys.Map")]
    public static bool RemoveValue(object? map, object? key, out object? value, object? missing, string tag)
    {
        // 比较器可能有副作用。删除和取回必须共享一次槽位查找，未命中也要覆盖 out 的旧值。
        var index = DictionarySlot(map, key, tag, false, true);
        value = index < 0 ? missing : DictionaryValueAt(map, index);
        if (index < 0) return false;
        JsRuntime.SetIndex(JsRuntime.Get(map, "$values"), index, null);
        return true;
    }

    /// <summary>instance void System.Collections.Generic.Dictionary&lt;K, V&gt;::Clear()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.Dictionary<K, V>::Clear()",
        Note = "Clears keys, values and normalized lookup keys.",
        DifferentialCase = "Collections.DictExtras")]
    [Jazor(Op.Import, "instance void System.Collections.Concurrent.ConcurrentDictionary<K, V>::Clear()", DifferentialCase = "ConcurrentKeys.Map")]
    public static void Clear(object? map)
    {
        if (JsRuntime.IsNullish(map)) throw new NullReferenceException();
        KeyCollectionModule.ResetKeyStorage(map, true);
    }

    internal static Array<string> DictionaryTypes(object? map)
    {
        var types = JsRuntime.GetStrings(map, "$entryTypes");
        if (JsRuntime.IsNotNullish(types)) return types!;
        var fields = RuntimeModule.PairTypes(RuntimeModule.BoxType(MetadataModule.Read(map).ElementBox));
        JsRuntime.Set(map, "$entryTypes", fields);
        return fields;
    }

    // ICollection<KeyValuePair<K,V>>.Remove 先验证当前值，再按键重新查找。
    // 两次之间可能执行用户代码、抛错甚至修改字典，不能沿用首次查到的槽。
    internal static bool MatchDictionaryPair(object? map, object? pair, bool remove)
    {
        var types = DictionaryTypes(map);
        var key = KeyValuePairT2Module.GetKey(pair);
        int index = FindDictionaryKey(map, key, types[0]);
        if (index < 0 || !RuntimeModule.ValueEquals(DictionaryValueAt(map, index), KeyValuePairT2Module.GetValue(pair), types[1])) return false;
        if (remove) Remove(map, key, types[0]);
        return true;
    }
}
