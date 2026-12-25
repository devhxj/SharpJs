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
        int? a = x > 0 ? x : null;
        object o = a;
        return (int? )o ?? -9;
    }
}
