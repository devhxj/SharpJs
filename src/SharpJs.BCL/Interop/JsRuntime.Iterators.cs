using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    [ESInline("__arg1[Symbol.asyncIterator]()")]
    public static extern object AsyncIterator(object? source);

    [ESInline("__arg1[__arg2](__arg3)")]
    public static extern object? InvokeSlot(object? source, string slot, object? value);

    [ESInline("__arg1[Symbol.iterator]()")]
    public static extern object Iterator(object? source);

    [ESInline("__arg1[Symbol.iterator]")]
    internal static extern object? IteratorFactory(object? source);

    [ESInline("(__arg1[Symbol.iterator] = __arg2)")]
    public static extern void SetIterator(object? source, object factory);

    [ESInline("__arg1.next()")]
    public static extern object Next(object? iterator);

    [ESInline("__arg1.return?.()")]
    public static extern void CloseIterator(object? iterator);

    [ESInline("Array.isArray(__arg1)")]
    public static extern bool IsArray(object? source);

    [ESInline("__arg1[__arg2]")]
    public static extern string? GetStringAt(object? array, int index);
}
