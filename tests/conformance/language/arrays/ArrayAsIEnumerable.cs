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
        IEnumerable<int> a = new int[]
        {
            x,
            1
        };
        int s = 0;
        foreach (var k in a)
            s += k;
        return s;
    }
}
