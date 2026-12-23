using System.Collections.Immutable;
using System.Text;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler;

public sealed class CompilationResult
{
    public required ReachabilityResult Reachability { get; init; }
    public required ImmutableArray<EmittedFile> Files { get; init; }
    /// <summary>Static dependencies in the generated ESTree, including support modules.</summary>
    public ImmutableArray<ModuleDependency> ModuleDependencies { get; init; } = [];
    public GeneratedModules GeneratedModules { get; init; } = GeneratedModules.Defaults;
    public required ImmutableArray<Diagnostic> Diagnostics { get; init; }

    public bool Success => !Diagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error);

    public void WriteTo(string outputDirectory)
    {
        var rootFull = Path.GetFullPath(outputDirectory);
        var rootPrefix = rootFull.EndsWith(Path.DirectorySeparatorChar) ? rootFull : rootFull + Path.DirectorySeparatorChar;
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        foreach (var file in Files)
        {
            var destination = Path.GetFullPath(Path.Combine(rootFull, file.RelativePath.Replace('/', Path.DirectorySeparatorChar)));
            if (!destination.StartsWith(rootPrefix, comparison))
                throw new InvalidOperationException($"Refusing to write emitted file outside output directory: '{file.RelativePath}'.");
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.WriteAllText(destination, file.Content, utf8NoBom);
        }
    }
}

/// <summary>End-to-end compiler entry point: scan bindings → scan modules → reachability (RTA + truncation) → IR → JS + bindings.mjs + types.mjs + .d.ts + runtime.mjs.</summary>
public static class SharpJsCompiler
{
    public static CompilationResult Compile(
        AssemblySet set,
        BindingTable? bindings = null,
        IReadOnlySet<string>? topLevelAwaitModules = null,
        IEnumerable<string>? extraBindingAssemblyPaths = null,
        bool sourceMap = false,
        string? typesModulePath = null)
    {
        if (BindingScanner.FindCoreRuntimePath() is { } runtimePath)
            set.LoadFile(runtimePath);
        // Even callers supplying their own binding table need the host projections
        // referenced by the C# runtime. Loading metadata does not opt into BCL mappings.
        if (bindings is not null && BindingScanner.FindCoreWebPath() is { } webPath)
            set.LoadFile(webPath);

        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var table = bindings is null
            ? BindingScanner.LoadAndScan(set, BindingTable.Default, formatter, diagnostics, extraBindingAssemblyPaths, includeCoreBindings: true)
            : (extraBindingAssemblyPaths is not null
                ? BindingScanner.LoadAndScan(set, bindings, formatter, diagnostics, extraBindingAssemblyPaths, includeCoreBindings: false)
                : bindings);
        var catalog = ModuleCatalog.Discover(set, formatter, diagnostics, typesModulePath);
        var modules = ModuleScanner.Scan(set, formatter, diagnostics, catalog.Outputs);
        if (modules.Count == 0)
            diagnostics.Add(new Diagnostic(DiagnosticIds.NoModules, DiagnosticSeverity.Error, $"{Path.GetFileName(set.Main.Path)} 中没有 [ESModule] 模块类。"));

        var reachability = ReachabilityAnalyzer.Analyze(set, modules, diagnostics, table, enableRta: true);
        var emitDiagnostics = new List<Diagnostic>(reachability.Diagnostics);

        ImmutableArray<EmittedFile> files = [];
        ImmutableArray<ModuleDependency> dependencies = [];
        if (!emitDiagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error))
            files = JsEmitter.EmitCore(set, reachability, formatter, table, emitDiagnostics, topLevelAwaitModules, out dependencies, catalog, sourceMap);

        return new CompilationResult
        {
            Reachability = reachability,
            ModuleDependencies = dependencies,
            GeneratedModules = catalog.Outputs,
            Files = emitDiagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error) ? [] : files,
            Diagnostics = [.. emitDiagnostics],
        };
    }
}
