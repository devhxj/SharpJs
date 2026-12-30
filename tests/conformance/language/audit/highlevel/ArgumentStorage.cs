[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private struct Cell(int value)
    {
        public int Value = value;
        public int Read(int first, int second) => Value * 31 + first * 7 + second;
    }

    private static int Replace(ref Cell target, int value)
    {
        int before = target.Value;
        target = new Cell(value);
        return before;
    }

    private static int Change(ref int value, int next)
    {
        int old = value;
        value = next;
        return old;
    }

    private static int Combine(int a, int b, int c, int d) => a * 101 + b * 13 + c * 3 + d;

    private static int Parameter(Cell argument, int x)
    {
        int call = argument.Read(argument.Value, Replace(ref argument, x + 3));
        argument.Value = Replace(ref argument, x + 4) + 1;
        return call * 17 + argument.Value;
    }

    public static int Run(int x)
    {
        var cell = new Cell(x);
        int local = cell.Read(cell.Value, Replace(ref cell, x + 1));
        int other = Parameter(cell, x);
        int n = x + 10;
        int reads = Combine(n, Change(ref n, x + 20), n = Change(ref n, x + 30) + 1, n);
        var array = new[] { cell };
        int element = array[0].Read(array[0].Value, Replace(ref array[0], x + 5));
        return ((local * 43 + other) * 23 + reads) * 37 + element;
    }
}
