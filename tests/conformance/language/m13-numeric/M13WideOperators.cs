using System;
using System.Numerics;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static T Shift<T>(T a, int n) where T : IBinaryInteger<T> => (a << n) ^ (a >>> n);
    private static T Difference<T>(T a, T b) where T : INumber<T> => checked(a - b);

    public static int Run(int x)
    {
        int bits = (int)Shift((ulong)(uint)x, 3);
        try { return bits ^ (int)Difference(long.MinValue, (long)x); }
        catch (OverflowException) { return bits; }
    }
}
