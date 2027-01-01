using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>冻结集合复用现有键索引。先构建独立快照，再在集合接口的写入口拒绝修改。</summary>
/// <remarks>重复键保留最后一个值。冻结后的源和请求的比较器相等时复用快照，避免重复枚举。</remarks>
[Jazor(Op.Allowed, "System.Collections.Frozen.FrozenDictionary<K, V>", Carrier = ValueCarrier.Entries)]
[Jazor(Op.Allowed, "System.Collections.Frozen.FrozenSet<T>", Carrier = ValueCarrier.Iterable)]
[Jazor(Op.Allowed, "System.Collections.Frozen.FrozenDictionary`2/AlternateLookup<K, V, A>")]
[Chunk("bcl/FrozenCollectionModule.js")]
internal static class FrozenCollectionModule
{
    private const string Assembly = "System.Collections.Immutable";
    private const string MapCase = "FrozenKeys.Dictionary", SetCase = "FrozenKeys.Set";

    [Jazor(Op.Import, "generic<2> System.Collections.Frozen.FrozenDictionary<K, V> System.Collections.Frozen.FrozenDictionary::ToFrozenDictionary(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<K, V>>, System.Collections.Generic.IEqualityComparer<K>)",
        TargetAssembly = Assembly, Context = ImportContext.Sequence, ComparisonType = "K", Compare = ComparisonUse.Key,
        Comparer = ComparerUse.WithDefault, DifferentialCase = MapCase)]
    public static object Dictionary(object? source, object? comparer, string types, object? box, string tag,
        string? equals, string? hash, string defaults)
    {
        if (source is null) throw new ArgumentNullException("source");
        var map = DictionaryT2Module.WithComparer(comparer, types, box, equals, hash);
        if (CollectionModule.IsFrozen(source) && CollectionModule.IsDictionaryCarrier(source) &&
            KeyCollectionModule.SameKeyComparer(map, source, tag, defaults)) return source;
        return CollectionModule.Freeze(DictionaryT2Module.Populate(map, source, tag, false), tag);
    }

    [Jazor(Op.Import, "generic<1> System.Collections.Frozen.FrozenSet<T> System.Collections.Frozen.FrozenSet::ToFrozenSet(System.Collections.Generic.IEnumerable<T>, System.Collections.Generic.IEqualityComparer<T>)",
        TargetAssembly = Assembly, Context = ImportContext.Sequence, ComparisonType = "T", Compare = ComparisonUse.Key,
        Comparer = ComparerUse.WithDefault, DifferentialCase = SetCase)]
    public static object Set(object? source, object? comparer, string types, object? box, string tag,
        string? equals, string? hash, string defaults)
    {
        if (source is null) throw new ArgumentNullException("source");
        var set = HashSetT1Module.WithComparer(comparer, types, box, equals, hash);
        if (CollectionModule.IsFrozen(source) && CollectionModule.IsSetCarrier(source) &&
            JsRuntime.StrictEquals(MetadataModule.Read(source).TypeName, MetadataModule.Read(set).TypeName) &&
            KeyCollectionModule.SameKeyComparer(set, source, tag, defaults)) return source;
        return CollectionModule.Freeze(KeyCollectionModule.PopulateSet(set, source, tag, defaults), tag);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.Frozen.FrozenDictionary<K, V>::get_Count()",
        TargetAssembly = Assembly, DifferentialCase = MapCase)]
    [Jazor(Op.Import, "instance int32 System.Collections.Frozen.FrozenSet<T>::get_Count()",
        TargetAssembly = Assembly, DifferentialCase = SetCase)]
    public static int Count(object? self) => CollectionModule.CarrierCount(self);

    [Jazor(Op.Import, "instance System.Collections.Generic.IEqualityComparer<K> System.Collections.Frozen.FrozenDictionary<K, V>::get_Comparer()",
        TargetAssembly = Assembly, FactoryType = typeof(EqualityComparer<>), DifferentialCase = MapCase)]
    [Jazor(Op.Import, "instance System.Collections.Generic.IEqualityComparer<T> System.Collections.Frozen.FrozenSet<T>::get_Comparer()",
        TargetAssembly = Assembly, FactoryType = typeof(EqualityComparer<>), DifferentialCase = SetCase)]
    public static object Comparer(object? self, string types, string element) => KeyCollectionModule.KeyComparer(self, types, element);

    [Jazor(Op.Import, "instance bool System.Collections.Frozen.FrozenSet<T>::Contains(T)", TargetAssembly = Assembly,
        ComparisonType = "T", Compare = ComparisonUse.Key, DifferentialCase = SetCase)]
    public static bool Contains(object? self, object? item, string tag) => CollectionModule.CarrierSetContains(self, item, tag);

    // 索引器按只读引用返回。同一个键的别名必须指向同一值槽，读取可变结构体时才复制。
    [Jazor(Op.Import, "instance V& System.Collections.Frozen.FrozenDictionary<K, V>::get_Item(K)", TargetAssembly = Assembly,
        Context = ImportContext.ResultDefault, ComparisonType = "K", Compare = ComparisonUse.Key, DifferentialCase = MapCase)]
    public static object GetItem(object? self, object? key, object? initial, int copy, string tag) =>
        CollectionsMarshalModule.GetOrNull(self, key, initial, copy, tag) ?? throw new KeyNotFoundException();

    [Jazor(Op.Import, "instance bool System.Collections.Frozen.FrozenDictionary<K, V>::TryGetValue(K, V&)", TargetAssembly = Assembly,
        ComparisonType = "K", Compare = ComparisonUse.Key, OutDefault = "V", DifferentialCase = MapCase)]
    public static bool TryGetValue(object? self, object? key, out object? value, object? missing, string tag) =>
        DictionaryT2Module.TryGetValue(self, key, out value, missing, tag);

    /// <summary>只读查找结构持有原字典。按实际切片查找，只接受提供字符跨度相等协议的内置字符串比较器。</summary>
    [Jazor(Op.Import, "generic<1> instance System.Collections.Frozen.FrozenDictionary`2/AlternateLookup<string, V, System.ReadOnlySpan<char>> System.Collections.Frozen.FrozenDictionary<string, V>::GetAlternateLookup()",
        TargetAssembly = Assembly, DifferentialCase = "FrozenKeys.Alternate")]
    public static object Alternate(object? self)
    {
        var map = RuntimeModule.EnsureNotNull(self);
        var comparer = MetadataModule.Read(map).KeyComparison?.Comparer;
        var layout = MetadataModule.Read(comparer);
        // 绑定已限定 string 键。逆变传入的 EqualityComparer<object>.Default 能比较字符串，
        // 但不能按 ReadOnlySpan<char> 查找，必须核对工厂与索引的闭合类型。
        if (comparer != null && !layout.OrdinalComparer && layout.DefaultComparisonType != CollectionModule.FrozenKeyType(map))
            throw new InvalidOperationException("The comparer does not support this alternate key.");
        return map!;
    }

    [Jazor(Op.Import, "instance bool System.Collections.Frozen.FrozenDictionary`2/AlternateLookup<string, V, System.ReadOnlySpan<char>>::TryGetValue(System.ReadOnlySpan<char>, V&)",
        TargetAssembly = Assembly, OutDefault = "V", DifferentialCase = "FrozenKeys.Alternate")]
    public static bool AlternateTryGetValue(object? lookup, object? key, out object? value, object? missing)
    {
        var map = RuntimeModule.Deref(lookup);
        return DictionaryT2Module.TryGetValue(map, SpanModule.SpanToString(key), out value, missing, CollectionModule.FrozenKeyType(map)!);
    }
}
