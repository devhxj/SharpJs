using System;
using System.Numerics;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var d = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        d["A"] = x;
        return d.TryGetValue("a", out var n) ? n : 42;
    }
}
