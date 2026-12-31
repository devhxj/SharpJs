using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    public static string[] Run(int x)
    {
        string text = x switch
        {
            -1 => "Þßà Straße ﬃ",
            0 => "Iİıi",
            1 => "ΣΟΣ ΟΣΑ",
            2 => "ᾀᾈᾐᾠᾳῃῳ",
            3 => "𐐨𐐀🦊",
            255 => "ωåéÄŉǰΐſ",
            _ => "abcXYZ 123"
        };
        return [
            text.ToUpperInvariant(), text.ToLowerInvariant(),
            text.Contains("S", System.StringComparison.OrdinalIgnoreCase) ? "yes" : "no",
            text.Contains("ᾈ", System.StringComparison.OrdinalIgnoreCase) ? "yes" : "no"
        ];
    }
}
