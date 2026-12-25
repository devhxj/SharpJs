using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        double n = x == 0 ? -0.0 : x * 0.125;
        string actual = $"{n:F2}";
        return actual == (x == 0 ? "-0.00" : x < 0 ? "-0.12" : "0.38") ? 1 : 0;
    }
}
