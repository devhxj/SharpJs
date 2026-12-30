using System;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var text = $"{(char)(x + 65),3}|{(uint)x}|{DayOfWeek.Monday}|{(long)x:X4}|{(1, x)}|{1e21:F2}|{(ulong)x:D3}";
        int hash = 0;
        foreach (var c in text) hash = hash * 31 + c;
        return hash;
    }
}
