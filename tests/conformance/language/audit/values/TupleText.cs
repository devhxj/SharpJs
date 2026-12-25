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
        var t = (x > 0, 'A');
        return t.ToString() == (x > 0 ? "(True, A)" : "(False, A)") ? 1 : 0;
    }
}
