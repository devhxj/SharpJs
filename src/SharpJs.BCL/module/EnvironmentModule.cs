using System.Diagnostics;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>浏览器目标的环境变量和单调时钟。变量只属于本次模块实例，不隐式读取构建机或 Node 进程的环境。</summary>
[Chunk("bcl/EnvironmentModule.js")]
internal static class EnvironmentModule
{
    private const string Variables = "ExecutionEnvironment.Variables";
    private static Map<string, string>? _variables;

    [Jazor(Op.Import, "string System.Environment::GetEnvironmentVariable(string)", DifferentialCase = Variables)]
    public static string? GetVariable(string name)
    {
        if (name == null) throw new ArgumentNullException("variable");
        return _variables?.Get(name) ?? null;
    }

    [Jazor(Op.Import, "void System.Environment::SetEnvironmentVariable(string, string)", DifferentialCase = Variables)]
    public static void SetVariable(string name, string? value)
    {
        if (name == null) throw new ArgumentNullException("variable");
        if (JsRuntime.StringLength(name) == 0 || JsRuntime.CharCodeAt(name, 0) == 0 || JsRuntime.Includes(name, "="))
            throw new ArgumentException("Invalid environment variable name.", "variable");
        // 环境变量采用以零结尾的字符串。空字符串是有效值，null 删除变量。
        if (value == null) { _variables?.Delete(name); return; }
        int end = JsRuntime.StringIndexOf(value, "\0");
        (_variables ??= new Map<string, string>()).Set(name, end < 0 ? value : JsRuntime.SliceText(value, 0, end));
    }

    [Jazor(Op.Import, "string System.Environment::ExpandEnvironmentVariables(string)", DifferentialCase = Variables)]
    public static string Expand(string name)
    {
        if (name == null) throw new ArgumentNullException("name");
        int length = JsRuntime.StringLength(name), start = 0;
        var result = "";
        while (start < length)
        {
            int end = start + 1;
            while (end < length && JsRuntime.CharCodeAt(name, end) != '%') end++;
            if (end == length) break;
            if (JsRuntime.CharCodeAt(name, start) == '%' &&
                GetVariable(JsRuntime.SliceText(name, start + 1, end - start - 1)) is { } value)
            {
                result = JsRuntime.Concat2(result, value);
                start = end + 1;
                continue;
            }
            // 未知名称保留原文。结束符也可能是下一次有效展开的开始符。
            result = JsRuntime.Concat2(result, JsRuntime.SliceText(name, start, end - start));
            start = end;
        }
        return JsRuntime.Concat2(result, JsRuntime.SliceText(name, start, length - start));
    }

    /// <summary>页面没有已授权的本机特殊目录。按 GetFolderPath 契约，目录不可用时返回空串，非法枚举仍抛出异常。</summary>
    [Jazor(Op.Import, "string System.Environment::GetFolderPath(System.Environment/SpecialFolder)",
        DifferentialCase = "ExecutionEnvironment.Folder")]
    public static string Folder(Environment.SpecialFolder folder)
    {
        if (!Enum.IsDefined(folder)) throw new ArgumentOutOfRangeException("folder");
        return "";
    }

    // Windows CoreLib 在 Stopwatch..cctor() 中调用 QueryPerformanceFrequency；
    // 浏览器目标固定采用纳秒频率（与 Unix CoreLib 一致），Stopwatch 的其余换算逻辑继续采用托管 IL。
    [Jazor(Op.Inline, "int64 System.Diagnostics.Stopwatch::GetFrequency()", "1000000000n",
        TargetAssembly = "System.Private.CoreLib", DifferentialCase = "ExecutionEnvironment.Clock")]
    public static extern long Frequency();

    // performance.now() 的单位固定为毫秒，按当前 Stopwatch.Frequency 换算为单调计数值。
    [Snippet("performance.now()")]
    private static extern double Milliseconds();

    [Jazor(Op.Import, "int64 System.Diagnostics.Stopwatch::GetTimestamp()", DifferentialCase = "ExecutionEnvironment.Clock")]
    public static long Timestamp() => (long)(Milliseconds() * (Stopwatch.Frequency / 1000.0));

    /// <summary>浏览器目标统一使用 POSIX 换行符，避免构建机为 Windows 时向产物泄露 \r\n。</summary>
    [Jazor(Op.Inline, "string System.Environment::get_NewLine()", "\"\\n\"",
        DifferentialCase = "TextEditing.Interpolation")]
    public static extern string NewLine();

    [Jazor(Op.Inline, "int64 System.Environment::get_TickCount64()", "BigInt(Math.trunc(performance.now()))",
        DifferentialCase = "ExecutionEnvironment.Clock")]
    public static extern long TickCount64();
}
