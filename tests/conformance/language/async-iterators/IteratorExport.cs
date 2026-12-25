using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[ESModule("probe.js")]
public static class Entry
{
    public static IEnumerable<int> Run(int x)
    {
        yield return x;
        yield return x + 1;
    }
}
