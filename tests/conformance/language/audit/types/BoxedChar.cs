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
        object a = (char)(65 + x);
        return a.ToString() == ((char)(65 + x)).ToString() ? 1 : 0;
    }
}
