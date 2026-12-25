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
        count = 0;
        await foreach (var i in Items(x))
        {
            if (i == x)
                break;
        }

        return count;
    }

    static int count;
    static async IAsyncEnumerable<int> Items(int x)
    {
        try
        {
            await Task.Yield();
            yield return x;
            yield return x + 1;
        }
        finally
        {
            count++;
        }
    }
}
