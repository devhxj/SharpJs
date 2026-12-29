using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int trace;

    private static IEnumerable<int> Rows(int id, bool fail)
    {
        trace = trace * 10 + id;
        try { yield return id; yield return id + 1; }
        finally
        {
            trace = trace * 10 + id + 4;
            if (fail) throw new ArgumentException();
        }
    }

    private static int Reject(int value) => value == 2 ? throw new InvalidOperationException() : value;

    public static int Run(int x)
    {
        trace = 0;
        var query = Rows(1, false).SelectMany(i => Rows(i + 1, false));
        using (var e = query.GetEnumerator()) { }
        if (query.Take(0).Any() || trace != 0) return -10;
        if (query.First() != 2 || trace != 1265) return -11;
        trace = 0;
        try { _ = Rows(1, false).SelectMany(i => Rows(i + 1, true)).First(); return -12; }
        catch (ArgumentException) { if (trace != 126) return -13; }
        trace = 0;
        var cursor = Rows(1, false).SelectMany(i => Rows(i + 1, true)).GetEnumerator();
        if (!cursor.MoveNext()) return -19;
        try { cursor.Dispose(); return -20; }
        catch (ArgumentException) { if (trace != 126) return -21; }
        cursor.Dispose();
        cursor.Dispose();
        if (trace != 1265) return -22;
        trace = 0;
        try { _ = Rows(1, false).SelectMany(i => Rows(i + 1, true)).Sum(); return -23; }
        catch (ArgumentException) { if (trace != 1265) return -24; }
        trace = 0;
        try { _ = query.GroupBy(Reject).First(); return -14; }
        catch (InvalidOperationException) { if (trace != 1265) return -15; }
        trace = 0;
        if (query.Take(1).Sum() != 2 || trace != 1265) return -16;
        trace = 0;
        if (Rows(1, false).Reverse().First() != 2 || trace != 15) return -17;
        trace = 0;
        var sorted = Rows(1, false).OrderBy(i => trace == 15 ? i : throw new InvalidOperationException());
        if (sorted.ToList()[0] != 1 || trace != 15) return -18;
        return x + 93;
    }
}
