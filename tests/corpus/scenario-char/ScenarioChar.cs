using SharpJs.Web;

[ESModule("scenario-char.js")]
public static class CharScenarios
{
    public static int Code(char c) => c;
    public static char FromCode(int value) => (char)value;
    public static char FromCodeChecked(int value) => checked((char)value);
    public static char Add(char c, int delta) => unchecked((char)(c + delta));
    public static bool Equal(char a, char b) => a == b;
    public static int Compare(char a, char b)
        => (a < b ? 1 : 0) * 100 + (a == b ? 1 : 0) * 10 + (a > b ? 1 : 0);


    public static bool IsAsciiDigit(char c) => c >= '0' && c <= '9';
    public static bool IsAsciiLetter(char c) => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
    public static bool IsAsciiLetterOrDigit(char c) => c >= '0' && c <= '9' || c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z';
    public static bool IsAsciiWhiteSpace(char c) => c is ' ' or '\t' or '\n' or '\r';

    public static char Rotate13(char c)
    {
        if (c >= 'a' && c <= 'z') return (char)('a' + (c - 'a' + 13) % 26);
        if (c >= 'A' && c <= 'Z') return (char)('A' + (c - 'A' + 13) % 26);
        return c;
    }

    public static int CountOccurrences(string text, char target)
    {
        var count = 0;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == target) count++;
        }
        return count;
    }

    public static char MostFrequentAscii(string text)
    {
        var counts = new int[128];
        var best = '\0';
        var bestCount = 0;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (c < 128)
            {
                counts[c]++;
                if (counts[c] > bestCount)
                {
                    bestCount = counts[c];
                    best = c;
                }
            }
        }
        return best;
    }

    public static string Classify(char c)
    {
        if (c >= '0' && c <= '9') return "digit";
        if (c >= 'A' && c <= 'Z') return "upper";
        if (c >= 'a' && c <= 'z') return "lower";
        if (c == ' ' || c == '\t') return "space";
        return "other";
    }
}
