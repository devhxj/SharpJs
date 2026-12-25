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
        int n = 0;
        for (int i = 0; i < 4; i++)
        {
            try
            {
                switch (i + x)
                {
                    case 0:
                        continue;
                    case 2:
                        n += 2;
                        break;
                    default:
                        n += 4;
                        break;
                }
            }
            finally
            {
                n += 1;
            }
        }

        return n;
    }
}
