using SharpJs.Web;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    [ESInline("(__arg1 !== null && __arg1 !== undefined && typeof __arg1[Symbol.iterator] === \"function\")")]
    public static extern bool HasSymbolIterator(object? source);

    [ESInline("(__arg1 !== null && __arg1 !== undefined && typeof __arg1.next === \"function\")")]
    public static extern bool HasNext(object? source);

    [ESInline("(__arg1 === __arg1)")]
    public static extern bool IsSelfEqual(object? value);
}
