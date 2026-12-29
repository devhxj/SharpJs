using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SharpJs.Web;

[Chunk("probe.js")]
public static class Entry
{
    public static IEnumerable<string> Run(int x)
    {
        yield return "hello";
        yield return "x";
    }
}
