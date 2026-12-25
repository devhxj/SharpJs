using System;
using System.Collections.Generic;
using System.Linq;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int trace;

    private static IEnumerable<int> Source(int x)
    {
        try
        {
            trace = 1;
            yield return x;
            trace = trace * 10 + 3;
            yield return x + 1;
        }
        finally { trace = trace * 10 + 4; }
    }

    private static int Key(int item)
    {
        trace = trace * 10 + 2;
        if ((item & 1) != 0) throw new InvalidOperationException();
        return item;
    }

    public static int Run(int x)
    {
        trace = 0;
        try
        {
            foreach (var group in Source(x).GroupBy(Key)) trace += group.Key;
        }
        catch (InvalidOperationException) { return trace; }
        return -1;
    }
}
