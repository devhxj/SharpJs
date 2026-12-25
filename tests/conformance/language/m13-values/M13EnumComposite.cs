using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    [Flags]
    private enum Mask : ulong { Top = 1UL << 63, AllLow = 3, One = 1, Two = 2, None = 0 }
    public static int Run(int x)
    {
        Mask flags = x < 0 ? Mask.Top | Mask.AllLow : (Mask)x;
        var expected = x < 0 ? "AllLow, Top" : x == 0 ? "None" : "AllLow";
        return flags.ToString() == expected ? 1 : 0;
    }
}
