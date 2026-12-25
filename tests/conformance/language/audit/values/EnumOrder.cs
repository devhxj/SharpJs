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
        return ((Bits)3).ToString() == "A, B" ? 1 : 0;
    }

    [Flags]
    enum Bits
    {
        B = 2,
        A = 1
    }
}
