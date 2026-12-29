using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int trace;
    private static int closed;

    private sealed class Parity : IEqualityComparer<int>
    {
        public bool Equals(int a, int b) { trace = trace * 10 + 4; return (a & 1) == (b & 1); }
        public int GetHashCode(int value)
        {
            trace = trace * 10 + 3;
            return value == 99 ? throw new InvalidOperationException() : value & 1;
        }
    }

    private static int Key(int value) { trace = trace * 10 + 1; return value; }
    private static int Element(int value) { trace = trace * 10 + 2; return value + 1; }

    private static IEnumerable<int> Source(int second)
    {
        try { yield return 1; yield return second; yield return 2; }
        finally { closed++; }
    }

    public static int Run(int x)
    {
        closed = trace = 0;
        var comparer = new Parity();
        try { Source(3).ToDictionary(Key, Element, comparer); return -10; }
        catch (ArgumentException e)
        {
            if (e.ParamName != null || closed != 1 || trace != 1231234) return -11;
        }
        trace = 0;
        try { Source(99).ToHashSet(comparer); return -12; }
        catch (InvalidOperationException)
        {
            if (closed != 2 || trace != 33) return -13;
        }
        trace = 0;
        var values = new[] { 1, 2 };
        var direct = values.ToDictionary(Key);
        var byKey = values.ToDictionary(Key, comparer);
        if (trace != 111313 || direct[1] != 1 || byKey[3] != 1 || !ReferenceEquals(comparer, byKey.Comparer)) return -14;
        var map = values.ToDictionary(i => i, i => i + x, comparer);
        if (map[4] != 2 + x || !ReferenceEquals(comparer, map.Comparer)) return -15;
        var set = Source(3).ToHashSet(comparer);
        if (closed != 3 || set.Count != 2 || !set.Contains(4) || !ReferenceEquals(comparer, set.Comparer)) return -16;
        var plain = Source(3).ToHashSet();
        if (closed != 4 || plain.Count != 3 || plain.Contains(4)) return -17;
        var ordinal = StringComparer.OrdinalIgnoreCase;
        var strings = new[] { "a", "B" }.ToDictionary(w => w, ordinal);
        if (strings["A"] != "a" || strings["b"] != "B" || !ReferenceEquals(ordinal, strings.Comparer)) return -18;
        trace = 0;
        try { Source(2).ToDictionary(i => (string)null!, Element, ordinal); return -19; }
        catch (ArgumentNullException e)
        {
            if (e.ParamName != "key" || trace != 2 || closed != 5) return -20;
        }
        try { Source(2).ToDictionary(Key, (Func<int, int>)null!, comparer); return -21; }
        catch (ArgumentNullException e) { if (e.ParamName != "elementSelector") return -22; }
        try { Source(2).GroupBy(Key, (Func<int, int>)null!, comparer); return -23; }
        catch (ArgumentNullException e) { if (e.ParamName != "elementSelector") return -24; }
        try { Enumerable.ToHashSet<int>(null!, comparer); return -25; }
        catch (ArgumentNullException e) { if (e.ParamName != "source") return -26; }
        return closed == 5 && trace == 2 ? x + 87 : -27;
    }
}
