using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>区分核心类型的合法声明范围和编译器可识别的框架库。</summary>
/// <remarks>
/// 引用程序集中的 TypeRef 可经门面转发到核心库。Nullable 和 Object 的身份检查
/// 只接受核心库及其门面，不能因为某个库也有内建操作就放宽这项检查。
/// </remarks>
internal static partial class FrameworkAssembly
{
    internal static bool IsCore(string? name) =>
        name is "System.Private.CoreLib" or "System.Runtime" or "mscorlib" or "netstandard";

    internal static bool IsFramework(string? name) => name != null && Identities.ContainsKey(name);

    /// <summary>签名分类只能读取声明映像。命名原语必须来自核心库或其门面，同名业务定义没有原语表示。</summary>
    internal static bool IsCoreScope(TypeInfo type) => IsFrameworkScope(type, coreOnly: true);

    internal static bool IsCoreDefinition(LoadedAssembly assembly) => IsCore(assembly.Name) && IsFramework(assembly);

    /// <summary>IntrinsicAttribute 是核心库的内部契约。只认当前映像内实际标记类型的构造器。</summary>
    internal static bool IsIntrinsic(LoadedAssembly assembly, CustomAttributeHandleCollection attributes)
    {
        if (!assembly.TryFindType("System.Runtime.CompilerServices.IntrinsicAttribute", out var marker)) return false;
        var metadata = assembly.Metadata;
        foreach (var handle in attributes)
        {
            var constructor = metadata.GetCustomAttribute(handle).Constructor;
            if (constructor.Kind == HandleKind.MethodDefinition &&
                metadata.GetMethodDefinition((MethodDefinitionHandle)constructor).GetDeclaringType() == marker)
                return true;
        }
        return false;
    }

    /// <summary>按声明范围核实定义或引用。有程序集集合时优先使用转发后的定义。</summary>
    internal static bool IsFrameworkScope(TypeInfo type, bool coreOnly = false)
    {
        if (type.Owner is not { } owner) return false;
        if (type.Source == TypeSource.Definition)
            return coreOnly ? IsCoreDefinition(owner) : IsFramework(owner);
        if (type.ReferenceAssembly is not { } reference) return false;
        var name = owner.Metadata.GetString(reference.Name);
        if (coreOnly && !IsCore(name)) return false;
        // 未签名引用没有足够的身份信息，不能仅凭简单名继承框架语义。
        if (reference.PublicKeyOrToken.IsNil) return false;
        return Identities.TryGetValue(name, out var expected) &&
            reference.GetAssemblyName().GetPublicKeyToken().AsSpan().SequenceEqual(expected);
    }

    /// <summary>按实际映像缓存公钥标记，编译器和分析器使用相同的框架身份清单。</summary>
    internal static bool IsFramework(LoadedAssembly assembly) =>
        assembly.Metadata.IsAssembly && Identities.TryGetValue(assembly.Name, out var expected) &&
        assembly.PublicKeyToken.SequenceEqual(expected);
}
