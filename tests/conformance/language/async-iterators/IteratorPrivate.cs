using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        int s = 0;
        foreach (var n in Values(x))
            s += n;
        return s;
    }

    static IEnumerable<int> Values(int x)
    {
        yield return x;
        yield return 2;
    }
}
