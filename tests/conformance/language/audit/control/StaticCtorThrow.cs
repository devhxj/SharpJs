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
        try
        {
            return Bad.A;
        }
        catch (TypeInitializationException)
        {
            return 1;
        }
        catch (Exception)
        {
            return 2;
        }
    }

    class Bad
    {
        public static int A;
        static Bad()
        {
            A = 1;
            throw new Exception();
        }
    }
}
