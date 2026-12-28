using System;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private sealed record Row(int X);

    private class Parent(int n) : IEquatable<Parent>
    {
        public readonly int Number = n;
        public bool Equals(Parent? other) => other != null && (Number & 1) == (other.Number & 1);
        public override bool Equals(object? other) => other is Parent p && p.Number == Number;
        public override int GetHashCode() => Number & 1;
    }

    private sealed class Child(int n) : Parent(n), IEquatable<Child>
    {
        public bool Equals(Child? other) => other != null && Number == other.Number;
    }

    public static int Run(int x)
    {
        object?[] mixed = [new Row(x), new Row(x + 1), new Row(x), null, x, (long)x, x, null];
        if (mixed.Distinct().Count() != 5 || mixed.GroupBy(k => k).Count() != 5) return -10;
        Parent[] rows = [new Child(2), new Child(4), new Child(6), new Child(3)];
        var unique = rows.Distinct();
        if (unique.Count() != 2 || rows.GroupBy(k => k).Count() != 2 || unique.Count() != 2) return -11;
        try { _ = rows.ToDictionary(k => k, k => k.Number); return -12; }
        catch (ArgumentException) { }
        return x + 21;
    }
}
