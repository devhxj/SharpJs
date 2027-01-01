using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class JsRuntime
{
    // 结构体引用允许随后取得字段地址，不能把字段暂时复制到普通 JS 数据属性。
    [Snippet("Object.defineProperty(__arg1, __arg2, { enumerable: true, configurable: true, get: __arg3, set: __arg4 })")]
    internal static extern void DefineStorageField(object? target, string name, object read, object write);

    [Snippet("(__arg1).set((__arg3).subarray(__arg4, __arg5), __arg2)")]
    internal static extern void CopyView(object? destination, int target, object? source, int start, int end);

    [Snippet("new Uint8Array(__arg1)")]
    internal static extern object AllocateBytes(int length);

    [Snippet("new Uint8Array(__arg1.buffer, __arg1.byteOffset, __arg1.byteLength)")]
    internal static extern object AsBytes(object? view);

    [Snippet("new Uint8Array(__arg1.buffer)")]
    internal static extern object BufferBytes(object? view);

    [Snippet("__arg1.buffer")]
    internal static extern object BufferOf(object? view);

    [Snippet("new Float64Array(__arg1.buffer, 0, Math.floor(__arg1.buffer.byteLength / 8))")]
    internal static extern object NumberElements(object? view);

    [Snippet("new DataView(__arg1.buffer)")]
    internal static extern object BufferWindow(object? view);

    [Snippet("__arg1.byteOffset")]
    internal static extern int ByteOffset(object? view);

    [Snippet("__arg1.buffer === __arg2.buffer")]
    internal static extern bool SameBuffer(object? left, object? right);

    [Snippet("(__arg1.BYTES_PER_ELEMENT | 0)")]
    internal static extern int ElementWidth(object? view);

    [Snippet("__arg1.length = __arg2")]
    internal static extern void SetLength(object? array, int length);

    [Snippet("new __arg1(__arg2.buffer, __arg2.byteOffset + __arg3, __arg4)")]
    internal static extern object View(object? ctor, object? buffer, int offset, int length);

    [Snippet("new DataView(__arg1.buffer, __arg1.byteOffset + __arg2, __arg3)")]
    internal static extern object DataWindow(object bytes, int offset, int count);

    [Snippet("ArrayBuffer.isView(__arg1)")]
    internal static extern bool IsBufferView(object? view);

    // 直接调用 %TypedArray%.prototype 的品牌读取器。跨 realm 仍识别相同存储，
    // 不访问实例自己的 constructor、Symbol.toStringTag，也不把 DataView 当作元素数组。
    [Snippet("Object.getOwnPropertyDescriptor(Object.getPrototypeOf(Uint8Array.prototype), Symbol.toStringTag).get.call(__arg1)")]
    internal static extern string? TypedArrayName(object? view);

    [Snippet("ArrayBuffer.isView(__arg1) && __arg1 instanceof DataView")]
    internal static extern bool IsDataWindow(object? view);

    // DataView 的 BigInt64 直接交付 i8 栈槽。只有本机整数地址需要 number 值。
    [Snippet("__arg3 === '" + BinaryLayout.NativeFormat + "' ? Number(__arg1.getBigInt64(__arg2, true)) : __arg1['get' + __arg3](__arg2, true)")]
    internal static extern object DataRead(object? view, int index, string format);

    [Snippet("__arg3 === '" + BinaryLayout.NativeFormat + "' ? __arg1.setBigInt64(__arg2, BigInt(__arg4), true) : __arg1['set' + __arg3](__arg2, __arg4, true)")]
    internal static extern void DataWrite(object? view, int index, string format, object? value);

    [Snippet("new TextEncoder().encode(__arg1)")]
    internal static extern object EncodeUtf8(string text);

    [Snippet("Uint8Array")]
    internal static extern object Uint8View();

    [Snippet("Int32Array")]
    internal static extern object Int32View();

    [Snippet("BigInt64Array")]
    internal static extern object BigInt64View();

}
