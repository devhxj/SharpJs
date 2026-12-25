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
        log = 0;
        try
        {
            Throw();
        }
        catch (Exception)when (Record())
        {
            log = log * 10 + 3;
        }

        return log;
    }

    static int log;
    static bool Record()
    {
        log = log * 10 + 1;
        return true;
    }

    static void Throw()
    {
        try
        {
            throw new Exception();
        }
        finally
        {
            log = log * 10 + 2;
        }
    }
}
