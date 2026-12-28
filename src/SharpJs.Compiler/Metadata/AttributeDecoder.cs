using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace SharpJs.Compiler.Metadata;

/// <summary>A custom attribute matched by its constructor's type name. <see cref="ArgumentsComplete"/> is false when a fixed or named value could not be decoded.</summary>
public sealed record DecodedAttribute(
    int Token,
    string FullTypeName,
    ImmutableArray<object?> Arguments,
    bool ArgumentsComplete,
    ImmutableDictionary<string, object?>? NamedArguments = null)
{
    public ImmutableDictionary<string, object?> Named { get; } = NamedArguments ?? ImmutableDictionary<string, object?>.Empty;
}

/// <summary>
/// Reads custom attributes from the metadata tables without loading the defining assembly (GOAL §4.1, D8).
/// </summary>
public static class AttributeDecoder
{
    public static IEnumerable<DecodedAttribute> Decode(LoadedAssembly assembly, CustomAttributeHandleCollection handles, TypeNameFormatter formatter, string? filterFullTypeName = null)
    {
        // Avoid allocating an iterator for each negative lookup across WebIDL members.
        if (filterFullTypeName is not null)
        {
            foreach (var handle in handles)
            {
                var constructor = assembly.Metadata.GetCustomAttribute(handle).Constructor;
                if (assembly.AttributeTypeName(constructor) == filterFullTypeName)
                    return DecodeMatches(assembly, handles, formatter, filterFullTypeName);
            }
            return [];
        }
        return DecodeMatches(assembly, handles, formatter, null);
    }

    private static IEnumerable<DecodedAttribute> DecodeMatches(LoadedAssembly assembly, CustomAttributeHandleCollection handles, TypeNameFormatter formatter, string? filterFullTypeName)
    {
        var metadata = assembly.Metadata;
        foreach (var handle in handles)
        {
            var attribute = metadata.GetCustomAttribute(handle);
            var typeName = assembly.AttributeTypeName(attribute.Constructor);
            if (filterFullTypeName is not null && !string.Equals(typeName, filterFullTypeName, StringComparison.Ordinal)) continue;
            var arguments = ImmutableArray<object?>.Empty;
            var named = ImmutableDictionary<string, object?>.Empty;
            var complete = false;
            try
            {
                (arguments, named, complete) = ReadArguments(assembly, attribute, formatter);
            }
            catch (BadImageFormatException)
            {
                complete = false;
            }
            yield return new DecodedAttribute(MetadataTokens.GetToken(handle), typeName, arguments, complete, named);
        }
    }

