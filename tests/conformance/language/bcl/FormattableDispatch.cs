using System;
using System.Globalization;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    private sealed class Custom : IFormattable
    {
        public int Calls;
        string IFormattable.ToString(string format, IFormatProvider provider)
        {
            Calls++;
            return format + (provider == null ? "-null" : "-provider");
        }
    }

    private static string Format(IFormattable value, string format) =>
        value.ToString(format, CultureInfo.InvariantCulture);

    public static string[] Run(int x)
    {
        object obj = x;
        var custom = new Custom();
        string error;
        try { error = Format(null, "X"); }
        catch (NullReferenceException) { error = "null"; }
        return [Format((IFormattable)obj, null), Format(x, "X4"), Format((short)x, "D3"),
            Format(custom, "user"), custom.Calls.ToString(), error];
    }
}
