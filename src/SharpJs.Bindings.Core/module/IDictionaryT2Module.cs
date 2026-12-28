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
    [Jazor(Op.Import, "instance void System.Collections.Generic.IDictionary<K, V>::Add(K, V)", PassKeyType = "K",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static void Add(object? self, object? key, object? value, string tag)
    {
        RuntimeModule.RequireWritableDictionaryView(self);
        RuntimeModule.DictionaryAddValue(RuntimeModule.UnwrapDictionaryView(self), key, value, tag);
    }

    [Jazor(Op.Import, "instance V System.Collections.Generic.IDictionary<K, V>::get_Item(K)", PassKeyType = "K",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static object? GetItem(object? self, object? key, string tag)
        => RuntimeModule.DictionaryGetValue(RuntimeModule.UnwrapDictionaryView(self), key, tag);

    [Jazor(Op.Import, "instance void System.Collections.Generic.IDictionary<K, V>::set_Item(K, V)", PassKeyType = "K",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryType")]
    public static void SetItem(object? self, object? key, object? value, string tag)
    {
        RuntimeModule.RequireWritableDictionaryView(self);
        RuntimeModule.DictionarySetValue(RuntimeModule.UnwrapDictionaryView(self), key, value, tag);
    }

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IDictionary<K, V>::ContainsKey(K)", PassKeyType = "K",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static bool ContainsKey(object? self, object? key, string tag)
        => RuntimeModule.DictionaryContainsKey(RuntimeModule.UnwrapDictionaryView(self), key, tag);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IDictionary<K, V>::TryGetValue(K, V&)",
        PassKeyType = "K", PassOutDefault = "V",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static bool TryGetValue(object? self, object? key, out object? value, object? missing, string tag)
        => RuntimeModule.DictionaryTryGetValue(RuntimeModule.UnwrapDictionaryView(self), key, out value, missing, tag);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IDictionary<K, V>::Remove(K)", PassKeyType = "K",
        DifferentialCase = "Interfaces.DictionaryOverDictionary")]
    public static bool Remove(object? self, object? key, string tag)
    {
        RuntimeModule.RequireWritableDictionaryView(self);
        return RuntimeModule.DictionaryRemoveValue(RuntimeModule.UnwrapDictionaryView(self), key, tag);
    }
}
