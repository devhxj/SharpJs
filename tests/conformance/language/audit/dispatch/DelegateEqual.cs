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
        C c = new C();
        Func<int> a = c.Get, b = c.Get;
        return a == b ? 1 : 0;
    }

    class C
    {
        public int Get() => 3;
    }
}
