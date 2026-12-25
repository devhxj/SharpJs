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
        var c = new C();
        int i = 0;
        c.A += v => i += v;
        c.Fire(x);
        return i;
    }

    class C
    {
        public event Action<int> A;
        public void Fire(int x) => A?.Invoke(x);
    }
}
