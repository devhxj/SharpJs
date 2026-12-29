using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Collisions : EqualityComparer<int>
    {
        internal int Trace;
        public override int GetHashCode(int value)
        {
            Trace = Trace * 10 + 9;
            if (value == 99) throw new ArgumentException();
            return 0;
        }
        public override bool Equals(int stored, int value)
        {
            Trace = Trace * 10 + stored;
            if (value == 98) throw new InvalidOperationException();
            return (stored & 3) == (value & 3);
        }
    }

    private struct Key(int value)
    {
        internal int Value = value;
    }

    private struct ByKey : IEqualityComparer<Key>
    {
        public int Calls;
        int IEqualityComparer<Key>.GetHashCode(Key key)
        {
            Calls++;
            return key.Value++ & 1;
        }
        bool IEqualityComparer<Key>.Equals(Key a, Key b)
        {
            Calls++;
            return a.Value++ == b.Value++;
        }
    }

    private sealed class Empty : IEqualityComparer<string?>
    {
        public int HashCalls;
        public bool Equals(string? a, string? b) => (a ?? "") == (b ?? "");
        public int GetHashCode(string? value)
        {
            if (value == null) throw new InvalidOperationException();
            HashCalls++;
            return 0;
        }
    }

    public static int Run(int x)
    {
        var comparer = new Collisions();
        var map = new Dictionary<int, int>(comparer);
        if (map.ContainsKey(1) || comparer.Trace != 0) return -10;
        map.Add(1, 10);
        map.Add(2, 20);
        if (comparer.Trace != 991) return -11;
        comparer.Trace = 0;
        map[5] = x;
        if (comparer.Trace != 921 || map.Count != 2) return -12;
        int order = 0;
        foreach (var pair in map) order = order * 10 + pair.Key;
        if (order != 12 || !map.TryGetValue(9, out int found) || found != x) return -13;
        try { map.Add(99, 1); return -14; }
        catch (ArgumentException) { }
        try { map.Remove(98); return -15; }
        catch (InvalidOperationException) { }
        if (map.Count != 2 || !map.Remove(6) || map.Remove(2) || map[1] != x) return -16;
        map.Clear();
        comparer.Trace = 0;
        if (map.ContainsKey(1) || comparer.Trace != 9) return -17;

        var set = new HashSet<int>(comparer) { 1, 2 };
        if (set.Add(5) || !set.Contains(6) || !set.Remove(5) || set.Count != 1) return -18;
        if (!set.Add(3)) return -19;
        order = 0;
        foreach (int value in set) order = order * 10 + value;
        if (order != 32) return -20;
        var cursor = set.GetEnumerator();
        if (!cursor.MoveNext() || set.Add(6) || !cursor.MoveNext()) return -21;
        set.Add(4);
        try { cursor.MoveNext(); return -22; }
        catch (InvalidOperationException) { }
        set.Clear();
        if (!set.Add(3) || set.Add(7)) return -23;

        IEqualityComparer<Key> boxed = new ByKey();
        var key = new Key(4);
        var keys = new Dictionary<Key, int>(boxed) { [key] = x };
        if (!keys.ContainsKey(key) || !keys.ContainsKey(key) || key.Value != 4 ||
            ((ByKey)boxed).Calls != 5) return -24;
        var empty = new Empty();
        var nullable = new HashSet<string?>(empty) { null };
        if (nullable.Add("") || empty.HashCalls != 1 || !nullable.Remove(null) || empty.HashCalls != 1) return -25;
        var strings = new Dictionary<string, int>(empty);
        try { strings.Add(null!, 1); return -26; }
        catch (ArgumentNullException) { }
        return strings.Count == 0 && empty.HashCalls == 1 ? x + 52 : -27;
    }
}
