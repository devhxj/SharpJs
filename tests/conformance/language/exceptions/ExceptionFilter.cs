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
        try
        {
            if (x < 0)
                throw new Exception();
            return x;
        }
        catch (Exception)when (x == -1)
        {
            return 7;
        }
    }
}
