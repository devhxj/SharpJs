using System.Globalization;
using SharpJs.Compiler;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Cli;

/// <summary>协调增量检查、编译、诊断和产物发布，只有成功写完全部文件后才更新缓存。</summary>
internal static class EmitCommand
{
    public static int Run(CommandOptions options)
    {
        var path = options.RequireAssemblyPath();
        var outDir = options.RequireOutputDirectory();
        var assets = options.Value(Option.Assets);
        var incremental = options.Flag(Option.Incremental);
        var sourceMap = options.Flag(Option.SourceMap);
        var searchDirectories = CompilerInputs.SearchDirectories(options, path, assets);

        var bindingPaths = options.Values(Option.Binding).ToArray();
        using var set = AssemblySet.Open(path, searchDirectories);
        string? inputHash = null;
        if (incremental)
        {
            inputHash = IncrementalCache.ComputeInputHash(set, assets, bindingPaths, sourceMap);
            if (IncrementalCache.IsUpToDate(outDir, inputHash))
            {
                Console.Out.WriteLine($"skipped (up-to-date, hash={inputHash})");
                return 0;
            }
        }

        var result = SharpJsCompiler.Compile(set, extraBindingAssemblyPaths: bindingPaths, sourceMap: sourceMap);
        CommandOutput.WriteDiagnostics(Console.Error, result.Diagnostics);
        if (!result.Success) return 1;

        if (options.Flag(Option.Verbose)) WriteTranslations(result);
        Publish(result, outDir, inputHash);
        Console.Out.WriteLine($"emitted {result.Files.Length.ToString(CultureInfo.InvariantCulture)} file(s) to {Path.GetFullPath(outDir)}");
        return 0;
    }

    private static void Publish(CompilationResult result, string outDir, string? inputHash)
    {
        var relativeOutputs = result.Files.Select(static f => f.RelativePath).ToArray();
        // A full emission or an interrupted write must not leave a valid hash for old contents.
        IncrementalCache.InvalidateStamp(outDir);
        // A former output (a.js) can become a directory (a.js/b.js), or vice versa.
        // Clean only after compilation succeeds and before creating the new layout.
        if (inputHash is not null)
            IncrementalCache.CleanStaleOutputs(outDir, relativeOutputs);
        result.WriteTo(outDir);
        if (inputHash is not null)
            IncrementalCache.WriteStamp(outDir, inputHash, relativeOutputs);
    }

    private static void WriteTranslations(CompilationResult result)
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
