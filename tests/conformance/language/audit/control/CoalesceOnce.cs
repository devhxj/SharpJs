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
        hits = 0;
        var c = new C();
        Get(c).A ??= x;
        Get(c).A ??= 4;
        return hits * 10 + c.A.Value;
    }

    class C
    {
        public int? A;
    }

    static int hits;
    static C Get(C c)
    {
        hits++;
        return c;
    }
}
