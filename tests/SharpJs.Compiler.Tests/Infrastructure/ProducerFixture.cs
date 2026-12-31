using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;

namespace SharpJs.Compiler.Tests;

/// <summary>为单元测试模拟内部白名单生成。只在测试项目编译声明读取器，应用编译入口始终使用内置索引。</summary>
internal static class ProducerFixture
{
    private static readonly string ContractPath = typeof(SharpJs.BCL.Contracts.JazorAttribute).Assembly.Location;
    internal static string AssemblyName { get; } = typeof(ProducerFixture).Assembly.GetName().Name!;

    /// <summary>在测试程序集的友元身份下编译自举模块，直接引用 BCL 的内部契约。</summary>
    /// <remarks>每个测试映像独立读取，不与测试宿主加载到同一个 AssemblySet。业务编译不添加该引用。</remarks>
    internal static void Emit(string path, params string[] modules) => Emit(path, [], modules);

    internal static void Emit(string path, Microsoft.CodeAnalysis.MetadataReference[] references, params string[] modules)
    {
        var compilation = TranslationTest.CreateCompilation(AssemblyName,
            [Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(ContractPath), .. references], modules);
        using var output = File.Create(path);
        var result = compilation.Emit(output);
        Xunit.Assert.True(result.Success, string.Join("\n", result.Diagnostics));
    }

    internal static CompilationResult CompileWithProducer(string application, string producerPath) =>
        TranslationTest.CompileApplication(application, set => CompileWithProducer(set, producerPath));

    internal static BindingTable Merge(this BindingTable table, IEnumerable<BindingEntry> declarations) =>
        new(table.Entries.Concat(declarations))
            { Operations = table.Operations, InlineOperations = table.InlineOperations, Sources = table.Sources };

    internal static BindingTable AttachProducer(this BindingTable table, AssemblySet set, LoadedAssembly producer,
        out OptimizationDeclarations rules)
    {
        var (source, optimizations) = ReadSource(set, producer);
        var linked = BindingScanner.Attach(producer, source, new TypeNameFormatter(set));
        var entries = linked.Entries;
        // 仅在测试夹具中允许替换指定操作。声明方仍决定真实导出，替换时一起移除失效的优化。
        var operations = new Dictionary<RuntimeOp, SelfHostedBinding>(table.Operations);
        var inline = new Dictionary<RuntimeOp, (InlineTemplate, int)>(table.InlineOperations);
        foreach (var (operation, implementation) in linked.Operations)
        {
            inline.Remove(operation);
            operations[operation] = implementation;
        }
        foreach (var (operation, template) in linked.InlineOperations)
        {
            operations.Remove(operation);
            inline[operation] = template;
        }
        rules = WhiteList.CreateOptimizations();
        rules.Candidates.RemoveAll(c => entries.Any(e => e.FullSignature == c.Signature &&
            StringComparer.OrdinalIgnoreCase.Equals(e.TargetAssembly, c.TargetAssembly)));
        rules.Candidates.AddRange(optimizations.Candidates);
        rules.Exclusions.AddRange(optimizations.Exclusions);
        return new(table.Entries.Concat(entries))
        {
            Operations = operations,
            InlineOperations = inline,
            Sources = new Dictionary<LoadedAssembly, LinkedProducer>(table.Sources) { [producer] = linked }
        };
    }

    private static (BindingDeclarations, OptimizationDeclarations) ReadSource(AssemblySet set, LoadedAssembly assembly)
    {
        // 解码枚举的底层类型需要先解析声明方，顺序与构建期生成器一致。
        set.LoadFile(ContractPath);
        return BindingDeclarationReader.Read(assembly, new TypeNameFormatter(set));
    }

    internal static (List<BindingEntry> Entries, List<string> RuntimeTypes, OptimizationDeclarations Optimizations)
        Read(AssemblySet set, LoadedAssembly assembly)
    {
        var (declarations, rules) = ReadSource(set, assembly);
        return (BindingScanner.Attach(assembly, declarations, new TypeNameFormatter(set)).Entries, [.. declarations.Types.Keys], rules);
    }

    internal static CompilationResult CompileWithProducer(AssemblySet set, string path,
        IReadOnlySet<string>? topLevelAwaitModules = null)
    {
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadBuiltIns(set, diagnostics);
        var index = OptimizationIndex.BuiltIns;
        try
        {
            var producer = set.LoadFile(path);
            table = table.AttachProducer(set, producer, out var rules);
            index = new(rules);
        }
        catch (InvalidDataException error)
        {
            diagnostics.Add(new(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error, error.Message));
        }
        using var compilation = new CompilationSession(set, declarations: index, bindings: table, priorDiagnostics: diagnostics);
        return compilation.Emit(topLevelAwaitModules);
    }

    internal static CompilationResult Compile(AssemblySet set, BindingTable? bindings,
        IReadOnlySet<string>? topLevelAwaitModules = null, bool sourceMap = false)
    {
        var diagnostics = new List<Diagnostic>();
        var table = BindingScanner.LoadBuiltIns(set, diagnostics);
        if (bindings != null) table = table.Merge(bindings.Entries);
        using var compilation = new CompilationSession(set, sourceMap, bindings: table, priorDiagnostics: diagnostics);
        return compilation.Emit(topLevelAwaitModules);
    }
}
