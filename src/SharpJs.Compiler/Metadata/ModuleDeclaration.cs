using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

/// <summary>一个映像中的模块路径和显式名称。自举模块在构建时读取，应用模块在编译入口读取。</summary>
/// <remarks>只保存元数据令牌。打开相同映像后，直接调用、函数指针、字段地址和导出都消费同一组名称。</remarks>
internal sealed record ModuleDeclaration(int TypeToken, string Path)
{
    public Dictionary<EntityHandle, string> Names { get; } = [];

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
            if (ReadName(property) is not { } name) continue;
            var accessors = metadata.GetPropertyDefinition(property).GetAccessors();
            // 访问器自己的 ESName 优先于从属性名推导的默认名称。
            if (!accessors.Getter.IsNil) module.Names.TryAdd(accessors.Getter, "get_" + name);
            if (!accessors.Setter.IsNil) module.Names.TryAdd(accessors.Setter, "set_" + name);
        }
        return module;

        string? ReadName(EntityHandle member)
        {
            foreach (var attribute in AttributeDecoder.Decode(assembly, metadata.GetCustomAttributes(member),
                         formatter, ContractNames.ESNameAttribute))
            {
                // 保留解码失败的声明。全局保留名要在平台表和白名单均已就绪时统一校验。
                var name = attribute.ArgumentsComplete && attribute.Arguments is [string value] ? value : string.Empty;
                module.Names.Add(member, name);
                return name;
            }
            return null;
        }
    }
}
