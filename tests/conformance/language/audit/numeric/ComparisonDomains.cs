[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    private static int trace;
    private static double Mark(int index, double value)
    {
        trace = trace * 10 + index;
        return value;
    }

    private static int Floating(double a, double b)
    {
        trace = 0;
        int result = Mark(1, a) >= Mark(2, b) ? 1 : 0;
        if (a <= b) result |= 2;
        if (a < b) result |= 4;
        if (a > b) result |= 8;
        if (a == b) result |= 16;
        if (a != b) result |= 32;
        if (!(a < b)) result |= 64;
        if (!(a >= b)) result |= 128;
        return result + 256 * trace;
    }

    private static int Wide(long a, long b)
    {
        var x = (ulong)a;
        var y = (ulong)b;
        return (a < b ? 1 : 0) | (a >= b ? 2 : 0) | (a > b ? 4 : 0) | (a <= b ? 8 : 0) |
            (x < y ? 16 : 0) | (x >= y ? 32 : 0) | (x > y ? 64 : 0) | (x <= y ? 128 : 0) |
            (x == y ? 256 : 0) | (a != b ? 512 : 0);
    }

    public static int Run(int x)
    {
        double a = x == -1 ? double.NaN : x == 1 ? double.NegativeInfinity : x == 2 ? double.PositiveInfinity : x;
        long value = x == -1 ? long.MinValue : x == 1 ? long.MaxValue : x;
        return (Floating(a, 0) * 1024 + Floating(0, a)) * 123 + Wide(value, 0);
    }
}
