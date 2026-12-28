using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int Hash<T>(T item) => item!.GetHashCode();
    private static int Compared<T>(T item) => EqualityComparer<T>.Default.GetHashCode(item!);

    private static bool Correct<T>(T item, int expected) where T : struct =>
        Hash(item) == expected && Hash<object>(item) == expected && Hash<T?>(item) == expected &&
        Compared(item) == expected && Compared<object>(item) == expected && Compared<T?>(item) == expected;

    public static int Run(int x)
    {
        if (!Correct(x, x) || !Correct((sbyte)-1, -1) || !Correct((short)-2, -2)) return -10;
        if (!Correct(byte.MaxValue, 255) || !Correct(ushort.MaxValue, 65535) || !Correct(uint.MaxValue, -1)) return -11;
        if (!Correct(true, 1) || !Correct(false, 0) || !Correct('a', 0x610061) || !Correct('\ufffe', -65538)) return -12;
        if (!Correct(-256L, 255) || !Correct(0xf12000000abcUL, 0xfb9c)) return -13;
        if (!Correct(unchecked((nint)0x4100000102L), 0x143) || !Correct(unchecked((nuint)0xf0100000001UL), 0xf00)) return -14;
        if (!Correct(1f, 0x3f800000) || !Correct(-1.0, unchecked((int)0xbff00000))) return -15;
        if (!Correct(float.NaN, 0x7f800000) || !Correct(double.NaN, 0x7ff00000)) return -16;
        if (!Correct(-0f, 0) || !Correct(-0.0, 0) || !Correct(double.NegativeInfinity, -0x100000)) return -17;
        if (!Correct(-1234.567800m, unchecked((int)0x80b8614e)) || !Correct(1.00m, 1)) return -18;
        if (!Correct(decimal.MaxValue, -1) || !Correct(decimal.MinValue, int.MaxValue)) return -19;
        var id = Guid.Parse("00112233-4455-6677-8899-aabbccddeeff");
        if (!Correct(id, 0x22222222) || !Correct(Guid.Empty, 0)) return -20;
        var date = new DateTime(12345678910111213L);
        if (!Correct(date, unchecked((int)date.Ticks ^ (int)(date.Ticks >> 32)))) return -21;
        if (Compared<int?>(null) != 0 || Compared<object?>(null) != 0) return -22;
        return x.GetHashCode() + 50;
    }
}
