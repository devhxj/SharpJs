using System;
using System.Threading.Tasks;
using System.Collections.Generic;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    static async IAsyncEnumerable<int> Items(int x)
    {
        await Task.Yield();
        yield return x;
        yield return x + 1;
    }

    public static async Task<int> Run(int x)
    {
        var items = Items(x);
        int total = 0;
        await foreach (int item in items) total += item;
        await foreach (int item in items) total += item * 3;
        return total;
    }
}
