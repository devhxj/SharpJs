/// <summary>跨 ESM 验证同一字段的直接读取、写入、静态初始化及 Interlocked 取址。</summary>
[SharpJs.Web.Chunk("static-peer.js")]
public static class StaticPeer
{
    private struct Counter { internal int Value; }
    private static Counter _counter;

    public static int Total = 1;
    public static int Read() => Total;
    public static int Bump() => ++Total;
    public static int BumpValue() => Interlocked.Increment(ref _counter.Value);
}
