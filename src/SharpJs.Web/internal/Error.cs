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
}
