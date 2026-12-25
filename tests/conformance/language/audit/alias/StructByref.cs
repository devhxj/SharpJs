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
        S s = new S
        {
            V = x
        };
        return Mut(ref s, ref s.V);
    }

    struct S
    {
        public int V;
    }

    static int Mut(ref S a, ref int b)
    {
        a = new S
        {
            V = 7
        };
        b++;
        return a.V;
    }
}
