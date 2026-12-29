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

    /// <summary>读取应用声明的模块路径。自举模块由生成器提供同一映像中的声明索引。</summary>
    internal static IEnumerable<(TypeDefinitionHandle Handle, DecodedAttribute Attribute)> Declarations(
        LoadedAssembly assembly, TypeNameFormatter formatter)
    {
        foreach (var handle in assembly.Metadata.TypeDefinitions)
            foreach (var attribute in AttributeDecoder.Decode(assembly,
                assembly.Metadata.GetTypeDefinition(handle).GetCustomAttributes(), formatter, ContractNames.ESModuleAttribute))
                yield return (handle, attribute);
    }

    internal static ModuleRecord Describe(LoadedAssembly assembly, ModuleDeclaration declaration, List<Diagnostic> diagnostics)
    {
        var handle = (TypeDefinitionHandle)MetadataTokens.EntityHandle(declaration.TypeToken);
        var typeName = assembly.TypeName(handle);
        foreach (var (member, name) in declaration.Names)
        {
            if (name.Length == 0 || JsIdentifier.ModuleMember(name) != name)
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidContractArgument, DiagnosticSeverity.Error,
                    $"{typeName} 的成员 0x{MetadataTokens.GetToken(member):X8} 的 [ESName] 需要有效且未保留的 JS 标识符。"));
        }
        return new ModuleRecord(assembly, handle, declaration.TypeToken, typeName, declaration.Path)
            { Names = declaration.Names.Count == 0 ? null : declaration.Names };
    }
}
