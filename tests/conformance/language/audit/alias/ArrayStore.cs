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
        object[] a = new string[1];
        try
        {
            a[0] = x;
            return 0;
        }
        catch (ArrayTypeMismatchException)
        {
            return 1;
        }
    }
}
