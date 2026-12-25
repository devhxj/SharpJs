using System;
using System.Collections.Generic;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private readonly struct Key(int value) : IEquatable<Key>
    {
        private readonly int number = value;
        public bool Equals(Key other) => number == other.number;
        bool IEquatable<Key>.Equals(Key other) => (number & 1) == (other.number & 1);
    }

    public static int Run(int x)
    {
        var a = new Key(x);
        var b = new Key(x + 2);
        return (a.Equals(b) ? 1 : 0) + (EqualityComparer<Key>.Default.Equals(a, b) ? 2 : 0);
    }
}
