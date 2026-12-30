using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

internal static partial class FrameworkAssembly
{
    /// <summary>优先核实转发后的定义。没有实现程序集时仅使用引用携带的框架身份。</summary>
    internal static bool IsFramework(AssemblySet set, TypeInfo type)
    {
        if (type.Source == TypeSource.Other) return TypeShapeInfo.PrimitiveCode(type) != default;
        if (type.Owner is not { } source) return false;
        if (TypeFacts.TryResolve(set, source, type, out var definition, out _)) return IsFramework(definition);
        return IsFrameworkScope(type);
    }

    private static IReadOnlyDictionary<string, byte[]> Identities => WhiteList.FrameworkAssemblies;
}
