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
        var t = Pair(x);
        return t.A + t.B;
    }

    private static (int A, int B) Pair(int x) => (x, x + 1);
}
