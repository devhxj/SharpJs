[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int calls;
    private static long Read(long value) { calls++; return value; }

    public static int Run(int x)
    {
        const long start = 1L << 60;
        const long unit = 1L << (60 - 23);
        calls = 0;
        long even = start + unit / 2 + x;
        long odd = start + unit + unit / 2 - x;
        int flags = (float)Read(even) > (float)start ? 1 : 0;
        if ((float)Read(odd) < (float)(start + 2 * unit)) flags += 2;
        if ((float)Read(-even) < (float)-start) flags += 4;
        if ((float)Read(-odd) > (float)-(start + 2 * unit)) flags += 8;
        return flags + calls * 100;
    }
}
