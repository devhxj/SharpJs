using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var a = new List<int>
        {
            x,
            2
        };
        int s = 0;
        foreach (var y in a)
            s += y;
        return s;
    }
}
