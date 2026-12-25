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
    public static async Task<int> Run(int x)
    {
        using var c = new CancellationTokenSource();
        c.Cancel();
        try
        {
            c.Token.ThrowIfCancellationRequested();
            return 1;
        }
        catch (OperationCanceledException)
        {
            return x;
        }
    }
}
