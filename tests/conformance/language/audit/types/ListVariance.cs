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
        object a = new List<string>
        {
            "X"
        };
        return (a is IEnumerable<object> ? 1 : 0) + (a is IReadOnlyList<object> ? 2 : 0) + (a is IList<object> ? 4 : 0);
    }
}
