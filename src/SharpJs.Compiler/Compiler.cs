using System.Collections.Immutable;
using System.Text;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler;

/// <summary>一次编译的可达闭包、翻译证据、诊断和待写入产物。编译失败时不交付部分文件。</summary>
public sealed class CompilationResult
{
    public required ReachabilityResult Reachability { get; init; }
    public required ImmutableArray<EmittedFile> Files { get; init; }
    /// <summary>Static dependencies in the generated ESTree, including support modules.</summary>
    public ImmutableArray<ModuleDependency> ModuleDependencies { get; init; } = [];
    public GeneratedModules GeneratedModules { get; init; } = GeneratedModules.Defaults;
    public ImmutableArray<MethodTranslation> MethodTranslations { get; init; } = [];
    public required ImmutableArray<Diagnostic> Diagnostics { get; init; }

    public bool Success => !Diagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error);

    /// <summary>将已生成的相对路径和内容按 UTF-8 无 BOM 写入目标目录。</summary>
    public void WriteTo(string outputDirectory)
    {
        var output = new OutputDirectory(outputDirectory);
        var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        foreach (var file in Files)
        {
            if (!output.TryResolve(file.RelativePath, out var destination))
                throw new InvalidOperationException($"Refusing to write emitted file outside output directory: '{file.RelativePath}'.");
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.WriteAllText(destination, file.Content, utf8NoBom);
        }
    }
}

/// <summary>End-to-end compiler entry point: scan bindings → scan modules → reachability (RTA + truncation) → IR → JS + bindings.mjs + types.mjs + .d.ts + runtime.mjs.</summary>
public static class SharpJsCompiler
{
    /// <summary>从入口程序集构建绑定表和闭包，验证可达方法并生成 ES2022 及声明文件。</summary>
    /// <remarks>
    /// 调用方拥有 AssemblySet。省略 bindings 时加载核心声明，显式传表时仍加载运行时与宿主。
    /// 在模块图和全部方法验证完成之前不会写文件，调用方可先检查诊断再决定是否发布产物。
    /// </remarks>
    public static CompilationResult Compile(
        AssemblySet set,
        BindingTable? bindings = null,
        IReadOnlySet<string>? topLevelAwaitModules = null,
        IEnumerable<string>? extraBindingAssemblyPaths = null,
        bool sourceMap = false,
        string? typesModulePath = null)
    {
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadAndScan(set, bindings ?? BindingTable.Default, formatter, diagnostics,
            extraBindingAssemblyPaths, includeCoreBindings: bindings is null);
        var catalog = ModuleCatalog.Discover(set, formatter, diagnostics, typesModulePath);
        var modules = ModuleScanner.Scan(set, formatter, diagnostics, catalog.Outputs);
        if (modules.Count == 0)
            diagnostics.Add(new Diagnostic(DiagnosticIds.NoModules, DiagnosticSeverity.Error, $"{Path.GetFileName(set.Main.Path)} 中没有 [ESModule] 模块类。"));

        var reachability = ReachabilityAnalyzer.Analyze(set, modules, diagnostics, table, enableRta: true);
        var emitDiagnostics = new List<Diagnostic>(reachability.Diagnostics);

        ImmutableArray<EmittedFile> files = [];
        ImmutableArray<ModuleDependency> dependencies = [];
        var translations = new List<MethodTranslation>();
        if (!emitDiagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error))
            files = JsEmitter.EmitCore(set, reachability, formatter, table, emitDiagnostics, topLevelAwaitModules, out dependencies, catalog, sourceMap, translations);

        return new CompilationResult
        {
            Reachability = reachability,
            ModuleDependencies = dependencies,
            MethodTranslations = [.. translations],
            GeneratedModules = catalog.Outputs,
            Files = emitDiagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error) ? [] : files,
            Diagnostics = [.. emitDiagnostics],
        };
    }
}
