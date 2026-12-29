using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class StringModule
{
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
