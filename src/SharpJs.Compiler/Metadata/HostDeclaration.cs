using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

/// <summary>宿主声明及其名称根。平台清单生成器与调用解析共用同一条声明链。</summary>
/// <remarks>生成器传入构建时的平台映像。编译器先由 WebProjection 核实映像身份，业务声明不能注册宿主。</remarks>
internal readonly record struct HostDeclaration(LoadedAssembly Image, TypeDefinitionHandle Type, TypeDefinitionHandle Root)
{
    internal const string GlobalObject = "globalThis";

    internal static HostDeclaration? Resolve(LoadedAssembly image, TypeDefinitionHandle type)
    {
        var reader = image.Metadata;
        for (var current = type; !current.IsNil; current = reader.GetTypeDefinition(current).GetDeclaringType())
        {
            if (!reader.GetTypeDefinition(current).GetCustomAttributes().Any(a =>
                    image.AttributeTypeName(reader.GetCustomAttribute(a).Constructor) == ContractNames.RealmAttribute))
                continue;

            // 根可以只是容器。嵌套的原生对象通过公开的原生成员声明其形状，
            // 相邻的枚举、选项记录和编译器合成的扩展辅助类型不改变表示。
            if (current != type && !reader.GetTypeDefinition(type).GetMethods().Any(handle =>
                    IsPublicNative(reader.GetMethodDefinition(handle)))) return null;
            return new(image, type, current);
        }
        return null;
    }

    // 委托的 Invoke 等方法也没有 CIL，但由 CLR 的委托协议提供，不能当作宿主 extern。
    internal static bool IsNative(MethodDefinition method) =>
        method.RelativeVirtualAddress == 0 &&
        (method.ImplAttributes & MethodImplAttributes.CodeTypeMask) != MethodImplAttributes.Runtime;

    internal static bool IsPublicNative(MethodDefinition method) =>
        (method.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public && IsNative(method);

    /// <summary>从声明向上拼接至根，包含根本身。任一级缺少名称时，宿主实例仍可使用，但没有全局路径。</summary>
    internal string? Path(TypeNameFormatter formatter)
    {
        string? path = null;
        for (var current = Type; ; current = Image.Metadata.GetTypeDefinition(current).GetDeclaringType())
        {
            if (AttributeDecoder.WireName(Image, current, formatter) is not { Length: > 0 } part) return null;
            path = path == null ? part : part + "." + path;
            if (current == Root) return path;
        }
    }

    /// <summary>全局容器上的扩展可指定独立接收者。this.* 使用首个实参，其余路径的根需要保留为全局名。</summary>
    internal static (string? Receiver, string Name) StaticMember(string? global, string name)
    {
        if (global != GlobalObject) return (global, name);
        var separator = name.LastIndexOf('.');
        if (separator <= 0) return (global, name);
        var receiver = name[..separator];
        return (receiver == "this" ? null : receiver, name[(separator + 1)..]);
    }
}
