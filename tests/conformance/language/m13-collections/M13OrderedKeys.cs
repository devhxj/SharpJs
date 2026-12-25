using System;
using System.Linq;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        int calls = 0;
        var ordered = new[] { x, 2, 3 }.OrderBy(n => { calls++; return n & 1; }).ThenByDescending(n => n);
        int result = calls;
        foreach (int value in ordered) result = result * 10 + value;
        return result * 10 + calls;
    }
}
