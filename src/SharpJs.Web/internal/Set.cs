namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>Set&lt;T&gt;</c>.</summary>
[ESHost]
public sealed class Set<T>
{
    [ESInline("new Set()")]
    public extern Set();

    public extern int Size
    {
        [ESInline("((__arg1).size | 0)")]
        get;
    }

    [ESInline("(__arg1).add(__arg2)")]
    public extern Set<T> Add(T value);

    [ESInline("(__arg1).has(__arg2)")]
    public extern bool Has(T value);

    [ESInline("(__arg1).delete(__arg2)")]
    public extern bool Delete(T value);

    [ESInline("(__arg1).clear()")]
    public extern void Clear();

    /// <summary>Attaches an optional key-normalization callback (used by <c>HashSet&lt;T&gt;</c> comparer bindings).</summary>
    [ESInline("((__arg2 && __arg2.$norm) ? (__arg1.$norm = __arg2.$norm) : null)")]
    public extern void AttachNorm(object? comparer);

    /// <summary>Applies the attached key-normalization callback if present.</summary>
    [ESInline("((__arg1).$norm ? (__arg1).$norm(__arg2) : __arg2)")]
    public extern T NormalizeKey(T item);
}
