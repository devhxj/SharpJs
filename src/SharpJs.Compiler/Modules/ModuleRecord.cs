using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Modules;

/// <summary>按映像和类型标识一个声明模块。用户入口未提供有效路径时，<see cref="OutputPath"/> 为空。</summary>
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

    /// <summary>入口和运行时从同一份元数据读取模块声明，各自校验路径和声明数量。</summary>
    internal static IEnumerable<(TypeDefinitionHandle Handle, DecodedAttribute Attribute)> Declarations(
        LoadedAssembly assembly, TypeNameFormatter formatter)
    {
        foreach (var handle in assembly.Metadata.TypeDefinitions)
            foreach (var attribute in AttributeDecoder.Decode(assembly,
                assembly.Metadata.GetTypeDefinition(handle).GetCustomAttributes(), formatter, ContractNames.ESModuleAttribute))
                yield return (handle, attribute);
    }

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
}
