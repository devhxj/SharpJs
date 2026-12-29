using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    [Snippet("(__arg1).set((__arg3).subarray(__arg4, __arg5), __arg2)")]
    internal static extern void CopyView(object? destination, int target, object? source, int start, int end);

    [Snippet("new Uint8Array(__arg1)")]
    internal static extern object AllocateBytes(int length);

    [Snippet("new Uint8Array(__arg1.buffer, __arg1.byteOffset, __arg1.byteLength)")]
    internal static extern object AsBytes(object? view);

    [Snippet("(__arg1.BYTES_PER_ELEMENT | 0)")]
    internal static extern int ElementWidth(object? view);

    [Snippet("__arg1.length = __arg2")]
    internal static extern void SetLength(object? array, int length);

    [Snippet("new __arg1(__arg2.buffer, __arg2.byteOffset + __arg3, __arg4)")]
    internal static extern object View(object? ctor, object? buffer, int offset, int length);

    [Snippet("new TextEncoder().encode(__arg1)")]
    internal static extern object EncodeUtf8(string text);

    [Snippet("Int8Array")]
    internal static extern object Int8View();

    [Snippet("Uint8Array")]
    internal static extern object Uint8View();

    [Snippet("Int16Array")]
    internal static extern object Int16View();

    [Snippet("Uint16Array")]
    internal static extern object Uint16View();

    [Snippet("Int32Array")]
    internal static extern object Int32View();

    [Snippet("Uint32Array")]
    internal static extern object Uint32View();

    [Snippet("BigInt64Array")]
    internal static extern object BigInt64View();

    [Snippet("BigUint64Array")]
    internal static extern object BigUint64View();

    [Snippet("Float32Array")]
    internal static extern object Float32View();

    [Snippet("Float64Array")]
    internal static extern object Float64View();
}
