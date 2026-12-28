using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Modules;

/// <summary>用同一份已核实的声明表区分用户入口、自举实现和运行时模块。实际调用决定输出依赖。</summary>
internal sealed class ModuleCatalog
{
    public required GeneratedModules Outputs { get; set; }
    public RuntimeModuleCatalog? Runtime { get; init; }
    public required IReadOnlyList<ModuleRecord> Roots { get; init; }
    public List<ModuleRecord> Producers { get; } = [];
    public Dictionary<string, string> TypeOwners { get; } = new(StringComparer.Ordinal);

    public static ModuleCatalog Discover(AssemblySet set, TypeNameFormatter formatter,
        List<Diagnostic> diagnostics, BindingTable bindings)
    {
        var runtime = RuntimeModuleCatalog.TryLoad(set, formatter, diagnostics);
        var path = runtime?.Module.OutputPath ?? WhiteList.RuntimePath;
        var outputs = new GeneratedModules(path, [path]);
        var catalog = new ModuleCatalog
        {
            Runtime = runtime, Outputs = outputs,
            Roots = ReadRoots(set, formatter, diagnostics, bindings, outputs)
        };
        var implementations = bindings.Entries.Select(e => e.SelfHosted).OfType<SelfHostedBinding>().Where(s => !s.IsRuntime);
        foreach (var group in implementations.GroupBy(s =>
            (s.Assembly, Type: s.Assembly.Metadata.GetMethodDefinition(s.Handle).GetDeclaringType())))
        {
            var (assembly, type) = group.Key;
            var first = group.First();
            var module = ModuleRecord.Describe(assembly, type, first.ModulePath, formatter, diagnostics);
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

    /// <summary>应用根只来自业务程序集。已核实的内部映像由实际引用请求。</summary>
    private static List<ModuleRecord> ReadRoots(AssemblySet set, TypeNameFormatter formatter,
        List<Diagnostic> diagnostics, BindingTable bindings, GeneratedModules outputs)
    {
        var modules = new List<ModuleRecord>();
        foreach (var assembly in set.Assemblies)
        {
            // 按本次加载的映像排除整份声明，空表和只含排除项的生产者也不产生入口。
            if (WebProjection.IsPlatform(assembly) || bindings.Sources.Contains(assembly)) continue;
            // 模块身份属于类型。即使元数据重复标注，同一个类型也只能成为一个入口。
            foreach (var (handle, attribute) in ModuleRecord.Declarations(assembly, formatter).DistinctBy(d => d.Handle))
            {
                var typeName = assembly.TypeName(handle);
                var attributes = assembly.Metadata.GetTypeDefinition(handle).Attributes;
                if (!attributes.HasFlag(TypeAttributes.Abstract) || !attributes.HasFlag(TypeAttributes.Sealed))
                    diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleNotStaticClass, DiagnosticSeverity.Error, $"模块类 {assembly.Name}::{typeName} 不是静态类（需要 abstract + sealed）。"));

                if (!attribute.ArgumentsComplete)
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UndecodableAttribute, DiagnosticSeverity.Warning, $"模块类 {assembly.Name}::{typeName} 的 [ESModule] 特性参数无法完整解码。"));

                var rawPath = attribute.ArgumentsComplete && attribute.Arguments.Length > 0 ? attribute.Arguments[0] as string : null;
                if (!ModuleOutputPath.TryNormalize(rawPath, out var normalizedPath, out var reason, outputs.Paths))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error, $"模块类 {assembly.Name}::{typeName} 输出路径无效（{reason}）；GOAL §4.1 要求有效的相对路径。"));
                }

                modules.Add(ModuleRecord.Describe(assembly, handle, normalizedPath, formatter, diagnostics));
            }
        }

        modules.Sort(static (left, right) =>
        {
            var byAssembly = string.CompareOrdinal(left.Assembly.Name, right.Assembly.Name);
            return byAssembly != 0 ? byAssembly : string.CompareOrdinal(left.TypeName, right.TypeName);
        });

        foreach (var (path, owners) in ModuleOutputPath.FindConflicts(modules, static module => module.OutputPath))
        {
            var names = string.Join("、", owners.Select(module => module.Assembly.Name + "::" + module.TypeName));
            diagnostics.Add(new Diagnostic(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error, $"输出路径 {path} 存在冲突，涉及模块类 {names}。"));
        }

        return modules;
    }
}
