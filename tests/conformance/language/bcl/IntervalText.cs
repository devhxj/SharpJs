using System;
using System.Globalization;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    public static string[] Run(int x)
    {
        var delta = new TimeSpan(x * (TimeSpan.TicksPerDay + TimeSpan.TicksPerHour +
            2 * TimeSpan.TicksPerMinute + 3 * TimeSpan.TicksPerSecond + 1200));
        IFormattable boxed = delta;
        var provider = CultureInfo.InvariantCulture;
        string invalid;
        try { invalid = delta.ToString("C"); }
        catch (FormatException) { invalid = "invalid"; }
        return [delta.ToString(), boxed.ToString(null, provider), delta.ToString("t"),
            delta.ToString("T"), delta.ToString("g", provider), delta.ToString("G", provider),
            new TimeSpan(-1).ToString(), invalid];
    }
}
