using NumericsExample;
using SharpJs.Web;

/// <summary>以直接 npm 导入验证批处理。每组只进入 Wasm 一次，保持输入和输出的存储独立。</summary>
[Chunk("numerics.mjs")]
public static class Numerics
{
    /// <summary>同一对输入执行七种运算，保留视图以便调用方验证内存和每步舍入。</summary>
    public static Float32Array[] Single(Float32Array x, Float32Array y, float k)
    {
        int n = (int)x.Length;
        if (n != (int)y.Length) throw new ArgumentException(nameof(y));
        var m = Layout.Allocate(n, 9);
        int count = Layout.Vectors(n);
        int bytes = count * 16;
        m.F32.Set(x, 0);
        m.F32.Set(y, count * 4);
        m.Add4(bytes * 2, 0, bytes, count, 4, 4, 4);
        m.Sub4(bytes * 3, 0, bytes, count, 4, 4, 4);
        m.Mul4(bytes * 4, 0, bytes, count, 4, 4, 4);
        m.Div4(bytes * 5, 0, bytes, count, 4, 4, 4);
        m.MulN4(bytes * 6, 0, k, count, 4, 4);
        m.MaddN4(bytes * 7, 0, k, bytes, count, 4, 4, 4);
        m.MixN4(bytes * 8, 0, bytes, k, count, 4, 4, 4);
        var result = new Float32Array[7];
        for (int i = 0; i < result.Length; i++)
        {
            int start = (i + 2) * count * 4;
            result[i] = m.F32.Subarray(start, start + n);
        }
        return result;
    }

    /// <summary>信号校准。在同一片内存上依次减去零点、应用增益和偏移。</summary>
    public static Float32Array Calibrate(Float32Array samples, Float32Array baseline, float gain, Float32Array offset)
    {
        int n = (int)samples.Length;
        if (n != (int)baseline.Length || n != (int)offset.Length) throw new ArgumentException();
        var m = Layout.Allocate(n, 2);
        int count = Layout.Vectors(n);
        m.F32.Set(samples, 0);
        m.F32.Set(baseline, count * 4);
        m.Sub4(0, 0, count * 16, count, 4, 4, 4);
        m.F32.Set(offset, count * 4);
        m.MaddN4(0, 0, gain, count * 16, count, 4, 4, 4);
        return m.F32.Subarray(0, n);
    }
}
