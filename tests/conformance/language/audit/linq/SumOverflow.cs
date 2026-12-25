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
            return new[]
            {
                int.MaxValue,
                x
            }.Sum();
        }
        catch (OverflowException)
        {
            return 5;
        }
    }
}
