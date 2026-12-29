using System;
using System.Numerics;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        unsafe
        {
            int[] a =
            {
                x
            };
            fixed (int* p = a)
            {
                byte* b = (byte*)p;
                b[1] = 1;
            }

            return a[0];
        }
    }
}
