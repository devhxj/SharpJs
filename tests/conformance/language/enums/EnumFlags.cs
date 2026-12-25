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
        return ((E)x).HasFlag(E.B) ? 1 : 0;
    }

    [Flags]
    enum E
    {
        A = 1,
        B = 2
    }
}
