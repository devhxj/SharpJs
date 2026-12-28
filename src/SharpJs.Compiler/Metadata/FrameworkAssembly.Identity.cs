using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

internal static partial class FrameworkAssembly
{
    private static readonly ConditionalWeakTable<LoadedAssembly, byte[]> Tokens = new();

    /// <summary>优先核实转发后的定义。没有实现程序集时仅使用引用携带的框架身份。</summary>
    internal static bool IsFramework(AssemblySet set, TypeInfo type)
    {
        if (type.Source == TypeSource.Other) return TypeShapeInfo.PrimitiveCode(type) != default;
        if (type.Owner is not { } source) return false;
        if (TypeFacts.TryResolve(set, source, type, out var definition, out _)) return IsFramework(definition);
        return IsFrameworkScope(type);
    }

    /// <summary>签名分类只能读取声明映像。命名原语必须来自核心库或其门面，同名业务定义没有原语表示。</summary>
    internal static bool IsCoreScope(TypeInfo type) => IsFrameworkScope(type, coreOnly: true);

    internal static bool IsCoreDefinition(LoadedAssembly assembly) => IsCore(assembly.Name) && IsFramework(assembly);

    /// <summary>按声明范围核实定义或引用。有程序集集合时优先使用转发后的定义。</summary>
    internal static bool IsFrameworkScope(TypeInfo type, bool coreOnly = false)
    {
        if (type.Owner is not { } owner) return false;
        if (type.Source == TypeSource.Definition)
            return coreOnly ? IsCoreDefinition(owner) : IsFramework(owner);
        if (type.ReferenceAssembly is not { } reference) return false;
        var name = owner.Metadata.GetString(reference.Name);
        if (coreOnly && !IsCore(name)) return false;
        // 无强名称的引用只能按已支持的框架门面查找。若已给出公钥标记，则不能忽略不匹配。
        if (reference.PublicKeyOrToken.IsNil) return IsFramework(name);
        return WhiteList.FrameworkAssemblies.TryGetValue(name, out var expected) &&
            reference.GetAssemblyName().GetPublicKeyToken().AsSpan().SequenceEqual(expected);
    }

    /// <summary>按实际映像缓存公钥标记，编译器和分析器使用相同的框架身份清单。</summary>
    internal static bool IsFramework(LoadedAssembly assembly) =>
        assembly.Metadata.IsAssembly && WhiteList.FrameworkAssemblies.TryGetValue(assembly.Name, out var expected) &&
        Tokens.GetValue(assembly, static a => a.Metadata.GetAssemblyDefinition().GetAssemblyName().GetPublicKeyToken() ?? [])
            .AsSpan().SequenceEqual(expected);
}
