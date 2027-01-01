/// <summary>跨 ESM 验证同一字段的直接读取、写入、静态初始化及 Interlocked 取址。</summary>
[SharpJs.Web.Chunk("static-peer.js")]
public static class StaticPeer
{
    private struct Counter { internal int Value; }
    private static Counter _counter;

    public static int Total = 1;
    public static uint Mask = uint.MaxValue;
    public static ulong Wide = ulong.MaxValue;
    public static ulong ReadWide() => Volatile.Read(ref Wide);
    public static int Read() => Total;
    public static int Bump() => ++Total;
    public static int BumpValue() => Interlocked.Increment(ref _counter.Value);
    public static uint ReadMask() => Volatile.Read(ref Mask);
    public static uint ExchangeMask() => Interlocked.Exchange(ref Mask, uint.MaxValue);
    public static uint IncrementMask() => Interlocked.Increment(ref Mask);
}
