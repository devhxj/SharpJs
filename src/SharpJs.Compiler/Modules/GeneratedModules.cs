using System.Collections.Immutable;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Modules;

/// <summary>一次编译中由声明或共享类型引入的依赖路径。用户入口不在此集合中。</summary>
public sealed record GeneratedModules
{
    internal static GeneratedModules Defaults { get; } = new(WhiteList.RuntimePath, []);
    internal GeneratedModules(string runtime, IEnumerable<string> dependencies)
    {
        Runtime = runtime;
        Paths = dependencies.ToImmutableSortedSet(StringComparer.Ordinal);
    }

    /// <summary>运行时声明的位置。只有存在实际引用时才输出。</summary>
    public string Runtime { get; }
    /// <summary>依赖模块的规范化相对路径，按序号排列。</summary>
    public ImmutableSortedSet<string> Paths { get; }
    public bool Contains(string path) => Paths.Contains(path);
    public bool Equals(GeneratedModules? other) => other != null && Runtime == other.Runtime && Paths.SetEquals(other.Paths);
    public override int GetHashCode() => HashCode.Combine(Runtime, Paths.Count);
}

/// <summary>读取生产者元数据。按声明类型注册实现，模块是否进入输出由实际调用决定。</summary>
internal sealed class ModuleCatalog
{
    public required GeneratedModules Outputs { get; set; }
    public RuntimeModuleCatalog? Runtime { get; init; }
    public required IReadOnlySet<LoadedAssembly> Sources { get; init; }
    public List<ModuleRecord> Producers { get; } = [];
    public Dictionary<string, string> TypeOwners { get; } = new(StringComparer.Ordinal);

    public static ModuleCatalog Discover(AssemblySet set, TypeNameFormatter formatter,
        List<Diagnostic> diagnostics, BindingTable? bindings = null)
    {
        var runtime = RuntimeModuleCatalog.TryLoad(set, formatter, diagnostics);
        var path = runtime?.Module.OutputPath ?? WhiteList.RuntimePath;
        var catalog = new ModuleCatalog
        {
            Runtime = runtime, Outputs = new(path, [path]),
            Sources = bindings?.Sources is { Count: > 0 } sources ? sources :
                set.Assemblies.Where(a => WhiteList.Find(a) != null).ToHashSet()
        };
        if (bindings is null) return catalog;
        var implementations = bindings.Entries.Select(e => e.SelfHosted).OfType<SelfHostedBinding>();
        foreach (var group in implementations.GroupBy(s =>
            (s.Assembly, Type: s.Assembly.Metadata.GetMethodDefinition(s.Handle).GetDeclaringType())))
        {
            var (assembly, type) = group.Key;
            var first = group.First();
            var module = ModuleScanner.Describe(assembly, type, first.ModulePath, formatter, diagnostics);
            var names = module.Names?.ToDictionary() ?? [];
            var exports = new Dictionary<string, MethodDefinitionHandle>(StringComparer.Ordinal);
            foreach (var source in group)
            {
                // 一份静态状态只能有一个归属。多个目标签名可以共用同一个 MethodDef 和导出。
                if (source.ModulePath != module.OutputPath ||
                    names.TryGetValue(source.Handle, out var prior) && prior != source.ExportName ||
                    exports.TryGetValue(source.ExportName, out var method) && method != source.Handle)
                {
                    diagnostics.Add(new(DiagnosticIds.InvalidContractArgument, DiagnosticSeverity.Error,
                        $"自举模块 {module.TypeName} 的路径或导出声明冲突：{source.ModulePath} / {source.ExportName}。"));
                    continue;
                }
                names[source.Handle] = source.ExportName;
                exports[source.ExportName] = source.Handle;
            }
            catalog.Producers.Add(module with { Names = names });
        }
        return catalog;
    }
}
