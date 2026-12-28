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
    /// <summary>沿用生成可达闭包的前端和模块目录，输出模块、声明、依赖及翻译记录。</summary>
    internal static ImmutableArray<EmittedFile> Emit(
        AssemblySet set, ReachabilityResult reachability, TypeNameFormatter formatter,
        BindingTable bindings, List<Diagnostic> diagnostics, IReadOnlySet<string>? topLevelAwaitModules,
        out ImmutableArray<ModuleDependency> dependencies, ModuleCatalog catalog, SourceSymbols symbols,
        StructuredMethodPipeline frontend)
    {
        try
        {
            frontend.DelegateConversions = reachability.DelegateConversions;
            var session = new EmissionSession(set, reachability, formatter, bindings, diagnostics, catalog, symbols, frontend);
            return session.EmitModules(topLevelAwaitModules, out dependencies);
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
