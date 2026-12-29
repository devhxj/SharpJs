using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Residue : IEqualityComparer<int>
    {
        internal int Calls;
        public bool Equals(int a, int b) { Calls++; return (a & 3) == (b & 3); }
        public int GetHashCode(int value) { Calls++; return 0; }
    }

    private struct Cell(int value)
    {
        public int Value = value;
    }

    private static int closes;
    private static IEnumerable<int> Source()
    {
        try { yield return 1; yield return 2; yield return 3; yield return 5; }
        finally { closes++; }
    }

    public static int Run(int x)
    {
        closes = 0;
        var comparer = new Residue();
        var set = new HashSet<int>(Source(), comparer);
        if (closes != 1 || set.Count != 3 || !set.Remove(6) || !set.Add(4)) return -10;
        comparer.Calls = 0;
        var target = new int[5];
        set.CopyTo(target, 1, 2);
        if (target[0] != 0 || target[1] != 1 || target[2] != 4 || target[3] != 0) return -11;
        set.CopyTo(target, 1);
        if (target[3] != 3 || !set.Remove(4)) return -12;
        comparer.Calls = 0;
        ((ICollection<int>)set).CopyTo(target, 2);
        if (target[2] != 1 || target[3] != 3 || comparer.Calls != 0) return -13;
        set.CopyTo(target, 0, 5);
        if (target[0] != 1 || target[1] != 3 || target[2] != 1) return -14;
        new HashSet<int>(new[] { 6, 6, 7 }).CopyTo(target);
        if (target[0] != 6 || target[1] != 7) return -15;
        try { set.CopyTo(null!, -1, -1); return -16; }
        catch (ArgumentNullException e) { if (e.ParamName != "array") return -17; }
        try { set.CopyTo(target, -1, -1); return -18; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "arrayIndex") return -19; }
        try { set.CopyTo(target, 0, -1); return -20; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "count") return -21; }
        try { set.CopyTo(target, 1, int.MaxValue); return -22; }
        catch (ArgumentException e) { if (e.ParamName != null) return -23; }
        if (comparer.Calls != 0) return -24;

        var cells = new List<Cell> { new(x) };
        var buffer = new Cell[2];
        cells.CopyTo(buffer);
        cells.CopyTo(buffer, 1);
        buffer[0].Value++;
        if (cells[0].Value != x || buffer[1].Value != x) return -25;
        var unique = new HashSet<Cell>(cells);
        unique.CopyTo(buffer);
        buffer[0].Value++;
        if (!unique.Contains(new Cell(x))) return -26;
        try { cells.CopyTo(buffer, -1); return -27; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "destinationIndex") return -28; }
        try { new List<object> { 1 }.CopyTo(new string[1]); return -29; }
        catch (InvalidCastException) { }
        try { new HashSet<object> { 1 }.CopyTo(new string[1]); return -30; }
        catch (ArrayTypeMismatchException) { }

        var map = new Dictionary<int, Cell> { [2] = new(3), [4] = new(x), [6] = new(7) };
        map.Remove(2);
        ICollection<KeyValuePair<int, Cell>> entries = map;
        var pairs = new KeyValuePair<int, Cell>[3];
        entries.CopyTo(pairs, 1);
        if (pairs[0].Key != 0 || pairs[0].Value.Value != 0 || pairs[1].Key != 4 ||
            pairs[1].Value.Value != x || pairs[2].Key != 6 || pairs[2].Value.Value != 7) return -31;
        try { entries.CopyTo(pairs, 4); return -32; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "index") return -33; }
        try { entries.CopyTo(pairs, 2); return -34; }
        catch (ArgumentException e) { if (e.ParamName != null) return -35; }
        KeyValuePair<string, Cell> empty = default;
        if (empty.Key != null || empty.Value.Value != 0) return -36;
        return x + 71;
    }
}
