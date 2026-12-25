using System;
using System.Threading.Tasks;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    static async Task<int> Later(int x)
    {
        await Task.Yield();
        return x + 1;
    }

    public static async Task<int> Run(int x)
    {
        var task = Later(x);
        var winner = await Task.WhenAny(new[] { task });
        return ReferenceEquals(task, winner) ? await winner : -40;
    }
}
