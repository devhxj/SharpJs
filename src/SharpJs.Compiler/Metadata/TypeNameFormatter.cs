using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Text;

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

    // Primitive signatures have no image or generic context. Only cache
    // defined codes so malformed metadata cannot grow a process-wide cache.
    private static readonly TypeInfo?[] Primitives = CreatePrimitives();
    private static readonly TypeInfo?[] OpenTypeParameters = CreateOpenParameters("!", TypeSource.GenericParameter);
    private static readonly TypeInfo?[] OpenMethodParameters = CreateOpenParameters("!!", TypeSource.GenericMethodParameter);

    private static TypeInfo?[] CreatePrimitives()
    {
        var codes = Enum.GetValues<PrimitiveTypeCode>();
        var table = new TypeInfo?[codes.Max(c => (int)c) + 1];
        foreach (var code in codes) table[(int)code] = DecodePrimitive(code);
        return table;
    }

    public TypeInfo GetPrimitiveType(PrimitiveTypeCode typeCode) =>
        (uint)typeCode < Primitives.Length && Primitives[(int)typeCode] is { } cached
            ? cached : DecodePrimitive(typeCode);

    private static TypeInfo DecodePrimitive(PrimitiveTypeCode typeCode) => typeCode switch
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
        => set[reader].DefinitionType(handle);

    public TypeInfo GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
        => set[reader].ReferenceType(handle);

    public TypeInfo GetTypeFromSpecification(MetadataReader reader, Instantiation? genericContext, TypeSpecificationHandle handle, byte rawTypeKind)
        => reader.GetTypeSpecification(handle).DecodeSignature(this, genericContext);

    private static TypeInfo?[] CreateOpenParameters(string prefix, TypeSource source)
    {
        var table = new TypeInfo?[32];
        for (int i = 0; i < table.Length; i++)
            table[i] = new TypeInfo(prefix + i, source, GenericParameterIndex: i);
        return table;
    }

    public TypeInfo GetGenericTypeParameter(Instantiation? genericContext, int index)
        => genericContext is { } context && !context.TypeArgs.IsDefaultOrEmpty && index < context.TypeArgs.Length
            ? context.TypeArgs[index]
            : (uint)index < (uint)OpenTypeParameters.Length ? OpenTypeParameters[index]!
                : new TypeInfo("!" + index, TypeSource.GenericParameter, GenericParameterIndex: index);

    public TypeInfo GetGenericMethodParameter(Instantiation? genericContext, int index)
        => genericContext is { } context && !context.MethodArgs.IsDefaultOrEmpty && index < context.MethodArgs.Length
            ? context.MethodArgs[index]
            : (uint)index < (uint)OpenMethodParameters.Length ? OpenMethodParameters[index]!
                : new TypeInfo("!!" + index, TypeSource.GenericMethodParameter, GenericParameterIndex: index);

    public TypeInfo GetArrayType(TypeInfo elementType, ArrayShape shape)
        => new(elementType.Display + "[" + new string(',', shape.Rank - 1) + "]", TypeSource.Other, GenericArgs: [elementType]);

    public TypeInfo GetByReferenceType(TypeInfo elementType) => new(elementType.Display + "&", TypeSource.Other, GenericArgs: [elementType]);

    public TypeInfo GetPointerType(TypeInfo elementType) => new(elementType.Display + "*", TypeSource.Other, GenericArgs: [elementType]);

    public TypeInfo GetFunctionPointerType(MethodSignature<TypeInfo> signature)
        => new("method " + Naming.MethodSignatureText(signature, "*"), TypeSource.Other);

    public TypeInfo GetGenericInstantiation(TypeInfo genericType, ImmutableArray<TypeInfo> typeArguments)
    {
        var builder = new StringBuilder(genericType.Display.Length + 2);
        builder.Append(Naming.StripArity(genericType.Display)).Append('<');
        Naming.AppendTypeArguments(builder, typeArguments);
        return new(
            builder.Append('>').ToString(),
            genericType.Source,
            genericType.Handle,
            genericType.Owner,
            typeArguments);
    }

    public TypeInfo GetModifiedType(TypeInfo modifier, TypeInfo unmodifiedType, bool isRequired) => unmodifiedType;

    public TypeInfo GetPinnedType(TypeInfo elementType) => elementType;

    public TypeInfo GetSZArrayType(TypeInfo elementType) => new(elementType.Display + "[]", TypeSource.Other, GenericArgs: [elementType]);
}
