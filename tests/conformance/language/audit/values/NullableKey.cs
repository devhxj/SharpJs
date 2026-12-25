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
        Key? a = new Key(x);
        Key? b = new Key(x);
        return Nullable.Equals(a, b) ? 1 : 0;
    }

    record struct Key(int Value);
}
