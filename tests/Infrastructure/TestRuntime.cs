using System.Runtime.InteropServices;

namespace SharpJs.Tests;

/// <summary>差分的一侧运行在当前 CoreCLR 上，因此另一侧必须读取这一版实现的 IL。只供测试和度量工具使用。</summary>
internal static class TestRuntime
{
    internal static string Directory { get; } = Path.TrimEndingDirectorySeparator(RuntimeEnvironment.GetRuntimeDirectory());

    internal static string[] SearchDirectories(string assemblyPath) =>
        [Path.GetDirectoryName(Path.GetFullPath(assemblyPath))!, Directory];
}
