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
        var c = new C(x);
        return c.S.Inc() * 10 + c.S.V;
    }

    struct S
    {
        public int V;
        public int Inc() => ++V;
    }

    class C(int x)
    {
        public readonly S S = new S
        {
            V = x
        };
    }
}
