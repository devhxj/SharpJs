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
        return b.Get() is string ? 1 : 0;
    }

    class B
    {
        public virtual object Get() => null;
    }

    class C : B
    {
        public override string Get() => "ok";
    }
}
