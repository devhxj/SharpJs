namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>RegExp</c>.</summary>
[ESHost]
public sealed class RegExp
{
    [ESInline("new RegExp(__arg1)")]
    public extern RegExp(string pattern);

    [ESInline("new RegExp(__arg1, __arg2)")]
    public extern RegExp(string pattern, string flags);

    public extern string Source
    {
        [ESInline("(__arg1).source")]
        get;
    }

    public extern string Flags
    {
        [ESInline("(__arg1).flags")]
        get;
    }

    [ESInline("(__arg1).test(__arg2)")]
    public extern bool Test(string input);
}
