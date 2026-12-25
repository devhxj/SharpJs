using SharpJs.Web;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    // 这些属性同时出现在绑定的内联表达式和运行时的属性访问中。保留 JS 标识符形式，
    // 以便绑定在编译期展开成原有的点访问，运行时也能用相同的键读取。
    internal const string ListVersion = "$listVersion";
    internal const string KeyNormalizer = "$norm";

    [ESInline("(__arg1 !== null && __arg1 !== undefined && typeof __arg1[Symbol.iterator] === \"function\")")]
    public static extern bool HasSymbolIterator(object? source);

    [ESInline("(__arg1 !== null && __arg1 !== undefined && typeof __arg1.next === \"function\")")]
    public static extern bool HasNext(object? source);

    [ESInline("(__arg1 === __arg1)")]
    public static extern bool IsSelfEqual(object? value);
}
