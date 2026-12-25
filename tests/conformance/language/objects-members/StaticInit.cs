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
        return C.Value + x;
    }

    class C
    {
        public static int Value;
        static C()
        {
            Value = 17;
        }
    }
}
