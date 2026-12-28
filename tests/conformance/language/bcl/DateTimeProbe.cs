using System;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static bool ObjectEquals<T>(T left, object? right) where T : struct => left.Equals(right);
    private static bool Same<T>(T left, T right) where T : IEquatable<T> => left.Equals(right);

    public static int Run(int x)
    {
        DateTime zero = default;
        var min = DateTime.MinValue;
        var max = DateTime.MaxValue;
        DateTime? present = zero;
        DateTime? absent = null;
        if (min != zero || !min.Equals(new DateTime(1, 1, 1)) || !Same(min, zero)) return -10;
        if (DateTime.MinValue.Ticks != 0 || DateTime.MaxValue.Ticks != 3155378975999999999L) return -11;
        if (min == max || max != new DateTime(DateTime.MaxValue.Ticks) || Same(min, max)) return -12;
        if (!present.HasValue || absent.HasValue || !present.Equals(min) || absent.Equals(min)) return -13;
        var dates = new DateTime[2];
        if (dates[0] != min || !ObjectEquals(dates[1], zero) || zero.Equals(null)) return -14;
        var date = new DateTime(2024, 2, 29);
        object box = date;
        if (!date.Equals(box) || !box.Equals(date) || date.Equals((object)date.Ticks)) return -15;
        if (!ObjectEquals(date, box) || ObjectEquals(date, date.Ticks) || ObjectEquals(max, min)) return -16;
        return date.Day + x;
    }
}
