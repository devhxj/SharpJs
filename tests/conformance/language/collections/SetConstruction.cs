using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Comparer(int id) : IEqualityComparer<int>
    {
        public int Calls;
        public int Comparisons;
        public object Last;

        public override bool Equals(object value)
        {
            Last = value;
            Comparisons++;
            return value is Comparer other && other.Id == Id;
        }

        private int Id => id;
        public override int GetHashCode() => id;
        public int GetHashCode(int item) { Calls++; return item; }
        public bool Equals(int a, int b) { Calls++; return a == b; }
    }

    public static int Run(int x)
    {
        var first = new Comparer(x);
        var equal = new Comparer(x);
        var other = new Comparer(x + 1);
        var source = new HashSet<int>(first) { 1, 2, 3, 4 };
        source.Remove(2);
        first.Calls = 0;
        var copy = new HashSet<int>(source, first);
        if (first.Comparisons != 1 || !ReferenceEquals(first.Last, first) || first.Calls != 0) return -10;
        var same = source.ToHashSet(equal);
        if (equal.Comparisons != 1 || !ReferenceEquals(equal.Last, first) || equal.Calls != 0 ||
            first.Comparisons != 1 || first.Calls != 0 || !ReferenceEquals(same.Comparer, equal)) return -11;
        copy.Add(8);
        if (copy.ElementAt(1) != 8 || same.ElementAt(1) != 3 || source.Contains(8)) return -12;
        source.Clear();
        if (copy.Count != 4 || !copy.Contains(1) || same.Count != 3 || !same.Contains(4)) return -13;

        var distinct = new HashSet<int>(same, other);
        if (distinct.Count != 3 || other.Comparisons != 2 || other.Calls != 3 || !ReferenceEquals(other.Last, equal)) return -14;
        var standard = new HashSet<int> { 7 };
        _ = new HashSet<int>(standard, other);
        if (!ReferenceEquals(other.Last, EqualityComparer<int>.Default) || other.Calls != 4) return -15;
        var moved = new HashSet<int>(standard, EqualityComparer<int>.Default);
        if (moved.Count != 1 || !moved.Contains(7)) return -16;

        var sparse = new HashSet<int>(first);
        for (int i = 0; i < 8; i++) sparse.Add(i);
        for (int i = 0; i < 4; i++) sparse.Remove(i);
        first.Calls = 0;
        var rebuilt = new HashSet<int>(sparse, first);
        if (first.Calls != 4 || sparse.Capacity != 17 || rebuilt.Capacity != 7 || rebuilt.Count != 4) return -17;
        var text = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "a", "b", "c" };
        text.Remove("B");
        var words = new HashSet<string>(text, StringComparer.OrdinalIgnoreCase);
        words.Add("d");
        if (words.ElementAt(1) != "d" || !words.Contains("A") || text.Contains("D")) return -18;
        var duplicates = new HashSet<int>(new[] { 1, 1, 1, 1, 1, 1, 1, 1 });
        if (duplicates.Capacity != 3 || duplicates.Count != 1) return -19;
        return x + 97;
    }
}
