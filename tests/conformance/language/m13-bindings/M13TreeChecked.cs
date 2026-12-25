using System;
using System.Linq.Expressions;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        Expression<Func<int, int>> expression = y => checked(y + int.MaxValue);
        try { return expression.Compile()(x); }
        catch (OverflowException) { return 42; }
    }
}
