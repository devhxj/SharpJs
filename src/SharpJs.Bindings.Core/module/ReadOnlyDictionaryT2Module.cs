using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.ObjectModel.ReadOnlyDictionary&lt;K, V&gt; 的只读包装载体。</summary>
/// <remarks>
/// 包装在运行时登记身份，<c>$items</c> 保存被包装的 Dictionary&lt;K, V&gt; 载体，因此保持对源字典的
/// 实时观察。读取复用 <see cref="RuntimeModule"/> 的字典路径，本模块只声明包装类型自身的成员。
/// </remarks>
[Jazor(Op.Allowed, "System.Collections.ObjectModel.ReadOnlyDictionary<K, V>")]
[SharpJs.Web.ESModule("clr/ReadOnlyDictionaryT2Module.js")]
internal static class ReadOnlyDictionaryT2Module
{
    [Jazor(Op.Import, "instance void System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::.ctor(System.Collections.Generic.IDictionary<K, V>)",
        Note = "Live read-only view over a Dictionary<K, V> carrier.",
        PassSequenceType = true, DifferentialCase = "Interfaces.ReadOnlyDictionaryType")]
    public static object? Create(object? dictionary, string types, object? box)
    {
        if (dictionary is null) throw new ArgumentNullException("dictionary");
        if (!RuntimeModule.IsDictionaryCarrier(dictionary))
            throw new NotSupportedException("ReadOnlyDictionary<K, V> requires a Dictionary<K, V> carrier.");
        return RuntimeModule.CreateDictionaryView(dictionary, types, box);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::get_Count()",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static int Count(object? self)
        => RuntimeModule.CarrierCount(RuntimeModule.UnwrapDictionaryView(self));

    [Jazor(Op.Import, "instance V System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::get_Item(K)", PassKeyType = "K",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static object? GetItem(object? self, object? key, string tag)
        => RuntimeModule.DictionaryGetValue(RuntimeModule.UnwrapDictionaryView(self), key, tag);

    [Jazor(Op.Import, "instance bool System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::ContainsKey(K)", PassKeyType = "K",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static bool ContainsKey(object? self, object? key, string tag)
        => RuntimeModule.DictionaryContainsKey(RuntimeModule.UnwrapDictionaryView(self), key, tag);

    [Jazor(Op.Import, "instance bool System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::TryGetValue(K, V&)",
        PassKeyType = "K", PassOutDefault = "V",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static bool TryGetValue(object? self, object? key, out object? value, object? missing, string tag)
        => RuntimeModule.DictionaryTryGetValue(RuntimeModule.UnwrapDictionaryView(self), key, out value, missing, tag);
}
