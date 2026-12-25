using System;
using System.Collections.Generic;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        int calls = 0;
        var list = new List<int> { 1, 2, 3 };
        int match = list.Find(i => { ++calls; return i == x; });
        return calls * 10 + match;
    }
}
