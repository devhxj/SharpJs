namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>Date</c>.</summary>
[ESHost]
public sealed class Date
{
    [ESInline("new Date()")]
    public extern Date();

    [ESInline("new Date(__arg1)")]
    public extern Date(double milliseconds);

    [ESInline("Date.now()")]
    public static extern double Now();

    [ESInline("(__arg1).getTime()")]
    public extern double GetTime();

    [ESInline("(__arg1).toISOString()")]
    public extern string ToISOString();
}
