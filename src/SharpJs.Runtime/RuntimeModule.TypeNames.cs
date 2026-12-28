using SharpJs.Bindings;
using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    // Closed tags use IL signature names. Only commas at depth one
    // separate arguments. Rectangular arrays also contain commas.
    private static Array<string> ClosedArguments(string tag)
    {
        var result = new Array<string>();
        int start = JsRuntime.StringIndexOf(tag, "<") + 1;
        if (start == 0) return result;
        int depth = 0;
        for (int i = start; i < JsRuntime.StringLength(tag); ++i)
        {
            int ch = JsRuntime.StringCharCodeAt(tag, i);
            if (depth == 0 && (ch == 44 || ch == 62))
            {
                result.Push(JsRuntime.Trim(JsRuntime.SliceText(tag, start, i - start)));
                if (ch == 62) return result;
                start = i + 1;
            }
            else if (ch == 60 || ch == 91) ++depth;
            else if (ch == 62 || ch == 93) --depth;
        }
        return result;
    }

    [Jazor(Op.Import, "instance string System.Reflection.MemberInfo::get_Name()", DifferentialCase = "language:m13-types/M13ClosedTypeName.cs")]
    [Jazor(Op.Import, "instance string System.Type::get_Name()", DifferentialCase = "language:m13-types/M13ClosedTypeName.cs")]
    public static string RuntimeTypeName(object? value)
    {
        string tag = RuntimeTypeToken(value);
        int open = JsRuntime.StringIndexOf(tag, "<");
        int end = open < 0 ? JsRuntime.StringLength(tag) : open;
        string name = JsRuntime.SliceText(tag, 0, end);
        int dot = JsRuntime.LastIndexOf(name, ".");
        int slash = JsRuntime.LastIndexOf(name, "/");
        int start = (slash > dot ? slash : dot) + 1;
        name = JsRuntime.SliceText(name, start, end - start);
        if (open < 0) return name;
        int suffix = JsRuntime.LastIndexOf(tag, ">") + 1;
        var arity = JsRuntime.ObjectText(JsRuntime.ToI32Object(JsRuntime.Length(ClosedArguments(tag))));
        return JsRuntime.Concat2(JsRuntime.Concat2(name, JsRuntime.Concat2("`", arity)),
            JsRuntime.SliceText(tag, suffix, JsRuntime.StringLength(tag) - suffix));
    }
}
