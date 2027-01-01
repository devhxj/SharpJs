using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>System.Collections.ObjectModel.ReadOnlyDictionary&lt;K, V&gt; 的只读包装载体。</summary>
/// <remarks>
/// 包装在运行时登记身份，私有弱表保存被包装的 Dictionary&lt;K, V&gt; 载体，因此保持对源字典的
/// 实时观察。读取复用 <see cref="DictionaryT2Module"/> 的字典路径，本模块只声明包装类型自身的成员。
/// </remarks>
[Jazor(Op.Allowed, "System.Collections.ObjectModel.ReadOnlyDictionary<K, V>")]
[SharpJs.Web.Chunk("bcl/ReadOnlyDictionaryT2Module.js")]
internal static class ReadOnlyDictionaryT2Module
{
    [Jazor(Op.Import, "instance void System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::.ctor(System.Collections.Generic.IDictionary<K, V>)",
        Note = "Live read-only view over a Dictionary<K, V> carrier.",
        Context = ImportContext.SequenceConstructor, DifferentialCase = "Interfaces.ReadOnlyDictionaryType")]
    public static object? Create(object? dictionary, string types, object? box, object? instance)
    {
        if (dictionary is null) throw new ArgumentNullException("dictionary");
        if (!CollectionModule.IsDictionaryCarrier(dictionary))
            throw new NotSupportedException("ReadOnlyDictionary<K, V> requires a Dictionary<K, V> carrier.");
        return CollectionModule.CreateDictionaryView(dictionary, types, box, instance);
    }

    [Jazor(Op.Import, "instance System.Collections.Generic.IDictionary<K, V> System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::get_Dictionary()",
        DifferentialCase = "DerivedViews.Map")]
    public static object? Dictionary(object self) => CollectionModule.ViewSource(self);

    [Jazor(Op.Import, "instance int32 System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::get_Count()",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static int Count(object? self)
        => CollectionModule.CarrierCount(CollectionModule.UnwrapDictionaryView(self));

    [Jazor(Op.Import, "instance V System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::get_Item(K)", ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static object? GetItem(object? self, object? key, string tag)
        => DictionaryT2Module.GetItem(CollectionModule.UnwrapDictionaryView(self), key, tag);

    [Jazor(Op.Import, "instance bool System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::ContainsKey(K)", ComparisonType = "K", Compare = ComparisonUse.Key,
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static bool ContainsKey(object? self, object? key, string tag)
        => DictionaryT2Module.ContainsKey(CollectionModule.UnwrapDictionaryView(self), key, tag);

    [Jazor(Op.Import, "instance bool System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::TryGetValue(K, V&)",
        ComparisonType = "K", Compare = ComparisonUse.Key, OutDefault = "V",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static bool TryGetValue(object? self, object? key, out object? value, object? missing, string tag)
        => DictionaryT2Module.TryGetValue(CollectionModule.UnwrapDictionaryView(self), key, out value, missing, tag);
}
