using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class StringModule
{
    [Jazor(Op.Import, "string System.String::Concat(System.Collections.Generic.IEnumerable<string>)", DifferentialCase = "TextWindows.Concat")]
    public static string Concatenate(object? values) => JoinStrings("", values);

    [Jazor(Op.Import, "string System.String::Concat(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>)", DifferentialCase = "TextWindows.Concat")]
    public static string ConcatTwo(object? a, object? b) =>
        JsRuntime.Concat2(SpanModule.SpanToString(a), SpanModule.SpanToString(b));

    [Jazor(Op.Import, "string System.String::Concat(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>)", DifferentialCase = "TextWindows.Concat")]
    public static string ConcatThree(object? a, object? b, object? c) =>
        JsRuntime.Concat2(ConcatTwo(a, b), SpanModule.SpanToString(c));

    [Jazor(Op.Import, "string System.String::Concat(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>)", DifferentialCase = "TextWindows.Concat")]
    public static string ConcatFour(object? a, object? b, object? c, object? d) => JsRuntime.Concat2(ConcatTwo(a, b), ConcatTwo(c, d));

    [Jazor(Op.Import, "string System.String::Concat(System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>, System.ReadOnlySpan<char>)", DifferentialCase = "TextWindows.Concat")]
    public static string ConcatFive(object? a, object? b, object? c, object? d, object? e) => JsRuntime.Concat2(ConcatThree(a, b, c), ConcatTwo(d, e));

    /// <summary>string System.String::Concat(System.ReadOnlySpan&lt;string&gt;)</summary>
    [Jazor(Op.Import,
        "string System.String::Concat(System.ReadOnlySpan<string>)",
        Note = "Handles C# 13+ / .NET 11 params ReadOnlySpan<string> lowering; null elements coerce to empty string.",
        DifferentialCase = "Strings.Concat5")]
    public static string ConcatSpan(object? span)
    {
        var s = RuntimeModule.Deref(span);
        var size = SpanModule.GetSpanLength(s);
        if (size == 0) return "";
        var source = JsRuntime.Get(s, "$arr");
        var start = JsRuntime.GetInt32(s, "$start");
        var result = "";
        for (var i = 0; i < size; i++)
            result = JsRuntime.Concat2(result, JsRuntime.GetStringAt(source, start + i));
        return result;
    }
}
