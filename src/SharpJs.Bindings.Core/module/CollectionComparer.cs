using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>Key normalization for the CLR Dictionary and HashSet comparer overloads.</summary>
internal static class CollectionComparer
{
    [ESInline("((__arg2 && __arg2.$norm) ? (__arg1.$norm = __arg2.$norm) : null)")]
    internal static extern void AttachNorm(this object collection, object? comparer);

    [ESInline("((__arg1).$norm ? (__arg1).$norm(__arg2) : __arg2)")]
    internal static extern object? NormalizeKey(this object collection, object? key);
}
