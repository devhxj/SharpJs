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
    /// <summary>入口的 CIL 可达闭包，与 Analyze 返回的阶段一致。降低后才出现的依赖见 ModuleDependencies。</summary>
    public required ReachabilityResult Reachability { get; init; }
    public required ImmutableArray<EmittedFile> Files { get; init; }
    /// <summary>Static dependencies in the generated ESTree, including support modules.</summary>
    public ImmutableArray<ModuleDependency> ModuleDependencies { get; init; } = [];
    public GeneratedModules GeneratedModules { get; init; } = GeneratedModules.Empty;
    public ImmutableArray<MethodTranslation> MethodTranslations { get; init; } = [];
    public required ImmutableArray<Diagnostic> Diagnostics { get; init; }

    public bool Success => !Diagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error);

    /// <summary>按 UTF-8 无 BOM 写入本次产物。嵌入式宿主自行管理其他文件和发布清单。</summary>
    public void WriteTo(string outputDirectory) => new OutputDirectory(outputDirectory).Write(Files);
}

/// <summary>从入口程序集展开可达闭包，按需继续翻译为 ESTree 模块和声明。</summary>
public static class SharpJsCompiler
{
    /// <summary>返回编译使用的可达闭包和截至此处的诊断。后续绑定及发射仍可能失败。</summary>
    public static ReachabilityResult Analyze(AssemblySet set)
    {
        using var compilation = new CompilationSession(set);
        return compilation.Analyze();
    }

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
    {
        using var compilation = new CompilationSession(set, sourceMap, whitelistOptimizations ? new() : null);
        return compilation.Emit(topLevelAwaitModules);
    }
}

/// <summary>一次编译拥有同一份声明、诊断和方法树。调用方持有程序集集合。</summary>
/// <remarks>内部声明测试可以提供已核对映像的表。基线观察者必须在回调内读取树，优化会就地改写节点。</remarks>
internal sealed class CompilationSession : IDisposable
{
    private readonly AssemblySet set;
    private readonly TypeNameFormatter formatter;
    private readonly BindingTable table;
    private readonly ModuleCatalog catalog;
    private readonly List<Diagnostic> diagnostics;
    private readonly SourceSymbols symbols;
    private readonly StructuredMethodPipeline frontend;
    private readonly ReachabilityAnalyzer.State graph;

    internal CompilationSession(AssemblySet set, bool sourceMap = false, Ir.ILAst.WhitelistOptimization? optimizations = null,
        Action<Ir.ILAst.StructuredMethodIr>? observeBaseline = null, BindingTable? bindings = null,
        List<Diagnostic>? priorDiagnostics = null)
    {
        this.set = set;
        formatter = new(set);
        diagnostics = priorDiagnostics ?? [];
        table = bindings ?? BindingScanner.LoadBuiltIns(set, diagnostics);
        BindingScanner.ValidateDefaultFactories(table, formatter, diagnostics);
        catalog = ModuleCatalog.Discover(set, formatter, diagnostics, table);
        if (catalog.Roots.Count == 0)
            diagnostics.Add(new Diagnostic(DiagnosticIds.NoModules, DiagnosticSeverity.Error, $"{Path.GetFileName(set.Main.Path)} 中没有 [ESModule] 模块类。"));

        symbols = new SourceSymbols(diagnostics, includePositions: sourceMap);
        frontend = new StructuredMethodPipeline(set, table, sourceMap ? symbols : null)
        {
            ObserveBaseline = observeBaseline,
            Optimizations = optimizations
        };
        graph = new(set, catalog, diagnostics, table, formatter, frontend.Session);
    }

    internal ReachabilityResult Analyze() => graph.Analyze();

    internal CompilationResult Emit(IReadOnlySet<string>? topLevelAwaitModules = null)
    {
        var baseline = Analyze();
        ImmutableArray<EmittedFile> files = [];
        ImmutableArray<ModuleDependency> dependencies = [];
        if (!diagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error))
            files = JsEmitter.Emit(set, graph, formatter, table, diagnostics, topLevelAwaitModules,
                out dependencies, catalog, symbols, frontend);

        var failed = diagnostics.Any(static d => d.Severity == DiagnosticSeverity.Error);
        return new CompilationResult
        {
            Reachability = baseline,
            ModuleDependencies = dependencies,
            MethodTranslations = failed ? [] : [.. frontend.Translations],
            GeneratedModules = catalog.Outputs,
            Files = failed ? [] : files,
            Diagnostics = [.. diagnostics],
        };
    }

    public void Dispose()
    {
        frontend.Dispose();
        symbols.Dispose();
    }
}
