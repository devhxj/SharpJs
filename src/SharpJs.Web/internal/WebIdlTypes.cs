namespace SharpJs.Web;

/// <summary>Host projection of JavaScript <c>BigInt</c> value (distinct from CLR <c>System.Numerics.BigInteger</c>).</summary>
[ESHost]
public readonly struct BigInt
{
    public static extern implicit operator BigInt(long value);
    public static extern implicit operator BigInt(ulong value);
}

/// <summary>Host projection of a JavaScript <c>Promise</c> returned by WebIDL async APIs.</summary>
[ESHost]
public class PromiseResult
{
    [ESInline("(__arg1).then(__arg2)")]
    public extern PromiseResult Then(Action onFulfilled);

    [ESInline("(__arg1).catch(__arg2)")]
    public extern PromiseResult Catch(Action<object?> onRejected);
}

/// <summary>Host projection of a JavaScript <c>Promise&lt;T&gt;</c> returned by WebIDL async APIs.</summary>
[ESHost]
public class PromiseResult<T> : PromiseResult
{
    [ESInline("(__arg1).then(__arg2)")]
    public extern PromiseResult<TResult> Then<TResult>(Func<T, TResult> onFulfilled);

    [ESInline("(__arg1).catch(__arg2)")]
    public extern PromiseResult<T> Catch(Func<object?, T> onRejected);
}

/// <summary>Marker interface for WebIDL <c>BufferSource</c>.</summary>
[ESHost]
public interface IBufferSource
{
}

/// <summary>Marker interface for WebIDL <c>AllowSharedBufferSource</c>.</summary>
[ESHost]
public interface IAllowSharedBufferSource : IBufferSource
{
}

/// <summary>Marker interface for WebIDL <c>ArrayBufferView</c>.</summary>
[ESHost]
public interface IArrayBufferView : IAllowSharedBufferSource
{
}

/// <summary>Host projection of JavaScript <c>ArrayBuffer</c>.</summary>
[ESHost]
public class ArrayBuffer : IAllowSharedBufferSource
{
    protected ArrayBuffer() { }

    [ESInline("new ArrayBuffer((__arg1) | 0)")]
    public extern ArrayBuffer(int byteLength);

    public extern int ByteLength
    {
        [ESInline("((__arg1).byteLength | 0)")]
        get;
    }
}

/// <summary>Host projection of JavaScript <c>SharedArrayBuffer</c>.</summary>
[ESHost]
public class SharedArrayBuffer : ArrayBuffer, IAllowSharedBufferSource
{
    [ESInline("new SharedArrayBuffer((__arg1) | 0)")]
    public extern SharedArrayBuffer(int byteLength);
}

/// <summary>Host projection of JavaScript <c>DataView</c>.</summary>
[ESHost]
public class DataView : IArrayBufferView
{
    [ESInline("new DataView(__arg1)")]
    public extern DataView(ArrayBuffer buffer);
}

/// <summary>Host projection of JavaScript <c>Int8Array</c>.</summary>
[ESHost]
public class Int8Array : IArrayBufferView
{
    [ESInline("new Int8Array((__arg1) | 0)")]
    public extern Int8Array(int length);
}

/// <summary>Host projection of JavaScript <c>Uint8Array</c>.</summary>
[ESHost]
public class Uint8Array : IArrayBufferView
{
    [ESInline("new Uint8Array((__arg1) | 0)")]
    public extern Uint8Array(int length);
}

/// <summary>Host projection of JavaScript <c>Uint8ClampedArray</c>.</summary>
[ESHost]
public class Uint8ClampedArray : IArrayBufferView
{
    [ESInline("new Uint8ClampedArray((__arg1) | 0)")]
    public extern Uint8ClampedArray(int length);
}

/// <summary>Host projection of JavaScript <c>Int16Array</c>.</summary>
[ESHost]
public class Int16Array : IArrayBufferView
{
    [ESInline("new Int16Array((__arg1) | 0)")]
    public extern Int16Array(int length);
}

/// <summary>Host projection of JavaScript <c>Uint16Array</c>.</summary>
[ESHost]
public class Uint16Array : IArrayBufferView
{
    [ESInline("new Uint16Array((__arg1) | 0)")]
    public extern Uint16Array(int length);
}

/// <summary>Host projection of JavaScript <c>Int32Array</c>.</summary>
[ESHost]
public class Int32Array : IArrayBufferView
{
    [ESInline("new Int32Array((__arg1) | 0)")]
    public extern Int32Array(int length);
}

/// <summary>Host projection of JavaScript <c>Uint32Array</c>.</summary>
[ESHost]
public class Uint32Array : IArrayBufferView
{
    [ESInline("new Uint32Array((__arg1) | 0)")]
    public extern Uint32Array(int length);
}

/// <summary>Host projection of JavaScript <c>Float16Array</c>.</summary>
[ESHost]
public class Float16Array : IArrayBufferView
{
    [ESInline("new Float16Array((__arg1) | 0)")]
    public extern Float16Array(int length);
}

/// <summary>Host projection of JavaScript <c>Float32Array</c>.</summary>
[ESHost]
public class Float32Array : IArrayBufferView
{
    [ESInline("new Float32Array((__arg1) | 0)")]
    public extern Float32Array(int length);
}

/// <summary>Host projection of JavaScript <c>Float64Array</c>.</summary>
[ESHost]
public class Float64Array : IArrayBufferView
{
    [ESInline("new Float64Array((__arg1) | 0)")]
    public extern Float64Array(int length);
}

/// <summary>Host projection of JavaScript <c>BigInt64Array</c>.</summary>
[ESHost]
public class BigInt64Array : IArrayBufferView
{
    [ESInline("new BigInt64Array((__arg1) | 0)")]
    public extern BigInt64Array(int length);
}

/// <summary>Host projection of JavaScript <c>BigUint64Array</c>.</summary>
[ESHost]
public class BigUint64Array : IArrayBufferView
{
    [ESInline("new BigUint64Array((__arg1) | 0)")]
    public extern BigUint64Array(int length);
}

/// <summary>Host projection of JavaScript <c>WindowProxy</c>.</summary>
[ESHost]
public class WindowProxy
{
}
