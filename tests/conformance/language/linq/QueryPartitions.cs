using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[Chunk("probe.js")]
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
        trace = 0;
        var sequence = Rows(x);
        var chunks = sequence.Chunk(2);
        if (trace != 0 || chunks.Take(0).Any() || trace != 0) return -1;
        int[] first = chunks.First();
        if (trace != 124 || first.Length != 2 || first[0] != x || first[1] != x + 1) return -2;
        trace = 0;
        first[0] = 99;
        var all = chunks.ToArray();
        if (trace != 1234 || all.Length != 2 || all[0][0] != x || all[1].Length != 1 || all[1][0] != x + 2) return -3;
        if ((object)all[0] is not int[] || (object)all[1] is not int[]) return -4;
        if (sequence.Chunk(int.MaxValue).Single().Length != 3) return -5;
        uint[] numbers = [uint.MaxValue, 1, 2];
        if (numbers.Chunk(1).First()[0] != uint.MaxValue) return -6;
        string[] names = [null, "a", "b"];
        if (names.DefaultIfEmpty("fallback").First() != null || names.Skip(2).Chunk(2).First()[0] != "b") return -7;
        if (names.Skip(3).DefaultIfEmpty("missing").Single() != "missing") return -8;
        if (sequence.Skip(int.MinValue).Count() != 3 || sequence.Skip(int.MaxValue).Any()) return -9;
        try { _ = sequence.Chunk(0); return -10; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "size") return -11; }
        try { _ = Enumerable.Chunk<int>(null, -1); return -12; }
        catch (ArgumentNullException e) { if (e.ParamName != "source") return -13; }
        return x + 30;
    }
}
