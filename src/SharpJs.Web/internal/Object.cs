namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>Object</c> static helpers.</summary>
[ESHost]
public static class Object
{
    [ESInline("Object.hasOwn(__arg1, __arg2)")]
    public static extern bool HasOwn(object target, string property);

    [ESInline("Object.keys(__arg1)")]
    public static extern Array<string> Keys(object target);

    [ESInline("Object.values(__arg1)")]
    public static extern Array<object?> Values(object target);

    [ESInline("Object.fromEntries(__arg1)")]
    public static extern object FromEntries(object entries);
}
