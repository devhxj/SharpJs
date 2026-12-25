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
        int[] a =
        {
            x,
            1
        };
        ref int r = ref a[x > 0 ? 1 : 0];
        r += 4;
        return a[0] + a[1];
    }
}
