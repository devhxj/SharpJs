using System;
using System.Collections.Generic;
using SharpJs.Web;
using ObjectComparer = System.Collections.IEqualityComparer;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Next : EqualityComparer<int>
    {
        public override bool Equals(int left, int right) => left + 1 == right;
        public override int GetHashCode(int value) => value + 10;
    }

    private struct Item(int value) : IEquatable<Item>
    {
        public int Value = value;
        public bool Equals(Item other) => Value + 1 == other.Value;
        public override int GetHashCode() => Value + 20;
    }

    private sealed class Other
    {
        public override bool Equals(object? other) => other is int;
        public override int GetHashCode() => 37;
    }

    private sealed class Explicit : ObjectComparer
    {
        bool ObjectComparer.Equals(object? a, object? b) => a == null && b != null;
        int ObjectComparer.GetHashCode(object value) => 42;
    }

    private static string WrongType(ObjectComparer comparer, object left, object right)
    {
        try { comparer.Equals(left, right); }
        catch (ArgumentException ex) { return ex.Message; }
        return "";
    }

    public static int Run(int x)
    {
        var custom = new Next();
        var set = new HashSet<int>(custom);
        var map = new Dictionary<int, string>(custom);
        if (!ReferenceEquals(custom, set.Comparer) || !ReferenceEquals(set.Comparer, map.Comparer)) return -10;
        var ordinal = StringComparer.OrdinalIgnoreCase;
        if (!ReferenceEquals(new HashSet<string>(ordinal).Comparer, ordinal) ||
            !ReferenceEquals(new Dictionary<string, int>(ordinal).Comparer, ordinal)) return -11;
        var d = new Dictionary<int, int>().Comparer;
        if (d is not EqualityComparer<int> || !ReferenceEquals(new HashSet<int>().Comparer, d) ||
            !ReferenceEquals(d, EqualityComparer<int>.Default) ||
            !ReferenceEquals(EqualityComparer<string>.Default, new HashSet<string>().Comparer)) return -12;

        ObjectComparer generic = (ObjectComparer)d;
        ObjectComparer nullable = EqualityComparer<int?>.Default;
        if (ReferenceEquals(generic, nullable) || generic.Equals(null, x) || !generic.Equals(x, x) ||
            !nullable.Equals(null, null) || nullable.GetHashCode(null!) != 0 || nullable.GetHashCode(x) != x) return -13;
        object same = new Other();
        if (!generic.Equals(same, same) || generic.Equals(null, same)) return -14;
        var expected = WrongType(custom, x, (long)x);
        if (expected.Length == 0 || WrongType(generic, x, (long)x) != expected) return -15;
        try { generic.GetHashCode(same); return -16; }
        catch (ArgumentException ex) { if (ex.Message != expected || ex.ParamName != null) return -17; }
        ObjectComparer user = custom;
        if (!user.Equals(x, x + 1) || user.GetHashCode(x) != x + 10) return -18;
        ObjectComparer items = EqualityComparer<Item>.Default;
        if (items.GetHashCode(new Item(x)) != x + 20 || !items.Equals(new Item(x), new Item(x + 1))) return -19;
        ObjectComparer strings = ordinal;
        if (!strings.Equals("x", "X") || strings.GetHashCode("x") != strings.GetHashCode("X") ||
            !strings.Equals(same, x) || strings.GetHashCode(same) != 37) return -20;
        if (!ordinal.Equals((object)"x", "X") || ordinal.GetHashCode((object)"X") != ordinal.GetHashCode("x")) return -21;
        try { strings.GetHashCode(null!); return -22; }
        catch (ArgumentNullException ex) { if (ex.ParamName != "obj") return -23; }
        ObjectComparer other = new Explicit();
        return other.Equals(null, x) && other.GetHashCode(x) == 42 ? x + 79 : -24;
    }
}
