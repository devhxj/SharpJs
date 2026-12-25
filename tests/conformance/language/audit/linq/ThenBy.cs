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
        return new[]
        {
            x,
            0,
            3
        }.OrderBy(n => n & 1).ThenBy(n => n).Last();
    }
}
