using System;
using System.Linq;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        try { return new[] { x, x }.ToDictionary(n => n, n => n + 1)[x]; }
        catch (ArgumentException) { return 17; }
    }
}
