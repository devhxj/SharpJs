using System.Collections.Generic;
using System.Linq;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int trace;

    private static IEnumerable<int> Values(int x)
    {
        try
        {
            for (int i = 0; i < 3; i++)
            {
                trace = trace * 10 + 1;
                yield return x + i;
            }
        }
        finally { trace = trace * 10 + 4; }
    }

    private static int Key(int n)
    {
        trace = trace * 10 + 2;
        return n & 1;
    }

    private static int Element(int n)
    {
        trace = trace * 10 + 3;
        return n * 2;
    }

    public static int Run(int x)
    {
        trace = 0;
        var query = Values(x).GroupBy(Key, Element);
        int sum = trace;
        foreach (var group in query)
        {
            sum = sum * 5 + group.Key;
            foreach (var item in group) sum = sum * 3 + item;
        }
        return trace + sum;
    }
}
