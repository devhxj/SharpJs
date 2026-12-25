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
        foreach (var kv in d)
            return kv.Value;
        return 5;
    }
}
