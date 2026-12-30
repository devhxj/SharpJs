using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private static int reads;
    private static int closed;

    private static IEnumerable<int> Rows(int x)
    {
        try
        {
            for (int i = 0; i < 7; i++)
            {
                reads++;
                yield return x + i;
            }
        }
        finally { closed++; }
    }

    public static int Run(int x)
    {
        reads = closed = 0;
        var rows = Rows(x);
        var window = rows.Take(1..^1);
        if (rows.Take(4..2).Any() || rows.Take(^0..).Any() || rows.Take(^2..^3).Any() || reads != 0) return -1;
        if (window.First() != x + 1 || reads != 3 || closed != 1) return -2;
        if (window.Sum() != x * 5 + 15 || reads != 10 || closed != 2) return -3;
        if (rows.Take(^3..^1).First() != x + 4 || reads != 17 || closed != 3) return -4;
        if (rows.Take(^4..6).Sum() != x * 3 + 12 || rows.Take(^4..2).Any()) return -5;
        if (rows.Take(^99..^3).Count() != 4 || rows.Take(^99..99).Count() != 7) return -6;
        if (rows.Take(3..5).Sum() != x * 2 + 7 || rows.Take(..).Count() != 7) return -7;
        if (rows.Take(..^7).Any() || rows.Take(..^8).Any() || rows.Take(8..).Any()) return -8;
        if (rows.Take(^7..^2).Sum() != x * 5 + 10 || rows.Take(0..4).Last() != x + 3) return -9;
        if (rows.Take(^1..^0).Single() != x + 6 || rows.Take(0).Take(^3..).Any()) return -10;
        return 40 + x;
    }
}
