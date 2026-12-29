using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Collections.Generic.KeyValuePair&lt;K, V&gt; 绑定。</summary>
[Jazor(Op.Allowed, "System.Collections.Generic.KeyValuePair")]
[SharpJs.Web.ESModule("clr/KeyValuePairT2Module.js")]
internal static class KeyValuePairT2Module
{
    [Jazor(Op.Import, "instance void System.Collections.Generic.KeyValuePair<K, V>::.ctor(K, V)",
        DefaultValueFor = "System.Collections.Generic.KeyValuePair`2", DifferentialCase = "language:collections/KeyCollectionCopy.cs")]
    public static object? Create(object? key, object? value)
        => RuntimeModule.CreateKeyValuePair(key, value);

    [Jazor(Op.Import, "instance K System.Collections.Generic.KeyValuePair<K, V>::get_Key()",
        DifferentialCase = "language:collections/DictionaryForeach.cs")]
    public static object? GetKey(object? pair)
        => RuntimeModule.GetKeyValuePairKey(pair);

    [Jazor(Op.Import, "instance V System.Collections.Generic.KeyValuePair<K, V>::get_Value()",
        DifferentialCase = "language:collections/DictionaryForeach.cs")]
    public static object? GetValue(object? pair)
        => RuntimeModule.GetKeyValuePairValue(pair);
}
