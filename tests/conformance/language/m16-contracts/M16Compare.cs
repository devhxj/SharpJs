using System.Numerics;

[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int Compare<T>(T a, T b) where T : INumber<T> =>
        (a == b ? 1 : 0) + (a != b ? 2 : 0) + (a < b ? 4 : 0) +
        (a <= b ? 8 : 0) + (a > b ? 16 : 0) + (a >= b ? 32 : 0);

    public static int Run(int x) =>
        Compare(x, 0) * 10000 + Compare((uint)x, 1u) * 100 + Compare((ulong)x, 255ul);
}
