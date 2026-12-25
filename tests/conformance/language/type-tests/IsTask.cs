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
        object o = x > 0 ? Task.FromResult(x) : Task.FromResult("hi");
        return o is Task<int> ? 37 : 19;
    }
}
