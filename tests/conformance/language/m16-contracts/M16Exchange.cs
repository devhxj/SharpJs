using System.Threading;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private sealed class Box(int value) { public int Value = value; }

    public static int Run(int x)
    {
        int cell = x;
        ref int alias = ref cell;
        int prior = Interlocked.Exchange(ref alias, x + 3);
        int observed = Interlocked.CompareExchange(ref cell, 17, 3);
        var old = new Box(x);
        var target = old;
        var next = new Box(5);
        var result = Interlocked.CompareExchange(ref target, next, old);
        return alias * 100000 + prior * 1000 + observed * 10 + target.Value + result.Value;
    }
}
