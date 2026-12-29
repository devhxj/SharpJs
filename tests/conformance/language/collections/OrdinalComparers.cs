using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class ByLength : StringComparer
    {
        public override int Compare(string? a, string? b) => (a?.Length ?? -1) - (b?.Length ?? -1);
        public override bool Equals(string? a, string? b) => Compare(a, b) == 0;
        public override int GetHashCode(string value) => value.Length;
    }

    private static int Compare(IComparer<string> comparer, string? a, string? b) => comparer.Compare(a, b);
    private static bool Same(IEqualityComparer<string> comparer, string? a, string? b) => comparer.Equals(a, b);

    private static bool NullHash(IEqualityComparer<string> comparer)
    {
        try { comparer.GetHashCode(null!); }
        catch (ArgumentNullException ex) { return ex.ParamName == "obj"; }
        return false;
    }

    private static bool TestDirect(StringComparer comparer, int difference) =>
        comparer.Compare("a", "aa") == difference && comparer.Equals("ab", "AB") &&
        comparer.GetHashCode("ab") == comparer.GetHashCode("AB");

    public static int Run(int x)
    {
        var ordinal = StringComparer.Ordinal;
        var folded = StringComparer.OrdinalIgnoreCase;
        if (!ReferenceEquals(ordinal, StringComparer.Ordinal) || !ReferenceEquals(folded, StringComparer.OrdinalIgnoreCase) ||
            ReferenceEquals(ordinal, folded) || ReferenceEquals(ordinal, EqualityComparer<string>.Default)) return -10;
        object boxed = folded;
        if (boxed is not StringComparer || boxed is not IComparer<string> || boxed is not IEqualityComparer<string> ||
            boxed is not System.Collections.IEqualityComparer || boxed is IEqualityComparer<object>) return -11;
        var user = new ByLength();
        if (!TestDirect(folded, -1) || !TestDirect(user, -1) || Same(ordinal, "ab", "AB") ||
            !Same(user, "ab", "cd") || Same(folded, "ab", "cd")) return -12;
        if (Compare(ordinal, null, "a") != -1 || Compare(folded, "a", null) != 1 ||
            Compare(ordinal, "a", "aa") != -97 || Compare(folded, "a", "Z") != -25 ||
            Compare(user, "a", "Z") != 0 || !Same(folded, null, null) || Same(ordinal, null, "")) return -13;
        if (!NullHash(ordinal) || !NullHash(folded) || EqualityComparer<string>.Default.GetHashCode(null!) != 0) return -14;
        if (folded.Equals("K", "K") || folded.Equals("ı", "i") || folded.Equals("ß", "ss") ||
            !folded.Equals("σ", "ς") || !folded.Equals("𐐨", "𐐀") || Compare(folded, "𐐨", "𐐀") != 0 ||
            folded.GetHashCode("σ") != folded.GetHashCode("ς")) return -15;
        var map = new Dictionary<string, int>(folded) { ["σ"] = 1, ["ς"] = x, ["K"] = 3, ["K"] = 4 };
        if (map.Count != 3 || map["Σ"] != x || map["k"] != 3 || map["K"] != 4) return -16;
        var set = new HashSet<string>(user) { "a", "xyz" };
        return !set.Add("b") && set.Remove("abc") && set.Count == 1 ? x + 46 : -17;
    }
}
