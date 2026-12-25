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
        I a = new S
        {
            X = x
        };
        a.Inc();
        return ((S)a).X;
    }

    interface I
    {
        void Inc();
    }

    struct S : I
    {
        public int X;
        public void Inc() => X++;
    }
}
