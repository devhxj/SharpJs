using System.Globalization;
using System.Text;
using SharpJs.Web;

[Chunk("text-editing.js")]
public static class TextEditing
{
    public static string CharacterQuery(string digits)
    {
        string[] parts = ["12", "3"];
        return string.Concat(digits.Select(digit => "abcdefghij"[digit - '0'])) + "/"
            + string.Concat(parts.Select(part => part[0])) + "/" + digits.Count();
    }

    public static string CharacterCursor(string text)
    {
        IEnumerable<char> source = text;
        using var cursor = source.GetEnumerator();
        string result = "";
        try { _ = cursor.Current; }
        catch (InvalidOperationException) { result += "before/"; }
        while (cursor.MoveNext()) result += (int)cursor.Current + "/";
        try { _ = cursor.Current; }
        catch (InvalidOperationException) { result += "after/"; }
        cursor.Reset();
        System.Collections.IEnumerator boxed = cursor;
        return result + (boxed.MoveNext() ? (int)(char)boxed.Current : -1);
    }

    public static string Address(string? text) =>
        System.Net.Mail.MailAddress.TryCreate(text, out var value)
            ? value.DisplayName + "/" + value.User + "/" + value.Host
            : "invalid";

    public static string Window(int length)
    {
        string value = "\u0085::abc:a ".TrimStart().TrimStart(':');
        var target = new char[9];
        bool copied = value.TryCopyTo(target.AsSpan(1, length));
        return value.Remove(1, 2) + "/" + value.LastIndexOf('a', 3) + "/" + copied + "/" + new string(target)
            + "/" + string.CompareOrdinal("a", "ab") + "/" + string.CompareOrdinal("ab", "abc")
            + "/" + string.CompareOrdinal("abc", "abd") + "/" + string.CompareOrdinal(null, "");
    }

    public static string Fields(bool shorter)
    {
        string[] separators = shorter ? [":", "::", "--"] : ["", "::", ":", "--"];
        var fields = " one :: two --three ".Split(separators, StringSplitOptions.TrimEntries);
        var parts = "ab:cd;e".Split("_:;_".AsSpan(1, 2));
        IEnumerable<char> characters = ['X', 'é'];
        return string.Join("/", fields, 1, fields.Length - 1) + "|" + string.Concat(parts) + "|" + string.Concat(characters)
            + "/" + string.Concat(parts.Select(part => part[0]));
    }

    public static string Replace(bool fold)
    {
        var comparison = fold ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        return "AbcABab".Replace("ab", "$&", comparison) + "/" + "Ää".Replace("ä", null, comparison);
    }

    public static string Builder(int length)
    {
        var b = new StringBuilder(16).Append("ab").Append("0123456789012345678901");
        b[1] = '-';
        b[3] = '+';
        b.Length = length;
        int capacity = b.Capacity;
        b.Insert(1, "xyz").Insert(0, (string?)null);
        return capacity + "/" + b.Length + "/" + b;
    }

    public static string Interpolation(string word)
    {
        var b = new StringBuilder();
        b.AppendLine("start").AppendLine();
        int firstLines = b.ToString().Replace(Environment.NewLine, "|").Length;
        b.AppendLine($"[{word}] {firstLines} {DayOfWeek.Sunday}");
        var normalized = b.ToString().Replace(Environment.NewLine, "|");
        return string.Create(CultureInfo.InvariantCulture, $"{normalized.Length:D3}:{word}") + "/" + normalized;
    }
}
