using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace SharpJs.Compiler.Metadata;

/// <summary>Renders a metadata token as the name a disassembler would show. Used for reports and IL dumps, not for comparison.</summary>
public static class TokenResolver
{
    public static string Describe(LoadedAssembly assembly, int token, TypeNameFormatter formatter, Instantiation? context = null)
    {
        if ((token & 0xFF000000) == 0x70000000)
            return "\"" + Escape(assembly.Metadata.GetUserString(MetadataTokens.UserStringHandle(token))) + "\"";
        var handle = MetadataTokens.EntityHandle(token);
        var metadata = assembly.Metadata;
        switch (handle.Kind)
        {
            case HandleKind.MethodDefinition:
                return assembly.MethodDisplayName((MethodDefinitionHandle)handle, formatter, context ?? Instantiation.Empty);
            case HandleKind.MemberReference:
            {
                var reference = metadata.GetMemberReference((MemberReferenceHandle)handle);
                var name = metadata.GetString(reference.Name);
                var parent = DescribeType(assembly, reference.Parent, formatter, context);
                if (reference.GetKind() == MemberReferenceKind.Field)
                    return parent + "::" + name + " : " + reference.DecodeFieldSignature(formatter, context).Display;
                return Naming.MethodSignatureText(reference.DecodeMethodSignature(formatter, context), parent + "::" + name);
            }
            case HandleKind.MethodSpecification:
            {
                var specification = metadata.GetMethodSpecification((MethodSpecificationHandle)handle);
                var arguments = specification.DecodeSignature(formatter, context);
                var underlying = Describe(assembly, MetadataTokens.GetToken(specification.Method), formatter, context);
                return underlying + "<" + string.Join(", ", arguments.Select(argument => argument.Display)) + ">";
            }
            case HandleKind.FieldDefinition:
                return assembly.FieldDisplayName((FieldDefinitionHandle)handle, formatter, context ?? Instantiation.Empty);
            case HandleKind.TypeDefinition:
            case HandleKind.TypeReference:
            case HandleKind.TypeSpecification:
                return DescribeType(assembly, handle, formatter, context);
            default:
                return "/*" + token.ToString("X8") + "*/";
        }
    }

    /// <summary>Decodes a TypeDef, TypeRef or TypeSpec handle into a <see cref="TypeInfo"/>.</summary>
    public static TypeInfo TypeOf(LoadedAssembly assembly, EntityHandle handle, TypeNameFormatter formatter, Instantiation? context)
    {
        switch (handle.Kind)
        {
            case HandleKind.TypeDefinition:
                return new TypeInfo(assembly.TypeName((TypeDefinitionHandle)handle), TypeSource.Definition, handle, assembly);
            case HandleKind.TypeReference:
                return new TypeInfo(Naming.TypeReferenceFullName(assembly.Metadata, (TypeReferenceHandle)handle), TypeSource.Reference, handle, assembly);
            case HandleKind.TypeSpecification:
                return assembly.Metadata.GetTypeSpecification((TypeSpecificationHandle)handle).DecodeSignature(formatter, context);
            default:
                return new TypeInfo("?", TypeSource.Other);
        }
    }

    public static string DescribeType(LoadedAssembly assembly, EntityHandle handle, TypeNameFormatter formatter, Instantiation? context)
        => TypeOf(assembly, handle, formatter, context).Display;

    private static string Escape(string value)
    {
        var builder = new System.Text.StringBuilder(value.Length + 2);
        foreach (var c in value)
        {
            switch (c)
            {
                case '\\': builder.Append("\\\\"); break;
                case '"': builder.Append("\\\""); break;
                case '\n': builder.Append("\\n"); break;
                case '\r': builder.Append("\\r"); break;
                case '\t': builder.Append("\\t"); break;
                default: builder.Append(c); break;
            }
        }
        return builder.ToString();
    }
}
