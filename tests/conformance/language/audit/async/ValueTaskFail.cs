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
            return await Fail();
        }
        catch (InvalidOperationException)
        {
            return x;
        }
    }

    static async ValueTask<int> Fail()
    {
        await Task.Yield();
        throw new InvalidOperationException();
    }
}
