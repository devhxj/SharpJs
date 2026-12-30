using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Modules;

/// <summary>按 <see cref="Name"/> 调用时，仅当 <see cref="SignatureHash"/> 非空才在业务实参前传它。</summary>
/// <remarks>每个公开实现都可以按 <see cref="Implementation"/> 直接调用。CIL 的 call 和 ldftn 已经选定了这个目标。
/// 例如只有 Find(int) 和 Find(double) 时，JS 都接收 number，两个导出各用自己的名称，不需要选择参数。</remarks>
public readonly record struct ExportedMember(string Name, string Implementation, string? SignatureHash)
{
    /// <summary>同名公开方法的 CIL 声明。JS 参数类型相同时仍可据此找到指定的实现。</summary>
    public string? CilSignature { get; internal init; }
}

/// <summary>按映像和类型标识一个声明模块。用户入口未提供有效路径时，<see cref="OutputPath"/> 为空。</summary>
public sealed record ModuleRecord(LoadedAssembly Assembly, TypeDefinitionHandle TypeHandle, int TypeToken, string TypeName, string OutputPath)
{
    internal static bool IsExport(MethodDefinition method) =>
        (method.Attributes & (MethodAttributes.MemberAccessMask | MethodAttributes.Static)) ==
        (MethodAttributes.Public | MethodAttributes.Static);

    // Resolve once per module. All uses, including ldftn, ldsflda and declarations,
    // must see the same spelling even when the declaring assembly is a reference.
    internal IReadOnlyDictionary<EntityHandle, string>? Names { get; init; }
    internal ModuleNamePlan Symbols { get; private set; } = null!;

    /// <summary>按当前映像内的成员句柄查询公开字段和方法的 JS 调用契约。</summary>
    /// <remarks>名称由声明与签名决定。查询无需重新读取 PE，关闭编译会话后仍可使用。</remarks>
    public IReadOnlyDictionary<EntityHandle, ExportedMember> Exports =>
        Symbols?.Exports ?? System.Collections.Immutable.ImmutableDictionary<EntityHandle, ExportedMember>.Empty;

    internal string NameOf(EntityHandle handle, string fallback) =>
        Names is not null && Names.TryGetValue(handle, out var name) ? name : fallback;

    /// <summary>读取应用声明的模块路径。自举模块由生成器提供同一映像中的声明索引。</summary>
    internal static IEnumerable<(TypeDefinitionHandle Handle, DecodedAttribute Attribute)> Declarations(
        LoadedAssembly assembly, TypeNameFormatter formatter)
    {
        foreach (var handle in assembly.Metadata.TypeDefinitions)
            foreach (var attribute in AttributeDecoder.Decode(assembly,
                assembly.Metadata.GetTypeDefinition(handle).GetCustomAttributes(), formatter, ContractNames.ChunkAttribute))
                yield return (handle, attribute);
    }

    internal static ModuleRecord Describe(LoadedAssembly assembly, ModuleDeclaration declaration, TypeNameFormatter formatter,
        List<Diagnostic> diagnostics)
    {
        var handle = (TypeDefinitionHandle)MetadataTokens.EntityHandle(declaration.TypeToken);
        var typeName = assembly.TypeName(handle);
        foreach (var (member, name) in declaration.Names)
        {
            if (!JsIdentifier.IsIdentifierName(name))
                diagnostics.Add(new Diagnostic(DiagnosticIds.InvalidContractArgument, DiagnosticSeverity.Error,
                    $"{typeName} 的成员 0x{MetadataTokens.GetToken(member):X8} 的 [Wire] 需要有效的 JS 标识符。"));
        }
        var module = new ModuleRecord(assembly, handle, declaration.TypeToken, typeName, declaration.Path)
            { Names = declaration.Names.Count == 0 ? null : declaration.Names };
        module.Symbols = ModuleNamePlan.Create(module, formatter);
        return module;
    }
}
