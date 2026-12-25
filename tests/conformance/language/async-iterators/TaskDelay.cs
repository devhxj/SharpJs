using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        await Task.Delay(1);
        return x;
    }
}
