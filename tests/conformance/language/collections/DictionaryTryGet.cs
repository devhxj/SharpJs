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
            }
        };
        return a.TryGetValue("x", out int y) ? y : -4;
    }
}
