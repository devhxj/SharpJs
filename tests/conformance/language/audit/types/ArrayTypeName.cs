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
        object a = new int[]
        {
            x
        };
        return a.GetType().Name == "Int32[]" ? 1 : 0;
    }
}
