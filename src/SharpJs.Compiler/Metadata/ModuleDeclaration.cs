using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

/// <summary>一个映像中的模块路径和显式名称。自举和应用模块都从当前映像解析。</summary>
/// <remarks>声明只在当前映像内有效。直接调用、函数指针、字段地址和导出都消费同一组名称。</remarks>
internal sealed record ModuleDeclaration(int TypeToken, string Path)
{
    internal static bool IsStaticClass(TypeDefinition definition) =>
        (definition.Attributes & (TypeAttributes.Abstract | TypeAttributes.Sealed)) ==
        (TypeAttributes.Abstract | TypeAttributes.Sealed);

    public Dictionary<EntityHandle, string> Names { get; } = [];

    internal static string? ProducerPath(LoadedAssembly assembly, TypeDefinitionHandle handle, TypeNameFormatter formatter)
    {
        var attribute = AttributeDecoder.Decode(assembly, assembly.Metadata.GetTypeDefinition(handle).GetCustomAttributes(),
            formatter, ContractNames.ChunkAttribute).FirstOrDefault();
        if (attribute == null) return null;
        if (!attribute.ArgumentsComplete || attribute.Arguments is not [string raw] ||
            !ModuleOutputPath.TryNormalize(raw, out var path, out _))
            throw new InvalidDataException($"Invalid Chunk path for {assembly.Name}::{assembly.TypeName(handle)}.");
        return path;
    }

    public static ModuleDeclaration Read(LoadedAssembly assembly, TypeDefinitionHandle handle, string path,
        TypeNameFormatter formatter)
    {
        var module = new ModuleDeclaration(MetadataTokens.GetToken(handle), path);
        var metadata = assembly.Metadata;
        var definition = metadata.GetTypeDefinition(handle);
        foreach (var field in definition.GetFields()) ReadName(field);
        foreach (var method in definition.GetMethods())
        {
            ReadName(method);
            foreach (var parameter in metadata.GetMethodDefinition(method).GetParameters())
                ReadName(parameter);
        }
        foreach (var property in definition.GetProperties())
        {
            if (AttributeDecoder.WireName(assembly, property, formatter) is not { } name) continue;
            var accessors = metadata.GetPropertyDefinition(property).GetAccessors();
            // 访问器自己的 Wire 优先于从属性名推导的默认名称。
            if (!accessors.Getter.IsNil) module.Names.TryAdd(accessors.Getter, "get_" + name);
            if (!accessors.Setter.IsNil) module.Names.TryAdd(accessors.Setter, "set_" + name);
        }
        return module;

        string? ReadName(EntityHandle member)
        {
            foreach (var attribute in AttributeDecoder.Decode(assembly, metadata.GetCustomAttributes(member),
                         formatter, ContractNames.WireAttribute))
            {
                // 保留解码失败的声明。只有最终的成员名参与标识符校验和分配。
                var name = attribute.ArgumentsComplete && attribute.Arguments is [string value] ? value : string.Empty;
                module.Names.Add(member, name);
                return name;
            }
            return null;
        }
    }
}
