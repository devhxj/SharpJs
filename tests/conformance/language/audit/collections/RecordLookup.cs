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
        var d = new Dictionary<Key, int>();
        d[new Key(x)] = 7;
        return d.TryGetValue(new Key(x), out var n) ? n : -1;
    }

    record struct Key(int N);
}
