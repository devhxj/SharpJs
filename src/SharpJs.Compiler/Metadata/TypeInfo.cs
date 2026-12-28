using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Text;

namespace SharpJs.Compiler.Metadata;

/// <summary>签名中类型的来源。句柄必须在产生它的元数据映像内解释。</summary>
public enum TypeSource
{
    /// <summary>Not a named type: primitive, array, pointer, by-ref, function pointer.</summary>
    Other,

    /// <summary>A TypeDef row; <see cref="TypeInfo.Handle"/> is a <see cref="TypeDefinitionHandle"/> valid in <see cref="TypeInfo.Owner"/>.</summary>
    Definition,

    /// <summary>A TypeRef row; <see cref="TypeInfo.Handle"/> is a <see cref="TypeReferenceHandle"/> valid in <see cref="TypeInfo.Owner"/>.</summary>
    Reference,

    /// <summary>An open generic parameter of the declaring type (!n).</summary>
    GenericParameter,

    /// <summary>An open generic parameter of the method (!!n).</summary>
    GenericMethodParameter,
}

/// <summary>
/// A decoded type: a display name plus enough structure to resolve it back to a type definition.
/// Generic instantiations keep the handle of their generic definition and the substituted arguments.
/// </summary>
public sealed record TypeInfo(
    string Display,
    TypeSource Source,
    EntityHandle? Handle = null,
    LoadedAssembly? Owner = null,
    ImmutableArray<TypeInfo> GenericArgs = default,
    int GenericParameterIndex = -1)
{
    public static readonly TypeInfo Void = new("void", TypeSource.Other);

    /// <summary>Generic arguments safe to enumerate: a default immutable array throws on Length, IsEmpty and enumeration.</summary>
    public ImmutableArray<TypeInfo> Args => GenericArgs.IsDefault ? ImmutableArray<TypeInfo>.Empty : GenericArgs;

    public bool IsGenericParameter => Source is TypeSource.GenericParameter or TypeSource.GenericMethodParameter;

    public bool IsNamed => Handle is not null && Source is TypeSource.Definition or TypeSource.Reference;

    /// <summary>签名声明的程序集范围。经门面转发后的实际定义由 AssemblySet 解析。</summary>
    internal string? DeclaredAssemblyName => Source switch
    {
        TypeSource.Definition when Handle is { Kind: HandleKind.TypeDefinition } => Owner?.Name,
        TypeSource.Reference => ReferenceAssemblyName,
        _ => null
    };

    internal string? ReferenceAssemblyName => ReferenceAssembly is { } reference
        ? Owner!.Metadata.GetString(reference.Name) : null;

    internal AssemblyReference? ReferenceAssembly
    {
        get
        {
            if (Owner is not { } owner || Handle is not { Kind: HandleKind.TypeReference } handle) return null;
            var reader = owner.Metadata;
            var scope = reader.GetTypeReference((TypeReferenceHandle)handle).ResolutionScope;
            // A nested TypeRef points to its enclosing TypeRef. A chain longer
            // than the table revisits a row, so malformed cycles have no scope.
            for (int remaining = reader.TypeReferences.Count; scope.Kind == HandleKind.TypeReference && remaining > 0; --remaining)
                scope = reader.GetTypeReference((TypeReferenceHandle)scope).ResolutionScope;
            return scope.Kind == HandleKind.AssemblyReference
                ? reader.GetAssemblyReference((AssemblyReferenceHandle)scope)
                : null;
        }
    }

    /// <summary>Open metadata identity, including the arity of a constructed type.</summary>
    internal string DefinitionName => !Args.IsEmpty && Owner is { } owner && Handle is { } handle
        ? handle.Kind switch
        {
            HandleKind.TypeDefinition => owner.TypeName((TypeDefinitionHandle)handle),
            HandleKind.TypeReference => owner.ReferenceType((TypeReferenceHandle)handle).Display,
            _ => Display
        }
        : Display;
}

/// <summary>Generic arguments in scope at a method: the declaring type's and the method's own.</summary>
public sealed record Instantiation(ImmutableArray<TypeInfo> TypeArgs, ImmutableArray<TypeInfo> MethodArgs)
{
    public static readonly Instantiation Empty = new(ImmutableArray<TypeInfo>.Empty, ImmutableArray<TypeInfo>.Empty);

    public bool IsEmpty => TypeArgs.IsDefaultOrEmpty && MethodArgs.IsDefaultOrEmpty;

    /// <summary>Stable key used for the (method, type-args) monomorphization cache: empty, <c>&lt;T1,T2&gt;</c>, <c>::&lt;M1&gt;</c>.</summary>
    public string Key => IsEmpty ? string.Empty : BuildKey();

    private string BuildKey()
    {
        var typeArgs = TypeArgs;
        var methodArgs = MethodArgs;
        var hasTypeArgs = !typeArgs.IsDefaultOrEmpty;
        var hasMethodArgs = !methodArgs.IsDefaultOrEmpty;
        if (!hasTypeArgs && !hasMethodArgs) return string.Empty;
        if (hasTypeArgs && !hasMethodArgs && typeArgs.Length == 1)
            return "<" + typeArgs[0].Display + ">";
        if (!hasTypeArgs && hasMethodArgs && methodArgs.Length == 1)
            return "::<" + methodArgs[0].Display + ">";
        var builder = new StringBuilder();
        if (hasTypeArgs)
        {
            builder.Append('<');
            Naming.AppendTypeArguments(builder, typeArgs, ",");
            builder.Append('>');
        }
        if (hasMethodArgs)
        {
            builder.Append("::<");
            Naming.AppendTypeArguments(builder, methodArgs, ",");
            builder.Append('>');
        }
        return builder.ToString();
    }
}
