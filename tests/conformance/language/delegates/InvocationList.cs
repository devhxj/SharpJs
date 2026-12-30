using System;

[SharpJs.Web.Chunk("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        int trace = 0;
        Action a = () => trace = 10 * trace + 1;
        Action b = () => trace = 10 * trace + 2;
        Action both = a + b + a;
        var snapshot = both.GetInvocationList();
        if (snapshot.Length != 3 || snapshot[1] != b || a.GetInvocationList()[0] != a) return -1;
        snapshot[0] = b;
        foreach (Action apply in both.GetInvocationList()) apply();
        both();
        return trace + x;
    }
}
