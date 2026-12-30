using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    [Snippet("(__arg1) | 0")]
    public static extern int ToInt32(int value);

    [Snippet("(__arg1) >>> 0")]
    public static extern uint ToUInt32(uint value);

    [Snippet("(__arg1) | 0")]
    public static extern object? ToI32Object(double value);

    /// <summary>向已擦除类型的内部调用方交付 number，不创建托管的 Double 箱。</summary>
    [Snippet("__arg1")]
    internal static extern object RawNumber(double value);
}
