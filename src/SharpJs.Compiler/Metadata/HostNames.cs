using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

/// <summary>由平台清单生成器与调用解析共同使用的宿主路径规则。调用方先核实宿主身份。</summary>
internal static class HostNames
{
    internal static string? Name(LoadedAssembly image, EntityHandle member, TypeNameFormatter formatter) =>
        AttributeDecoder.Decode(image, image.Metadata.GetCustomAttributes(member), formatter, ContractNames.ESNameAttribute)
            .FirstOrDefault() is { ArgumentsComplete: true, Arguments: [string name] } ? name : null;

    /// <summary>从内向外拼接名称。Boundary 本身没有构造器，直接挂在它上面的静态成员取自全局对象。</summary>
    internal static string? Path(LoadedAssembly image, TypeDefinitionHandle type, TypeNameFormatter formatter)
    {
        string? path = null;
        for (var current = type; !current.IsNil; current = image.Metadata.GetTypeDefinition(current).GetDeclaringType())
        {
            var attributes = image.Metadata.GetTypeDefinition(current).GetCustomAttributes();
            if (AttributeDecoder.Decode(image, attributes, formatter, ContractNames.BoundaryAttribute).Any())
                return path ?? "globalThis";
            if (Name(image, current, formatter) is not { Length: > 0 } part) return null;
            path = path == null ? part : part + "." + path;
        }
        return path;
    }
}
