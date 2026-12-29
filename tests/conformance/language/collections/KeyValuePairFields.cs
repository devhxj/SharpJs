using System;
using System.Collections.Generic;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    private static int trace;
    private struct Cell(int n) : IEquatable<Cell>
    {
        public int N = n;
        public bool Equals(Cell b) { trace = trace * 10 + 1; return N % 10 == b.N % 10; }
        public override bool Equals(object o) { trace = trace * 10 + 2; return o is Cell b && N == b.N; }
        public override int GetHashCode() { trace = trace * 10 + 3; return N++ % 10; }
        public override string ToString() { N++; return "c"; }
    }

    public static int Run(int x)
    {
        var a = new KeyValuePair<Cell, Cell>(new(1), new(x));
        var b = new KeyValuePair<Cell, Cell>(new(1), new(x));
        var different = new KeyValuePair<Cell, Cell>(new(11), new(x));
        trace = 0;
        if (!a.Equals(b) || a.Equals(different) || trace != 222) return -10;
        trace = 0;
        if (!EqualityComparer<KeyValuePair<Cell, Cell>>.Default.Equals(a, b) || trace != 22) return -11;
        trace = 0;
        if (a.GetHashCode() != b.GetHashCode() || trace != 33 || a.Key.N != 1 || b.Key.N != 1) return -12;
        object box = a;
        trace = 0;
        if (!box.Equals(b) || box.Equals(new KeyValuePair<int, Cell>(1, new(x))) || trace != 22) return -13;
        if (a.ToString() != "[c, c]" || box.ToString() != "[c, c]" || a.Key.N != 1 || a.Value.N != x) return -14;
        if (new KeyValuePair<char, string>('k', null).ToString() != "[k, ]") return -15;
        var entries = new HashSet<KeyValuePair<Cell, Cell>> { a, different };
        if (!entries.Contains(b) || entries.Count != 2) return -16;
        trace = 0;
        _ = new KeyValuePair<int?, Cell>(null, new(x)).GetHashCode();
        if (trace != 0) return -17;
        _ = new KeyValuePair<string, Cell>(null, new(x)).GetHashCode();
        if (trace != 3) return -18;
        var nested = new HashSet<KeyValuePair<decimal?, (int, bool?)>> { new(1.00m, (x, true)) };
        if (!nested.Contains(new(1m, (x, true))) || nested.Contains(new(1m, (x, null)))) return -19;
        return x + 96;
    }
}
