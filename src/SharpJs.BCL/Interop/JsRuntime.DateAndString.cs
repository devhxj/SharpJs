using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    [Snippet("__arg1")]
    internal static extern long ReadTicks(object? ticks);

    [Snippet("String.fromCodePoint(__arg1.codePointAt(__arg2))")]
    internal static extern string ScalarAt(string text, int index);
}
