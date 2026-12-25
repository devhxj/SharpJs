using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        string text = "ZÅß";
        var comparison = x < 0 ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        return (text.Contains("å", comparison) ? 1 : 0) + (text.Contains("SS", comparison) ? 2 : 0);
    }
}
