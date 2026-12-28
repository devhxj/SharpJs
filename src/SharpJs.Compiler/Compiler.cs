using System.Collections.Immutable;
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

    /// <summary>按 UTF-8 无 BOM 写入本次产物。嵌入式宿主自行管理其他文件和发布清单。</summary>
    public void WriteTo(string outputDirectory) => new OutputDirectory(outputDirectory).Write(Files);
}

/// <summary>End-to-end compiler entry point: scan declarations → reachability → verified ILAst → ESTree modules and declarations.</summary>
public static class SharpJsCompiler
{
    /// <summary>从入口程序集构建绑定表和闭包，验证可达方法并生成 ES2022 及声明文件。</summary>
    /// <remarks>
    /// 调用方拥有 AssemblySet。内置白名单仅由编译器构建产物提供。
    /// whitelistOptimizations 只控制结构恢复后的可选替换。关闭时保留相同的基础调用、必要适配与诊断。
    /// 在模块图和全部方法验证完成之前不会写文件，调用方可先检查诊断再决定是否发布产物。
    /// </remarks>
    public static CompilationResult Compile(
        AssemblySet set,
        IReadOnlySet<string>? topLevelAwaitModules = null,
        bool sourceMap = false,
        bool whitelistOptimizations = true)
        => CompileCore(set, null, topLevelAwaitModules, sourceMap, whitelistOptimizations);

    /// <summary>观察者必须在回调内读取 ILAst 基线。后续优化会就地改写方法树。</summary>
    internal static CompilationResult CompileCore(AssemblySet set, Action<Ir.ILAst.StructuredMethodIr>? observeBaseline,
        IReadOnlySet<string>? topLevelAwaitModules = null, bool sourceMap = false,
        bool whitelistOptimizations = true)
    {
        var formatter = new TypeNameFormatter(set);
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadBuiltIns(set, diagnostics);
        return CompileModules(set, formatter, table, diagnostics,
            whitelistOptimizations ? new() : null, topLevelAwaitModules, sourceMap, observeBaseline);
    }

    /// <summary>从已核对映像的声明表构建闭包。表、格式化器和模块均属于同一个 AssemblySet。</summary>
    internal static CompilationResult CompileModules(AssemblySet set, TypeNameFormatter formatter, BindingTable table,
        List<Diagnostic> diagnostics, Ir.ILAst.WhitelistOptimization? optimizations,
        IReadOnlySet<string>? topLevelAwaitModules = null, bool sourceMap = false, Action<Ir.ILAst.StructuredMethodIr>? observeBaseline = null)
    {
        BindingScanner.ValidateDefaultFactories(table, formatter, diagnostics);
        var catalog = ModuleCatalog.Discover(set, formatter, diagnostics, table);
        var modules = ModuleScanner.Scan(set, formatter, diagnostics, catalog);
        if (modules.Count == 0)
            diagnostics.Add(new Diagnostic(DiagnosticIds.NoModules, DiagnosticSeverity.Error, $"{Path.GetFileName(set.Main.Path)} 中没有 [ESModule] 模块类。"));

        var emitDiagnostics = new List<Diagnostic>();
        using var symbols = new SourceSymbols(emitDiagnostics, includePositions: sourceMap);
        using var frontend = new StructuredMethodPipeline(set, table, sourceMap ? symbols : null)
        {
            ObserveBaseline = observeBaseline,
            Optimizations = optimizations
        };
        var reachability = ReachabilityAnalyzer.AnalyzeInScope(set, modules, diagnostics, table, true, frontend.Session);
        emitDiagnostics.AddRange(reachability.Diagnostics);

        ImmutableArray<EmittedFile> files = [];
        ImmutableArray<ModuleDependency> dependencies = [];
        var translations = new List<MethodTranslation>();
        if (!emitDiagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error))
            files = JsEmitter.EmitCore(set, reachability, formatter, table, emitDiagnostics, topLevelAwaitModules,
                out dependencies, catalog, symbols, frontend, sourceMap, translations);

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
