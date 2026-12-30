using System.Text;
using SharpJs.Compiler.Diagnostics;

namespace SharpJs.Cli;

/// <summary>统一文本编码及诊断缩进。扫描报告包含诊断，其余命令将诊断写入标准错误。</summary>
internal static class CommandOutput
{
    public static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    public static void WriteDiagnostics(TextWriter writer, IEnumerable<Diagnostic> diagnostics)
    {
        foreach (var diagnostic in diagnostics)
            writer.WriteLine("  " + diagnostic);
    }

    /// <summary>Streams to the console or to <c>--out</c>. A closure that enters the shared framework has millions of rows; it never fits one string.</summary>
    public static int Write(string? output, Action<TextWriter> write)
    {
        if (output is null)
        {
            write(Console.Out);
            Console.Out.Flush();
            return 0;
        }
        using var writer = new StreamWriter(output, append: false, Utf8);
        write(writer);
        Console.Out.WriteLine("written: " + Path.GetFullPath(output));
        return 0;
    }
}
