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
        var d = new Dictionary<string, int>();
        d["x"] = x;
        return d.TryGetValue("x", out var n) ? n : 9;
    }
}
