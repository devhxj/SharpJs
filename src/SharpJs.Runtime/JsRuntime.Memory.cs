using SharpJs.Web;

namespace SharpJs.Runtime;

internal static partial class JsRuntime
{
    [ESInline("(__arg1).set((__arg3).subarray(__arg4, __arg5), __arg2)")]
    internal static extern void CopyView(object? destination, int target, object? source, int start, int end);

    [ESInline("new Uint8Array(__arg1)")]
    internal static extern object AllocateBytes(int length);

    [ESInline("new Uint8Array(__arg1.buffer, __arg1.byteOffset, __arg1.byteLength)")]
    internal static extern object AsBytes(object? view);

    [ESInline("(__arg1.BYTES_PER_ELEMENT | 0)")]
    internal static extern int ElementWidth(object? view);

    [ESInline("__arg1.length = __arg2")]
    internal static extern void SetLength(object? array, int length);

    [ESInline("new __arg1(__arg2.buffer, __arg2.byteOffset + __arg3, __arg4)")]
    internal static extern object View(object? ctor, object? buffer, int offset, int length);

    [ESInline("new TextEncoder().encode(__arg1)")]
    internal static extern object EncodeUtf8(string text);

    [ESInline("Int8Array")]
    internal static extern object Int8View();

    [ESInline("Uint8Array")]
    internal static extern object Uint8View();

    [ESInline("Int16Array")]
    internal static extern object Int16View();

    [ESInline("Uint16Array")]
    internal static extern object Uint16View();

    [ESInline("Int32Array")]
    internal static extern object Int32View();

    [ESInline("Uint32Array")]
    internal static extern object Uint32View();

    [ESInline("BigInt64Array")]
    internal static extern object BigInt64View();

    [ESInline("BigUint64Array")]
    internal static extern object BigUint64View();

    [ESInline("Float32Array")]
    internal static extern object Float32View();

    [ESInline("Float64Array")]
    internal static extern object Float64View();
}
