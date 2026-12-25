using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static class Cache
    {
        public static Item Value;
        static Cache() => Value.Number += 3;
    }

    private struct Item
    {
        public int Number;
    }

    public static int Run(int x)
    {
        if (x == 0) Cache.Value.Number++;
        return Cache.Value.Number;
    }
}
