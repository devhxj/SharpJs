using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;

namespace SharpJs.Compiler.Tests;

/// <summary>为单元测试模拟内部白名单生成。只在测试项目编译声明读取器，应用编译入口始终使用内置索引。</summary>
internal static class ProducerFixture
{
    private static readonly string RuntimePath = typeof(SharpJs.Bindings.JazorAttribute).Assembly.Location;
    internal static string AssemblyName { get; } = typeof(ProducerFixture).Assembly.GetName().Name!;

    /// <summary>在测试程序集的友元身份下编译自举模块，直接引用 Runtime 的内部契约。</summary>
    /// <remarks>每个测试映像独立读取，不与测试宿主加载到同一个 AssemblySet。业务编译不添加该引用。</remarks>
    internal static void Emit(string path, params string[] modules)
    {
        var compilation = TranslationTest.CreateCompilation(AssemblyName,
            [Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(RuntimePath)], modules);
        using var output = File.Create(path);
        var result = compilation.Emit(output);
        Xunit.Assert.True(result.Success, string.Join("\n", result.Diagnostics));
    }

    internal static CompilationResult CompileWithProducer(string application, string producerPath) =>
        TranslationTest.CompileApplication(application, set => CompileWithProducer(set, producerPath));

    internal static BindingTable Merge(this BindingTable table, IEnumerable<BindingEntry> declarations,
        LoadedAssembly? producer = null) => new(table.Entries.Concat(declarations))
        {
            Hosts = table.Hosts,
            Sources = producer == null ? table.Sources : table.Sources.Append(producer).ToHashSet()
        };

    internal static (List<BindingEntry> Entries, List<string> RuntimeTypes, OptimizationDeclarations Optimizations)
        Read(AssemblySet set, LoadedAssembly assembly)
    {
        // 解码枚举的底层类型需要先解析声明方，顺序与构建期生成器一致。
        set.LoadFile(RuntimePath);
        var (declarations, rules) = BindingDeclarationReader.Read(assembly, new TypeNameFormatter(set));
        return (BindingScanner.Attach(assembly, declarations), [.. declarations.Types.Keys], rules);
    }

    internal static CompilationResult CompileWithProducer(AssemblySet set, string path, bool whitelistOptimizations = true)
    {
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadBuiltIns(set, diagnostics);
        WhitelistOptimization? optimization = null;
        try
        {
            var producer = set.LoadFile(path);
            var (entries, _, rules) = Read(set, producer);
            table = table.Merge(entries, producer);
            if (whitelistOptimizations)
            {
                // 测试可用独立映像替换内置声明。被替换的声明即使具有相同签名也不能留下候选。
                var combined = WhiteList.CreateOptimizations();
                combined.Candidates.RemoveAll(c => entries.Any(e => e.FullSignature == c.Signature &&
                    StringComparer.OrdinalIgnoreCase.Equals(e.TargetAssembly, c.TargetAssembly)));
                combined.Candidates.AddRange(rules.Candidates);
                combined.Exclusions.AddRange(rules.Exclusions);
                optimization = new(new OptimizationIndex(combined));
            }
        }
        catch (InvalidDataException error)
        {
            diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, error.Message));
        }
        using var compilation = new CompilationSession(set, optimizations: optimization, bindings: table, priorDiagnostics: diagnostics);
        return compilation.Emit();
    }

    internal static CompilationResult Compile(AssemblySet set, BindingTable? bindings,
        IReadOnlySet<string>? topLevelAwaitModules = null, bool sourceMap = false)
    {
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadBuiltIns(set, diagnostics);
        if (bindings != null) table = table.Merge(bindings.Entries);
        using var compilation = new CompilationSession(set, sourceMap, new(), bindings: table, priorDiagnostics: diagnostics);
        return compilation.Emit(topLevelAwaitModules);
    }
}
