using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private record struct Cell(int N);
    private record Item(int N);
    private static int trace;

    private static IEnumerable<Cell> Rows(int x)
    {
        var cell = new Cell(x);
        trace = trace * 10 + 1;
        try
        {
            yield return cell;
            cell.N++;
            trace = trace * 10 + 2;
            yield return cell;
        }
        finally { trace = trace * 10 + 3; }
    }

    private static T[] Materialize<T>(IEnumerable<T> rows) => rows.ToArray();

    public static int Run(int x)
    {
        var empty = Array.Empty<int>();
        if (empty != Array.Empty<int>() || empty != default(Span<int>).ToArray() ||
            empty != new ReadOnlySpan<int>(new int[0]).ToArray() || empty != (new int[0])[0..0]) return -10;
        var list = new List<int>();
        if (empty != Enumerable.ToArray(list) || empty != Materialize(new int[0])) return -11;
        var blank = list.ToArray();
        if (blank == empty || blank != new List<int>().ToArray()) return -12;
        if (ReferenceEquals(empty, Array.Empty<uint>()) || ReferenceEquals(empty, Array.Empty<int?>())) return -13;
        list.Add(x);
        list.Add(2);
        var first = list.ToArray();
        list[0] = x + 1;
        if (first[0] != x || first.Length != 2 || list.ToArray()[0] != x + 1) return -14;
        var cells = new List<Cell> { new(x) };
        var copy = cells.ToArray();
        copy[0].N++;
        if (cells[0].N != x || copy[0].N != x + 1) return -15;
        var item = new Item(x);
        if (!ReferenceEquals(Materialize(new[] { item })[0], item)) return -16;
        object box = new Cell(x);
        if (!ReferenceEquals(new List<object> { box }.ToArray()[0], box)) return -17;
        trace = 0;
        var result = Materialize(Rows(x));
        if (trace != 123 || result[0].N != x || result[1].N != x + 1) return -18;
        result[1].N++;
        if (result[0].N != x) return -19;
        trace = 0;
        try { _ = Rows(x).Select(c => c.N == x ? c : throw new ArgumentException()).ToArray(); return -20; }
        catch (ArgumentException) { if (trace != 123) return -21; }
        Func<IEnumerable<int>, int[]> convert = Enumerable.ToArray;
        if (convert(list)[0] != x + 1) return -22;
        try { _ = Enumerable.ToArray<int>(null); return -23; }
        catch (ArgumentNullException e) { if (e.ParamName != "source") return -24; }
        try { _ = ((List<int>)null).ToArray(); return -25; }
        catch (NullReferenceException) { }
        return x + 102;
    }
}
