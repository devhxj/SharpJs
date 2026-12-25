using SharpJs.Web;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    [ESInline("__arg1.catch(__arg2)")]
    internal static extern void ObserveRejection(object? task, Action<object?> observer);

    [ESInline("Promise.allSettled(__arg1)")]
    public static extern object? PromiseAllSettled(object? tasks);

    [ESInline("setTimeout(__arg1, (__arg2) | 0)")]
    public static extern object? SetTimeoutId(object? callback, int milliseconds);

    [ESInline("clearTimeout(__arg1)")]
    public static extern void ClearTimeout(object? timerId);
}
