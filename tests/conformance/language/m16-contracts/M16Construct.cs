using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        int second = x & 31;
        var date = new DateTime(2024, 2, 29);
        date = new DateTime(date.Year, date.Month, date.Day, 7, 8, second);
        var precise = new DateTime(2024, 2, 29, 7, 8, second, 23);
        return date.Day * 100000 + date.Second * 1000 + date.Millisecond * 100 + precise.Millisecond;
    }
}
