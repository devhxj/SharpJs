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
        B b = new C();
        return b.F(x);
    }

    class B
    {
        public virtual int F(int x) => x + 1;
    }

    class C : B
    {
        public override int F(int x) => base.F(x) + 1;
    }
}
