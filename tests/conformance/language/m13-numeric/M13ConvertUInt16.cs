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
        int hash = (int)Truncate<ushort, long>(signed);
        hash = hash * 31 + (int)Truncate<ushort, ulong>(unsigned);
        hash = hash * 31 + (int)Truncate<ushort, int>(x);
        hash = hash * 31 + (int)Truncate<ushort, uint>((uint)x);
        try { hash = hash * 31 + (int)Checked<ushort, long>(signed); }
        catch (OverflowException) { hash += 89; }
        try { hash = hash * 31 + (int)Checked<ushort, ulong>(unsigned); }
        catch (OverflowException) { hash += 97; }
        return hash;
    }
}
