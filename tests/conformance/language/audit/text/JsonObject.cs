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
        return System.Text.Json.JsonSerializer.Serialize(new P { N = x }) == $"{{\"N\":{x}}}" ? 1 : 0;
    }

    class P
    {
        public int N { get; set; }
    }
}
