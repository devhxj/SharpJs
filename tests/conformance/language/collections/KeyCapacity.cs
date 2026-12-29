using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Collide : IEqualityComparer<int>
    {
        public int Calls;
        public bool Equals(int a, int b) { Calls++; return a == b; }
        public int GetHashCode(int value) { Calls++; return 0; }
    }

    public static int Run(int x)
    {
        var c = new Collide();
        var set = new HashSet<int>(4, c);
        var map = new Dictionary<int, int>(10, c);
        if (set.Capacity != 7 || map.Capacity != 11 || set.Contains(0) || map.ContainsKey(0) || c.Calls != 2) return -10;
        if (new HashSet<int>(5).Capacity != 7 || new Dictionary<int, int>(0).Capacity != 0) return -11;
        for (int i = 0; i < 5; i++) { set.Add(i); map.Add(i, x + i); }
        set.Remove(1);
        map.Remove(1);
        var beforeSet = set.GetEnumerator();
        var beforeMap = map.GetEnumerator();
        c.Calls = 0;
        if (!beforeSet.MoveNext() || !beforeMap.MoveNext() || set.EnsureCapacity(32) != 37 || map.EnsureCapacity(32) != 37)
            return -12;
        if (!beforeSet.MoveNext() || beforeSet.Current != 2) return -13;
        try { beforeMap.MoveNext(); return -14; }
        catch (InvalidOperationException) { }
        set.TrimExcess(8);
        map.TrimExcess();
        if (set.Capacity != 11 || map.Capacity != 7 || c.Calls != 0) return -15;
        try { beforeSet.MoveNext(); return -16; }
        catch (InvalidOperationException) { }
        if (set.Contains(1) || !set.Contains(4) || map.ContainsKey(1) || map[2] != x + 2) return -17;
        map.Add(8, x);
        int digits = 0;
        foreach (var entry in map) digits = digits * 10 + entry.Key;
        if (digits != 2348) return -18;
        set.Clear();
        map.Clear();
        if (set.Capacity != 11 || map.Capacity != 7) return -19;
        set.TrimExcess();
        map.TrimExcess(1);
        if (set.Capacity != 3 || map.Capacity != 3) return -20;
        var grown = new HashSet<int>();
        for (int i = 0; i < 20; i++) grown.Add(i);
        grown.Clear();
        if (grown.Capacity != 37 || grown.EnsureCapacity(1) != 37) return -21;
        var words = new Dictionary<string, int>(32, StringComparer.OrdinalIgnoreCase) { ["A"] = 1, ["B"] = x, ["C"] = 3 };
        words.Remove("a");
        words.TrimExcess();
        if (words["b"] != x || words["c"] != 3 || words.ContainsKey("A")) return -22;
        try { _ = new HashSet<int>(-2); return -23; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "capacity") return -24; }
        try { map.EnsureCapacity(-1); return -25; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "capacity") return -26; }
        try { words.TrimExcess(1); return -27; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "capacity") return -28; }
        return x + 98;
    }
}
