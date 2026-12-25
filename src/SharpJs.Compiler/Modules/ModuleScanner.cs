using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Modules;

/// <summary>A class marked <c>[ESModule]</c>: one output module (GOAL D1). <see cref="OutputPath"/> is empty when the attribute gave none or an invalid path.</summary>
public sealed record ModuleRecord(LoadedAssembly Assembly, TypeDefinitionHandle TypeHandle, int TypeToken, string TypeName, string OutputPath)
{
    internal static bool IsExport(MethodDefinition method) =>
        (method.Attributes & (MethodAttributes.MemberAccessMask | MethodAttributes.Static)) ==
        (MethodAttributes.Public | MethodAttributes.Static);

    // Resolve once per module. All uses, including ldftn, ldsflda and declarations,
    // must see the same spelling even when the declaring assembly is a reference.
    internal IReadOnlyDictionary<EntityHandle, string>? Names { get; init; }
    internal string NameOf(EntityHandle handle, string fallback) =>
        Names is not null && Names.TryGetValue(handle, out var name) ? name : fallback;
}

/// <summary>Pipeline stage [2]: finds module classes by attribute full name (GOAL §4.1).</summary>
public static class ModuleScanner
{
    public const string AttributeFullName = ContractNames.ESModuleAttribute;

    internal static ModuleRecord Describe(LoadedAssembly assembly, TypeDefinitionHandle handle, string path,
        TypeNameFormatter formatter, List<Diagnostic> diagnostics)
    {
        var metadata = assembly.Metadata;
        var definition = metadata.GetTypeDefinition(handle);
        Dictionary<EntityHandle, string>? names = null;
        foreach (var field in definition.GetFields()) ReadName(field);
        foreach (var method in definition.GetMethods())
        {
            ReadName(method);
            foreach (var parameter in metadata.GetMethodDefinition(method).GetParameters())
                ReadName(parameter);
        }
        foreach (var property in definition.GetProperties())
        {
            if (ReadName(property) is not { } name) continue;
            var accessors = metadata.GetPropertyDefinition(property).GetAccessors();
            if (!accessors.Getter.IsNil) names!.TryAdd(accessors.Getter, "get_" + name);
            if (!accessors.Setter.IsNil) names!.TryAdd(accessors.Setter, "set_" + name);
        }
        return new ModuleRecord(assembly, handle, MetadataTokens.GetToken(handle), assembly.TypeName(handle), path)
            { Names = names };

        string? ReadName(EntityHandle member)
        {
            foreach (var attribute in AttributeDecoder.Decode(assembly, metadata.GetCustomAttributes(member),
                         formatter, ContractNames.ESNameAttribute))
            {
                if (attribute.ArgumentsComplete && attribute.Arguments is [string name] &&
                    name.Length > 0 && JsIdentifier.ModuleMember(name) == name)
                {
                    (names ??= []).Add(member, name);
                    return name;
                }
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidContractArgument, DiagnosticSeverity.Error,
                    $"{assembly.TypeName(handle)} 的成员 0x{MetadataTokens.GetToken(member):X8} 的 [ESName] 需要有效且未保留的 JS 标识符。"));
            }
            return null;
        }
    }

    /// <summary>按程序集和类型名返回用户模块，并报告无效声明、输出路径冲突和保留名。</summary>
    /// <remarks>错误模块仍参与冲突检测。调用方必须在发射前检查诊断。</remarks>
    public static List<ModuleRecord> Scan(AssemblySet set, TypeNameFormatter formatter, List<Diagnostic> diagnostics)
        => Scan(set, formatter, diagnostics, ModuleCatalog.Discover(set, formatter, diagnostics).Outputs);

    internal static List<ModuleRecord> Scan(AssemblySet set, TypeNameFormatter formatter,
        List<Diagnostic> diagnostics, GeneratedModules generated)
    {
        var reserved = generated.Paths;
        var modules = new List<ModuleRecord>();
        foreach (var assembly in set.Assemblies)
        {
            // The runtime assembly is a compiler support source. Its helpers are lowered on demand
            // into the canonical runtime.mjs module by JsEmitter.EmitRuntime.
            if (RuntimeModuleCatalog.IsRuntimeAssembly(assembly)) continue;
            // 只对生成期已经检查过的同一映像跳过空扫描。用户替换绑定程序集后仍要检查全部模块。
            if (WhiteList.Find(assembly.Name, BindingDeclarations.ModuleVersionId(assembly)) is { HasModules: false }) continue;
            foreach (var handle in assembly.Metadata.TypeDefinitions)
            {
                var definition = assembly.Metadata.GetTypeDefinition(handle);
                var attribute = AttributeDecoder.Decode(assembly, definition.GetCustomAttributes(), formatter,
                    AttributeFullName).FirstOrDefault();
                if (attribute is null) continue;

                var typeName = assembly.TypeName(handle);
                var attributes = definition.Attributes;
                if (!attributes.HasFlag(TypeAttributes.Abstract) || !attributes.HasFlag(TypeAttributes.Sealed))
                    diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleNotStaticClass, DiagnosticSeverity.Error, $"模块类 {assembly.Name}::{typeName} 不是静态类（需要 abstract + sealed）。"));

                if (!attribute.ArgumentsComplete)
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UndecodableAttribute, DiagnosticSeverity.Warning, $"模块类 {assembly.Name}::{typeName} 的 [ESModule] 特性参数无法完整解码。"));

                var rawPath = attribute.ArgumentsComplete && attribute.Arguments.Length > 0 ? attribute.Arguments[0] as string : null;
                if (!ModuleOutputPath.TryNormalize(rawPath, out var normalizedPath, out var reason, reserved))
                {
                    diagnostics.Add(new Diagnostic(DiagnosticIds.ModuleWithoutPath, DiagnosticSeverity.Error, $"模块类 {assembly.Name}::{typeName} 输出路径无效（{reason}）；GOAL §4.1 要求有效的相对路径。"));
                }

                modules.Add(Describe(assembly, handle, normalizedPath, formatter, diagnostics));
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
