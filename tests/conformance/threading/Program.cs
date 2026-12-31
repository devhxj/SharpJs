// CoreCLR 各线程共享静态字段。生成的 JS 从每个 Worker 的宿主取得同一数据区。
Storage.Local = new int[1024];
Storage.Gate = new object();
if (Probe.IsBrowser()) throw new InvalidOperationException("Unexpected browser host on CoreCLR");
int value = Probe.Run();
if (value != 12_000) throw new InvalidOperationException($"CoreCLR threading probe failed ({value})");
if (await Entry.Run(7) != 1007) throw new InvalidOperationException("CoreCLR dispatcher probe failed");
File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "reference.txt"), value.ToString());
Console.WriteLine($"CoreCLR threads={value}");

internal static class Storage
{
    internal static int[]? Local;
    internal static object? Gate;
    internal static int[] Words => Local ?? SharpJs.Web.ThreadingRuntime.Current!.Words;
    internal static object Monitor => Gate ?? SharpJs.Web.ThreadingRuntime.Current!.Monitor(9);
}
