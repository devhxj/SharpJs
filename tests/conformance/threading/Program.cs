// CoreCLR 各线程共享静态字段。生成的 JS 从每个 Worker 的宿主取得同一数据区。
Storage.Local = new int[1024];
Storage.Gate = new object();
if (Probe.IsBrowser()) throw new InvalidOperationException("Unexpected browser host on CoreCLR");
int value = Probe.Run();
if (value != 12_000) throw new InvalidOperationException($"CoreCLR threading probe failed ({value})");
if (await Entry.Run(7) != 1007) throw new InvalidOperationException("CoreCLR dispatcher probe failed");
var shared = SharedProbe.Share();
var pool = SharedProbe.Pool();
if (SharedProbe.RecursivePool() != 42) throw new InvalidOperationException("CoreCLR nested ThreadPool probe failed");
if (shared != 3043 || pool != 357) throw new InvalidOperationException($"CoreCLR shared={shared}, pool={pool}");
var statics = StaticProbe.Run();
if (EventProbe.Run() != 29) throw new InvalidOperationException("CoreCLR event probe failed");
if (statics != 1002) throw new InvalidOperationException($"CoreCLR static fields={statics}");
if (!StaticProbe.UpdateMask() || StaticPeer.ExchangeMask() != 0x8000_0000u ||
    StaticPeer.ReadMask() != uint.MaxValue || StaticPeer.IncrementMask() != 0u)
    throw new InvalidOperationException("CoreCLR atomic exports failed");
var local = AtomicProbe.Local();
var wide = AtomicProbe.Run();
if (local != (1L << 54) + 2 || wide != (1L << 54) + 2000)
    throw new InvalidOperationException($"CoreCLR atomic local={local}, shared={wide}");
var reference = $"{value},{shared},{pool},{statics},{local},{wide}";
File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "reference.txt"), reference);
Console.WriteLine($"CoreCLR threads,shared,pool,statics,local,wide={reference}");

internal static class Storage
{
    internal static int[]? Local;
    internal static object? Gate;
    internal static int[] Words => Local ?? SharpJs.Web.ThreadingRuntime.Current!.Words;
    internal static object Monitor => Gate ?? SharpJs.Web.ThreadingRuntime.Current!.Monitor(9);
}
