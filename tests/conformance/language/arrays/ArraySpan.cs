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
        ReadOnlySpan<int> a = new[]
        {
            0,
            x,
            3
        };
        return a[1];
    }
}
