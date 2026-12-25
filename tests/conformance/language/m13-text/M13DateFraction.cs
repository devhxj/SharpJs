using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var date = new DateTime(2024, 3, 1);
        var previous = date.AddDays(x - 0.5);
        try { return new DateTime(0L).AddDays(x).Day * 100 + previous.Day; }
        catch (ArgumentOutOfRangeException) { return -previous.Day; }
    }
}
