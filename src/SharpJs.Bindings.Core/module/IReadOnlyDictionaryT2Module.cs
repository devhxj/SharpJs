using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.IReadOnlyDictionary&lt;K, V&gt; 在原生载体上的实现。</summary>
/// <remarks>
/// 只读接口没有写入，所有载体都复用 <see cref="RuntimeModule"/> 的字典读取路径。
/// 只读字典包装保持对被包装字典的实时观察，读取结果跟随源字典变化。
/// </remarks>
[SharpJs.Web.ESModule("clr/IReadOnlyDictionaryT2Module.js")]
internal static class IReadOnlyDictionaryT2Module
{
    [Jazor(Op.Import, "instance V System.Collections.Generic.IReadOnlyDictionary<K, V>::get_Item(K)",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryOverDictionary")]
    public static object? GetItem(object? self, object? key)
        => RuntimeModule.DictionaryGetValue(RuntimeModule.UnwrapDictionaryView(self), key);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IReadOnlyDictionary<K, V>::ContainsKey(K)",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryOverDictionary")]
    public static bool ContainsKey(object? self, object? key)
        => RuntimeModule.DictionaryContainsKey(RuntimeModule.UnwrapDictionaryView(self), key);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.IReadOnlyDictionary<K, V>::TryGetValue(K, V&)",
        DifferentialCase = "Interfaces.ReadOnlyDictionaryOverDictionary")]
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
