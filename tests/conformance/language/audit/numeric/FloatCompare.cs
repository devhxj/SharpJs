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
        double n = x == 0 ? double.NaN : x;
        return (n < 1 ? 1 : 0) + (n >= 1 ? 2 : 0) + (n != 0 ? 4 : 0);
    }
}
