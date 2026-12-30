using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class ArrayModule
{
    // 向量附加的泛型接口由编译器按完整元素身份登记。多维数组和向量共同继承这些非泛型协议。
    internal static bool MatchesArrayInterface(string type) =>
        JsRuntime.Equal(type, "System.Array") || JsRuntime.Equal(type, "System.Collections.IEnumerable") ||
        JsRuntime.Equal(type, "System.Collections.IList") || JsRuntime.Equal(type, "System.Collections.ICollection");
}
