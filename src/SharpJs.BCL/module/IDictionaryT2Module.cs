using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>System.Collections.Generic.IDictionary&lt;K, V&gt; 在原生载体上的实现。</summary>
/// <remarks>
/// 键的查找、比较和异常由 <see cref="DictionaryT2Module"/> 的字典方法维护，这里只负责解开只读包装并拒绝写入。
/// </remarks>
[SharpJs.Web.Chunk("bcl/IDictionaryT2Module.js")]
internal static class IDictionaryT2Module
{
    [Jazor(Op.Import, "instance void System.Collections.Generic.IDictionary<K, V>::Add(K, V)", ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static void Add(object? self, object? key, object? value, string tag)
    {
        CollectionModule.RequireWritableDictionaryView(self);
        DictionaryT2Module.Add(CollectionModule.UnwrapDictionaryView(self), key, value, tag);
    }

    [Jazor(Op.Import, "instance V System.Collections.Generic.IDictionary<K, V>::get_Item(K)", ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static object? GetItem(object? self, object? key, string tag)
        => DictionaryT2Module.GetItem(CollectionModule.UnwrapDictionaryView(self), key, tag);

    [Jazor(Op.Import, "instance void System.Collections.Generic.IDictionary<K, V>::set_Item(K, V)", ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.ReadOnlyDictionaryType")]
    public static void SetItem(object? self, object? key, object? value, string tag)
    {
        CollectionModule.RequireWritableDictionaryView(self);
        DictionaryT2Module.SetItem(CollectionModule.UnwrapDictionaryView(self), key, value, tag);
    }

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IDictionary<K, V>::ContainsKey(K)", ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static bool ContainsKey(object? self, object? key, string tag)
        => DictionaryT2Module.ContainsKey(CollectionModule.UnwrapDictionaryView(self), key, tag);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IDictionary<K, V>::TryGetValue(K, V&)",
        ComparisonType = "K", Compare = ComparisonUse.Key, OutDefault = "V",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static bool TryGetValue(object? self, object? key, out object? value, object? missing, string tag)
        => DictionaryT2Module.TryGetValue(CollectionModule.UnwrapDictionaryView(self), key, out value, missing, tag);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IDictionary<K, V>::Remove(K)", ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static bool Remove(object? self, object? key, string tag)
    {
        CollectionModule.RequireWritableDictionaryView(self);
        return DictionaryT2Module.Remove(CollectionModule.UnwrapDictionaryView(self), key, tag);
    }
}
