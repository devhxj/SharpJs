using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    [Snippet("__arg1.catch(__arg2)")]
    internal static extern void ObserveRejection(object? task, object observer);

    [Snippet("Promise.allSettled(__arg1)")]
    public static extern object? PromiseAllSettled(object? tasks);

    [Snippet("setTimeout(__arg1, (__arg2) | 0)")]
    public static extern object? SetTimeoutId(object? callback, int milliseconds);

    [Snippet("clearTimeout(__arg1)")]
    public static extern void ClearTimeout(object? timerId);
}
