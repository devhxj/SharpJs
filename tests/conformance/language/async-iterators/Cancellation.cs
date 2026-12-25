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
        using var c = new CancellationTokenSource();
        c.Cancel();
        return c.Token.IsCancellationRequested ? 1 : 0;
    }
}
