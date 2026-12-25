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
        return Same<int>(x, 3) ? 1 : 0;
    }

    static bool Same<T>(T a, T b)
        where T : IEquatable<T> => a.Equals(b);
}
