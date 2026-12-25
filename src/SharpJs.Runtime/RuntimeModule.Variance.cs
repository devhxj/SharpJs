using SharpJs.Web;
using Text = SharpJs.Web.String;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    [RuntimeIntrinsic(RuntimeOp.TagList)]
    public static object? TagList(object? list, string type, string assignable)
    {
        JsRuntime.Set(list, "$type", type);
        JsRuntime.Set(list, "$listTypes", JsRuntime.EnumEntries(assignable));
        JsRuntime.SetInt32(list, JsRuntime.ListVersion, 0);
        return list;
    }

    private static string CanonicalElement(string type)
    {
        if (Text.Equal(type, "bool")) return "System.Boolean";
        if (Text.Equal(type, "char")) return "System.Char";
        if (Text.Equal(type, "int8")) return "System.SByte";
        if (Text.Equal(type, "uint8")) return "System.Byte";
        if (Text.Equal(type, "int16")) return "System.Int16";
        if (Text.Equal(type, "uint16")) return "System.UInt16";
        if (Text.Equal(type, "int32")) return "System.Int32";
        if (Text.Equal(type, "uint32")) return "System.UInt32";
        if (Text.Equal(type, "int64")) return "System.Int64";
        if (Text.Equal(type, "uint64")) return "System.UInt64";
        if (Text.Equal(type, "native int")) return "System.IntPtr";
        if (Text.Equal(type, "native uint")) return "System.UIntPtr";
        if (Text.Equal(type, "float32")) return "System.Single";
        if (Text.Equal(type, "float64")) return "System.Double";
        if (Text.Equal(type, "string")) return "System.String";
        if (Text.Equal(type, "object")) return "System.Object";
        if (Text.EndsWith(type, "[]"))
            return Text.Concat2(CanonicalElement(Text.Slice(type, 0, Text.Length(type) - 2)), "[]");
        return type;
    }

    private static bool MatchesCollection(object? value, string type)
    {
        var list = JsRuntime.Get(value, "$listTypes");
        if (Text.Equal(type, "System.Array")) return JsRuntime.IsNullish(list);
        if (Text.Equal(type, "System.Collections.IEnumerable") || Text.Equal(type, "System.Collections.IList") ||
            Text.Equal(type, "System.Collections.ICollection")) return true;
        if (!Text.StartsWith(type, "System.Collections.Generic.") ||
            JsRuntime.IsNotNullish(JsRuntime.Get(value, "$dimensions"))) return false;
        bool variant = Text.StartsWith(type, "System.Collections.Generic.IEnumerable<") ||
            Text.StartsWith(type, "System.Collections.Generic.IReadOnlyCollection<") ||
            Text.StartsWith(type, "System.Collections.Generic.IReadOnlyList<");
        if (!variant && !Text.StartsWith(type, "System.Collections.Generic.IList<") &&
            !Text.StartsWith(type, "System.Collections.Generic.ICollection<")) return false;
        string element = CanonicalElement(ClosedArguments(type)[0]);
        if (JsRuntime.IsNotNullish(list))
            return variant ? JsRuntime.ArrayIncludes(list, element) : JsRuntime.StrictEquals(JsRuntime.GetIndex(list, 0), element);
        string vector = Text.Concat2(element, "[]");
        if (Text.Equal(JsRuntime.GetText(value, "$type"), vector)) return true;
        if (!JsRuntime.GetBoolean(value, "$isRefArray")) return false;
        var types = JsRuntime.Get(value, "$types");
        return Text.Equal(element, "System.Object") || JsRuntime.IsNotNullish(types) && JsRuntime.ArrayIncludes(types, vector);
    }
}
