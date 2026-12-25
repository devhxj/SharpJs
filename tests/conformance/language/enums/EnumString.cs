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
        return ((E)x).ToString().Length;
    }

    enum E
    {
        A = 0,
        B = 3
    }
}
