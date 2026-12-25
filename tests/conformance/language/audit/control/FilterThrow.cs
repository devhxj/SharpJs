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
            throw new InvalidOperationException();
        }
        catch (Exception)when (Fail())
        {
            return 1;
        }
        catch (InvalidOperationException)
        {
            return x;
        }
    }

    static bool Fail() => throw new Exception();
}
