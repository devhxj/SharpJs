using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int log;
    private static int Ignore(ref int value, int order) => order;

    public static int Run(int x)
    {
        if (x < 0) return log;
        return Ignore(ref Data.N, log);
    }

    private static class Data
    {
        public static int N;
        static Data()
        {
            log++;
            N = 7;
        }
    }
}
