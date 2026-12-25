using System;
using System.Collections.Generic;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var list = new List<int> { x, 1 };
        var it = list.GetEnumerator();
        it.MoveNext();
        if (x < 0) list[0] = x;
        else if (x == 0) { list.RemoveAt(1); list.Add(2); }
        else list.Clear();
        try { return it.MoveNext() ? 1 : 0; }
        catch (InvalidOperationException) { return it.Current + 10; }
    }
}
