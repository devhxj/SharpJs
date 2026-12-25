using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        bool[] flags = { true, false, true, true, false, true };
        ushort[] values = { 1, 255, 256, 510, 65535 };
        double[] fractions = { -1.25, 2.5, 1.75, 3.5 };
        int y = x & 3;
        return (flags[y] ? values[y + 1] : -values[y]) + (int)(fractions[y] * 4);
    }
}
