using System.Collections.Immutable;
using System.Reflection.Metadata;

namespace SharpJs.Compiler.Metadata;

/// <summary>
/// Decodes signatures into <see cref="TypeInfo"/> (GOAL §5.2: signature decoding through
/// <c>ISignatureTypeProvider</c>). Display names follow ECMA-335 / ILAsm keywords so they can be compared
/// with disassembler output.
/// </summary>
public sealed class TypeNameFormatter(AssemblySet set) : ISignatureTypeProvider<TypeInfo, Instantiation?>
{
    // Instructions such as initobj and ldelem carry a TypeRef, whereas method
    // signatures encode the same primitive as an ELEMENT_TYPE_* code.
    internal static string SignatureName(string display) => display switch
    {
        "System.Boolean" => "bool",
        "System.Char" => "char",
        "System.SByte" => "int8",
        "System.Byte" => "uint8",
        "System.Int16" => "int16",
        "System.UInt16" => "uint16",
        "System.Int32" => "int32",
        "System.UInt32" => "uint32",
        "System.Int64" => "int64",
        "System.UInt64" => "uint64",
        "System.IntPtr" => "native int",
        "System.UIntPtr" => "native uint",
        "System.Single" => "float32",
        "System.Double" => "float64",
        _ => display,
    };

    public TypeInfo GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode switch
    {
        PrimitiveTypeCode.Boolean => Prim("bool"),
        PrimitiveTypeCode.Byte => Prim("uint8"),
        PrimitiveTypeCode.SByte => Prim("int8"),
        PrimitiveTypeCode.Char => Prim("char"),
        PrimitiveTypeCode.Int16 => Prim("int16"),
        PrimitiveTypeCode.UInt16 => Prim("uint16"),
        PrimitiveTypeCode.Int32 => Prim("int32"),
        PrimitiveTypeCode.UInt32 => Prim("uint32"),
        PrimitiveTypeCode.Int64 => Prim("int64"),
        PrimitiveTypeCode.UInt64 => Prim("uint64"),
        PrimitiveTypeCode.Single => Prim("float32"),
        PrimitiveTypeCode.Double => Prim("float64"),
        PrimitiveTypeCode.String => Prim("string"),
        PrimitiveTypeCode.Object => Prim("object"),
        PrimitiveTypeCode.IntPtr => Prim("native int"),
        PrimitiveTypeCode.UIntPtr => Prim("native uint"),
        PrimitiveTypeCode.Void => Prim("void"),
        PrimitiveTypeCode.TypedReference => Prim("typedref"),
        _ => Prim(typeCode.ToString()),
    };

    private static TypeInfo Prim(string display) => new(display, TypeSource.Other);

    public TypeInfo GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind)
        => new(Naming.TypeDefinitionFullName(reader, handle), TypeSource.Definition, handle, set[reader]);

    public TypeInfo GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
        => new(Naming.TypeReferenceFullName(reader, handle), TypeSource.Reference, handle, set[reader]);

    public TypeInfo GetTypeFromSpecification(MetadataReader reader, Instantiation? genericContext, TypeSpecificationHandle handle, byte rawTypeKind)
        => reader.GetTypeSpecification(handle).DecodeSignature(this, genericContext);

    public TypeInfo GetGenericTypeParameter(Instantiation? genericContext, int index)
        => genericContext is { } context && !context.TypeArgs.IsDefaultOrEmpty && index < context.TypeArgs.Length
            ? context.TypeArgs[index]
            : new TypeInfo("!" + index, TypeSource.GenericParameter, GenericParameterIndex: index);

    public TypeInfo GetGenericMethodParameter(Instantiation? genericContext, int index)
        => genericContext is { } context && !context.MethodArgs.IsDefaultOrEmpty && index < context.MethodArgs.Length
            ? context.MethodArgs[index]
            : new TypeInfo("!!" + index, TypeSource.GenericMethodParameter, GenericParameterIndex: index);

    public TypeInfo GetArrayType(TypeInfo elementType, ArrayShape shape)
        => new(elementType.Display + "[" + new string(',', shape.Rank - 1) + "]", TypeSource.Other, GenericArgs: [elementType]);

    public TypeInfo GetByReferenceType(TypeInfo elementType) => new(elementType.Display + "&", TypeSource.Other, GenericArgs: [elementType]);

    public TypeInfo GetPointerType(TypeInfo elementType) => new(elementType.Display + "*", TypeSource.Other, GenericArgs: [elementType]);

    public TypeInfo GetFunctionPointerType(MethodSignature<TypeInfo> signature)
        => new("method " + Naming.MethodSignatureText(signature, "*"), TypeSource.Other);

    public TypeInfo GetGenericInstantiation(TypeInfo genericType, ImmutableArray<TypeInfo> typeArguments)
        => new(
            Naming.StripArity(genericType.Display) + "<" + string.Join(", ", typeArguments.Select(argument => argument.Display)) + ">",
            genericType.Source,
            genericType.Handle,
            genericType.Owner,
            typeArguments);

    public TypeInfo GetModifiedType(TypeInfo modifier, TypeInfo unmodifiedType, bool isRequired) => unmodifiedType;

    public TypeInfo GetPinnedType(TypeInfo elementType) => elementType;

    public TypeInfo GetSZArrayType(TypeInfo elementType) => new(elementType.Display + "[]", TypeSource.Other, GenericArgs: [elementType]);
}
