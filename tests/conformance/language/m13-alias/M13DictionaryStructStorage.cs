using System;
using System.Collections.Generic;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var map = new Dictionary<int, Box>();
        var source = new Box { Number = x };
        map[1] = source;
        source.Number += 1;
        var copy = map[1];
        copy.Number += 2;
        return map[1].Number;
    }

    private struct Box
    {
        public int Number;
    }
}
