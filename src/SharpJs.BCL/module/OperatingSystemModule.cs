using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>平台查询描述 SharpJs 编译目标。构建机 CoreLib 中的平台常量不能跨目标复用。</summary>
[Chunk("bcl/OperatingSystemModule.js")]
internal static class OperatingSystemModule
{
    /// <summary>平台常量求值和动态字符串查询必须使用同一目标名。</summary>
    internal const string PlatformName = "BROWSER";
    // Node 运行相同的浏览器目标产物。DOM 等具体能力另由宿主提供。
    [Jazor(Op.Inline, "bool System.OperatingSystem::IsBrowser()", "true",
        DifferentialCase = ThreadModule.Probe)]
    public static extern bool IsBrowser();

    // SharpJs 在构建时闭合并翻译托管方法。宿主能执行 JS 不代表产物可以生成或 JIT 新的托管代码。
    [Jazor(Op.Inline, "bool System.Runtime.CompilerServices.RuntimeFeature::get_IsDynamicCodeSupported()", "false",
        DifferentialCase = "TargetFeatures.ManagedCode")]
    [Jazor(Op.Inline, "bool System.Runtime.CompilerServices.RuntimeFeature::get_IsDynamicCodeCompiled()", "false",
        DifferentialCase = "TargetFeatures.ManagedCode")]
    public static extern bool DynamicManagedCode();

    // 浏览器目标不会加载宿主操作系统的 DLL 或框架。即使 JS 引擎本身运行在 macOS 或 Windows 上也保持该约定。
    [Jazor(Op.Inline, "bool System.OperatingSystem::IsWindows()", "false", DifferentialCase = ThreadModule.Probe)]
    [Jazor(Op.Inline, "bool System.OperatingSystem::IsAndroid()", "false", DifferentialCase = ThreadModule.Probe)]
    [Jazor(Op.Inline, "bool System.OperatingSystem::IsIOS()", "false", DifferentialCase = ThreadModule.Probe)]
    [Jazor(Op.Inline, "bool System.OperatingSystem::IsMacCatalyst()", "false", DifferentialCase = ThreadModule.Probe)]
    [Jazor(Op.Inline, "bool System.OperatingSystem::IsMacOS()", "false", DifferentialCase = ThreadModule.Probe)]
    [Jazor(Op.Inline, "bool System.OperatingSystem::IsLinux()", "false", DifferentialCase = ThreadModule.Probe)]
    public static extern bool OtherPlatform();

    [Jazor(Op.Inline, "bool System.OperatingSystem::IsWindowsVersionAtLeast(int32, int32, int32, int32)", "false",
        DifferentialCase = ThreadModule.Probe)]
    public static extern bool IsWindowsVersionAtLeast(int major, int minor, int build, int revision);

    [Jazor(Op.Import, "bool System.OperatingSystem::IsOSPlatform(string)", DifferentialCase = ThreadModule.Probe)]
    public static bool IsPlatform(string platform)
    {
        if (platform == null) throw new ArgumentNullException("platform");
        return JsRuntime.Equal(StringModule.OrdinalUpper(platform), PlatformName);
    }

    // 同一 JS 堆上执行托管代码的线程只有当前一个。显式 Worker 拥有独立的堆，
    // 不可按 navigator.hardwareConcurrency 向同步托管循环承诺共享对象并行性。
    [Jazor(Op.Inline, "int32 System.Environment::get_ProcessorCount()", "1", DifferentialCase = ThreadModule.Probe)]
    public static extern int ProcessorCount();
}
