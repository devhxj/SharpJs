using System;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private const string D = "00112233-4455-6677-8899-aabbccddeeff";
    private const string N = "00112233445566778899aabbccddeeff";
    private const string X = "{0x00112233,0x4455,0x6677,{0x88,0x99,0xaa,0xbb,0xcc,0xdd,0xee,0xff}}";
    private const string Overflow = "{0x100000000,0x2,0x3,{0x4,0x5,0x6,0x7,0x8,0x9,0xa,0xb}}";

    private static bool RoundTrip(Guid value, string format, string text)
    {
        if (value.ToString(format) != text || Guid.ParseExact(text, format) != value) return false;
        if (!Guid.TryParse(text, out var parsed) || parsed != value) return false;
        if (!Guid.TryParseExact(text, format, out parsed) || parsed != value) return false;
        return !Guid.TryParseExact(text, "q", out parsed) && parsed == Guid.Empty;
    }

    public static int Run(int x)
    {
        var id = new Guid(D);
        if (id.ToString() != D || id.ToString("") != D || id.ToString(null) != D) return -10;
        if (!RoundTrip(id, "N", N) || !RoundTrip(id, "d", D)) return -11;
        if (!RoundTrip(id, "B", "{" + D + "}") || !RoundTrip(id, "p", "(" + D + ")")) return -12;
        if (!RoundTrip(id, "X", X) || Guid.ParseExact(" \u0085" + N + " ", "n") != id) return -13;
        if (Guid.Parse("{ 0X112233,0x4455,0x6677, {0x88,0x99,0xAA,0xBB,0xCC,0xDD,0xEE,0xFF}}") != id) return -14;
        if (new Guid("0x112233-4455-6677-8899-aabbccddeeff") != id) return -15;
        var result = id;
        if (Guid.TryParseExact(D, "N", out result) || result != Guid.Empty) return -16;
        if (Guid.TryParseExact(D, null, out result) || Guid.TryParse((string?)null, out result)) return -17;
        result = id;
        if (Guid.TryParse(Overflow, out result) || result != Guid.Empty) return -18;
        if (Guid.TryParse("00112233-4455-6677-8899-aabbccddeefg", out result)) return -19;
        if (Guid.TryParse("{0x1,0x2,0x3,{0x4,0x5,0x6,0x7,0x8,0x9,0xa,0x100}}", out result)) return -20;
        try { _ = id.ToString("NN"); return -21; }
        catch (FormatException) { }
        try { _ = Guid.ParseExact(N, "D"); return -22; }
        catch (FormatException) { }
        try { _ = new Guid(Overflow); return -23; }
        catch (OverflowException) { }
        try { _ = Guid.Parse(Overflow); return -24; }
        catch (FormatException) { }
        try { _ = new Guid((string)null!); return -25; }
        catch (ArgumentNullException error) { if (error.ParamName != "g") return -26; }
        try { _ = Guid.Parse((string)null!); return -27; }
        catch (ArgumentNullException error) { if (error.ParamName != "input") return -28; }
        try { _ = Guid.ParseExact(D, null!); return -29; }
        catch (ArgumentNullException error) { if (error.ParamName != "format") return -30; }
        return id.ToString("N").Length + x;
    }
}
