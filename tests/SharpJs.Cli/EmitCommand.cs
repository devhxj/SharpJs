using SharpJs.Compiler;

namespace SharpJs.Cli;

/// <summary>用给定的测试输入复现 SDK 发射过程，按需打印方法翻译记录。</summary>
internal static class EmitCommand
{
    public static int Run(CommandOptions options)
    {
        var outDir = options.RequireOutputDirectory();
        var result = CompilerInputs.Application(options).Publish(outDir, options.Values(Option.TopLevelAwait),
            options.Flag(Option.SourceMap), options.Flag(Option.Incremental));
        CommandOutput.WriteDiagnostics(Console.Error, result.Diagnostics);
        if (!result.Success) return 1;
        if (options.Flag(Option.Verbose)) WriteTranslations(result);
        Console.Out.WriteLine(result.Skipped ? "skipped (up-to-date)" : $"emitted to {Path.GetFullPath(outDir)}");
        return 0;
    }

    private static void WriteTranslations(PublicationResult result)
    {
        foreach (var method in result.MethodTranslations)
        {
            Console.Out.WriteLine($"provider={method.Provider} profile={method.Profile} {method.Method} [{string.Join(" -> ", method.CompletedStages)}] blocks={method.Blocks} locals={method.Locals} merges={method.Merges} spills={method.Spills} iterations={method.IterationBindings} rewrites={method.Rewrites} revisits={method.Revisited} {method.FallbackReason}");
            Console.Out.WriteLine($"  engine={method.EngineVersion} assembly={method.Assembly} token=0x{method.Token:X8} instance={method.Instantiation} nodes={string.Join(",", method.VisitedNodes)}");
            foreach (var warning in method.Warnings) Console.Out.WriteLine($"  warning: {warning}");
            foreach (var site in method.Protocols)
                Console.Out.WriteLine($"  IL_{site.Offset:X4} B{site.Block} {site.Kind}" +
                    (site.Target is int target ? $" -> B{target}" : "") + (site.Line is int line ? $" line={line}" : ""));
            foreach (var decision in method.Decisions) Console.Out.WriteLine($"  {decision}");
            foreach (var local in method.SourceLocals) Console.Out.WriteLine($"  {local}");
        }
    }
}
