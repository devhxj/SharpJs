namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>console</c>.</summary>
[ESHost]
public static class Console
{
    [ESInline("console.log(__arg1)")]
    public static extern void Log(object? value);

    [ESInline("console.warn(__arg1)")]
    public static extern void Warn(object? value);

    [ESInline("console.error(__arg1)")]
    public static extern void Error(object? value);
}
