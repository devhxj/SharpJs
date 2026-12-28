using SharpJs.Bindings;
using SharpJs.Web;
using Text = SharpJs.Web.String;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    // Closed tags use IL signature names. Only commas at depth one
    // separate arguments. Rectangular arrays also contain commas.
    private static Array<string> ClosedArguments(string tag)
    {
        var result = new Array<string>();
        int start = Text.IndexOf(tag, "<") + 1;
        if (start == 0) return result;
        int depth = 0;
        for (int i = start; i < Text.Length(tag); ++i)
        {
            int ch = Text.CharCodeAt(tag, i);
            if (depth == 0 && (ch == 44 || ch == 62))
            {
                result.Push(Text.Trim(Text.Slice(tag, start, i - start)));
                if (ch == 62) return result;
                start = i + 1;
            }
            else if (ch == 60 || ch == 91) ++depth;
            else if (ch == 62 || ch == 93) --depth;
        }
        return result;
    }

    [RuntimeIntrinsic(RuntimeOp.RuntimeTypeName)]
    [Jazor(Op.Compile, "instance string System.Reflection.MemberInfo::get_Name()",
        nameof(RuntimeOp.RuntimeTypeName), RawStack = true, DifferentialCase = "language:m13-types/M13ClosedTypeName.cs")]
    [Jazor(Op.Compile, "instance string System.Type::get_Name()",
        nameof(RuntimeOp.RuntimeTypeName), RawStack = true, DifferentialCase = "language:m13-types/M13ClosedTypeName.cs")]
    public static string RuntimeTypeName(object? value)
    {
        string tag = RuntimeTypeToken(value);
        int open = Text.IndexOf(tag, "<");
        int end = open < 0 ? Text.Length(tag) : open;
        string name = Text.Slice(tag, 0, end);
        int dot = Text.LastIndexOf(name, ".");
        int slash = Text.LastIndexOf(name, "/");
        int start = (slash > dot ? slash : dot) + 1;
        name = Text.Slice(name, start, end - start);
        if (open < 0) return name;
        int suffix = Text.LastIndexOf(tag, ">") + 1;
        var arity = JsRuntime.ObjectText(JsRuntime.ToI32Object(JsRuntime.Length(ClosedArguments(tag))));
        return Text.Concat2(Text.Concat2(name, Text.Concat2("`", arity)),
            Text.Slice(tag, suffix, Text.Length(tag) - suffix));
    }
}
