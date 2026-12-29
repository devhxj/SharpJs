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
}
