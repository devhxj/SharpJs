using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private static int trace;

    private static IEnumerable<int> Rows(int id)
    {
        try
        {
            trace = trace * 10 + id;
            yield return id;
            yield return id + 2;
        }
        finally { trace = trace * 10 + id + 4; }
    }

    public static int Run(int x)
    {
        trace = 0;
        var joined = Rows(1).Join(Rows(2), a => a & 1, b => (b + 1) & 1, (a, b) => a * 10 + b);
        if (trace != 0 || joined.First() != 12 || trace != 1265) return -1;
        trace = 0;
        var rows = joined.ToArray();
        if (trace != 1265 || rows.Length != 4 || rows[0] != 12 || rows[1] != 14 || rows[2] != 32 || rows[3] != 34) return -2;
        trace = 0;
        if (Rows(1).Take(0).Join(Rows(2), a => a, b => b, (a, b) => a).Any() || trace != 0) return -3;
        int keys = 0;
        if (Rows(1).Join(Rows(2).Take(0), a => ++keys, b => b, (a, b) => a).Any() || keys != 0 || trace != 15) return -4;
        string[] left = ["x", null, "z", "X"];
        string[] right = ["X", null, "x", "X"];
        var matches = left.GroupJoin(right, a => a, b => b, (a, g) => g).ToArray();
        if (matches.Length != 4 || matches[0].Single() != "x" || matches[1].Any() || matches[2].Any()) return -5;
        if (matches[3].Count() != 2 || matches[3].Count() != 2) return -6;
        int count = left.Join(right, a => a, b => b, (a, b) => 1, StringComparer.OrdinalIgnoreCase).Sum();
        if (count != 6) return -7;
        var groups = left.GroupJoin(right, a => a, b => b, (a, g) => g.Count(), StringComparer.OrdinalIgnoreCase);
        if (groups.Sum() != count || groups.Count() != 4) return -8;
        try { _ = left.Join(right, (Func<string, string>)null, b => b, (a, b) => a); return -9; }
        catch (ArgumentNullException e) { if (e.ParamName != "outerKeySelector") return -10; }
        try { _ = left.GroupJoin(right, a => a, (Func<string, string>)null, (a, g) => a); return -11; }
        catch (ArgumentNullException e) { if (e.ParamName != "innerKeySelector") return -12; }
        return x + 50;
    }
}
