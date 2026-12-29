using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int trace;

    private static int Mark(int value)
    {
        trace = trace * 10 + value;
        return value;
    }

    private static bool Equal<T>(T a, T b) => EqualityComparer<T>.Default.Equals(a, b);
    private static int Hash<T>(T value) => EqualityComparer<T>.Default.GetHashCode(value!);

    public static int Run(int x)
    {
        trace = 0;
        if (EqualityComparer<int>.Default.Equals(Mark(1), Mark(2))) return -10;
        if (EqualityComparer<int>.Default.GetHashCode(Mark(3)) != 3 || trace != 123) return -11;
        if (!Equal(x, x) || Equal(x, x + 1) || Hash(x) != x) return -12;
        if (!Equal("text", "text") || Equal(null, "") || !Equal<string>(null!, null!)) return -13;
        if (!Equal('A', 'A') || Equal('A', 'a') || Hash('A') != ('A' | 'A' << 16)) return -14;
        if (!Equal(uint.MaxValue, unchecked((uint)-1L)) || Hash(uint.MaxValue) != -1) return -15;
        if (!Equal(1L << 55, 1L << 55) || Equal(long.MinValue, long.MaxValue) ||
            !Equal(ulong.MaxValue, ulong.MaxValue) || Hash(1L << 55) != 1 << 23) return -16;
        if (!Equal((short)-3, (short)-3) || Hash((short)-3) != -3 ||
            !Equal((ushort)50000, (ushort)50000) || Hash((ushort)50000) != 50000) return -17;
        if (!Equal((byte)255, (byte)255) || Hash((byte)255) != 255 ||
            !Equal((sbyte)-1, (sbyte)-1) || Hash((sbyte)-1) != -1) return -18;
        if (!Equal(double.NaN, double.NaN) || !Equal(-0f, +0f) || Hash(-0d) != 0) return -19;
        if (Equal<int?>(null, 0) || Hash<int?>(null) != 0 || !Equal(x == x + 1, false)) return -20;
        var words = new uint[] { uint.MaxValue, 0x80000000 };
        var wide = new ulong[] { ulong.MaxValue, 0x8000000000000000 };
        if (!Equal(words[0], uint.MaxValue) || !Equal(words[1], 0x80000000u) || Hash(words[0]) != -1 ||
            !Equal(wide[0], ulong.MaxValue) || !Equal(wide[1], 0x8000000000000000UL)) return -21;
        return x + 69;
    }
}
