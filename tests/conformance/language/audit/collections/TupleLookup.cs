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
        var d = new Dictionary<(int, int), int>();
        d[(x, 4)] = 7;
        return d.TryGetValue((x, 4), out var n) ? n : -1;
    }
}
