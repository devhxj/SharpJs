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
        var a = new Pair(x, 3);
        var b = a with
        {
            B = x
        };
        return a == b ? 0 : b.A + 1;
    }

    private record struct Pair(int A, int B);
}
