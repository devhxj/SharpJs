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
            int[] a = new int[x];
            return a.Length;
        }
        catch (OverflowException)
        {
            return 7;
        }
    }
}
