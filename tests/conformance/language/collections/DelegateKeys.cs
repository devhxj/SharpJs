using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private delegate int Other(int x);

    private sealed class Target
    {
        public int Invoke(int x) => throw new InvalidOperationException();
        public override int GetHashCode() => throw new InvalidOperationException();
        public override bool Equals(object? other) => throw new InvalidOperationException();
    }

    public static int Run(int x)
    {
        var target = new Target();
        Func<int, int> a = target.Invoke, b = target.Invoke, c = new Target().Invoke;
        Other other = target.Invoke;
        var comparer = EqualityComparer<Func<int, int>>.Default;
        if (ReferenceEquals(a, b) || a != b || a == c || a.Equals(other) || !a.Equals(b)) return -10;
        if (!comparer.Equals(a, b) || comparer.GetHashCode(a) != comparer.GetHashCode(b)) return -11;
        object u = a + c, v = b + c;
        if (!u.Equals(v) || u.GetHashCode() != v.GetHashCode() || u.Equals(c + a)) return -12;
        if (!ReferenceEquals(a, (a + c) - c)) return -13;

        var map = new Dictionary<Func<int, int>, int> { [a] = x, [a + c] = 2 };
        if (!map.TryGetValue(b, out var value) || value != x || map[b + c] != 2 || map.ContainsKey(c + b)) return -14;
        var set = new HashSet<object?> { "first", a, c, 1, 1L, null };
        if (set.Add(b) || !set.Remove(b) || set.Contains(a) || !set.Contains(c)) return -15;
        if (!set.Remove(1) || !set.Remove(null) || !set.Contains(1L) || !set.Contains("first") || set.Count != 3) return -16;

        // 委托闭包保留装箱目标，使用引用身份时不得将箱拆成 JS 数字。
        object boxed = x;
        Func<string> text = boxed.ToString!, same = boxed.ToString!;
        if (text != same || text.GetHashCode() != same.GetHashCode()) return -17;
        return x + 23;
    }
}
