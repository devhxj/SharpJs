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
        type == PrimitiveSignature.Decode(PrimitiveTypeCode.Object) || IsCoreIdentity(set, owner, type, typeof(object).FullName!);

    internal static bool IsString(AssemblySet set, LoadedAssembly owner, TypeInfo type) =>
        type == PrimitiveSignature.Decode(PrimitiveTypeCode.String) || IsCoreIdentity(set, owner, type, typeof(string).FullName!);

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

    /// <summary>方法引用、覆盖槽和接口映射共用同一签名判定。变参分界与调用约定也是签名的一部分。</summary>
    internal static bool SameMethod(AssemblySet set, LoadedAssembly owner, MethodSignature<TypeInfo> left,
        MethodSignature<TypeInfo> right) =>
        left.Header == right.Header && left.GenericParameterCount == right.GenericParameterCount &&
        left.RequiredParameterCount == right.RequiredParameterCount &&
        SameType(set, owner, left.ReturnType, right.ReturnType) &&
        SameArguments(set, owner, left.ParameterTypes.AsSpan(), right.ParameterTypes.AsSpan());

    internal static bool SameArguments(AssemblySet set, LoadedAssembly owner, ReadOnlySpan<TypeInfo> left, ReadOnlySpan<TypeInfo> right)
    {
        if (left.Length != right.Length) return false;
        for (int i = 0; i < left.Length; i++)
            if (!SameType(set, owner, left[i], right[i])) return false;
        return true;
    }

    /// <summary>不同元数据映像的句柄不能直接比较。先还原命名类型，再递归比较闭合参数。</summary>
    internal static bool SameType(AssemblySet set, LoadedAssembly owner, TypeInfo left, TypeInfo right)
    {
        if (TypeShapeInfo.SameSignature(left, right)) return true;
        // newarr 的操作数可为 System.Int32 的 TypeRef，泛型签名则使用 ELEMENT_TYPE_I4。
        // 同名业务类型没有经过核心库作用域验证，不能满足这条等价关系。
        var primitive = TypeShapeInfo.PrimitiveCode(left);
        if (primitive != default) return primitive == TypeShapeInfo.PrimitiveCode(right);
        if (TypeShapeInfo.TryGetArray(left, out var element, out var rank))
            return TypeShapeInfo.TryGetArray(right, out var other, out var dimension) && rank == dimension &&
                SameType(set, owner, element, other);
        if (left.FunctionPointer is { } pointer)
            return right.FunctionPointer is { } candidate && SameMethod(set, owner, pointer.Value, candidate.Value);
        if (TypeShapeInfo.IsByReference(left, out var target))
            return TypeShapeInfo.IsByReference(right, out var reference) && SameType(set, owner, target, reference);
        if (TypeShapeInfo.IsPointer(left) && left.Args is [var pointee])
            return TypeShapeInfo.IsPointer(right) && right.Args is [var pointed] && SameType(set, owner, pointee, pointed);
        return left.IsNamed && right.IsNamed && left.Args.Length == right.Args.Length &&
            TypeFacts.TryResolve(set, owner, left, out var a, out var x) &&
            TypeFacts.TryResolve(set, owner, right, out var b, out var y) && a == b && x == y &&
            SameArguments(set, owner, left.Args.AsSpan(), right.Args.AsSpan());
    }
}
