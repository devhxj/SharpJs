namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>Error</c>.</summary>
[ESHost]
public sealed class Error
{
    [ESInline("new Error(__arg1)")]
    public extern Error(string message);

    public extern string Message
    {
        [ESInline("(__arg1).message")]
        get;
    }

    public extern string Name
    {
        [ESInline("(__arg1).name")]
        get;
    }

    public extern string? Stack
    {
        [ESInline("(__arg1).stack ?? null")]
        get;
    }

    public extern object? Cause
    {
        [ESInline("(__arg1).cause ?? null")]
        get;
    }

    [ESInline("((__arg1).$type = __arg2)")]
    public static extern void SetType(Error error, string typeName);

    [ESInline("((__arg1).$types = __arg2)")]
    public static extern void SetTypes(Error error, Array<string> types);

    [ESInline("((__arg1).cause = __arg2)")]
    public static extern void SetCause(Error error, object? inner);
}
