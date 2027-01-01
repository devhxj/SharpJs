using System.Text.RegularExpressions;
using SharpJs.Web;

[Chunk("pattern-matching.js")]
public static class PatternMatching
{
    public static string Groups(int mode)
    {
        var regex = new Regex(@"^(\w+)(?::(\d*))?\s*$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
        string input = mode switch { 0 => "é:٣\u0085", 1 => "x:\n", 2 => "x", _ => "!" };
        var match = regex.Match(input);
        Group first = match.Groups[1], last = match.Groups[2];
        return $"{regex.IsMatch(input)}/{match.Success}/{match.Index}/{match.Length}/{first.Value}/{last.Success}/{last.Index}/{last.Length}/{last.Value}/{match.Groups[12].Success}/{ReferenceEquals(match, match.Groups[0])}";
    }

    public static string Scan(bool empty)
    {
        var regex = new Regex(empty ? "(?=b)|$" : @"(a)|(b)", RegexOptions.ECMAScript | RegexOptions.CultureInvariant);
        string input = "ab😀b";
        var matches = regex.Matches(input);
        string positions = "";
        foreach (Match match in matches) positions += match.Index + ":" + match.Value + ";";
        return matches.Count + "/" + matches[0].Index + "/" + positions + "/" + string.Join(",", regex.Split(input))
            + "/" + regex.Replace(input, "[$0/$1/$2/$$/$10]") + "/" + Regex.Replace(input, @"\b(a)(b)", "$2$1$10");
    }

    public static string Flags()
    {
        var lines = new Regex("^a.b$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
        var tokens = new Regex(@"^\[(?:(\w[\w-]*):)?(.+)\]$", RegexOptions.ECMAScript | RegexOptions.IgnoreCase);
        var all = new Regex("a.*b", RegexOptions.Singleline);
        var text = tokens.Match("[Ab-c:X]");
        return $"{lines.IsMatch("x\nA\rb\nz")}/{lines.IsMatch("a\nb")}/{all.IsMatch("a\nb")}/{text.Groups[1].Value}/{text.Groups[2].Value}";
    }
}
