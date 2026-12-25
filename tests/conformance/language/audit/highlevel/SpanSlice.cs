using System;
using System.Numerics;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        Span<int> a = stackalloc int[]
        {
            x,
            1,
            2
        };
        var b = a[1..];
        b[0] = x;
        return a[1];
    }
}
