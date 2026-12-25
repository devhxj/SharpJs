using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        return typeof(System.Collections.Generic.Dictionary<string, Tuple<int, int>>[]).Name == "Dictionary`2[]" ? 1 : 0;
    }
}
