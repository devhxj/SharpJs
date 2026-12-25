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
        int[] a = [1, x, 3];
        return a is [1, ..var b, 3] ? b[0] : 0;
    }
}
