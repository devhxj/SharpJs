using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int count;
    private static int Next() => ++count;

    public static int Run(int x)
    {
        if (x < 0) return count;
        if (x == 0) Cache<int>.N = Next();
        return Cache<string>.N * 100 + Cache<int>.N * 10 + count;
    }

    private static class Cache<T>
    {
        public static int N;
        static Cache() => N = Next();
    }
}
