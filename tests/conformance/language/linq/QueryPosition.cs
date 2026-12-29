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
            yield return x + 2;
            trace = trace * 10 + 3;
            yield return x + 3;
        }
        finally { trace = trace * 10 + 4; }
    }

    public static int Run(int x)
    {
        trace = 0;
        if (Rows(x).ElementAtOrDefault(-1) != 0 || Rows(x).ElementAtOrDefault(^0) != 0 || trace != 0) return -10;
        if (Rows(x).ElementAt(1) != x + 2 || trace != 124) return -11;
        trace = 0;
        if (Rows(x).ElementAt(^2) != x + 2 || trace != 1234) return -12;
        trace = 0;
        if (Rows(x).ElementAtOrDefault(^4) != 0 || trace != 1234) return -13;
        trace = 0;
        try { _ = Rows(x).ElementAt(3); return -14; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "index" || trace != 1234) return -15; }
        try { _ = Rows(x).ElementAt(^5); return -16; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "index") return -17; }
        var set = new HashSet<int> { x, x + 3, x + 4 };
        if (set.ElementAt(^1) != x + 4 || set.ElementAtOrDefault(4) != 0 || set.ElementAtOrDefault(^4) != 0) return -18;
        var words = new List<string> { "a", null, "c" };
        if (words.ElementAt(^2) != null || words.ElementAt(new Index(2)) != "c" || words.ElementAtOrDefault(4) != null) return -19;
        var data = new uint[] { uint.MaxValue, 0x80000000 };
        if (data.ElementAt(0) != uint.MaxValue || data.ElementAt(^1) != 0x80000000u) return -20;
        var pair = new KeyValuePair<string, int>[] { new("k", x) }.ElementAtOrDefault(^2);
        if (pair.Key != null || pair.Value != 0) return -21;
        try { _ = Enumerable.ElementAt<int>(null, -1); return -22; }
        catch (ArgumentNullException e) { if (e.ParamName != "source") return -23; }
        return x + 99;
    }
}
