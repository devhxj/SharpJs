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
        var a = new List<S>
        {
            new S
            {
                V = x
            }
        };
        var b = a[0];
        b.V++;
        return a[0].V;
    }

    struct S
    {
        public int V;
    }
}
