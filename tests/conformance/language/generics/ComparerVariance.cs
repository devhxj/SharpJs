using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed class Item(int id) : IEquatable<Item>
    {
        public int Id = id;
        public bool Equals(Item? other) => other != null;
        public override bool Equals(object? other) => other is Item item && Id == item.Id;
        public override int GetHashCode() => 0;
    }

    private class Wide : IEqualityComparer<object>
    {
        bool IEqualityComparer<object>.Equals(object? a, object? b) => true;
        int IEqualityComparer<object>.GetHashCode(object value) => 42;
    }

    private sealed class Both : Wide, IEqualityComparer<string>
    {
        bool IEqualityComparer<string>.Equals(string? a, string? b) => false;
        int IEqualityComparer<string>.GetHashCode(string value) => 7;
    }

    private static int ViaStrings(IEqualityComparer<string> comparer) =>
        (comparer.Equals("a", "b") ? 100 : 0) + comparer.GetHashCode("c");

    private static bool Tests(object comparer) =>
        comparer is IEqualityComparer<string> && comparer is IEqualityComparer<Item> &&
        comparer is not IEqualityComparer<int> && comparer is not IEqualityComparer<int?>;

    public static int Run(int x)
    {
        var wide = new Wide();
        if (!Tests(wide) || !Tests(EqualityComparer<object>.Default)) return -10;
        if (ViaStrings(wide) != 142 || ViaStrings(new Both()) != 7) return -11;
        IEqualityComparer<Item> objects = EqualityComparer<object>.Default;
        var a = new Item(1);
        var b = new Item(2);
        if (objects.Equals(a, b) || !EqualityComparer<Item>.Default.Equals(a, b)) return -12;
        var set = new HashSet<Item>(objects) { a };
        if (set.Contains(b) || !set.Contains(new Item(1))) return -13;
        var map = new Dictionary<string, int>(wide) { ["a"] = x };
        return map["b"] == x ? x + 61 : -14;
    }
}
