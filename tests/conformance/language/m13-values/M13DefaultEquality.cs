using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    struct Inner { public int Number; }
    struct Pair { public Inner Child; public object Reference; }

    public static int Run(int x)
    {
        var shared = new object();
        var a = new Pair { Child = new Inner { Number = x }, Reference = shared };
        var b = new Pair { Child = new Inner { Number = 0 }, Reference = shared };
        int result = Nullable.Equals<Pair>(a, b) ? 1 : 0;
        b.Child.Number = x;
        result += Nullable.Equals<Pair>(a, b) ? 2 : 0;
        b.Reference = new object();
        return result + (Nullable.Equals<Pair>(a, b) ? 4 : 0);
    }
}
