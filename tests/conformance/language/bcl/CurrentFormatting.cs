using System;
using System.Globalization;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        var culture = CultureInfo.CurrentCulture;
        if (culture == null || !ReferenceEquals(culture, CultureInfo.CurrentCulture)) return -10;
        var amount = (decimal)(x + 10);
        var text = amount.ToString(culture);
        if (text != amount.ToString(CultureInfo.InvariantCulture)) return -11;
        return text.Length;
    }
}
