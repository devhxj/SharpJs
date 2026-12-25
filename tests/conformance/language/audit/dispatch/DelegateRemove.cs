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
        count = 0;
        Action a = F;
        a += F;
        a -= F;
        a();
        return count;
    }

    static int count;
    static void F() => count++;
}
