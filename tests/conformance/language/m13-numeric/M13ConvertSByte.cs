using System;
using System.Numerics;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static T Checked<T, U>(U value) where T : INumber<T> where U : INumber<U>
        => T.CreateChecked(value);

    private static T Truncate<T, U>(U value) where T : INumber<T> where U : INumber<U>
        => T.CreateTruncating(value);

    public static int Run(int x)
    {
        long signed = (long)x * 65537;
        ulong unsigned = (ulong)(signed + 131071);
        int hash = (int)Truncate<sbyte, long>(signed);
        hash = hash * 31 + (int)Truncate<sbyte, ulong>(unsigned);
        hash = hash * 31 + (int)Truncate<sbyte, int>(x);
        hash = hash * 31 + (int)Truncate<sbyte, uint>((uint)x);
        try { hash = hash * 31 + (int)Checked<sbyte, long>(signed); }
        catch (OverflowException) { hash += 89; }
        try { hash = hash * 31 + (int)Checked<sbyte, ulong>(unsigned); }
        catch (OverflowException) { hash += 97; }
        return hash;
    }
}
