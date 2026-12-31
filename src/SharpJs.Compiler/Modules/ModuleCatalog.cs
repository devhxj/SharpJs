using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Modules;

/// <summary>ESM 声明由所属模块和本地名共同标识。不同文件可各自声明同名类。</summary>
internal readonly record struct ModuleSymbol(string Module, string Name);

/// <summary>用户模块作为入口，自举模块按声明归属和实际使用加入依赖图。</summary>
internal sealed class ModuleCatalog(AssemblySet set)
{
    public GeneratedModules Outputs { get; set; } = GeneratedModules.Empty;
    public required IReadOnlyList<ModuleRecord> Roots { get; init; }
    internal List<ModuleRecord[]> Files { get; } = [];
    public required ExternalMembers External { get; init; }
    public List<ModuleRecord> Producers { get; } = [];
    public Dictionary<(int Assembly, int Type), ModuleRecord> ByType { get; } = [];
    /// <summary>IR 中的闭合类型键在归属确定后才映射到 ESM 声明。不能仅凭短名反查类型或文件。</summary>
    internal Dictionary<string, ModuleSymbol> TypeOwners { get; } = new(StringComparer.Ordinal);

    internal IReadOnlySet<(ModuleSymbol Owner, string Method)> EmittedMembers(IReadOnlySet<(string Owner, string Method)> methods) =>
        methods.Where(m => TypeOwners.ContainsKey(m.Owner)).Select(m => (TypeOwners[m.Owner], m.Method)).ToHashSet();

    /// <summary>实现按生产映像和声明类型定位。输出路径在实际发射时才参与冲突检查。</summary>
    public string LocalName(SelfHostedBinding binding) => ByType[(set.IndexOf(binding.Assembly),
        MetadataTokens.GetToken(binding.Assembly.Metadata.GetMethodDefinition(binding.Handle).GetDeclaringType()))]
        .Symbols.Local(binding.Handle);

    public static ModuleCatalog Discover(AssemblySet set, TypeNameFormatter formatter,
        List<Diagnostic> diagnostics, BindingTable bindings, SourceSymbols symbols)
    {
        var external = new ExternalMembers(formatter, diagnostics);
        var files = ReadRoots(set, formatter, diagnostics, bindings, external, symbols);
        var catalog = new ModuleCatalog(set)
        {
            External = external,
            Roots = [.. files.SelectMany(file => file).OrderBy(m => m.Assembly.Name, StringComparer.Ordinal)
                .ThenBy(m => m.TypeName, StringComparer.Ordinal)]
        };
        foreach (var (assembly, source) in bindings.Sources)
            foreach (var declaration in source.Modules)
                catalog.Producers.Add(ModuleRecord.Describe(assembly, declaration, diagnostics));
        catalog.Files.AddRange(files);
        foreach (var producer in catalog.Producers) catalog.Files.Add([producer]);
        foreach (var file in catalog.Files)
        {
            ModuleRecord.AssignNames(file, formatter);
            foreach (var module in file)
                catalog.ByType.Add((set.IndexOf(module.Assembly), module.TypeToken), module);
        }
        return catalog;
    }

    /// <summary>应用根只来自业务程序集。已核实的内部映像由实际引用请求。</summary>
    private static List<ModuleRecord[]> ReadRoots(AssemblySet set, TypeNameFormatter formatter,
        List<Diagnostic> diagnostics, BindingTable bindings, ExternalMembers external, SourceSymbols symbols)
    {
        var files = new List<ModuleRecord[]>();
        // 闭合重载参数时可能按需加载定义映像。这些解析出的依赖不应改变正在枚举的入口集合。
        foreach (var assembly in set.Assemblies.ToArray())
        {
            // 按本次加载的映像排除整份声明，空表和只含排除项的生产者也不产生入口。
            if (WebProjection.IsPlatform(assembly) || bindings.IsProducer(assembly)) continue;
            var declarations = new List<(ModuleRecord Module, string? Document)>();
            // 模块身份属于类型。即使元数据重复标注，同一个类型也只能成为一个入口。
            foreach (var (handle, attribute) in ModuleRecord.Declarations(assembly, formatter).DistinctBy(d => d.Handle))
            {
                var typeName = assembly.TypeName(handle);
                if (external.Read(assembly, handle, attribute)) continue;
                if (!ModuleDeclaration.IsStaticClass(assembly.Metadata.GetTypeDefinition(handle)))
                    diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleNotStaticClass, DiagnosticSeverity.Error, $"模块类 {assembly.Name}::{typeName} 不是静态类（需要 abstract + sealed）。"));

                if (!attribute.ArgumentsComplete)
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UndecodableAttribute, DiagnosticSeverity.Warning, $"模块类 {assembly.Name}::{typeName} 的 [Chunk] 特性参数无法完整解码。"));

                // 只有无参构造器请求按文档定位。空字符串、null 和解码失败均不能隐式改用另一文件。
                var byDocument = attribute.ArgumentsComplete && attribute.Arguments.IsEmpty;
                var source = byDocument ? symbols.SourceModule(assembly, handle) : null;
                var rawPath = byDocument ? source?.Path
                    : attribute.ArgumentsComplete && attribute.Arguments is [string path] ? path : null;
                if (!ModuleOutputPath.TryNormalize(rawPath, out var normalizedPath, out var reason))
                {
                    if (byDocument && rawPath == null)
                        reason = "未找到声明文档，请提供匹配的 Portable PDB 或显式指定输出路径";
                    diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error, $"模块类 {assembly.Name}::{typeName} 输出路径无效（{reason}）；GOAL §4.1 要求有效的相对路径。"));
                }

                var declaration = ModuleDeclaration.Read(assembly, handle, normalizedPath, formatter);
                declarations.Add((ModuleRecord.Describe(assembly, declaration, diagnostics), source?.Document));
            }
            foreach (var group in ModuleOutputPath.GroupFiles(declarations, d => (d.Module.OutputPath, d.Document)))
                files.Add([.. group.Select(d => d.Module).OrderBy(m => m.TypeName, StringComparer.Ordinal)]);
        }

        var outputs = files.OrderBy(file => file[0].Assembly.Name, StringComparer.Ordinal)
            .ThenBy(file => file[0].TypeName, StringComparer.Ordinal)
            .Select(file => (Path: file[0].OutputPath, Owner: string.Join("、", file.Select(m => m.Assembly.Name + "::" + m.TypeName))));
        foreach (var (path, owners) in ModuleOutputPath.FindConflicts(outputs, static item => item.Path,
                     external: external.Files.Select(file => (Path: file, Owner: "[Chunk(Import)] " + file))))
        {
            var names = string.Join("、", owners.Select(module => module.Owner));
            diagnostics.Add(new Diagnostic(DiagnosticIds.DuplicateModulePath, DiagnosticSeverity.Error, $"输出路径 {path} 存在冲突，涉及模块类 {names}。"));
        }

        return files;
    }
}
