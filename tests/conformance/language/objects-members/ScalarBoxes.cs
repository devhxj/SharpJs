using System;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static bool Same<T>(T item, object? other) => item!.Equals(other);

    public static int Run(int x)
    {
        object boxed = x;
        if (!x.Equals(boxed) || x.Equals((object)(long)x) || x.Equals(null)) return -10;
        if (!Same(x, boxed) || Same(x, (long)x) || Same((uint)x, boxed)) return -11;
        if (!Same(true, true) || Same(true, 1) || !Same('a', 'a') || Same('a', 97)) return -12;
        if (!Same(1.1, 1.1) || !Same(float.NaN, float.NaN) || Same(float.NaN, double.NaN)) return -13;
        if (!Same(1m, 1.00m) || Same(1m, 1.0) || !Same(DayOfWeek.Friday, DayOfWeek.Friday)) return -14;
        int? present = x, missing = null;
        if (!present.Equals(boxed) || !Same(present, boxed) || Same(present, (long)x)) return -15;
        if (!missing.Equals(null) || !Same(missing, null) || present.Equals(missing)) return -16;
        return x + 62;
    }
}
