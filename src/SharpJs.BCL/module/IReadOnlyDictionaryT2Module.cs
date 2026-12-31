using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>System.Collections.Generic.IReadOnlyDictionary&lt;K, V&gt; 在原生载体上的实现。</summary>
/// <remarks>
/// 只读接口没有写入，所有载体都复用 <see cref="DictionaryT2Module"/> 的字典读取路径。
/// 只读字典包装保持对被包装字典的实时观察，读取结果跟随源字典变化。
/// </remarks>
[Jazor(Op.Allowed, "System.Collections.Generic.IReadOnlyDictionary<K, V>", Carrier = ValueCarrier.Entries)]
[SharpJs.Web.Chunk("bcl/IReadOnlyDictionaryT2Module.js")]
internal static class IReadOnlyDictionaryT2Module
{
    [Jazor(Op.Import, "instance System.Collections.Generic.IEnumerable<K> System.Collections.Generic.IReadOnlyDictionary<K, V>::get_Keys()",
        Context = ImportContext.Sequence, FactoryType = typeof(Dictionary<,>.KeyCollection), DifferentialCase = "DictionaryViews.Interface")]
    public static object? Keys(object? self, string types, object? box) =>
        DictionaryT2Module.Keys(CollectionModule.UnwrapDictionaryView(self), types, box);

    [Jazor(Op.Import, "instance System.Collections.Generic.IEnumerable<V> System.Collections.Generic.IReadOnlyDictionary<K, V>::get_Values()",
        Context = ImportContext.Sequence, FactoryType = typeof(Dictionary<,>.ValueCollection), DifferentialCase = "DictionaryViews.Interface")]
    public static object? Values(object? self, string types, object? box) =>
        DictionaryT2Module.Values(CollectionModule.UnwrapDictionaryView(self), types, box);

    [Jazor(Op.Import, "instance V System.Collections.Generic.IReadOnlyDictionary<K, V>::get_Item(K)", ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.ReadOnlyDictionaryOverDictionary")]
    public static object? GetItem(object? self, object? key, string tag)
        => DictionaryT2Module.GetItem(CollectionModule.UnwrapDictionaryView(self), key, tag);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IReadOnlyDictionary<K, V>::ContainsKey(K)", ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.ReadOnlyDictionaryOverDictionary")]
    public static bool ContainsKey(object? self, object? key, string tag)
        => DictionaryT2Module.ContainsKey(CollectionModule.UnwrapDictionaryView(self), key, tag);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IReadOnlyDictionary<K, V>::TryGetValue(K, V&)",
        ComparisonType = "K", Compare = ComparisonUse.Key, OutDefault = "V",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryOverDictionary")]
    public static bool TryGetValue(object? self, object? key, out object? value, object? missing, string tag)
        => DictionaryT2Module.TryGetValue(CollectionModule.UnwrapDictionaryView(self), key, out value, missing, tag);
}
