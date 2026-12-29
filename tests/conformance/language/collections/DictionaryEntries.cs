using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Residue : IEqualityComparer<int>
    {
        public int Trace;
        public bool Equals(int a, int b) { Trace = Trace * 10 + 2; return a % 10 == b % 10; }
        public int GetHashCode(int key) { Trace = Trace * 10 + 1; return key % 10; }
    }

    private sealed class Item(int n) : IEquatable<Item>
    {
        public int N = n;
        public bool Equals(Item other) => N % 10 == other.N % 10;
        public override bool Equals(object other) => other is Item item && item.N == N;
        public override int GetHashCode() => N % 10;
    }

    public static int Run(int x)
    {
        var comparer = new Residue();
        var map = new Dictionary<int, Item>(comparer);
        ICollection<KeyValuePair<int, Item>> entries = map;
        ICollection<KeyValuePair<int, Item>> view = new ReadOnlyDictionary<int, Item>(map);
        if (entries.IsReadOnly || !view.IsReadOnly) return -10;
        entries.Add(new(1, new(x + 10)));
        var equivalent = new KeyValuePair<int, Item>(11, new(x + 20));
        if (!entries.Contains(equivalent) || !view.Contains(equivalent) || !Enumerable.Contains(view, equivalent) ||
            Enumerable.Contains(view, equivalent, null)) return -11;
        try { entries.Add(equivalent); return -12; }
        catch (ArgumentException) { }
        if (entries.Count != 1 || map[11].N != x + 10) return -13;

        comparer.Trace = 0;
        if (entries.Remove(new(1, new(x + 11))) || comparer.Trace != 12 || entries.Count != 1) return -14;
        comparer.Trace = 0;
        if (!entries.Remove(equivalent) || comparer.Trace != 1212 || view.Count != 0) return -15;
        entries.Add(equivalent);
        comparer.Trace = 0;
        try { view.Add(equivalent); return -16; }
        catch (NotSupportedException) { }
        try { view.Remove(equivalent); return -17; }
        catch (NotSupportedException) { }
        try { view.Clear(); return -18; }
        catch (NotSupportedException) { }
        if (comparer.Trace != 0 || view.Count != 1) return -19;
        entries.Clear();
        if (view.Count != 0 || map.Count != 0) return -20;

        var words = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        ICollection<KeyValuePair<string, int>> pairs = words;
        pairs.Add(new("Key", x));
        if (!pairs.Contains(new("KEY", x)) || pairs.Contains(new("KEY", x + 1))) return -21;
        try { pairs.Remove(new(null, x)); return -22; }
        catch (ArgumentNullException e) { if (e.ParamName != "key") return -23; }
        return x + 95;
    }
}
