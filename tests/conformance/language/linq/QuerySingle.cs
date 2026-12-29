using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int trace;

    private static IEnumerable<int> Rows(int x)
    {
        try
        {
            trace = trace * 10 + 1;
            yield return x;
            trace = trace * 10 + 2;
            yield return x + 1;
            trace = trace * 10 + 3;
            yield return x + 2;
        }
        finally { trace = trace * 10 + 4; }
    }

    public static int Run(int x)
    {
        int[] empty = [];
        if (new[] { x }.Single() != x || empty.SingleOrDefault() != 0) return -1;
        if (empty.SingleOrDefault(37) != 37 || empty.SingleOrDefault(i => true, 43) != 43) return -2;
        if (new string[] { null }.SingleOrDefault("missing") != null) return -3;
        if (new[] { uint.MaxValue }.Single() != uint.MaxValue) return -4;
        if (new KeyValuePair<int, int>[0].SingleOrDefault().Value != 0) return -5;
        trace = 0;
        if (Rows(x).Single(i => i == x + 1) != x + 1 || trace != 1234) return -6;
        if (Rows(x).SingleOrDefault(i => false) != 0 || Rows(x).SingleOrDefault(i => i == x, 42) != x) return -7;
        try { _ = empty.Single(); return -8; }
        catch (InvalidOperationException e) { if (e.Message != "Sequence contains no elements") return -9; }
        try { _ = Rows(x).Single(i => false); return -10; }
        catch (InvalidOperationException e) { if (e.Message != "Sequence contains no matching element") return -11; }
        trace = 0;
        try { _ = Rows(x).SingleOrDefault(); return -12; }
        catch (InvalidOperationException e) { if (trace != 124 || e.Message != "Sequence contains more than one element") return -13; }
        trace = 0;
        try { _ = Rows(x).Single(i => true); return -14; }
        catch (InvalidOperationException e) { if (trace != 124 || e.Message != "Sequence contains more than one matching element") return -15; }
        trace = 0;
        try { _ = Enumerable.Single<int>(null, null); return -16; }
        catch (ArgumentNullException e) { if (e.ParamName != "source") return -17; }
        try { _ = Rows(x).SingleOrDefault(null); return -18; }
        catch (ArgumentNullException e) { if (e.ParamName != "predicate" || trace != 0) return -19; }
        return x + 110;
    }
}
