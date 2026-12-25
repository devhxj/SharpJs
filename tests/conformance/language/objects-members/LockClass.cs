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
        var a = new C();
        lock (a)
        {
            return x + 1;
        }
    }

    class C
    {
    }
}
