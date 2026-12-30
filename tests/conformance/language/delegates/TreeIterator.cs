using System;
using System.Collections.Generic;
using System.Linq.Expressions;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private static int Twice<T>(T item) => item is int n ? n * 2 : 7;

    private static IEnumerable<int> Values<T>(T item)
    {
        Expression<Func<T, int>> tree = value => Twice(value) + 3;
        yield return tree.Compile()(item);
    }

    public static int Run(int x)
    {
        int result = 0;
        foreach (var value in Values(x)) result += 100 * value;
        foreach (var value in Values("text")) result += value;
        return result;
    }
}
