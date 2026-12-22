namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>Map&lt;K, V&gt;</c>.</summary>
[ESHost]
public sealed class Map<TKey, TValue>
{
    [ESInline("new Map()")]
    public extern Map();

    public extern int Size
    {
        [ESInline("((__arg1).size | 0)")]
        get;
    }

    [ESInline("(__arg1).set(__arg2, __arg3)")]
    public extern Map<TKey, TValue> Set(TKey key, TValue value);

    [ESInline("(__arg1).get(__arg2)")]
    public extern TValue Get(TKey key);

    [ESInline("(__arg1).has(__arg2)")]
    public extern bool Has(TKey key);

    [ESInline("(__arg1).delete(__arg2)")]
    public extern bool Delete(TKey key);

    [ESInline("(__arg1).clear()")]
    public extern void Clear();

    /// <summary>Attaches an optional key-normalization callback (used by <c>Dictionary&lt;K, V&gt;</c> comparer bindings).</summary>
    [ESInline("((__arg2 && __arg2.$norm) ? (__arg1.$norm = __arg2.$norm) : null)")]
    public extern void AttachNorm(object? comparer);

    /// <summary>Applies the attached key-normalization callback if present.</summary>
    [ESInline("((__arg1).$norm ? (__arg1).$norm(__arg2) : __arg2)")]
    public extern TKey NormalizeKey(TKey key);
}
