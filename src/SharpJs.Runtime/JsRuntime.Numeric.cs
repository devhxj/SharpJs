using SharpJs.Web;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    [ESInline("(__arg1) | 0")]
    public static extern int ToInt32(int value);

    [ESInline("(__arg1) >>> 0")]
    public static extern uint ToUInt32(uint value);

    [ESInline("(__arg1) | 0")]
    public static extern object? ToI32Object(double value);
}
