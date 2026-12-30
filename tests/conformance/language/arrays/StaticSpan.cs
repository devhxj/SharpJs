using System;
using System.Linq.Expressions;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        ReadOnlySpan<int> data = [int.MinValue, -3, 11, int.MaxValue];
        Span<short> local = stackalloc short[] { (short)x, -1, 2, 4 };
        ReadOnlySpan<double> floats = [0.5, 1.25, 2.5, -0.125];
        int i = x & 3;
        Expression<Func<int, int>> add = n => n + x;
        return add.Compile()(data[i]) + local[i] * 100 + (int)(floats[i] * 8);
    }
}
