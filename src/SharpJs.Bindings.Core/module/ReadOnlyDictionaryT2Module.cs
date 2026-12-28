using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.ObjectModel.ReadOnlyDictionary&lt;K, V&gt; 的只读包装载体。</summary>
/// <remarks>
/// 包装是带 <c>$view</c> 标记的对象，<c>$items</c> 保存被包装的 Dictionary&lt;K, V&gt; 载体，因此保持对源字典的
/// 实时观察。读取复用 <see cref="RuntimeModule"/> 的字典路径，本模块只声明包装类型自身的成员。
/// </remarks>
[Jazor(Op.Allowed, "System.Collections.ObjectModel.ReadOnlyDictionary<K, V>")]
[SharpJs.Web.ESModule("clr/ReadOnlyDictionaryT2Module.js")]
internal static class ReadOnlyDictionaryT2Module
{
    [Jazor(Op.Import, "instance void System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::.ctor(System.Collections.Generic.IDictionary<K, V>)",
        Note = "Live read-only view over a Dictionary<K, V> carrier.",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryType")]
    public static object? Create(object? dictionary)
    {
        if (dictionary is null) throw new ArgumentNullException("dictionary");
        if (!RuntimeModule.IsDictionaryCarrier(dictionary))
            throw new NotSupportedException("ReadOnlyDictionary<K, V> requires a Dictionary<K, V> carrier.");
        return RuntimeModule.CreateDictionaryView(dictionary);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::get_Count()",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static int Count(object? self)
        => RuntimeModule.CarrierCount(RuntimeModule.UnwrapDictionaryView(self));

    [Jazor(Op.Import, "instance V System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::get_Item(K)",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static object? GetItem(object? self, object? key)
        => RuntimeModule.DictionaryGetValue(RuntimeModule.UnwrapDictionaryView(self), key);

    [Jazor(Op.Import, "instance bool System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::ContainsKey(K)",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static bool ContainsKey(object? self, object? key)
        => RuntimeModule.DictionaryContainsKey(RuntimeModule.UnwrapDictionaryView(self), key);

    [Jazor(Op.Import, "instance bool System.Collections.ObjectModel.ReadOnlyDictionary<K, V>::TryGetValue(K, V&)",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryMembers")]
    public static bool TryGetValue(object? self, object? key, ref object? value)
    {
        var map = RuntimeModule.UnwrapDictionaryView(self);
        if (RuntimeModule.DictionaryContainsKey(map, key))
        {
            value = RuntimeModule.DictionaryGetValue(map, key);
            return true;
        }
        value = JsRuntime.DefaultReferenceSlot(value);
        return false;
    }
}
