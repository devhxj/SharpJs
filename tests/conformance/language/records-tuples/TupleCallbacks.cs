using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int trace;

    private struct Stamp(int n) : IEquatable<Stamp>
    {
        public int N = n;

        public bool Equals(Stamp other)
        {
            trace++;
            return N++ == other.N;
        }

        public override int GetHashCode()
        {
            trace = trace * 10 + N;
            return N++;
        }

        public override string ToString()
        {
            trace++;
            return (++N).ToString();
        }
    }

    private struct Key(int value) : IEquatable<Key>
    {
        public int Number = value;
        public override bool Equals(object? obj) => throw new InvalidOperationException();
        public bool Equals(Key other)
        {
            trace += 10;
            return Number == other.Number && Number != 0;
        }
        public override int GetHashCode()
        {
            trace++;
            return Number;
        }
        public override string ToString()
        {
            trace += 100;
            return "key";
        }
    }

    private static bool Boxed(object a, object b)
    {
        trace = 0;
        _ = a.GetHashCode();
        if (!a.Equals(b) || a.ToString() != "(key, 1)" || trace != 111) return false;
        var comparer = EqualityComparer<object>.Default;
        _ = comparer.GetHashCode(a);
        if (!comparer.Equals(a, b) || trace != 122) return false;
        object same = (new Key(0), 1);
        return !same.Equals(same) && trace == 132;
    }

    private static bool LongTuple()
    {
        var ten = (new Stamp(1), new Stamp(2), new Stamp(3), new Stamp(4), new Stamp(5),
            new Stamp(6), new Stamp(7), new Stamp(8), new Stamp(9), new Stamp(0));
        trace = 0;
        _ = ten.GetHashCode();
        // 先求 Rest 的散列，再处理本层参与散列的分量。前两项连回调都不会发生。
        if (trace != 89034567 || ten.Item1.N != 1 || ten.Item2.N != 2 || ten.Item3.N != 4 || ten.Item8.N != 9)
            return false;
        var sixteen = (1, 2, 3, 4, 5, 6, 7, new Stamp(8), new Stamp(9), new Stamp(0),
            new Stamp(1), new Stamp(2), new Stamp(3), new Stamp(4), new Stamp(5), new Stamp(6));
        trace = 0;
        _ = sixteen.GetHashCode();
        return trace == 56901234 && sixteen.Item8.N == 8 && sixteen.Item9.N == 10;
    }

    public static int Run(int x)
    {
        if (!LongTuple()) return -10;
        var pair = (First: new Stamp(2), Second: (Stamp?)new Stamp(3));
        trace = 0;
        if (!pair.Equals(pair) || trace != 2 || pair.First.N != 2 || pair.Second.Value.N != 3) return -11;
        trace = 0;
        _ = pair.GetHashCode();
        if (trace != 23 || pair.First.N != 3 || pair.Second.Value.N != 3) return -12;
        trace = 0;
        if (pair.ToString() != "(4, 4)" || trace != 2 || pair.First.N != 4 || pair.Second.Value.N != 3) return -13;
        var a = (1m, (decimal?)2.100m, true);
        var b = (1.0m, (decimal?)2.1m, x != int.MaxValue);
        if (!a.Equals(b) || !a.Equals((object)b) || !((object)b).Equals(a) || a.GetHashCode() != b.GetHashCode()) return -14;
        if (!Boxed((new Key(2), 1), (new Key(2), 1))) return -15;
        return x + 41;
    }
}
