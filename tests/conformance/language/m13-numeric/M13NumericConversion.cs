using System;
using System.Numerics;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static T Convert<T, U>(U x) where T : INumber<T> where U : INumber<U> => T.CreateChecked(x);
    private static T Narrow<T>(long x) where T : INumber<T> => T.CreateTruncating(x);

    public static int Run(int x)
    {
        int n = Narrow<byte>(x + 256L);
        try { return n + Convert<short, long>(Convert<long, uint>((uint)x)); }
        catch (OverflowException) { return n - 1000; }
    }
}
