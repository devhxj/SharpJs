using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int count;

    public static int Run(int x)
    {
        if (x < 0) return count;
        return First.N * 100 + Second.N * 10 + count;
    }

    private static class First
    {
        public static readonly int N;
        static First()
        {
            count++;
            N = 1;
            N += Second.N;
        }
    }

    private static class Second
    {
        public static readonly int N;
        static Second()
        {
            count++;
            N = First.N + 2;
        }
    }
}
