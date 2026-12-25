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
        return $"{(double)x + 0.125:F2}" == (x < 0 ? "-0.88" : x == 0 ? "0.12" : "3.12") ? 1 : 0;
    }
}
