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
            2,
            3
        };
        Array.Copy(a, 0, a, 1, 2);
        return a[1] * 10 + a[2];
    }
}
