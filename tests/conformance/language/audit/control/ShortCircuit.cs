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
        int n = 0;
        if ((x < 0 && Add(ref n)) || (x == 3 && Add(ref n)))
            n += 10;
        return n;
    }

    static bool Add(ref int n)
    {
        n++;
        return true;
    }
}
