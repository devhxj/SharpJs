using SharpJs.Bindings;

namespace SharpJs.Bindings.Core;

/// <summary>把按行写入标准输出的 BCL 重载投影到宿主控制台。原生 Log、Time 等扩展由 Web.Global 声明。</summary>
/// <remarks>每行只传一个值，避免宿主将正文中的百分号解释成格式指令。null 字符串写空行。</remarks>
[Jazor(Op.Alias, "System.Console", "console")]
internal static class ConsoleModule
{
    // C# 的静态成员优先于同名扩展。Console.Clear() 的 MemberRef 指向框架程序集。
    [Jazor(Op.Alias, "void System.Console::Clear()", "clear",
        TargetAssembly = "System.Console", DifferentialCase = "ConsoleOutput.Clear")]
    public static extern void Clear();

    [Jazor(Op.Alias, "void System.Console::WriteLine()", "log",
        TargetAssembly = "System.Console", DifferentialCase = "ConsoleOutput.Blank")]
    public static extern void WriteLine();

    [Jazor(Op.Alias, "void System.Console::WriteLine(int32)", "log",
        TargetAssembly = "System.Console", DifferentialCase = "ConsoleOutput.Integer")]
    public static extern void WriteLine(int value);

    [Jazor(Op.Inline, "void System.Console::WriteLine(string)", "console.log(__arg1 ?? \"\")",
        TargetAssembly = "System.Console", DifferentialCase = "ConsoleOutput.Text")]
    public static extern void WriteLine(string? value);
}
