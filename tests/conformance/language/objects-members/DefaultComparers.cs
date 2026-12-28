using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private class Parent(int x) : IEquatable<Parent>
    {
        public readonly int Number = x;
        public bool Equals(Parent? other) => other != null && (Number & 1) == (other.Number & 1);
        public override bool Equals(object? obj) => obj is Parent other && Number == other.Number;
        public override int GetHashCode() => 91;
    }

    private sealed class Child(int x) : Parent(x)
    {
        public override int GetHashCode() => 93;
    }

    private readonly struct Key(int x) : IEquatable<Key>
    {
        private readonly int number = x;
        public bool Equals(Key other) => (number & 1) == (other.number & 1);
        public override bool Equals(object? obj) => obj is Key other && number == other.number;
        public override int GetHashCode() => 79;
        public override string ToString() => throw new Exception();
    }

    private static bool Same<T>(T left, T right) => EqualityComparer<T>.Default.Equals(left, right);
    private static int Hash<T>(T value) => EqualityComparer<T>.Default.GetHashCode(value!);

    public static int Run(int x)
    {
        Parent a = new Parent(x), b = new Child(x + 2), c = new Child(x);
        if (!Same(a, b) || Same<object>(a, b) || !Same<object>(a, c)) return -10;
        if (!Same(b, c) || Same((Child)b, (Child)c)) return -11;
        if (Hash(a) != 91 || Hash(b) != 93 || Hash<object>(b) != 93) return -12;
        var first = new Key(x);
        var second = new Key(x + 2);
        if (!Same(first, second) || !Same<Key?>(first, second) || Same<object>(first, second)) return -13;
        if (!Same<object>(first, new Key(x)) || Same<Key?>(first, null)) return -14;
        if (Hash(first) != 79 || Hash<Key?>(first) != 79 || Hash<object>(first) != 79) return -15;
        if (Hash<object>(x) != x || Same<object>(x, (long)x)) return -16;
        return Hash(b) + x;
    }
}
