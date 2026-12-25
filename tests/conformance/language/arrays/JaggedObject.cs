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
        object[] a = new object[1];
        a[0] = new int[]
        {
            x
        };
        return ((int[])a[0])[0];
    }
}
