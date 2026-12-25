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
        var d = new Dictionary<int, S>();
        var a = new S
        {
            V = x
        };
        d[1] = a;
        a.V++;
        var b = d[1];
        b.V += 2;
        return d[1].V;
    }

    struct S
    {
        public int V;
    }
}
