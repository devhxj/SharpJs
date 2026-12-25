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
        return ((Bits)0x80000000u).ToString() == "High" ? 1 : 0;
    }

    enum Bits : uint
    {
        High = 0x80000000u
    }
}
