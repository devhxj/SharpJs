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
        Cache<int>.N = x;
        Cache<string>.N = 42;
        return Cache<int>.N;
    }

    class Cache<T>
    {
        public static int N;
    }
}
