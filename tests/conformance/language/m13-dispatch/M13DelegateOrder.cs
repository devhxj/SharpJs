using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private sealed class Target
    {
        public int Read() => 3;
        public int Other() => 5;
    }
    public static int Run(int x)
    {
        var first = new Target();
        var second = new Target();
        Func<int> f = first.Read, a = first.Other, b = second.Read;
        Func<int> copy = first.Read;
        return (f != b ? 1 : 0) + (f + a == copy + a ? 2 : 0) + (a + f != f + a ? 4 : 0);
    }
}
