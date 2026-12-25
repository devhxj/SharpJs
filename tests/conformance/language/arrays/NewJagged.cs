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
        var a = new int[1][];
        a[0] = new int[2];
        a[0][0] = x;
        return a[0][0];
    }
}
