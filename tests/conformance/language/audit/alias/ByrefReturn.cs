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
            1,
            2
        };
        ref int r = ref Get(a, x > 0 ? 1 : 0);
        r += x;
        return a[0] * 10 + a[1];
    }

    static ref int Get(int[] a, int i) => ref a[i];
}
