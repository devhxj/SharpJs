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
        object[] a = new string[1];
        try
        {
            a[0] = new C();
            return -3;
        }
        catch (ArrayTypeMismatchException)
        {
            return 1;
        }
    }

    class C
    {
    }
}
