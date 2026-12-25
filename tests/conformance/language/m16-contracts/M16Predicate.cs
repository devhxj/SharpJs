using System.Collections.Generic;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var values = new List<int> { 1, 2, 3 };
        int calls = 0;
        int found = values.Find(value => { calls++; return value == x; });
        return calls * 10 + found;
    }
}
