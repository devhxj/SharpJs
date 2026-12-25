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
        int n = x;
        C c = null;
        try
        {
            c.F(++n);
        }
        catch (NullReferenceException)
        {
            return n;
        }

        return 100;
    }

    class C
    {
        public void F(int x)
        {
        }
    }
}
