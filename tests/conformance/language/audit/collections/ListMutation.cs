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
        var l = new List<int>
        {
            x
        };
        try
        {
            foreach (var n in l)
            {
                if (l.Count == 1)
                    l.Add(n);
            }
        }
        catch (InvalidOperationException)
        {
            return 1;
        }

        return 0;
    }
}
