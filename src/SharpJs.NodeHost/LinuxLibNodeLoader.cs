using System.Runtime.InteropServices;

namespace SharpJs.NodeHost;

/// <summary>在 Linux 上从 .NET 选择的原生资产目录加载 LibNode，隔离宿主与 Node 的 OpenSSL 符号。</summary>
/// <remarks>两个库都保持到进程结束，后续运行时和原生插件仍需解析其符号。</remarks>
internal static class LinuxLibNodeLoader
{
    private const int Now = 0x2;
    private const int DeepBind = 0x8;
    private const int Global = 0x100;

    public static string Load()
    {
        var searchPaths = (string?)AppContext.GetData("NATIVE_DLL_SEARCH_DIRECTORIES") ?? string.Empty;
        var path = searchPaths.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(static directory => Path.Combine(directory, "libnode.so"))
            .FirstOrDefault(File.Exists)
            ?? throw new DllNotFoundException("Could not find the selected libnode.so in the .NET native asset paths.");

        // Addons need global napi_* symbols. Register system OpenSSL first for
        // .NET's TLS calls, and bind libnode's relocations to its bundled OpenSSL.
        Open("libssl.so.3", Now | Global);
        Open(path, Now | DeepBind | Global);
        return path;
    }

    private static void Open(string path, int flags)
    {
        if (DlOpen(path, flags) == 0)
            throw new DllNotFoundException($"Cannot load '{path}': {Marshal.PtrToStringUTF8(DlError())}");
    }

    [DllImport("libdl.so.2", EntryPoint = "dlopen")]
    private static extern nint DlOpen([MarshalAs(UnmanagedType.LPUTF8Str)] string path, int flags);

    [DllImport("libdl.so.2", EntryPoint = "dlerror")]
    private static extern nint DlError();
}
