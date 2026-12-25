[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int trace;

    private static bool Test(int id, int x)
    {
        trace = trace * 10 + id;
        return x >= id;
    }

    public static int Run(int x)
    {
        trace = 0;
        bool result = (Test(1, x) && Test(2, x)) || (x >= 0 && Test(3, x));
        int plain = result ? x : 0;
        return trace * 1000 + plain;
    }
}
