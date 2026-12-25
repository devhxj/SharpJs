using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        ReadOnlySpan<byte> b = "abc"u8;
        return b[x > 0 ? 1 : 2];
    }
}
