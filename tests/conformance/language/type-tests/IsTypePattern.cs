using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        object o = x > 0 ? new C() : new D();
        return o is C c ? c.Value : 19;
    }

    class C
    {
        public int Value = 37;
    }

    class D
    {
    }
}
