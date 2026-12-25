using System;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    public static int Run(int x)
    {
        object first = (Func<Func<string>>)(() => () => "abc");
        object second = (Action<object[]>)(_ => { });
        object third = (Func<int>)(() => x);
        return (first is Func<Func<object>> ? 1 : 0) + (second is Action<string[]> ? 2 : 0)
            + (third is Func<object> ? 4 : 0) + (second is Action<int[]> ? 8 : 0);
    }
}
