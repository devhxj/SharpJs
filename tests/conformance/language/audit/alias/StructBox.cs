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
        var s = new S
        {
            V = x
        };
        I i = s;
        i.Inc();
        return s.V * 10 + ((S)i).V;
    }

    interface I
    {
        void Inc();
    }

    struct S : I
    {
        public int V;
        public void Inc() => V++;
    }
}
