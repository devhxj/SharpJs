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
        count = x;
        try
        {
            await using var d = new D();
            throw new Exception();
        }
        catch (Exception)
        {
            return count;
        }
    }

    static int count;
    class D : IAsyncDisposable
    {
        public async ValueTask DisposeAsync()
        {
            await Task.Yield();
            count++;
        }
    }
}
