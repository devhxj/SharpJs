using System.Text;
using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>标准输出和错误输出各有一个稳定的托管接收者。保留 TextWriter 的正常虚分派。</summary>
[Chunk("bcl/ConsoleWriterModule.js")]
internal static class ConsoleWriterModule
{
    private static ConsoleWriter? _error;
    private static ConsoleWriter? _output;

    [Jazor(Op.Import, "System.IO.TextWriter System.Console::get_Error()", TargetAssembly = "System.Console",
        DifferentialCase = "ConsoleOutput.Writers")]
    public static TextWriter Error() => _error ??= new ConsoleWriter(true);

    [Jazor(Op.Import, "System.IO.TextWriter System.Console::get_Out()", TargetAssembly = "System.Console",
        DifferentialCase = "ConsoleOutput.Writers")]
    public static TextWriter Out() => _output ??= new ConsoleWriter(false);

    /// <summary>向宿主按行提交文本。只传一个字符串，避免百分号触发控制台参数格式化。</summary>
    private sealed class ConsoleWriter(bool error) : TextWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
        public override void WriteLine() => WriteLine((string?)null);

        public override void WriteLine(string? value)
        {
            if (error) Console.Error(value ?? "");
            else Console.WriteLine(value);
        }
    }
}
