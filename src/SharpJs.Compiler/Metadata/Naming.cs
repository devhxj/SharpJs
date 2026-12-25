using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Text;

namespace SharpJs.Compiler.Metadata;

/// <summary>ECMA-335 style names: <c>int32</c>, <c>System.String</c>, nested types joined with <c>/</c>.</summary>
public static class Naming
{
    public static string Join(string? @namespace, string name) => string.IsNullOrEmpty(@namespace) ? name : @namespace + "." + name;

    public static string TypeDefinitionFullName(MetadataReader reader, TypeDefinitionHandle handle)
    {
        var definition = reader.GetTypeDefinition(handle);
        var name = reader.GetString(definition.Name);
        if (!definition.IsNested) return Join(reader.GetString(definition.Namespace), name);
        var declaring = definition.GetDeclaringType();
        return declaring.IsNil ? name : TypeDefinitionFullName(reader, declaring) + "/" + name;
    }

    public static string TypeReferenceFullName(MetadataReader reader, TypeReferenceHandle handle)
    {
        var reference = reader.GetTypeReference(handle);
        var name = reader.GetString(reference.Name);
        // Nested type references carry their parent as the resolution scope (ECMA-335 II.22.38).
        if (reference.ResolutionScope is { Kind: not HandleKind.TypeReference } scope) return scope.IsNil ? name : Join(reader.GetString(reference.Namespace), name);
        return TypeReferenceFullName(reader, (TypeReferenceHandle)reference.ResolutionScope) + "/" + name;
    }

    /// <summary>Renders a method signature as <c>generic&lt;n&gt; instance ReturnType Name(T1, T2)</c>.</summary>
    public static string MethodSignatureText(MethodSignature<TypeInfo> signature, string name)
    {
        var builder = new StringBuilder();
        if (signature.GenericParameterCount > 0) builder.Append("generic<").Append(signature.GenericParameterCount).Append("> ");
        if (signature.Header.IsInstance) builder.Append("instance ");
        builder.Append(signature.ReturnType.Display).Append(' ').Append(name).Append('(');
        for (int i = 0; i < signature.ParameterTypes.Length; i++)
        {
            if (i > 0) builder.Append(", ");
            builder.Append(signature.ParameterTypes[i].Display);
        }
        return builder.Append(')').ToString();
    }

    /// <summary>Removes the metadata arity suffix: <c>List`1</c> → <c>List</c>.</summary>
    public static string StripArity(string displayName)
    {
        var index = displayName.LastIndexOf('`');
        if (index <= 0 || index == displayName.Length - 1) return displayName;
        for (int i = index + 1; i < displayName.Length; i++)
            if (!char.IsAsciiDigit(displayName[i])) return displayName;
        return displayName[..index];
    }

    /// <summary>Appends comma-separated type argument display names without LINQ or intermediate strings.</summary>
    internal static void AppendTypeArguments(StringBuilder builder, ImmutableArray<TypeInfo> typeArgs, string separator = ", ")
    {
        if (typeArgs.IsDefaultOrEmpty) return;
        for (int i = 0; i < typeArgs.Length; i++)
        {
            if (i > 0) builder.Append(separator);
            builder.Append(typeArgs[i].Display);
        }
    }

    /// <summary>Formats a declaring type name together with its instantiated type arguments when present.</summary>
    public static string TypeWithArgs(string typeName, ImmutableArray<TypeInfo> typeArgs)
    {
        if (typeArgs.IsDefaultOrEmpty) return typeName;
        var builder = new StringBuilder(typeName.Length + typeArgs.Length * 8);
        builder.Append(StripArity(typeName)).Append('<');
        AppendTypeArguments(builder, typeArgs);
        return builder.Append('>').ToString();
    }
}
