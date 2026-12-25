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
        I a = new C();
        return a.F(x);
    }

    interface I
    {
        int F(int x) => x + 1;
    }

    class C : I
    {
    }
}
