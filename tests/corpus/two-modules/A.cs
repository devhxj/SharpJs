using SharpJs.Web;

/// <summary>M1 跨模块写降级的输入，对应 GOAL 附录 B：跨模块调用，以及对另一模块静态字段的写。</summary>
[Chunk("a.js")]
public static class A
{
    public static void Bump() => B.Counter++;
    public static int WriteShadowed(int x)
    {
        B.s0 = x;
        return B.DivideInt32(6);
    }
    public static int Twice(int value) => value * 2;

    private static int Scale(int value) => value + 2;
    private static int Scale(int value, int factor) => value * factor;

    public static int ViaOverloads(int value)
    {
        System.Func<int, int> increment = Scale;
        return Scale(increment(value), 3);
    }

    public static int Shadow(int s0, int l0, int Math, int DivideInt32, int Twice)
        => A.Twice(s0 * l0 + Math) / DivideInt32 + Twice;

    public static int Peek() => B.Peek() + 10;

    // Deliberately shadow the default import alias for "./b.js\0Peek".
    public static int WithAliasParameter(int _e1879b65cc678e9b) => B.Peek() + _e1879b65cc678e9b;

    public static int ViaDelegate(int Peek)
    {
        var read = new System.Func<int>(B.Peek);
        return read() + Peek;
    }

    public static int AddByRef(int v)
    {
        Add(ref v, in B.Step);
        Add(ref B.Total, in v);
        return v;
    }

    private static void Add(ref int target, in int delta) => target += delta;

    public static int FilterAcrossModules(bool accept)
    {
        B.Trace = 0;
        try
        {
            B.ThrowAndCleanUp();
        }
        catch (System.ArgumentException) when (B.RecordFilter(accept))
        {
            B.Trace = B.Trace * 10 + 3;
        }
        catch (System.Exception)
        {
            B.Trace = B.Trace * 10 + 4;
        }
        return B.Trace;
    }

    public static int AdjustAccount(int delta)
    {
        Add(ref B.Account, in delta);
        return B.Snapshot;
    }

    public static int ReadThroughDelegate(int value)
    {
        var read = new System.Func<int, int>(B.Read);
        return read(value);
    }

    public static int ViaGeneric(int value) => B.Identity(value);
    public static string ViaGenericDelegate(string value)
    {
        var echo = new System.Func<string, string>(B.Echo<string>);
        return echo(value);
    }

    public static string? CachePeer(string? value, bool reset)
    {
        if (reset) B.Cached = null;
        return B.Cached ??= value;
    }

    public static long Price(int amount) => B.Apply((a, b) => a + b, B.Quote(amount), B.Opening) + B.Quote((long)amount);
}
