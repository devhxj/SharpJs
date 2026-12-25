using System;
using System.Numerics;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static T Product<T>(T a, T b) where T : INumber<T> => checked(a * b);
    private static T Subtract<T>(T a, T b) where T : INumber<T> => a - b;

    public static int Run(int x)
    {
        int n = Subtract((sbyte)x, sbyte.MaxValue);
        try { return n + Product((ushort)x, (ushort)30000); }
        catch (OverflowException) { return n - 500; }
    }
}
