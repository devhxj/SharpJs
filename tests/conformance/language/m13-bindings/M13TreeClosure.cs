using System;
using System.Linq.Expressions;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        Expression<Func<int, int>> expression = y => (y + x) * 3;
        var f = expression.Compile();
        x += 5;
        return f(7);
    }
}
