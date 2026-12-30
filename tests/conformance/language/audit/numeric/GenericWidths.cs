using System.Numerics;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var high = (1UL << 63) + (1UL << 39) + (ulong)x;
        int value = Left((byte)1, 8 + x) + Logical((sbyte)-2, x) * 257;
        value += Logical((short)-2, x) * 65537 + Right((byte)255, 8 + x);
        if ((float)high > (float)(double)high) value++;
        if (1 / Negate((double)x) < 0) value--;
        return value + Trunc<byte, double>(300.0 + x);
    }

    static T Left<T>(T x, int n) where T : IShiftOperators<T, int, T> => x << n;
    static T Right<T>(T x, int n) where T : IShiftOperators<T, int, T> => x >> n;
    static T Logical<T>(T x, int n) where T : IShiftOperators<T, int, T> => x >>> n;
    static T Negate<T>(T x) where T : IUnaryNegationOperators<T, T> => checked(-x);
    static T Trunc<T, U>(U x) where T : INumberBase<T> where U : INumberBase<U> => T.CreateTruncating(x);
}
