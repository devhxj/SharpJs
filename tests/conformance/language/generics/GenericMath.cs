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
        return Add(x, x);
    }

    static T Add<T>(T x, T y)
        where T : System.Numerics.INumber<T> => x + y;
}
