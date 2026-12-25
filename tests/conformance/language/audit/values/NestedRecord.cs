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
        return new Outer(new Item(x)) == new Outer(new Item(x)) ? 1 : 0;
    }

    record Item(int X);
    record Outer(Item I);
}
