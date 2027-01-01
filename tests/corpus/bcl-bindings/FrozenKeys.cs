using SharpJs.Web;
using System.Collections.Frozen;

[Chunk("frozen-keys.js")]
public static class FrozenKeys
{
    public static int Dictionary(bool found)
    {
        var source = new Dictionary<string, int> { ["A"] = 2, ["a"] = 5, ["z"] = 4 };
        var frozen = source.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
        source["a"] = 7;
        if (!ReferenceEquals(frozen.Comparer, StringComparer.OrdinalIgnoreCase) ||
            !ReferenceEquals(frozen, frozen.ToFrozenDictionary(frozen.Comparer)) ||
            ReferenceEquals(frozen, frozen.ToFrozenDictionary()) ||
            !ReferenceEquals(frozen.ToFrozenDictionary().Comparer, EqualityComparer<string>.Default)) return -1;
        bool hit = frozen.TryGetValue(found ? "A" : "none", out int value);
        return (hit ? 1000 : 0) + 100 * frozen.Count + 10 * frozen["a"] + value;
    }

    public static int Set(bool ignoreCase)
    {
        string[] items = ["z", "Z", "a"];
        var comparer = ignoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
        var frozen = items.ToFrozenSet(comparer);
        items[2] = "x";
        if (!ReferenceEquals(frozen.Comparer, comparer) || !ReferenceEquals(frozen, frozen.ToFrozenSet(comparer)) ||
            !((ICollection<string>)frozen).IsReadOnly || frozen.Contains("x")) return -1;
        return 10 * frozen.Count + (frozen.Contains("A") ? 1 : 0);
    }

    public static int Alternate(int mode)
    {
        var source = new Dictionary<string, int> { ["aa"] = 7 };
        IEqualityComparer<string>? comparer = mode switch
        {
            0 => null,
            4 => EqualityComparer<string>.Default,
            5 => EqualityComparer<object>.Default,
            _ => StringComparer.OrdinalIgnoreCase
        };
        var frozen = source.ToFrozenDictionary(comparer);
        var lookup = mode == 3 ? default : frozen.GetAlternateLookup<ReadOnlySpan<char>>();
        char[] data = (mode >= 4 ? "_aa_" : "_aA_").ToCharArray();
        bool found = lookup.TryGetValue(data.AsSpan(1, mode == 2 ? 3 : 2), out int value);
        return (found ? 10 : 0) + value;
    }

    public static int Write(int mode)
    {
        var set = new[] { "x", "y" }.ToFrozenSet();
        var dict = new Dictionary<int, int> { [1] = 2 }.ToFrozenDictionary();
        if (mode == 0) ((ISet<string>)set).Add("Z");
        if (mode == 1) ((ICollection<string>)set).Remove("x");
        if (mode == 2) ((IDictionary<int, int>)dict)[1] = 7;
        if (mode == 3) ((ICollection<KeyValuePair<int, int>>)dict).Clear();
        return set.Count + dict.Count;
    }
}
