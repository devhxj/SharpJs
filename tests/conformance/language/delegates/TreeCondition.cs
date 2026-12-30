using System;
using System.Linq.Expressions;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        Expression<Func<int, int>> choose = n => (int?)(n > 0 ? null : x) ?? n;
        Expression<Func<int, int>> gate = n => n != 0 && 12 / n > 0 ? Math.Max(n, 4) : 0;
        Expression<Func<int?, int>> lifted = n => (n + x) ?? 7;
        Expression<Func<int?, long>> widen = n => (long?)n ?? -8L;
        var test = lifted.Compile();
        var convert = widen.Compile(true);
        return choose.Compile()(x) * 100 + gate.Compile()(x) * 10 + test(null) + test(3)
            + (int)convert(null) + (int)convert(x);
    }
}
