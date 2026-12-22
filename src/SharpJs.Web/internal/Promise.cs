namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>Promise</c> static combinators.</summary>
[ESHost]
public static class Promise
{
    [ESInline("Promise.resolve(__arg1)")]
    public static extern object Resolve(object? value);

    [ESInline("Promise.reject(__arg1)")]
    public static extern object Reject(object? reason);

    [ESInline("Promise.all(__arg1)")]
    public static extern object All(object? iterable);
}
