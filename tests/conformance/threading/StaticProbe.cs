using System.Threading;

/// <summary>没有传给线程入口的对象也须按静态声明共享。不同泛型实例各有独立存储。</summary>
[SharpJs.Web.Chunk("statics.js")]
public static class StaticProbe
{
    private static readonly object Gate = new();
    private static int _inside;
    private static int _failures;
    private static int _initializations;
    private static int _faults;
    [ThreadStatic] private static int _local;

    public static int Touch() => ++Counts<int>.Value;

    // 公开字段保留 ES 模块的边界值。跨模块的原子地址必须按 CIL 槽位比较和返回旧值。
    public static bool UpdateMask()
    {
        if (Interlocked.CompareExchange(ref StaticPeer.Mask, 42u, uint.MaxValue) != uint.MaxValue ||
            StaticPeer.Mask != 42u) return false;
        Volatile.Write(ref StaticPeer.Mask, 0x8000_0000u);
        return Interlocked.CompareExchange(ref StaticPeer.Mask, 0u, 42u) == 0x8000_0000u &&
            StaticPeer.ReadMask() == 0x8000_0000u && Interlocked.Increment(ref StaticPeer.Wide) == 0 &&
            Interlocked.CompareExchange(ref StaticPeer.Wide, 0x7ff9_0000_ffff_ffffUL, 0UL) == 0 &&
            StaticPeer.ReadWide() == 0x7ff9_0000_ffff_ffffUL;
    }

    private static class Counts<T>
    {
        internal static int Value;

        static Counts()
        {
            Interlocked.Increment(ref _initializations);
            Value = 10;
        }
    }

    private static class Broken
    {
        static Broken()
        {
            Interlocked.Increment(ref _faults);
            throw new InvalidOperationException("failed initialization");
        }

        internal static int Read() => 0;
    }

    private static void Add()
    {
        if (_local != 0) Interlocked.Increment(ref _failures);
        _local = 9;
        try
        {
            _ = Broken.Read();
            Interlocked.Increment(ref _failures);
        }
        catch (TypeInitializationException) { }
        for (int i = 0; i < 500; i++)
        {
            Interlocked.Increment(ref Counts<int>.Value);
            Interlocked.Increment(ref StaticPeer.Total);
            lock (Gate) _inside++;
        }
    }

    public static int Run()
    {
        _local = 17;
        var one = new Thread(Add);
        var two = new Thread(Add);
        one.Start();
        two.Start();
        one.Join();
        two.Join();
        if (_local != 17 || _failures != 0 || _faults != 1) return -1;
        if (_inside != 1000 || Counts<int>.Value != 1010 || Counts<string>.Value != 10) return -2;
        if (StaticPeer.Total != 1001 || _initializations != 2) return -3;
        StaticPeer.Total++;
        return StaticPeer.Read();
    }
}
