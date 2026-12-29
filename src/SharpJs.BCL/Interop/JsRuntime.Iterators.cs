using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    [Snippet("__arg1[Symbol.asyncIterator]()")]
    public static extern object AsyncIterator(object? source);

    [Snippet("__arg1[__arg2](__arg3)")]
    public static extern object? InvokeSlot(object? source, string slot, object? value);

    [Snippet("__arg1[Symbol.iterator]()")]
    public static extern object Iterator(object? source);

    [Snippet("__arg1[Symbol.iterator]")]
    internal static extern object? IteratorFactory(object? source);

    [Snippet("(__arg1[Symbol.iterator] = __arg2)")]
    public static extern void SetIterator(object? source, object factory);

    [Snippet("__arg1.next()")]
    public static extern object Next(object? iterator);

    [Snippet("__arg1.return?.()")]
    public static extern void CloseIterator(object? iterator);

    [Snippet("Array.isArray(__arg1)")]
    public static extern bool IsArray(object? source);

    [Snippet("__arg1[__arg2]")]
    public static extern string? GetStringAt(object? array, int index);
}
