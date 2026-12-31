using SharpJs.Web;
using Wasm = SharpJs.Web.WebAssembly;

namespace SharpJs.BCL;

/// <summary>当前 ES 模块独占一个同步 Wasm 实例。内核无宿主导入，运算过程中不保留调用方的数组。</summary>
/// <remarks>实例的线性内存仅用作工作区。原地覆盖第一段，完成后仅写回有效元素。
/// 输入和输出都允许是带偏移的视图，不能将 JS 的 byteOffset 当作 Wasm 地址。</remarks>
[Chunk("bcl/TensorKernels.js")]
internal static class TensorKernels
{
    private static object? _exports;
    private static object? _single;
    private static object? _double;

    [Snippet("typeof WebAssembly === 'object' && typeof atob === 'function'")]
    private static extern bool Available();

    [Snippet("atob(__arg1)")]
    private static extern string Atob(string base64);

    private static Uint8Array Decode(string base64)
    {
        // atob 的每个码元正好对应一个字节。不能用 UTF-8 编码，否则高位字节会被展开。
        string binary = Atob(base64);
        int length = JsRuntime.Length(binary);
        var bytes = new Uint8Array(length);
        for (int i = 0; i < length; i++)
            bytes[i] = (byte)JsRuntime.CharCodeAt(binary, i);
        return bytes;
    }

    [Snippet("(__arg1).memory.grow(__arg2)")]
    private static extern void Grow(object exports, int pages);

    [Snippet("new Float32Array(__arg1.memory.buffer, __arg2)")]
    private static extern object Singles(object exports, int start);

    [Snippet("new Float64Array(__arg1.memory.buffer, __arg2)")]
    private static extern object Doubles(object exports, int start);

    [Snippet("(__arg1)[__arg2](__arg3, __arg4, __arg5, __arg6)")]
    private static extern void Invoke(object exports, string name, int target, int source, double operand, int count);

    private static object Load()
    {
        if (!Available()) throw new PlatformNotSupportedException();
        var bytes = Decode(TensorKernelBytes.Base64);
        if (!Wasm.WebAssembly.Validate(bytes)) throw new PlatformNotSupportedException();
        return new Wasm.Instance(new Wasm.Module(bytes)).Exports;
    }

    private static object Reserve(object exports, int start, int width, int length)
    {
        var view = width == 4 ? _single : _double;
        if (view != null && JsRuntime.Length(view) >= length) return view;
        var buffer = JsRuntime.Get(JsRuntime.Get(exports, "memory"), "buffer");
        int missing = start + length * width - JsRuntime.GetInt32(buffer, "byteLength");
        if (missing > 0)
        {
            // grow 会使旧的 ArrayBuffer 脱离。两种精度共享同一个 Memory，必须同时失效。
            Grow(exports, (missing + 65535) >> 16);
            _single = _double = null;
        }
        if (width == 4) return _single = Singles(exports, start);
        return _double = Doubles(exports, start);
    }

    /// <summary>验证完成后调用。第二输入为 null 时，第三个 Wasm 实参传系数，否则传第二段字节地址。</summary>
    internal static void Execute(string name, int width, object x, object? y, double factor, object destination, int count)
    {
        var exports = _exports ??= Load();
        int start = JsRuntime.GetInt32(JsRuntime.Get(exports, "__heap_base"), "value");
        // 每个输入最多暂存 1 MiB，限制长寿命模块的高水位和 wasm32 地址范围。
        int block = Math.Min(count, (1 << 20) / width);
        var work = Reserve(exports, start, width, y == null ? block : block * 2);
        int offset = 0;
        while (offset < count)
        {
            int n = Math.Min(count - offset, block);
            Copy(work, 0, JsRuntime.Get(x, "$arr"), JsRuntime.GetInt32(x, "$start") + offset, n);
            if (y != null)
            {
                Copy(work, block, JsRuntime.Get(y, "$arr"), JsRuntime.GetInt32(y, "$start") + offset, n);
                factor = start + block * width;
            }
            Invoke(exports, name, start, start, factor, n);
            Copy(JsRuntime.Get(destination, "$arr"), JsRuntime.GetInt32(destination, "$start") + offset, work, 0, n);
            offset += n;
        }
    }

    private static void Copy(object? target, int to, object? source, int from, int n)
    {
        if (JsRuntime.IsBufferView(source) && JsRuntime.IsBufferView(target))
        {
            ArrayModule.CopyView(target, to, source, from, n);
            return;
        }
        // 内联数组的 Span 也可参与运算，它的存储是普通数组，没有 subarray 和 set。
        for (int i = 0; i < n; i++)
            JsRuntime.SetIndex(target, to + i, JsRuntime.GetIndex(source, from + i));
    }
}
