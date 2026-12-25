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
        int n = x;
        try
        {
            await Task.Yield();
            throw new InvalidOperationException();
        }
        catch (InvalidOperationException)
        {
            n += 2;
        }
        finally
        {
            await Task.Yield();
            n++;
        }

        return n;
    }
}
