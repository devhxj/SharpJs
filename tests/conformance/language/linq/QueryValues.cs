using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private struct Cell(int n)
    {
        public int Number = n;
        public int Next() => Number++;
    }

    private struct Key : IEqualityComparer<Cell>
    {
        public int Calls;
        public bool Equals(Cell a, Cell b) { Calls++; return a.Next() == b.Next(); }
        public int GetHashCode(Cell c) { Calls++; return c.Next(); }
    }

    public static int Run(int x)
    {
        Cell[] data = [new Cell(x), new Cell(x + 1), new Cell(x)];
        var first = data.Where(c => c.Next() == x).First();
        if (first.Number != x || data[0].Number != x) return -10;
        if (!data.Any(c => c.Next() == x) || data[0].Number != x) return -11;
        if (data.FirstOrDefault(c => c.Next() == x, new Cell(12)).Number != x || data[0].Number != x) return -12;
        if (data.Select(c => c.Next()).Sum() != x * 3 + 1 || data[2].Number != x) return -13;
        if (data.Aggregate(0, (sum, c) => sum + c.Next()) != x * 3 + 1 || data[1].Number != x + 1) return -14;
        if (data.SelectMany(c => new[] { c.Next() }).Sum() != x * 3 + 1 || data[0].Number != x) return -15;
        if (data.OrderBy(c => c.Next()).Last().Number != x + 1 || data[1].Number != x + 1) return -16;
        var list = data.ToList();
        var map = data.Take(2).ToDictionary(c => c.Next(), c => c.Next());
        var groups = data.GroupBy(c => c.Next(), c => c.Next()).ToList();
        if (groups.Count != 2 || groups[0].Key != x || groups[0].Sum() != x * 2 || map[x] != x) return -17;

        IEqualityComparer<Cell> comparer = new Key();
        if (!Enumerable.Contains(data, new Cell(x + 1), comparer) || ((Key)comparer).Calls != 2) return -18;
        var distinct = data.Distinct(comparer).ToList();
        if (distinct.Count != 2 || distinct[0].Number != x || ((Key)comparer).Calls != 6) return -19;
        data[0].Number++;
        if (list[0].Number != x || distinct[0].Number != x || groups[0].Sum() != 2 * x) return -20;
        object box = x;
        object[] objects = [box, new[] { x }, box];
        var copied = objects.Where(o => true).ToList();
        if (!ReferenceEquals(box, copied[0]) || !ReferenceEquals(copied[0], copied[2]) ||
            !ReferenceEquals(objects[1], copied[1]) || (int)copied[0] != x) return -21;
        return x + 91;
    }
}
