using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int hashes, comparisons;

    private sealed class Key(int n) : IEquatable<Key>
    {
        private readonly int number = n;
        public bool Equals(Key? other)
        {
            comparisons++;
            if (number == 88) throw new ArgumentException();
            return other != null && number == other.number;
        }

        public override int GetHashCode()
        {
            hashes++;
            if (number == 99) throw new InvalidOperationException();
            return number % 2;
        }
    }

    private struct Mutable(int value)
    {
        public int Number = value;
        public override bool Equals(object? other) => other is Mutable key && key.Number == Number;
        public override int GetHashCode()
        {
            hashes++;
            return Number++;
        }
    }

    private static bool Dictionary(int x)
    {
        hashes = comparisons = 0;
        var map = new Dictionary<Key, int>();
        if (map.ContainsKey(new(3)) || hashes != 0) return false;
        map.Add(new(1), x);
        map.Add(new(3), 10);
        map.Add(new(5), 11);
        map.Add(new(2), 20);
        if (!map.TryGetValue(new(1), out var result) || result != x || hashes != 5 || comparisons != 6) return false;
        try { map.Add(new(3), 12); return false; }
        catch (ArgumentException) { }
        if (!map.Remove(new(3)) || map.ContainsKey(new(3)) || map[new(1)] != x || map[new(5)] != 11) return false;
        map[new(7)] = 12;
        if (map.Count != 4 || map[new(7)] != 12 || map[new(2)] != 20) return false;
        try { map[new(99)] = 1; return false; }
        catch (InvalidOperationException) { }
        map.Add(new(88), 14);
        try { map.Remove(new(2)); return false; }
        catch (ArgumentException) { }
        if (map.Count != 5) return false;
        map.Clear();
        hashes = 0;
        if (map.ContainsKey(new(1)) || hashes != 1) return false;
        map[new(9)] = 29;
        return map.Count == 1 && map[new(9)] == 29;
    }

    public static int Run(int x)
    {
        if (!Dictionary(x)) return -10;
        hashes = comparisons = 0;
        var set = new HashSet<Key?>();
        if (set.Contains(new(1)) || hashes != 0) return -11;
        set.Add(new(1));
        set.Add(new(3));
        set.Add(new(5));
        if (set.Add(new(1)) || hashes != 4 || comparisons != 6) return -12;
        if (!set.Remove(new(3)) || set.Contains(new(3)) || !set.Contains(new(1)) || !set.Contains(new(5))) return -13;
        if (!set.Add(new(7)) || !set.Add(null) || set.Add(null) || !set.Remove(null)) return -14;
        set.Clear();
        if (!set.Add(new(2)) || set.Count != 1) return -15;
        object key = new Mutable(1);
        hashes = 0;
        var boxed = new Dictionary<object, int> { [key] = x };
        // 装箱对象的用户散列方法修改同一个箱。第二次查找进入不同的桶。
        if (boxed.ContainsKey(key) || hashes != 2 || ((Mutable)key).Number != 3) return -16;
        return x + 56;
    }
}
