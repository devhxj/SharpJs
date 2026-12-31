using System.Numerics;
using System.Runtime.InteropServices;

/// <summary>输出 CoreCLR 的标量结果与原始输入。测试程序按元素读取，保留负零和非正规数。</summary>
internal static class Reference
{
    private static void Main()
    {
        if (!BitConverter.IsLittleEndian) throw new PlatformNotSupportedException();
        var root = Directory.GetParent(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar))!.FullName;
        Write<float>(Path.Combine(root, "float32.bin"));
        Write<double>(Path.Combine(root, "float64.bin"));
    }

    // 每种精度共十段。第一段是系数，后九段等长，依次是 x、y 和七种运算的结果。
    private static void Write<T>(string path) where T : unmanaged, IFloatingPointIeee754<T>, IMinMaxValue<T>
    {
        const int n = 8193;
        var random = new Random(1701);
        var x = new T[n];
        var y = new T[n];
        var k = T.CreateChecked(0.73);
        T[] edges = [T.NegativeZero, T.Zero, T.One, -T.One, T.Epsilon, -T.Epsilon,
            T.MaxValue, T.MinValue, T.PositiveInfinity, T.NegativeInfinity, T.NaN,
            T.BitIncrement(T.One), T.BitDecrement(T.One), T.CreateChecked(1.0 / 255)];
        for (int i = 0; i < n; i++)
        {
            x[i] = i < edges.Length * edges.Length ? edges[i % edges.Length] : Next();
            y[i] = i < edges.Length * edges.Length ? edges[i / edges.Length] : Next();
        }
        using var stream = File.Create(path);
        WriteValues([k]);
        WriteValues(x);
        WriteValues(y);
        Apply((a, b) => a + b);
        Apply((a, b) => a - b);
        Apply((a, b) => a * b);
        Apply((a, b) => a / b);
        Apply((a, _) => a * k);
        Apply((a, b) => a * k + b);
        Apply((a, b) => a + (b - a) * k);

        T Next() => T.CreateChecked(Math.ScaleB(random.NextDouble() - 0.5, random.Next(-90, 90)));
        void WriteValues(T[] data) => stream.Write(MemoryMarshal.AsBytes(data.AsSpan()));
        void Apply(Func<T, T, T> op)
        {
            var result = new T[n];
            for (int i = 0; i < n; i++) result[i] = op(x[i], y[i]);
            WriteValues(result);
        }
    }
}
