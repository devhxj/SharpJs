using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class RuntimeModule
{
    // Closed tags use IL signature names. Only commas at depth one
    // separate arguments. Rectangular arrays also contain commas.
    internal static Array<string> ClosedArguments(string tag)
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

    // 签名中的 Nullable<T> 是值字段，空值也会终止字段散列查找。Nullable<T>[] 则是引用字段。
    internal static bool OptionalField(string type) =>
        JsRuntime.StartsWith(type, "System.Nullable<") && JsRuntime.EndsWith(type, ">");

    internal static string FieldType(string type) =>
        ArrayModule.CanonicalElement(OptionalField(type) ? ClosedArguments(type)[0] : type);

    /// <summary>从闭合键值对的元素标签取得两个字段的比较标签。标签按签名语法分隔，保留嵌套参数和数组。</summary>
    internal static Array<string> PairTypes(string tag)
    {
        var fields = ClosedArguments(tag);
        for (int i = 0; i < JsRuntime.Length(fields); i++)
            fields[i] = FieldType(fields[i]);
        return fields;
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
