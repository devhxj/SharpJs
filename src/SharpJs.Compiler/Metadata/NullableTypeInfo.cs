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

    internal static bool IsStaticHelper(TypeInfo type) => type.Display == "System.Nullable" &&
        IsFrameworkAssembly(type.Source == TypeSource.Reference ? type.ReferenceAssemblyName : type.Owner?.Name);

    public static bool IsNullable(TypeInfo type) => TryGetUnderlying(type, out _);

    public static bool IsNullable(AssemblySet set, TypeInfo type) => TryGetUnderlying(set, type, out _);

    public static bool TryGetUnderlying(TypeInfo type, out TypeInfo underlying)
    {
        underlying = null!;
        if (type.Args.Length != 1 || type.DefinitionName != FrameworkDefinitionName)
            return false;

        switch (type.Source)
        {
            case TypeSource.Definition:
                if (type.Owner is not { } owner || !IsFrameworkAssembly(owner.Name) ||
                    type.Handle is not { Kind: HandleKind.TypeDefinition })
                    return false;
                break;
            case TypeSource.Reference:
                if (type.Handle is not { Kind: HandleKind.TypeReference } ||
                    !IsFrameworkAssembly(type.ReferenceAssemblyName))
                    return false;
                break;
            default:
                return false;
        }

        underlying = type.Args[0];
        return true;
    }

    public static bool TryGetUnderlying(AssemblySet set, TypeInfo type, out TypeInfo underlying)
    {
        if (!TryGetUnderlying(type, out underlying))
            return false;

        // A reference can point at a non-framework assembly that happens to
        // define the same full name. Resolve it when possible and require the
        // resolved definition to be the framework type.
        if (type.Source != TypeSource.Reference || type.Owner is not { } owner ||
            type.Handle is not { Kind: HandleKind.TypeReference } handle)
            return true;
        if (!set.TryResolveType(owner.Metadata, (TypeReferenceHandle)handle, out var assembly, out var definition))
            return true;
        return IsFrameworkAssembly(assembly.Name) && assembly.TypeName(definition) == FrameworkDefinitionName;
    }

    private static bool IsFrameworkAssembly(string? name)
        => name is "System.Private.CoreLib" or "System.Runtime" or "mscorlib" or "netstandard";
}
