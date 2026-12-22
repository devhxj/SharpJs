namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>JSON</c>.</summary>
[ESHost]
public static class JSON
{
    [ESInline("JSON.stringify(__arg1)")]
    public static extern string Stringify(object? value);

    [ESInline("JSON.parse(__arg1)")]
    public static extern object? Parse(string text);
}
