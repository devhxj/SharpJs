using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.IDictionary&lt;K, V&gt; 在原生载体上的实现。</summary>
/// <remarks>
/// 键的查找、比较和异常由 <see cref="RuntimeModule"/> 的字典方法维护，这里只负责解开只读包装并拒绝写入。
/// </remarks>
[SharpJs.Web.ESModule("clr/IDictionaryT2Module.js")]
internal static class IDictionaryT2Module
{
    [Jazor(Op.Import, "instance void System.Collections.Generic.IDictionary<K, V>::Add(K, V)",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static void Add(object? self, object? key, object? value)
    {
        RuntimeModule.RequireWritableDictionaryView(self);
        RuntimeModule.DictionaryAddValue(RuntimeModule.UnwrapDictionaryView(self), key, value);
    }

    [Jazor(Op.Import, "instance V System.Collections.Generic.IDictionary<K, V>::get_Item(K)",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static object? GetItem(object? self, object? key)
        => RuntimeModule.DictionaryGetValue(RuntimeModule.UnwrapDictionaryView(self), key);

    [Jazor(Op.Import, "instance void System.Collections.Generic.IDictionary<K, V>::set_Item(K, V)",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryType")]
    public static void SetItem(object? self, object? key, object? value)
    {
        RuntimeModule.RequireWritableDictionaryView(self);
        RuntimeModule.DictionarySetValue(RuntimeModule.UnwrapDictionaryView(self), key, value);
    }

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IDictionary<K, V>::ContainsKey(K)",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static bool ContainsKey(object? self, object? key)
        => RuntimeModule.DictionaryContainsKey(RuntimeModule.UnwrapDictionaryView(self), key);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IDictionary<K, V>::TryGetValue(K, V&)",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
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

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IDictionary<K, V>::Remove(K)",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static bool Remove(object? self, object? key)
    {
        RuntimeModule.RequireWritableDictionaryView(self);
        return RuntimeModule.DictionaryRemoveValue(RuntimeModule.UnwrapDictionaryView(self), key);
    }
}
