using System.Reflection;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Modules;

/// <summary>用户模块作为入口，自举模块按声明归属和实际使用加入依赖图。</summary>
internal sealed class ModuleCatalog
{
    public GeneratedModules Outputs { get; set; } = GeneratedModules.Empty;
    public required IReadOnlyList<ModuleRecord> Roots { get; init; }
    public List<ModuleRecord> Producers { get; } = [];
    public Dictionary<(int Assembly, int Type), ModuleRecord> ByType { get; } = [];
    public Dictionary<string, string> TypeOwners { get; } = new(StringComparer.Ordinal);

    public static ModuleCatalog Discover(AssemblySet set, TypeNameFormatter formatter,
        List<Diagnostic> diagnostics, BindingTable bindings)
    {
        var catalog = new ModuleCatalog { Roots = ReadRoots(set, formatter, diagnostics, bindings) };
        foreach (var (assembly, source) in bindings.Sources)
            foreach (var declaration in source.Modules)
                catalog.Producers.Add(ModuleRecord.Describe(assembly, declaration, diagnostics));
        foreach (var module in catalog.Roots.Concat(catalog.Producers))
            catalog.ByType.Add((set.IndexOf(module.Assembly), module.TypeToken), module);
        return catalog;
    }

    /// <summary>应用根只来自业务程序集。已核实的内部映像由实际引用请求。</summary>
    private static List<ModuleRecord> ReadRoots(AssemblySet set, TypeNameFormatter formatter,
        List<Diagnostic> diagnostics, BindingTable bindings)
    {
        var modules = new List<ModuleRecord>();
        foreach (var assembly in set.Assemblies)
        {
            // 按本次加载的映像排除整份声明，空表和只含排除项的生产者也不产生入口。
            if (WebProjection.IsPlatform(assembly) || bindings.IsProducer(assembly)) continue;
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
                if (!ModuleOutputPath.TryNormalize(rawPath, out var normalizedPath, out var reason))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error, $"模块类 {assembly.Name}::{typeName} 输出路径无效（{reason}）；GOAL §4.1 要求有效的相对路径。"));
                }

                modules.Add(ModuleRecord.Describe(assembly, ModuleDeclaration.Read(assembly, handle, normalizedPath, formatter), diagnostics));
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
