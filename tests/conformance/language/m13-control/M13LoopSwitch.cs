using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        int n = 0;
        for (int i = 0; i < 4; ++i)
        {
            int j = 0;
            do
            {
                try
                {
                    switch ((x + i + j++) & 3)
                    {
                        case 0: continue;
                        case 1: n += j; goto case 2;
                        case 2: n *= 2; break;
                        default: n -= i; break;
                    }
                }
                finally
                {
                    ++n;
                }
            } while (j < 3);
        }
        return n;
    }
}
