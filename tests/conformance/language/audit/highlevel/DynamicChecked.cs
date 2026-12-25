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
        dynamic v = x;
        try
        {
            return (int)checked(v + int.MaxValue);
        }
        catch (OverflowException)
        {
            return 5;
        }
    }
}
