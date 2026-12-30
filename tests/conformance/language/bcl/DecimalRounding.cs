using System;
using System.Globalization;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        decimal n = x < 0 ? -2.50m : x == 0 ? 0.00m : 2.50m;
        int sign = x < 0 ? -1 : x == 0 ? 0 : 1;
        var culture = CultureInfo.InvariantCulture;
        if (!ReferenceEquals(culture, CultureInfo.InvariantCulture)) return -1;
        if (n.ToString(culture) != (x < 0 ? "-2.50" : x == 0 ? "0.00" : "2.50")) return -2;
        if (decimal.ToInt32(n).ToString(culture) != (sign * 2).ToString()) return -3;
        if (decimal.Round(n) != sign * 2 || decimal.Round(n, MidpointRounding.AwayFromZero) != sign * 3) return -4;
        if (decimal.Round(n, 1).Scale != 1 || decimal.Round(n, 3).Scale != 2) return -5;
        if (decimal.Round(n, 0, MidpointRounding.ToZero) != decimal.Truncate(n)) return -6;
        if (decimal.Floor(n) != (x < 0 ? -3 : x == 0 ? 0 : 2)) return -7;
        if (decimal.Ceiling(n) != (x < 0 ? -2 : x == 0 ? 0 : 3)) return -8;
        decimal remainder = n % 2m;
        if (remainder.Scale != 2 || remainder != sign * 0.5m) return -9;
        if (decimal.Remainder(n, 3.0000m).Scale != 2) return -10;
        decimal zero = (n * 2m) % 5.000m;
        if (zero.Scale != (x == 0 ? 2 : 3) || decimal.IsNegative(zero) != (x < 0)) return -11;
        if (decimal.IsNegative(decimal.Round(remainder)) != (x < 0)) return -12;
        try { _ = decimal.Round(n, 29); return -13; }
        catch (ArgumentOutOfRangeException e) { if (e.ParamName != "decimals") return -14; }
        try { _ = decimal.Round(n, 0, (MidpointRounding)77); return -15; }
        catch (ArgumentException e) { if (e.ParamName != "mode") return -16; }
        try { _ = n % 0m; return -17; }
        catch (DivideByZeroException) { }
        try { _ = decimal.ToInt32(decimal.MaxValue); return -18; }
        catch (OverflowException) { }
        return x + 60;
    }
}
