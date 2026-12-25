[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int seen;
    private static int Read(int value) => value + seen++;

    public static int Run(int x)
    {
        seen = 0;
        var word = x < 0 ? "negative" : "value";
        var text = $"{word}:{Read(x),-5}:{Read(x):D3}:{Read(x),6:D4}";
        int result = seen;
        for (int i = 0; i < text.Length; i++) result = result * 31 + text[i];
        return result;
    }
}
