using System;
using System.Threading.Tasks;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static async Task<int> Run(int x)
    {
        var first = Task.FromException<int>(new InvalidOperationException());
        var winner = await Task.WhenAny(first, Task.FromResult(x));
        if (!ReferenceEquals(first, winner)) return -50;
        try { return await winner; }
        catch (InvalidOperationException) { return x + 20; }
    }
}
