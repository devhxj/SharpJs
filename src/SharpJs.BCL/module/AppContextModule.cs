using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>每个应用图共享一组启动数据和显式开关，键按原文区分大小写。读取不会访问进程环境。</summary>
[Chunk("bcl/AppContextModule.js")]
internal static class AppContextModule
{
    private const string Probe = "ApplicationState.Options";
    private static Map<string, object?>? _data;
    private static Map<string, bool>? _switches;

    [Jazor(Op.Import, "object System.AppContext::GetData(string)", DifferentialCase = Probe)]
    public static object? GetData(string name)
    {
        if (name == null) throw new ArgumentNullException("name");
        return _data?.Get(name) ?? null;
    }

    [Jazor(Op.Import, "void System.AppContext::SetData(string, object)", DifferentialCase = Probe)]
    public static void SetData(string name, object? value)
    {
        if (name == null) throw new ArgumentNullException("name");
        (_data ??= new Map<string, object?>()).Set(name, value);
    }

    [Jazor(Op.Import, "bool System.AppContext::TryGetSwitch(string, bool&)", DifferentialCase = Probe)]
    public static bool TryGetSwitch(string name, out bool enabled)
    {
        ArgumentException.ThrowIfNullOrEmpty(name, "switchName");
        if (_switches != null && _switches.Has(name))
        {
            enabled = _switches.Get(name);
            return true;
        }
        // 显式 false 覆盖数据项。后者只接受可解析的字符串，装箱的布尔量不参与解析。
        if (GetData(name) is string text) return bool.TryParse(text, out enabled);
        enabled = false;
        return false;
    }

    [Jazor(Op.Import, "void System.AppContext::SetSwitch(string, bool)", DifferentialCase = Probe)]
    public static void SetSwitch(string name, bool enabled)
    {
        ArgumentException.ThrowIfNullOrEmpty(name, "switchName");
        (_switches ??= new Map<string, bool>()).Set(name, enabled);
    }

    // 保留 BaseDirectory 对 APP_CONTEXT_BASE_DIRECTORY 的优先级。浏览器没有物理程序集路径。
    [Jazor(Op.Inline, "string System.AppContext::GetBaseDirectoryCore()", "\"/\"",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = Probe)]
    public static extern string DefaultDirectory();
}
