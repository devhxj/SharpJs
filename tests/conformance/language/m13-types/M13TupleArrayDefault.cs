using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var items = new (int A, int B)[2];
        items[0].A = x;
        return items[1].A * 100 + items[0].A;
    }
}
