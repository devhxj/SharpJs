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
        int i = 0;
        int[] a =
        {
            int.MaxValue
        };
        try
        {
            checked
            {
                a[i++] += x;
            }
        }
        catch (OverflowException)
        {
            return i;
        }

        return a[0] ^ i;
    }
}
