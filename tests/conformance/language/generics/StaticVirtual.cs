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
        return Add<N>(x);
    }

    interface I
    {
        static virtual int F(int x) => x + 17;
    }

    struct N : I
    {
        public static int F(int x) => x + 1;
    }

    static int Add<T>(int x)
        where T : I => T.F(x);
}
