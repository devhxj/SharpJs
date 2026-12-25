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
        var l = new List<int>
        {
            x,
            2
        };
        l.Sort();
        return l[0];
    }
}