    internal static string ConstructorTypeName(LoadedAssembly assembly, EntityHandle constructor)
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
                    HandleKind.TypeReference => assembly.ReferenceType((TypeReferenceHandle)parent).Display,
                    HandleKind.TypeDefinition => assembly.TypeName((TypeDefinitionHandle)parent),
                    _ => "?",
                };
            default:
                return "?";
        }
    }

    private static (ImmutableArray<object?> Values, ImmutableDictionary<string, object?> Named, bool Complete) ReadArguments(LoadedAssembly assembly, CustomAttribute attribute, TypeNameFormatter formatter)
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
            var (value, ok) = ReadValue(formatter, ref blob, signature.ParameterTypes[i]);
            values[i] = value;
            if (ok) continue;
            complete = false;
            break;
        }

        ImmutableDictionary<string, object?> named = ImmutableDictionary<string, object?>.Empty;
        if (complete && blob.RemainingBytes >= 2)
        {
            ImmutableDictionary<string, object?>.Builder? builder = null;
            var namedCount = blob.ReadUInt16();
            for (var i = 0; i < namedCount; i++)
            {
                if (blob.RemainingBytes < 2) { complete = false; break; }
                var kind = blob.ReadByte();
                if (kind is not (0x53 or 0x54)) { complete = false; break; } // FIELD / PROPERTY
                var elemType = blob.ReadByte();
                // ECMA-335 II.23.3 的 SZARRAY 先写元素类型，随后才是属性名。
                bool boxedArray = elemType == (byte)SerializationTypeCode.SZArray;
                if (boxedArray && blob.ReadByte() != (byte)SerializationTypeCode.TaggedObject)
                {
                    complete = false;
                    break;
                }
                var name = blob.ReadSerializedString();
                if (name is null) { complete = false; break; }
                var (val, ok) = boxedArray ? ReadBoxedArray(ref blob) : ReadNamedValue(ref blob, elemType);
                if (!ok) { complete = false; break; }
                (builder ??= ImmutableDictionary.CreateBuilder<string, object?>(StringComparer.Ordinal))[name] = val;
            }
            if (builder is not null) named = builder.ToImmutable();
        }
        return (ImmutableArray.Create(values), named, complete);
    }

    private static (object? Value, bool Decoded) ReadBoxedArray(ref BlobReader reader)
    {
        int count = reader.ReadInt32();
        if (count == -1) return (null, true);
        // 每项至少占用类型码和值各一字节。先检查长度，避免按损坏的元数据分配数组。
        if ((uint)count > reader.RemainingBytes / 2) return (null, false);
        var values = new object?[count];
        for (int i = 0; i < count; i++)
        {
            byte type = reader.ReadByte();
            var (value, ok) = ReadNamedValue(ref reader, type);
            if (!ok) return (null, false);
            values[i] = value;
        }
        return (values, true);
    }

    private static (object? Value, bool Decoded) ReadNamedValue(ref BlobReader reader, byte elemType) => elemType switch
    {
        0x02 => (reader.ReadBoolean(), true),
        0x03 => ((char)reader.ReadUInt16(), true),
        0x04 => (reader.ReadSByte(), true),
        0x05 => (reader.ReadByte(), true),
        0x06 => (reader.ReadInt16(), true),
        0x07 => (reader.ReadUInt16(), true),
        0x08 => (reader.ReadInt32(), true),
        0x09 => (reader.ReadUInt32(), true),
        0x0A => (reader.ReadInt64(), true),
        0x0B => (reader.ReadUInt64(), true),
        0x0C => (reader.ReadSingle(), true),
        0x0D => (reader.ReadDouble(), true),
        0x0E => (reader.ReadSerializedString(), true),
        _ => (null, false),
    };

    private static (object? Value, bool Decoded) ReadValue(TypeNameFormatter formatter, ref BlobReader reader, TypeInfo type)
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
            default:
                return ReadEnum(formatter, ref reader, type);
        }
    }

    private static (object? Value, bool Decoded) ReadEnum(TypeNameFormatter formatter, ref BlobReader reader, TypeInfo type)
    {
        // ECMA-335 II.23.3 按枚举的实际存储类型写入固定参数。猜测宽度会错读后续字符串和命名参数。
        if (formatter.ResolveDefinition(type) is not { Owner: { } owner, Handle: { Kind: HandleKind.TypeDefinition } handle })
            return (null, false);
        var definition = owner.Metadata.GetTypeDefinition((TypeDefinitionHandle)handle);
        if (definition.BaseType.IsNil || TokenResolver.TypeOf(owner, definition.BaseType, formatter, Instantiation.Empty).Display != "System.Enum")
            return (null, false);
        foreach (var fieldHandle in definition.GetFields())
        {
            var field = owner.Metadata.GetFieldDefinition(fieldHandle);
            if ((field.Attributes & System.Reflection.FieldAttributes.Static) != 0) continue;
            var code = PrimitiveSignature.Code(field.DecodeSignature(formatter, null).Display);
            return code is >= PrimitiveTypeCode.SByte and <= PrimitiveTypeCode.UInt64
                ? ReadNamedValue(ref reader, (byte)code) : (null, false);
        }
        return (null, false);
    }
}
