using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Parity : IEqualityComparer<int>
    {
        public int Reads, Hashes;
        public bool Equals(int stored, int value)
        {
            Reads = Reads * 10 + stored;
            return (stored & 1) == (value & 1);
        }
        public int GetHashCode(int value)
        {
            if (value == 99) throw new ArgumentException();
            Hashes++;
            return 0;
        }
    }

    private sealed class Empty : IEqualityComparer<string?>
    {
        public int Reads, Hashes;
        public bool Equals(string? a, string? b) { Reads++; return (a ?? "") == (b ?? ""); }
        public int GetHashCode(string? value)
        {
            if (value == null) throw new ArgumentException();
            Hashes++;
            return int.MinValue;
        }
    }

    private static int closed;
    private static IEnumerable<int> Source()
    {
        try { yield return 1; yield return 2; yield return 3; yield return 4; }
        finally { closed++; }
    }

    public static int Run(int x)
    {
        closed = 0;
        var comparer = new Parity();
        if (!Source().Contains(99, comparer) || comparer.Reads != 1 || comparer.Hashes != 0 || closed != 1) return -10;
        var set = new HashSet<int>(comparer) { 1, 2 };
        if (!Enumerable.Contains(set, 3) || set.Contains(3, null)) return -11;
        comparer.Reads = comparer.Hashes = 0;
        var distinct = Source().Distinct(comparer);
        if (comparer.Reads != 0 || comparer.Hashes != 0 || closed != 1) return -12;
        using (var a = distinct.GetEnumerator())
        using (var b = distinct.GetEnumerator())
        {
            if (!a.MoveNext() || !b.MoveNext() || a.Current != 1 || b.Current != 1) return -13;
            if (!b.MoveNext() || b.Current != 2 || a.Current != 1) return -14;
        }
        if (closed != 3 || comparer.Reads != 1 || comparer.Hashes != 3) return -15;
        comparer.Reads = comparer.Hashes = 0;
        if (distinct.Sum() != 3 || comparer.Reads != 1212 || comparer.Hashes != 4 || closed != 4) return -16;
        var groups = Source().GroupBy(i => i, i => 10 * i, comparer);
        if (closed != 4) return -17;
        int order = 0;
        foreach (var group in groups)
        {
            order = order * 10 + group.Key;
            if (group.Sum() != 20 * group.Key + 20) return -18;
        }
        if (order != 12 || closed != 5 || groups.Count() != 2 || closed != 6) return -19;

        string?[] words = [null, "", "a", "A", null];
        var empty = new Empty();
        if (words.GroupBy(w => w, empty).Count() != 3 || empty.Hashes != 3 || empty.Reads != 7) return -20;
        var ordinal = StringComparer.OrdinalIgnoreCase;
        if (words.Distinct(ordinal).Count() != 3 || words.GroupBy(w => w, ordinal).Last().Key != "a") return -21;
        if (words.Distinct(null).Count() != 4 || !new[] { "A" }.Contains("a", ordinal)) return -22;
        Span<int> span = new int[] { 2, 1 };
        comparer.Reads = comparer.Hashes = 0;
        if (!span.Contains(99, comparer) || comparer.Reads != 21 || comparer.Hashes != 0) return -23;
        return x + 83;
    }
}
