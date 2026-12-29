using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private record struct Cell(int N);
    private static int disposed;

    private static IEnumerable<Cell> Items(int x)
    {
        var items = new Cell[] { new(x), new(x + 1) };
        foreach (var cell in items) yield return cell;
        Cell last = default;
        yield return last;
        last.N = x;
        yield return last;
        yield return default;
    }

    private static IEnumerable<long> Numbers(int x)
    {
        long n = x;
        yield return n;
        n++;
        yield return n;
    }

    private static IEnumerable<int> Checked(int x)
    {
        try
        {
            foreach (var value in new List<int> { x, x + 1 })
                yield return checked(int.MaxValue + value);
        }
        finally { disposed++; }
    }

    public static int Run(int x)
    {
        var items = Items(x).ToArray();
        if (items.Length != 5 || items[0].N != x || items[1].N != x + 1 ||
            items[2].N != 0 || items[3].N != x || items[4].N != 0) return -10;
        var values = Numbers(x).ToArray();
        if (values[0] != x || values[1] != (long)x + 1) return -11;
        disposed = 0;
        try
        {
            var first = Checked(x).First();
            if (x > 0 || first != int.MaxValue + x) return -12;
        }
        catch (OverflowException) { if (x <= 0) return -13; }
        if (disposed != 1) return -14;
        try
        {
            var all = Checked(x).ToArray();
            if (x >= 0 || all.Length != 2 || all[1] != int.MaxValue + x + 1) return -15;
        }
        catch (OverflowException) { if (x < 0) return -16; }
        if (disposed != 2) return -17;
        return x + 105;
    }
}
