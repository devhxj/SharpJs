using SharpJs.Web;

namespace SharpJs.Runtime;

public static partial class RuntimeModule
{
    private static string CanonicalElement(string type)
    {
        if (JsRuntime.Equal(type, "bool")) return "System.Boolean";
        if (JsRuntime.Equal(type, "char")) return "System.Char";
        if (JsRuntime.Equal(type, "int8")) return "System.SByte";
        if (JsRuntime.Equal(type, "uint8")) return "System.Byte";
        if (JsRuntime.Equal(type, "int16")) return "System.Int16";
        if (JsRuntime.Equal(type, "uint16")) return "System.UInt16";
        if (JsRuntime.Equal(type, "int32")) return "System.Int32";
        if (JsRuntime.Equal(type, "uint32")) return "System.UInt32";
        if (JsRuntime.Equal(type, "int64")) return "System.Int64";
        if (JsRuntime.Equal(type, "uint64")) return "System.UInt64";
        if (JsRuntime.Equal(type, "native int")) return "System.IntPtr";
        if (JsRuntime.Equal(type, "native uint")) return "System.UIntPtr";
        if (JsRuntime.Equal(type, "float32")) return "System.Single";
        if (JsRuntime.Equal(type, "float64")) return "System.Double";
        if (JsRuntime.Equal(type, "string")) return "System.String";
        if (JsRuntime.Equal(type, "object")) return "System.Object";
        if (JsRuntime.EndsWith(type, "[]"))
            return JsRuntime.Concat2(CanonicalElement(JsRuntime.SliceText(type, 0, JsRuntime.StringLength(type) - 2)), "[]");
        return type;
    }

    private static bool MatchesCollection(object? value, string type)
    {
        var list = JsRuntime.Get(value, "$listTypes");
        if (JsRuntime.Equal(type, "System.Array")) return JsRuntime.IsNullish(list);
        if (JsRuntime.Equal(type, "System.Collections.IEnumerable") || JsRuntime.Equal(type, "System.Collections.IList") ||
            JsRuntime.Equal(type, "System.Collections.ICollection")) return true;
        if (!JsRuntime.StartsWith(type, "System.Collections.Generic.") ||
            JsRuntime.IsNotNullish(JsRuntime.Get(value, "$dimensions"))) return false;
        bool variant = JsRuntime.StartsWith(type, "System.Collections.Generic.IEnumerable<") ||
            JsRuntime.StartsWith(type, "System.Collections.Generic.IReadOnlyCollection<") ||
            JsRuntime.StartsWith(type, "System.Collections.Generic.IReadOnlyList<");
        if (!variant && !JsRuntime.StartsWith(type, "System.Collections.Generic.IList<") &&
            !JsRuntime.StartsWith(type, "System.Collections.Generic.ICollection<")) return false;
        string element = CanonicalElement(ClosedArguments(type)[0]);
        if (JsRuntime.IsNotNullish(list))
            return variant ? JsRuntime.ArrayIncludes(list, element) : JsRuntime.StrictEquals(JsRuntime.GetIndex(list, 0), element);
        string vector = JsRuntime.Concat2(element, "[]");
        if (JsRuntime.Equal(JsRuntime.GetText(value, "$type"), vector)) return true;
        if (!JsRuntime.GetBoolean(value, "$isRefArray")) return false;
        var types = JsRuntime.Get(value, "$types");
        return JsRuntime.Equal(element, "System.Object") || JsRuntime.IsNotNullish(types) && JsRuntime.ArrayIncludes(types, vector);
    }
}
