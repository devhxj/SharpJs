using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Collections.Generic.KeyValuePair&lt;K, V&gt; 绑定。</summary>
[Jazor(Op.Allowed, "System.Collections.Generic.KeyValuePair<K, V>", Carrier = ValueCarrier.Entry)]
[SharpJs.Web.Chunk("bcl/KeyValuePairT2Module.js")]
internal static class KeyValuePairT2Module
{
    [Jazor(Op.Import, "instance void System.Collections.Generic.KeyValuePair<K, V>::Deconstruct(K&, V&)",
        DifferentialCase = "KeyOperations.Copy")]
    public static void Deconstruct(object? pair, out object? key, out object? value)
    {
        key = GetKey(pair);
        value = GetValue(pair);
    }

    [Jazor(Op.Import, "instance void System.Collections.Generic.KeyValuePair<K, V>::.ctor(K, V)",
        DefaultValueFor = "System.Collections.Generic.KeyValuePair`2", DifferentialCase = "language:collections/KeyCollectionCopy.cs")]
    public static object? Create(object? key, object? value)
    {
        var pair = JsRuntime.NewObject();
        CollectionModule.RegisterCarrier(pair, CollectionModule.PairKind);
        JsRuntime.Set(pair, CarrierKeys.Key, key);
        JsRuntime.Set(pair, CarrierKeys.Value, value);
        return pair;
    }

    [Jazor(Op.Import, "instance K System.Collections.Generic.KeyValuePair<K, V>::get_Key()",
        DifferentialCase = "language:collections/DictionaryForeach.cs")]
    public static object? GetKey(object? pair)
    {
        var p = RuntimeModule.Deref(pair);
        if (JsRuntime.IsNullish(p)) throw new NullReferenceException();
        return JsRuntime.Get(p, CarrierKeys.Key);
    }

    [Jazor(Op.Import, "instance V System.Collections.Generic.KeyValuePair<K, V>::get_Value()",
        DifferentialCase = "language:collections/DictionaryForeach.cs")]
    public static object? GetValue(object? pair)
    {
        var p = RuntimeModule.Deref(pair);
        if (JsRuntime.IsNullish(p)) throw new NullReferenceException();
        return JsRuntime.Get(p, CarrierKeys.Value);
    }
}
