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
        var a = new Dictionary<string, int>
        {
            {
                "x",
                x
            },
            {
                "b",
                1
            }
        };
        int s = 0;
        foreach (var kv in a)
            s += kv.Value;
        return s;
    }
}
