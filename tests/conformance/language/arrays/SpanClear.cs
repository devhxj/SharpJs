using System;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private struct Point { public int X; }

    public static int Run(int x)
    {
        Point[] points = [new() { X = x }, new() { X = 11 }, new() { X = 12 }];
        ref var alias = ref points[1];
        points.AsSpan(1).Clear();
        if (alias.X != 0 || points[0].X != x) return -1;
        alias.X = 7;
        if (points[2].X != 0 || points[1].X != 7) return -2;
        string[] words = ["a", "b"];
        words.AsSpan(0, 1).Clear();
        if (words[0] != null || words[1] != "b") return -3;
        bool[] flags = [true, true];
        flags.AsSpan().Clear();
        if (flags[0] || flags[1]) return -4;
        Span<long> values = stackalloc long[3];
        values.Fill(123);
        values.Slice(1, 1).Clear();
        values[1..1].Clear();
        return (int)(values[0] + values[1] * 10 + values[2]);
    }
}
