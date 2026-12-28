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

        public bool Equals(Stamp other) => (N & 1) == (other.N & 1);

        public override bool Equals(object? obj)
        {
            trace = trace * 10 + N;
            return obj is Stamp other && ++N == other.N;
        }

        public override int GetHashCode()
        {
            trace = trace * 10 + N;
            return N++;
        }
    }

    private sealed class Tag(int n)
    {
        public override bool Equals(object? obj)
        {
            trace = trace * 10 + n;
            return obj == null;
        }

        public override int GetHashCode()
        {
            trace = trace * 10 + n;
            return n;
        }
    }

    // 特意让声明顺序和名称排序不同，字段回调必须遵循声明顺序。
    private struct Row(Tag? tag, Stamp item, Tag? tail)
    {
        public Tag? Z = tag;
        public Stamp Middle = item;
        public Tag? A = tail;
    }

    private struct Optional(Stamp? item, Tag tag)
    {
        public Stamp? Item = item;
        public Tag Tag = tag;
    }

    private struct Data(decimal? n, bool? flag)
    {
        public decimal? N = n;
        public bool? Flag = flag;
    }

    public static int Run(int x)
    {
        var tag = new Tag(1);
        var row = new Row(tag, new Stamp(2), new Tag(3));
        var other = new Row(null, new Stamp(3), null);
        trace = 0;
        if (!row.Equals(other) || trace != 123 || row.Middle.N != 2) return -10;
        trace = 0;
        if (other.Equals(row) || trace != 0 || row.Equals(row) || trace != 1) return -11;
        if (EqualityComparer<Tag>.Default.Equals(tag, null) || trace != 1) return -12;
        if (!EqualityComparer<Stamp>.Default.Equals(row.Middle, new Stamp(4)) || trace != 1) return -13;
        trace = 0;
        _ = row.GetHashCode();
        _ = other.GetHashCode();
        _ = ((object)other).GetHashCode();
        if (trace != 133 || other.Middle.N != 3) return -14;
        trace = 0;
        _ = new Optional(null, tag).GetHashCode();
        _ = new Optional(new Stamp(4), tag).GetHashCode();
        if (trace != 4) return -15;
        if (!new Data(1m, true).Equals(new Data(1.00m, x != int.MaxValue))) return -16;
        object boxed = row;
        trace = 0;
        // 调用同一个箱的实例 Equals 也要访问字段，静态 object.Equals 才可以按身份返回。
        if (boxed.Equals(boxed) || trace != 1 || !object.Equals(boxed, boxed) || trace != 1) return -17;
        return x + 34;
    }
}
