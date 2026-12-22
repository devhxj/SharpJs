namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>String</c> primitives.</summary>
[ESHost]
public static class String
{
    [ESInline("((__arg1 ?? \"\") + (__arg2 ?? \"\"))")]
    public static extern string Concat2(string? a, string? b);

    [ESInline("((__arg1).length | 0)")]
    public static extern int Length(string s);

    [ESInline("((__arg1).charCodeAt((__arg2) | 0) | 0)")]
    public static extern int CharCodeAt(string s, int index);

    [ESInline("String.fromCharCode((__arg1) & 65535)")]
    public static extern string FromCharCode(int codeUnit);

    [ESInline("((__arg1 ?? null) === (__arg2 ?? null))")]
    public static extern bool Equal(string? a, string? b);

    [ESInline("(__arg1).slice((__arg2) | 0, ((__arg2) | 0) + ((__arg3) | 0))")]
    public static extern string Slice(string s, int start, int length);

    [ESInline("((__arg1).indexOf(__arg2) | 0)")]
    public static extern int IndexOf(string s, string value);

    [ESInline("((__arg1).lastIndexOf(__arg2) | 0)")]
    public static extern int LastIndexOf(string s, string value);

    [ESInline("(__arg1).includes(__arg2)")]
    public static extern bool Includes(string s, string value);

    [ESInline("(__arg1).startsWith(__arg2)")]
    public static extern bool StartsWith(string s, string value);

    [ESInline("(__arg1).endsWith(__arg2)")]
    public static extern bool EndsWith(string s, string value);

    [ESInline("(__arg1).replaceAll(__arg2, __arg3 ?? \"\")")]
    public static extern string ReplaceAll(string s, string oldValue, string? newValue);

    [ESInline("(__arg1).toUpperCase()")]
    public static extern string ToUpperCase(string s);

    [ESInline("(__arg1).toLowerCase()")]
    public static extern string ToLowerCase(string s);

    [ESInline("(__arg1).trim()")]
    public static extern string Trim(string s);
}
