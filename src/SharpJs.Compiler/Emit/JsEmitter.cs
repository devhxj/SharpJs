using System.Collections.Immutable;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Reachability;

namespace SharpJs.Compiler.Emit;

/// <summary>发射生成的一个文本文件，路径相对于调用方的输出目录。</summary>
public sealed record EmittedFile(string RelativePath, string Content);

/// <summary>
/// Pipeline stage [7] (GOAL §4.2–§4.4, §5.2–§5.4, §6.1–§6.4, §7.4): emits deterministic ES2022 modules,
/// companion <c>.d.ts</c> declarations and their transitive dependencies.
/// </summary>
public static partial class JsEmitter
{
    /// <summary>按可达性结果生成模块和配套声明，文件按相对路径的序号顺序返回。</summary>
    /// <remarks>错误写入调用方提供的诊断列表。存在错误时返回空集合，避免交付不完整的模块图。</remarks>
    public static ImmutableArray<EmittedFile> Emit(
        AssemblySet set,
        ReachabilityResult reachability,
        TypeNameFormatter formatter,
        BindingTable bindings,
        List<Diagnostic> diagnostics,
        IReadOnlySet<string>? topLevelAwaitModules = null)
        => EmitCore(set, reachability, formatter, bindings, diagnostics, topLevelAwaitModules, out _,
            ModuleCatalog.Discover(set, formatter, diagnostics, bindings), new());

    /// <summary>为编译驱动提供最终模块依赖、可选源码映射及成功发射的方法翻译记录。</summary>
    internal static ImmutableArray<EmittedFile> EmitCore(
        AssemblySet set, ReachabilityResult reachability, TypeNameFormatter formatter,
        BindingTable bindings, List<Diagnostic> diagnostics, IReadOnlySet<string>? topLevelAwaitModules,
        out ImmutableArray<ModuleDependency> dependencies, ModuleCatalog catalog, Ir.ILAst.WhitelistOptimization? optimizations,
        bool sourceMap = false, List<MethodTranslation>? translations = null,
        Action<Ir.ILAst.StructuredMethodIr>? observeBaseline = null)
    {
        try
        {
            using var symbols = new SourceSymbols(diagnostics, includePositions: sourceMap);
            using var frontend = new StructuredMethodPipeline(set, bindings, sourceMap ? symbols : null)
            {
                DelegateConversions = reachability.DelegateConversions,
                ObserveBaseline = observeBaseline,
                Optimizations = optimizations
            };
            var session = new EmissionSession(set, reachability, formatter, bindings, diagnostics, catalog, symbols, frontend);
            return session.EmitModules(topLevelAwaitModules, sourceMap, translations, out dependencies);
        }
        catch (StructuredMethodPipeline.TranslationFailure error)
        {
            dependencies = [];
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnsupportedIL, DiagnosticSeverity.Error, error.Message));
            return [];
        }
        catch (MissingIntrinsicException error)
        {
            dependencies = [];
            diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, error.Message));
            return [];
        }
    }

    private sealed class MissingIntrinsicException(RuntimeOp operation)
        : Exception($"运行时缺少操作 {operation} 的实现。");

    /// <summary>返回与 JS 模块路径配对的 TypeScript 声明路径。</summary>
    public static string DtsPathFor(string jsPath)
        => ModuleOutputPath.DeclarationPath(jsPath);
}
