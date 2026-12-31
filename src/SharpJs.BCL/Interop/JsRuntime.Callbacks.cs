using SharpJs.Web;

namespace SharpJs.BCL;

internal static unsafe partial class JsRuntime
{
    // ldftn 同时保留 fn、arity 和 key。宿主只消费 fn，各声明让 C# 在取址处检查完整签名。
    // 函数可能是共享的模块方法，调用方不得向其写入状态。需要独立身份时再显式 bind。
    private const string PointerFunction = "__arg1.fn";

    [Snippet(PointerFunction)]
    internal static extern object Function(delegate* managed<object?, object?> address);

    [Snippet(PointerFunction)]
    internal static extern object Function(delegate* managed<object?, object?, object?> address);

    [Snippet(PointerFunction)]
    internal static extern object Function(delegate* managed<object?, int, bool, object?> address);

    [Snippet(PointerFunction)]
    internal static extern object Function<T>(delegate* managed<T, object?> address);

    [Snippet(PointerFunction)]
    internal static extern object Function<T>(delegate* managed<T, object?, void> address);

    [Snippet(PointerFunction)]
    internal static extern object Function<T>(delegate* managed<T, object?, object?, object?> address);

    [Snippet(PointerFunction)]
    internal static extern object Function(delegate* managed<object?, void> address);

    [Snippet(PointerFunction)]
    internal static extern object Function(delegate* managed<object?, object?, void> address);

    [Snippet(PointerFunction)]
    internal static extern object Function(delegate* managed<object?, object?, object?, void> address);

    [Snippet(PointerFunction)]
    internal static extern object Function(delegate* managed<object?, int, bool, object?, void> address);
}
