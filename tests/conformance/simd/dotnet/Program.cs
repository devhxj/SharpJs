using System.Diagnostics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Wasm;

// 单独运行 .NET Browser，直测平台内建函数。与 JS 路径的常驻内存计时同样排除加载和分配。
if (!PackedSimd.IsSupported) throw new PlatformNotSupportedException(nameof(PackedSimd));
Console.WriteLine($"PackedSimd.IsSupported={PackedSimd.IsSupported} Vector128.IsHardwareAccelerated={Vector128.IsHardwareAccelerated}");
const float k = 0.73f;
foreach (int n in new[] { 4, 64, 1024, 8193, 65536 })
{
    var input = new float[n];
    var output = new float[n];
    for (int i = 0; i < n; i++) input[i] = (i % 257) / 23f;
    int count = 16;
    while (Run(count) < 0.005) count *= 2;
    var samples = new double[9];
    for (int i = 0; i < samples.Length; i++) samples[i] = Run(count) * 1e9 / count;
    Array.Sort(samples);
    for (int i = 0; i < n; i++)
        if (BitConverter.SingleToInt32Bits(output[i]) != BitConverter.SingleToInt32Bits(input[i] * k))
            throw new InvalidDataException($"PackedSimd mismatch at {i}");
    Console.WriteLine($"PackedSimd {n} {samples[2]:F2} {samples[4]:F2} {samples[6]:F2}");

    double Run(int repetitions)
    {
        var start = Stopwatch.GetTimestamp();
        for (int i = 0; i < repetitions; i++) Scale(input, k, output);
        return Stopwatch.GetElapsedTime(start).TotalSeconds;
    }
}

static unsafe void Scale(float[] input, float factor, float[] output)
{
    fixed (float* src = input, dst = output)
    {
        int i = 0;
        var k = PackedSimd.Splat(factor);
        for (; i <= input.Length - 4; i += 4)
            PackedSimd.Store(dst + i, PackedSimd.Multiply(PackedSimd.LoadVector128(src + i), k));
        for (; i < input.Length; i++) dst[i] = src[i] * factor;
    }
}
