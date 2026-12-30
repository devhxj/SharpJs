using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private static int trace;

    private static IEnumerable<int> Rows(int id, bool fail)
    {
        try
        {
            trace = trace * 10 + id;
            yield return id;
            trace = trace * 10 + id + 2;
            yield return id + 1;
        }
        finally
        {
            trace = trace * 10 + id + 4;
            if (fail) throw new InvalidOperationException();
        }
    }

    public static int Run(int x)
    {
        trace = 0;
        var concat = Rows(1, false).Concat(Rows(2, false));
        if (trace != 0 || concat.First() != 1 || trace != 15) return -1;
        trace = 0;
        if (concat.Sum() != 8 || trace != 135246) return -2;
        trace = 0;
        var zip = Rows(1, false).Zip(Rows(2, false), (a, b) => a * 10 + b);
        if (trace != 0 || zip.First() != 12 || trace != 1265) return -3;
        trace = 0;
        if (zip.Sum() != 35 || trace != 123456) return -4;
        trace = 0;
        if (Rows(1, false).Take(1).Zip(Rows(2, false), (a, b) => a + b).Count() != 1 || trace != 1256) return -5;
        trace = 0;
        var pairs = Rows(1, false).SelectMany(i => Rows(i + 1, false), (a, b) => 10 * a + b);
        if (pairs.First() != 12 || trace != 1265) return -6;
        trace = 0;
        try { _ = Rows(1, false).Zip(Rows(2, true), (a, b) => a + b).First(); return -7; }
        catch (InvalidOperationException) { if (trace != 1265) return -8; }
        trace = 0;
        try { _ = Rows(1, false).SelectMany(i => Rows(i + 1, true), (a, b) => a + b).First(); return -9; }
        catch (InvalidOperationException) { if (trace != 1265) return -10; }
        try { _ = concat.Concat(null); return -11; }
        catch (ArgumentNullException e) { if (e.ParamName != "second") return -12; }
        try { _ = Enumerable.Zip<int, int, int>(null, null, (Func<int, int, int>)null); return -13; }
        catch (ArgumentNullException e) { if (e.ParamName != "first") return -14; }
        try { _ = concat.Zip(concat, (Func<int, int, int>)null); return -15; }
        catch (ArgumentNullException e) { if (e.ParamName != "resultSelector") return -16; }
        try { _ = concat.SelectMany<int, int, int>(i => concat, null); return -17; }
        catch (ArgumentNullException e) { if (e.ParamName != "resultSelector") return -18; }
        return pairs.Sum() + x;
    }
}
