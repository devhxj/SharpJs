using System;
using System.Collections.Generic;
using System.Linq;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int trace;

    private class Parent(int n) : IEquatable<Parent>
    {
        public readonly int Number = n;

        public bool Equals(Parent? other)
        {
            trace++;
            return other != null && (Number & 1) == (other.Number & 1);
        }

        public override bool Equals(object? other)
        {
            trace += 10;
            return other is Parent p && p.Number == Number;
        }

        public override int GetHashCode() => Number & 1;
    }

    private sealed class Child(int n) : Parent(n), IEquatable<Child>
    {
        public bool Equals(Child? other)
        {
            trace += 100;
            return other != null && other.Number == Number;
        }
    }

    public static int Run(int x)
    {
        Parent[] array = [new Child(x)];
        Parent match = new Child(x + 2);
        var list = new List<Parent> { array[0] };
        ICollection<Parent> collection = array;
        IList<Parent> items = array;
        trace = 0;
        // 引用数组经 ICollection<T> 走对象槽，List<T> 走声明的 IEquatable<T>。
        if (collection.Contains(match) || items.IndexOf(match) >= 0 || Enumerable.Contains(array, match) || trace != 30) return -10;
        if (!collection.Contains(new Child(x)) || !Enumerable.Contains(array, array[0]) || trace != 50) return -11;
        if (!list.Contains(match) || !Enumerable.Contains(list, match) || trace != 52) return -12;
        if (EqualityComparer<Child>.Default.Equals((Child)array[0], (Child)match) || trace != 152) return -13;
        // C# 15 对数组的扩展语法选择 MemoryExtensions.Contains，Span 仍走强类型比较器。
        if (!array.Contains(match) || trace != 153) return -16;
        if (!Enumerable.Contains(array, match, null) || trace != 154) return -18;
        Parent?[] sparse = [array[0], null];
        if (((IList<Parent?>)sparse).IndexOf(null) != 1 || !((ICollection<Parent?>)sparse).Contains(null) ||
            !Enumerable.Contains(sparse, null) || trace != 154) return -17;

        var decimals = new List<decimal?> { 1.00m, 2m, null };
        var map = new Dictionary<decimal, int> { { 1.0m, x } };
        var set = new HashSet<decimal?> { 1.00m, 2m, null };
        if (!decimals.Contains(1m) || !decimals.Contains(null) || !map.ContainsKey(1m)) return -14;
        if (!set.Contains(1m) || !set.Remove(null) || set.Add(2.00m)) return -15;
        return x + 28;
    }
}
