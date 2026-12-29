using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    [Snippet("!!__arg1.$equals(__arg2)")]
    internal static extern bool InvokeEquals(object? receiver, object? other);

    [Snippet("Number(__arg1) >>> 0")]
    internal static extern object UnsignedNumber(object? value);

    [Snippet("(__arg1 & __arg2) === __arg2")]
    internal static extern bool ContainsBits(object? value, object? flag);

    [Snippet("__arg1.split('|')")]
    internal static extern Array<string> SplitTags(string map);

    [Snippet("__arg1.names")]
    internal static extern Array<string> EnumNames(object map);

    [Snippet("__arg1.values")]
    internal static extern Array<BigInt> EnumValues(object map);

    [Snippet("__arg1.format(__arg2, __arg1)")]
    internal static extern string FormatEnum(object map, object? value);

    [Snippet("__arg1 === 0 || __arg1 === 0n")]
    internal static extern bool IsZero(object? value);

    [Snippet("__arg1 === 1 || __arg1 === 1n")]
    internal static extern bool IsOne(object? value);

    [Snippet("__arg1 + __arg2")]
    internal static extern object? AddNumbers(object? value, object? delta);

    [Snippet("-__arg1")]
    internal static extern object? Negated(object? value);

    [Snippet("Number(__arg1) | 0")]
    internal static extern object? SignedNumber(object? value);

    [Snippet("Math.abs(__arg1)")]
    internal static extern object AbsoluteNumber(object? value);

    [Snippet("Math.fround(__arg1)")]
    internal static extern object RoundSingle(object? value);

    [Snippet("typeof __arg1.$layout === 'number' && Array.isArray(__arg1.$items)")]
    internal static extern bool IsTuple(object? value);
}
