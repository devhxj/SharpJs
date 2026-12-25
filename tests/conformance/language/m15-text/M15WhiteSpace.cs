using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        string space = (x & 1) == 0 ? "\u0085" : "\uFEFF";
        string value = space + "\u2000x\t" + space;
        return value.Trim().Length * 10 + (string.IsNullOrWhiteSpace(space) ? 1 : 0);
    }
}
