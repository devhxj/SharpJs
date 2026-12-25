using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int order;
    private static string Source() { order = order * 10 + 1; return "a,,b,c"; }
    private static char Separator() { order = order * 10 + 2; return ','; }
    private static StringSplitOptions Options() { order = order * 10 + 3; return StringSplitOptions.RemoveEmptyEntries; }

    public static int Run(int x)
    {
        order = 0;
        var first = Source().Split(Separator(), Options());
        int count = (x & 3) + 1;
        char[] separators = [','];
        var text = "a,,b,c";
        return order * 10000 + first.Length * 1000 + text.Split(separators).Length * 100 +
            text.Split(separators, count).Length * 10 + text.Split(",", count, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
