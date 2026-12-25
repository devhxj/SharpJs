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
        object o = x > 0 ? new C<int>() : new C<string>();
        return o is C<int> ? 37 : 19;
    }

    class C<T>
    {
    }
}
