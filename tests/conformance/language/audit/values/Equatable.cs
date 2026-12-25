using System;
using System.Numerics;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        return EqualityComparer<Key>.Default.Equals(new Key(x), new Key(x + 2)) ? 1 : 0;
    }

    readonly struct Key(int n) : IEquatable<Key>
    {
        public readonly int N = n;
        public bool Equals(Key other) => (N & 1) == (other.N & 1);
    }
}
