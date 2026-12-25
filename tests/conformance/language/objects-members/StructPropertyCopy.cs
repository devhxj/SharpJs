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
        var s = new S
        {
            X = x
        };
        var z = s;
        z.X++;
        return s.X;
    }

    struct S
    {
        public int X;
    }
}
