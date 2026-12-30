using System;
using System.Collections.Generic;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private sealed class Row(int number) : IShapeObject
    {
        public int Number { get; } = number;
    }
    private static int trace;

    private static int Tick(int value)
    {
        trace++;
        return value + trace;
    }

    private static IEnumerable<Row> Rows(int seed)
    {
        yield return new Row(Tick(seed));
        yield return new Row(Tick(seed + 5));
    }

    private static IEnumerable<int> Numbers(int seed)
    {
        yield return Math.Max(Tick(seed), 1);
        yield return Tick(seed);
    }

    public static int Run(int x)
    {
        trace = 0;
        var rows = Rows(x);
        if (trace != 0) return -10;
        foreach (var row in rows)
        {
            if (trace != 1 || row.Number != x + 1) return -11;
            break;
        }
        if (trace != 1) return -12;
        int sum = 0;
        foreach (var row in rows) sum += row.Number;
        if (trace != 3 || sum != 2 * x + 10) return -13;
        using var it = Numbers(x).GetEnumerator();
        if (trace != 3 || !it.MoveNext() || it.Current != (x + 4 < 1 ? 1 : x + 4)) return -14;
        if (!it.MoveNext() || it.Current != x + 5 || it.MoveNext() || trace != 5) return -15;
        return x + 42;
    }
}
