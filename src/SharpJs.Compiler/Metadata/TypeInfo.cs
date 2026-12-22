using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Text;

namespace SharpJs.Compiler.Metadata;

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
}

/// <summary>Generic arguments in scope at a method: the declaring type's and the method's own.</summary>
public sealed record Instantiation(ImmutableArray<TypeInfo> TypeArgs, ImmutableArray<TypeInfo> MethodArgs)
{
    public static readonly Instantiation Empty = new(ImmutableArray<TypeInfo>.Empty, ImmutableArray<TypeInfo>.Empty);

    public bool IsEmpty => TypeArgs.IsDefaultOrEmpty && MethodArgs.IsDefaultOrEmpty;

    /// <summary>Stable key used for the (method, type-args) monomorphization cache: empty, <c>&lt;T1,T2&gt;</c>, <c>::&lt;M1&gt;</c>.</summary>
    public string Key
    {
        get
        {
            if (IsEmpty) return string.Empty;
            var builder = new StringBuilder();
            if (!TypeArgs.IsDefaultOrEmpty)
                builder.Append('<').Append(string.Join(",", TypeArgs.Select(argument => argument.Display))).Append('>');
            if (!MethodArgs.IsDefaultOrEmpty)
                builder.Append("::<").Append(string.Join(",", MethodArgs.Select(argument => argument.Display))).Append('>');
            return builder.ToString();
        }
    }
}
