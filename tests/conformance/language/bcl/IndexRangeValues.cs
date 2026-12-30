using System;
using System.Collections.Generic;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        int n = x & 255;
        Index a = ^n;
        Index b = new Index(n, true);
        Range r = n..a;
        Range s = new Range(n, b);
        var keys = new Dictionary<Index, int> { [a] = 10, [n] = 20 };
        var set = new HashSet<Range> { r, s, 0..0, .. };
        if (!a.Equals(b) || !r.Equals(s) || !a.Equals((object)b) || !r.Equals((object)s)) return -1;
        if (a.Equals((object)~n) || r.Equals((object)1L) || !((object)r).Equals(s)) return -2;
        if (s.GetHashCode() != r.GetHashCode() || a.GetHashCode() != ~n) return -3;
        if (a.ToString() != ((object)b).ToString() || r.ToString() != ((object)s).ToString()) return -4;
        return keys[b] * 100 + keys[n] * 10 + set.Count;
    }
}
