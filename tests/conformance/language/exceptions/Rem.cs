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
            return int.MinValue % x;
        }
        catch (OverflowException)
        {
            return 17;
        }
        catch (DivideByZeroException)
        {
            return 19;
        }
    }
}
