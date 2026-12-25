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
        Func<int>[] a = new Func<int>[3];
        for (int i = 0; i < 3; i++)
        {
            int n = i + x;
            a[i] = () => n;
        }

        return a[0]() * 100 + a[1]() * 10 + a[2]();
    }
}
