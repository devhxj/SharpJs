using System;
using System.Numerics;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static T Increase<T>(T value) where T : INumber<T> => checked(++value);
    private static T Negate<T>(T value) where T : INumber<T> => checked(-value);

    public static int Run(int x)
    {
        try { return Increase((byte)x) + Negate((sbyte)(x - 128)); }
        catch (OverflowException) { return -7; }
    }
}
