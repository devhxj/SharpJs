using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>
/// Recognizes the framework's <c>System.Nullable&lt;T&gt;</c> by metadata identity.
/// A user-defined type that merely shares the display name must not be treated as
/// the framework nullable value type.
/// </summary>
public static class NullableTypeInfo
{
    private static readonly string FrameworkDefinitionName = typeof(Nullable<>).FullName!;

    internal static bool IsStaticHelper(TypeInfo type) =>
        type.IsNamed && type.Args.IsEmpty && type.DefinitionName == typeof(Nullable).FullName! &&
        FrameworkAssembly.IsCoreScope(type);

    internal static bool IsStaticHelper(AssemblySet set, LoadedAssembly owner, TypeInfo type) =>
        type.Args.IsEmpty && FrameworkTypeInfo.IsCoreIdentity(set, owner, type, typeof(Nullable).FullName!);

    public static bool IsNullable(TypeInfo type) => TryGetUnderlying(type, out _);

    public static bool IsNullable(AssemblySet set, TypeInfo type) => TryGetUnderlying(set, type, out _);

    /// <summary>调用方已核实 Nullable 的身份。带参数的重载使用调用者提供的值，不构造隐式默认值。</summary>
    internal static bool NeedsDefault(AssemblySet set, LoadedAssembly owner, TypeInfo element, string name,
        MethodSignature<TypeInfo> signature) =>
        name == nameof(Nullable<int>.GetValueOrDefault) && signature is
            { Header.IsInstance: true, GenericParameterCount: 0, ParameterTypes.IsEmpty: true } &&
        FrameworkTypeInfo.SameType(set, owner, signature.ReturnType, element);

    public static bool TryGetUnderlying(TypeInfo type, out TypeInfo underlying)
    {
        underlying = null!;
        if (!type.IsNamed || type.Args.Length != 1 || type.DefinitionName != FrameworkDefinitionName ||
            !FrameworkAssembly.IsCoreScope(type))
            return false;

        underlying = type.Args[0];
        return true;
    }

    public static bool TryGetUnderlying(AssemblySet set, TypeInfo type, out TypeInfo underlying)
    {
        underlying = null!;
        if (type.Args.Length != 1 || type.Owner is not { } owner ||
            !FrameworkTypeInfo.IsCoreIdentity(set, owner, type, FrameworkDefinitionName))
            return false;
        underlying = type.Args[0];
        return true;
    }
}
