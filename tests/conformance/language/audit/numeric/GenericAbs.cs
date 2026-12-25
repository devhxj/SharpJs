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
        try
        {
            return Abs(x < 0 ? int.MinValue : x);
        }
        catch (OverflowException)
        {
            return 5;
        }
    }

    static T Abs<T>(T n)
        where T : INumber<T> => T.Abs(n);
}
