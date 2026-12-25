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
        int n = 0;
        await foreach (var a in Items(x).WithCancellation(CancellationToken.None))
            n += a;
        return n;
    }

    static async IAsyncEnumerable<int> Items(int x)
    {
        yield return x;
        await Task.Yield();
        yield return 1;
    }
}
