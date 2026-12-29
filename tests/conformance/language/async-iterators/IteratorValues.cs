using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private record struct Cell(int N)
    {
        public int Count;
    }

    private static int closed;

    private static IEnumerable<Cell> Rows(Cell cell)
    {
        try
        {
            yield return cell;
            cell.N++;
            cell.Count++;
            yield return cell;
            Replace(ref cell, cell.N + 1);
            yield return cell;
        }
        finally
        {
            cell.N++;
            closed = cell.N;
        }
    }

    private static void Replace(ref Cell value, int n) => value = new Cell(n);

    private static IEnumerable<object> Boxes(int x)
    {
        var cell = new Cell(x);
        yield return cell;
        cell.Count = 1;
        yield return cell;
    }

    private static IEnumerable<Cell?> Optional(int x)
    {
        Cell? first = new Cell(x);
        yield return first;
        first = null;
        yield return first;
    }

    public static int Run(int x)
    {
        var seed = new Cell(x) { Count = 5 };
        closed = -50;
        var rows = Rows(seed);
        seed.N = 19;
        if (closed != -50) return -10;
        var a = rows.GetEnumerator();
        var b = rows.GetEnumerator();
        if (!a.MoveNext() || !b.MoveNext()) return -11;
        var old = a.Current;
        var copy = a.Current;
        copy.N++;
        if (a.Current.N != x || copy.N != x + 1) return -12;
        if (!a.MoveNext() || a.Current.N != x + 1 || a.Current.Count != 6) return -13;
        if (old.N != x || old.Count != 5 || b.Current.N != x) return -14;
        b.Dispose();
        if (closed != x + 1 || b.MoveNext()) return -15;
        if (!a.MoveNext() || a.Current.N != x + 2 || a.Current.Count != 0) return -16;
        if (a.MoveNext() || closed != x + 3 || old.N != x) return -17;
        a.Dispose();
        b.Dispose();
        if (closed != x + 3 || rows.First().N != x || closed != x + 1) return -18;
        var objects = Boxes(x).ToArray();
        if (((Cell)objects[0]).Count != 0 || ((Cell)objects[1]).Count != 1) return -19;
        var values = Optional(x).ToArray();
        if (values[0].Value.N != x || values[1].HasValue) return -20;
        return x + 103;
    }
}
