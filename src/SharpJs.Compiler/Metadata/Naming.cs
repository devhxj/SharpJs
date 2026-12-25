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
        var builder = new System.Runtime.CompilerServices.DefaultInterpolatedStringHandler(0, 0,
            System.Globalization.CultureInfo.InvariantCulture, stackalloc char[256]);
        if (signature.GenericParameterCount > 0)
        {
            builder.AppendLiteral("generic<");
            builder.AppendFormatted(signature.GenericParameterCount);
            builder.AppendLiteral("> ");
        }
        if (signature.Header.IsInstance) builder.AppendLiteral("instance ");
        builder.AppendLiteral(signature.ReturnType.Display);
        builder.AppendLiteral(" ");
        builder.AppendLiteral(name);
        builder.AppendLiteral("(");
        for (int i = 0; i < signature.ParameterTypes.Length; i++)
        {
            if (i > 0) builder.AppendLiteral(", ");
            builder.AppendLiteral(signature.ParameterTypes[i].Display);
        }
        builder.AppendLiteral(")");
        return builder.ToStringAndClear();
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
        return GenericName(typeName, typeArgs);
    }

    // 与 TypeSpec 解码共用规范拼写。长嵌套泛型的显示名只分配最终字符串。
    internal static string GenericName(string name, ImmutableArray<TypeInfo> arguments)
    {
        name = StripArity(name);
        int length = name.Length + 2 + Math.Max(0, arguments.Length - 1) * 2;
        foreach (var argument in arguments) length += argument.Display.Length;
        return string.Create(length, (name, arguments), static (span, state) =>
        {
            state.name.CopyTo(span);
            int next = state.name.Length;
            span[next++] = '<';
            for (int i = 0; i < state.arguments.Length; i++)
            {
                if (i > 0)
                {
                    span[next++] = ',';
                    span[next++] = ' ';
                }
                var display = state.arguments[i].Display;
                display.CopyTo(span[next..]);
                next += display.Length;
            }
            span[next] = '>';
        });
    }
}
