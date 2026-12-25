[SharpJs.Web.ESModule("probe.js")]
public static class Entry
{
    private static int calls;
    private static int Next(int x) => x + ++calls;
    private static int Combine(int a, int b, int c, int d) => a * 1000 + b * 100 + c * 10 + d;

    public static int Run(int x)
    {
        calls = 0;
        int a = x;
        int b = x;
        int result = Combine(a, b = Next(b), a = Next(a), a + b);
        return result * 10 + calls;
    }
}
