using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>
/// Recognizes the framework's <c>System.Nullable&lt;T&gt;</c> by metadata identity.
/// A user-defined type that merely shares the display name must not be treated as
/// the framework nullable value type.
/// </summary>
public static class NullableTypeInfo
{
    private const string FrameworkDefinitionName = "System.Nullable`1";

    internal static bool IsStaticHelper(TypeInfo type) =>
        type.IsNamed && type.Args.IsEmpty && type.DefinitionName == "System.Nullable" &&
        FrameworkAssembly.IsCore(type.DeclaredAssemblyName);

    internal static bool IsStaticHelper(AssemblySet set, LoadedAssembly owner, TypeInfo type) =>
        type.Args.IsEmpty && FrameworkTypeInfo.IsCoreIdentity(set, owner, type, "System.Nullable");

    public static bool IsNullable(TypeInfo type) => TryGetUnderlying(type, out _);

    public static bool IsNullable(AssemblySet set, TypeInfo type) => TryGetUnderlying(set, type, out _);

    public static bool TryGetUnderlying(TypeInfo type, out TypeInfo underlying)
    {
        underlying = null!;
        if (!type.IsNamed || type.Args.Length != 1 || type.DefinitionName != FrameworkDefinitionName ||
            !FrameworkAssembly.IsCore(type.DeclaredAssemblyName))
            return false;

        underlying = type.Args[0];
        return true;
    }

    public static bool TryGetUnderlying(AssemblySet set, TypeInfo type, out TypeInfo underlying)
    {
        underlying = null!;
        if (!type.IsNamed || type.Args.Length != 1 || type.DefinitionName != FrameworkDefinitionName)
            return false;
        if (type.Source == TypeSource.Reference && type.Owner is { } owner &&
            type.Handle is { Kind: HandleKind.TypeReference } handle &&
            set.TryResolveType(owner.Metadata, (TypeReferenceHandle)handle, out var assembly, out var definition))
        {
            if (!FrameworkAssembly.IsCore(assembly.Name) || assembly.TypeName(definition) != FrameworkDefinitionName)
                return false;
        }
        else if (!FrameworkAssembly.IsCore(type.DeclaredAssemblyName))
            return false;
        underlying = type.Args[0];
        return true;
    }
}
