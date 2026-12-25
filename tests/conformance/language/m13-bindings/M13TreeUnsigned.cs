using System;
using System.Linq.Expressions;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        Expression<Func<uint, uint>> quotient = n => ((n + 1) / 3u) % 123u;
        Expression<Func<uint, long>> widen = n => (long)(n + 2u);
        Expression<Func<uint, uint>> sum = n => checked(1u + n);
        int value = (int)quotient.Compile()((uint)(x - 2)) + (int)(widen.Compile()((uint)(x - 4)) >> 24);
        try { return value + (int)sum.Compile()((uint)x); }
        catch (OverflowException) { return value + 1000; }
    }
}
