using System;
using System.Linq;
using System.Linq.Expressions;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private sealed class Cell
    {
        public int Value { get; set; }
    }

    private static int choices;
    private static bool PreferInterpreter()
    {
        choices++;
        return true;
    }

    public static int Run(int x)
    {
        choices = 0;
        Func<int, int> recurse = null!;
        Expression<Func<int, int>> tree = n => new[] { n, n > 0 ? recurse(n - 1) : 0 }[0];
        recurse = tree.Compile(PreferInterpreter());
        int first = recurse(3);
        Expression<Func<int, int>> cells = y => new Cell
        {
            Value = new[] { x, y }.Select(v => v + y).Sum()
        }.Value;
        var run = cells.Compile(false);
        int before = run(2);
        x++;
        int after = run(1);
        return choices * 1000 + first * 100 + before * 10 + after;
    }
}
