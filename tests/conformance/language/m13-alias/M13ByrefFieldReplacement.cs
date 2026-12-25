using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var value = new Box { Number = x };
        return Replace(ref value, ref value.Number);
    }

    private static int Replace(ref Box whole, ref int field)
    {
        whole = new Box { Number = 7 };
        field += 1;
        return whole.Number;
    }

    private struct Box
    {
        public int Number;
    }
}
