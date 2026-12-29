using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>依据签名原语、声明范围和转发后的定义识别核心类型。用户定义的同名类型不能接管框架操作。</summary>
internal static class FrameworkTypeInfo
{
    /// <summary>从已解析的核心库取定义。签名中的 ELEMENT_TYPE 原语本身没有可供分派的 TypeRef。</summary>
    internal static bool TryFindCoreType(AssemblySet set, string name, out LoadedAssembly image, out TypeDefinitionHandle type)
    {
        foreach (var assembly in set.Assemblies)
            if (FrameworkAssembly.IsCoreDefinition(assembly) && assembly.TryFindType(name, out type))
            {
                image = assembly;
                return true;
            }
        image = null!;
        type = default;
        return false;
    }

    internal static bool IsCoreIdentity(AssemblySet set, LoadedAssembly owner, TypeInfo type, string fullName)
    {
        if (!type.IsNamed || type.DefinitionName != fullName) return false;
        return TypeFacts.TryResolve(set, owner, type, out var assembly, out var definition)
            ? FrameworkAssembly.IsCoreDefinition(assembly) && assembly.TypeName(definition) == fullName
            : FrameworkAssembly.IsCoreScope(type);
    }

    internal static bool IsObject(AssemblySet set, LoadedAssembly owner, TypeInfo type) =>
        type is { Source: TypeSource.Other, Display: "object" } || IsCoreIdentity(set, owner, type, typeof(object).FullName!);

    internal static bool IsString(AssemblySet set, LoadedAssembly owner, TypeInfo type) =>
        type is { Source: TypeSource.Other, Display: "string" } || IsCoreIdentity(set, owner, type, typeof(string).FullName!);

    internal static bool IsIEquatable(AssemblySet set, LoadedAssembly owner, TypeInfo type) =>
        IsCoreIdentity(set, owner, type, typeof(IEquatable<>).FullName!);

    internal static bool IsKeyValuePair(AssemblySet set, LoadedAssembly owner, TypeInfo type) =>
        type.Args.Length == 2 && IsCoreIdentity(set, owner, type, typeof(KeyValuePair<,>).FullName!);

    /// <summary>以分量存储的框架值没有托管原型，仍能接收对象槽调用。</summary>
    internal static bool IsComponentValue(AssemblySet set, LoadedAssembly owner, TypeInfo type) =>
        IsKeyValuePair(set, owner, type) || IsValueTuple(set, owner, type, out _);

    // 第八项是嵌套元组 Rest。使用完整定义和元数，拒绝同前缀的类型及开放定义。
    private static readonly Type[] Tuples = [typeof(ValueTuple), typeof(ValueTuple<>), typeof(ValueTuple<,>),
        typeof(ValueTuple<,,>), typeof(ValueTuple<,,,>), typeof(ValueTuple<,,,,>), typeof(ValueTuple<,,,,,>),
        typeof(ValueTuple<,,,,,,>), typeof(ValueTuple<,,,,,,,>)];

    internal static bool IsValueTuple(TypeInfo type) =>
        type.Args.Length < Tuples.Length && type.DefinitionName == Tuples[type.Args.Length].FullName &&
        FrameworkAssembly.IsCoreScope(type);

    internal static bool IsValueTuple(AssemblySet set, LoadedAssembly owner, TypeInfo type, out int arity)
    {
        arity = type.Args.Length;
        return arity < Tuples.Length && IsCoreIdentity(set, owner, type, Tuples[arity].FullName!);
    }

    /// <summary>不同元数据映像的句柄不能直接比较。先还原命名类型，再递归比较闭合参数。</summary>
    internal static bool SameType(AssemblySet set, LoadedAssembly owner, TypeInfo left, TypeInfo right)
    {
        if (TypeShapeInfo.SameSignature(left, right)) return true;
        if (left.Args.Length != right.Args.Length) return false;
        if (left.IsNamed && right.IsNamed)
        {
            if (!TypeFacts.TryResolve(set, owner, left, out var a, out var x) ||
                !TypeFacts.TryResolve(set, owner, right, out var b, out var y) || a != b || x != y) return false;
        }
        else if (left.Source != TypeSource.Other || right.Source != TypeSource.Other ||
            left.Args.IsEmpty || left.Display != right.Display) return false;
        for (int i = 0; i < left.Args.Length; i++)
            if (!SameType(set, owner, left.Args[i], right.Args[i])) return false;
        return true;
    }
}
