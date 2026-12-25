using System;
using System.Collections.Generic;
using System.Linq;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var items = new[] { x, 4, 3, -2, 1 };
        Array.Sort(items);
        int result = items[0];
        Array.Sort((Array)items);
        var list = new List<int>();
        foreach (int item in items) list.Add(item);
        list.Sort();
        result += list.Find(n => n > 3) + list.Find(n => n > 999);
        if (!items.Any() || !items.Any(n => n < 0)) return -1;
        foreach (int n in items.OrderByDescending(n => n & 1).ThenBy(n => n))
            result = result * 3 + n;
        foreach (int n in items.OrderBy(n => n & 1).ThenByDescending(n => n))
            result = result * 2 + n;
        return result;
    }
}
