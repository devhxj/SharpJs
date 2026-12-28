using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>自举实现内部使用的字符串操作。保留 CLR 的空值和 Int32 约定，业务侧的原生扩展由 Global 声明。</summary>
internal static partial class JsRuntime
{
    [ESInline("((__arg1 ?? \"\") + (__arg2 ?? \"\"))")]
    public static extern string Concat2(string? a, string? b);

    [ESInline("((__arg1).length | 0)")]
    public static extern int StringLength(string s);

    [ESInline("((__arg1).charCodeAt((__arg2) | 0) | 0)")]
    public static extern int StringCharCodeAt(string s, int index);

    [ESInline("((__arg1 ?? null) === (__arg2 ?? null))")]
    public static extern bool Equal(string? a, string? b);

    [ESInline("((__arg1).indexOf(__arg2) | 0)")]
    public static extern int StringIndexOf(string s, string value);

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
