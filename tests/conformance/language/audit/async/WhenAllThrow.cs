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
        try
        {
            return (await Task.WhenAll(new[] { Fail(), Task.FromResult(x) }))[0];
        }
        catch (InvalidOperationException)
        {
            return x;
        }
    }

    static async Task<int> Fail()
    {
        await Task.Yield();
        throw new InvalidOperationException();
    }
}
