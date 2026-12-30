using System;
using System.Linq;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        int[] data = [x, x + 1, x + 2, x + 3, x + 4];
        int calls = 0;
        var odds = data.Where((v, i) => { calls++; return (i & 1) != 0; })
            .Select((v, i) => v * 10 + i);
        if (calls != 0 || odds.FirstOrDefault(-1) != (x + 1) * 10 || calls != 2) return -1;
        if (odds.Sum() != x * 20 + 41 || calls != 7) return -2;
        if (odds.SkipWhile((v, i) => i == 0).First() != (x + 3) * 10 + 1) return -3;
        if (data.TakeWhile((v, i) => i < 2).Sum() != x * 2 + 1) return -4;
        calls = 0;
        if (data.SkipWhile(v => ++calls < 3).Count() != 3 || calls != 3) return -5;
        calls = 0;
        if (data.TakeWhile(v => ++calls < 3).Count() != 2 || calls != 3) return -6;
        string[] text = [null];
        if (text.FirstOrDefault("missing") != null || text.Take(0).FirstOrDefault("empty") != "empty") return -7;
        try { _ = data.Where((Func<int, int, bool>)null); return -8; }
        catch (ArgumentNullException e) { if (e.ParamName != "predicate") return -9; }
        try { _ = data.Select((Func<int, int, int>)null); return -10; }
        catch (ArgumentNullException e) { if (e.ParamName != "selector") return -11; }
        try { _ = data.SkipWhile((Func<int, int, bool>)null); return -12; }
        catch (ArgumentNullException e) { if (e.ParamName != "predicate") return -13; }
        return x + 20;
    }
}
