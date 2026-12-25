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
        P? p = x > 0 ? new P
        {
            N = x
        }

        : null;
        var a = p.GetValueOrDefault();
        a.N++;
        return p?.N ?? -3;
    }

    struct P
    {
        public int N;
    }
}
