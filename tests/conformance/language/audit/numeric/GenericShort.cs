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
        return Add((short)x, short.MaxValue);
    }

    static T Add<T>(T a, T b)
        where T : INumber<T> => a + b;
}
