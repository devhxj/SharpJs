using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace Disguiser.Cil.Metadata;

/// <summary>A custom attribute matched by its constructor's type name. Arguments are fixed args only; <see cref="ArgumentsComplete"/> is false when a value could not be decoded.</summary>
public sealed record DecodedAttribute(int Token, string FullTypeName, ImmutableArray<object?> Arguments, bool ArgumentsComplete);

/// <summary>
/// Reads custom attributes from the metadata tables without loading the defining assembly (GOAL §4.1, D8).
/// </summary>
public static class AttributeDecoder
{
    public static IEnumerable<DecodedAttribute> Decode(LoadedAssembly assembly, CustomAttributeHandleCollection handles, TypeNameFormatter formatter, string? filterFullTypeName = null)
    {
        var metadata = assembly.Metadata;
        foreach (var handle in handles)
        {
            var attribute = metadata.GetCustomAttribute(handle);
            var typeName = ConstructorTypeName(assembly, attribute.Constructor);
            if (filterFullTypeName is not null && !string.Equals(typeName, filterFullTypeName, StringComparison.Ordinal)) continue;
            var arguments = ImmutableArray<object?>.Empty;
            var complete = false;
            try
            {
                (arguments, complete) = ReadFixedArguments(assembly, attribute, formatter);
            }
            catch (BadImageFormatException)
            {
                complete = false;
            }
            yield return new DecodedAttribute(MetadataTokens.GetToken(handle), typeName, arguments, complete);
        }
    }

    private static string ConstructorTypeName(LoadedAssembly assembly, EntityHandle constructor)
    {
        var metadata = assembly.Metadata;
        switch (constructor.Kind)
        {
            case HandleKind.MethodDefinition:
                return assembly.TypeName(metadata.GetMethodDefinition((MethodDefinitionHandle)constructor).GetDeclaringType());
            case HandleKind.MemberReference:
                var parent = metadata.GetMemberReference((MemberReferenceHandle)constructor).Parent;
                return parent.Kind switch
                {
                    HandleKind.TypeReference => Naming.TypeReferenceFullName(metadata, (TypeReferenceHandle)parent),
                    HandleKind.TypeDefinition => Naming.TypeDefinitionFullName(metadata, (TypeDefinitionHandle)parent),
                    _ => "?",
                };
            default:
                return "?";
        }
    }

    private static (ImmutableArray<object?> Values, bool Complete) ReadFixedArguments(LoadedAssembly assembly, CustomAttribute attribute, TypeNameFormatter formatter)
    {
        var metadata = assembly.Metadata;
        var signature = attribute.Constructor.Kind switch
        {
            HandleKind.MethodDefinition => metadata.GetMethodDefinition((MethodDefinitionHandle)attribute.Constructor).DecodeSignature(formatter, null),
            HandleKind.MemberReference => metadata.GetMemberReference((MemberReferenceHandle)attribute.Constructor).DecodeMethodSignature(formatter, null),
            _ => throw new BadImageFormatException(),
        };
        var blob = metadata.GetBlobReader(attribute.Value);
        if (blob.ReadUInt16() != 0x0001) throw new BadImageFormatException(); // ECMA-335 II.23.3 custom attribute blob prolog
        var values = new object?[signature.ParameterTypes.Length];
        var complete = true;
        for (var i = 0; i < values.Length; i++)
        {
            var (value, ok) = ReadValue(ref blob, signature.ParameterTypes[i]);
            values[i] = value;
            if (ok) continue;
            complete = false;
            break;
        }
        return (ImmutableArray.Create(values), complete);
    }

    private static (object? Value, bool Decoded) ReadValue(ref BlobReader reader, TypeInfo type)
    {
        switch (type.Display)
        {
            case "string": return (reader.ReadSerializedString(), true);
            case "bool": return (reader.ReadBoolean(), true);
            case "char": return ((char)reader.ReadUInt16(), true);
            case "int8": return (reader.ReadSByte(), true);
            case "uint8": return (reader.ReadByte(), true);
            case "int16": return (reader.ReadInt16(), true);
            case "uint16": return (reader.ReadUInt16(), true);
            case "int32": return (reader.ReadInt32(), true);
            case "uint32": return (reader.ReadUInt32(), true);
            case "int64": return (reader.ReadInt64(), true);
            case "uint64": return (reader.ReadUInt64(), true);
            case "float32": return (reader.ReadSingle(), true);
            case "float64": return (reader.ReadDouble(), true);
            // Enums, System.Type, object and arrays need the enum's underlying type or a SerString type prefix: not decoded yet.
            default: return (null, false);
        }
    }
}
