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
        int[, ] a = new int[2, 2];
        a[1, 0] = x;
        return a[1, 0] + a.GetLength(0);
    }
}
