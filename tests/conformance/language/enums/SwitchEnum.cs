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
        return ((E)x) switch
        {
            E.A => 1,
            E.B => 2,
            _ => 3
        };
    }

    enum E
    {
        A = 0,
        B = 3
    }
}
