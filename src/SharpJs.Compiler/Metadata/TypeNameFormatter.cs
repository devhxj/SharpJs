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
    internal AssemblySet Assemblies => set;

    internal static string SignatureName(string display) => PrimitiveSignature.Normalize(display);

    private static readonly TypeInfo?[] OpenTypeParameters = CreateOpenParameters("!", TypeSource.GenericParameter);
    private static readonly TypeInfo?[] OpenMethodParameters = CreateOpenParameters("!!", TypeSource.GenericMethodParameter);

    public TypeInfo GetPrimitiveType(PrimitiveTypeCode typeCode) => PrimitiveSignature.Decode(typeCode);

    /// <summary>TypeDef 由所属映像按行缓存，句柄不能用于其他读取器。</summary>
    public TypeInfo GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind)
        => set[reader].DefinitionType(handle);

    /// <summary>保留 TypeRef 的声明范围，允许缺失的框架定义通过绑定清单解释。</summary>
    public TypeInfo GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
        => set[reader].ReferenceType(handle);

    /// <summary>在签名所属的程序集集合中解析类型定义。无法解析的引用保留原状。</summary>
    internal TypeInfo ResolveDefinition(TypeInfo type) =>
        type is { Source: TypeSource.Reference, Owner: { } owner, Handle: { Kind: HandleKind.TypeReference } handle } &&
        set.TryResolveType(owner.Metadata, (TypeReferenceHandle)handle, out var target, out var definition)
            ? target.DefinitionType(definition)
            : type;

    /// <summary>解析特性中按反射全名编码的枚举定义。只允许使用声明映像的真实 AssemblyRef。</summary>
    internal TypeInfo? SerializedEnum(LoadedAssembly image, string name)
    {
        if (!TypeName.TryParse(name, out var parsed) || !parsed.IsSimple || parsed.AssemblyName is not { } assembly)
            return null;
        var reader = image.Metadata;
        foreach (var handle in reader.AssemblyReferences)
        {
            var reference = reader.GetAssemblyReference(handle).GetAssemblyName();
            if (StringComparer.OrdinalIgnoreCase.Equals(reference.FullName, assembly.FullName) &&
                set.ResolveAssembly(reader, handle) is { } owner &&
                owner.TryFindType(parsed.FullName.Replace('+', '/'), out var type))
                return owner.DefinitionType(type);
        }
        return null;
    }

    /// <summary>按已解析枚举的唯一实例字段确定存储类型。特性参数、验证栈和内存布局共用此结果。</summary>
    internal TypeInfo? EnumStorage(TypeInfo type) => EnumDefinition(type)?.Storage;

    /// <summary>枚举成员、底层存储和装箱类型必须来自同一具体定义。System.Enum 本身没有枚举存储。</summary>
    internal (LoadedAssembly Assembly, TypeDefinitionHandle Definition, TypeInfo Storage)? EnumDefinition(TypeInfo type)
    {
        if (ResolveDefinition(type) is not { Owner: { } owner, Handle: { Kind: HandleKind.TypeDefinition } handle })
            return null;
        var definition = (TypeDefinitionHandle)handle;
        var parent = owner.Metadata.GetTypeDefinition(definition).BaseType;
        if (parent.IsNil) return null;
        var baseType = TokenResolver.TypeOf(owner, parent, this, Instantiation.Empty);
        return baseType.DefinitionName == typeof(Enum).FullName && FrameworkAssembly.IsCoreScope(ResolveDefinition(baseType))
            && TypeShape.SingleInstanceField(owner, definition, this, Instantiation.Empty) is { } storage
            ? (owner, definition, storage) : null;
    }

    /// <summary>TypeSpec 依赖调用点的泛型上下文，不能仅按元数据行缓存。</summary>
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
        => new("method " + Naming.MethodSignatureText(signature, "*"), TypeSource.Other) { FunctionPointer = new(signature) };

    public TypeInfo GetGenericInstantiation(TypeInfo genericType, ImmutableArray<TypeInfo> typeArguments)
    {
        return new(Naming.GenericName(genericType.Display, typeArguments),
            genericType.Source,
            genericType.Handle,
            genericType.Owner,
            typeArguments);
    }

    public TypeInfo GetModifiedType(TypeInfo modifier, TypeInfo unmodifiedType, bool isRequired) => unmodifiedType;

    public TypeInfo GetPinnedType(TypeInfo elementType) => elementType;

    public TypeInfo GetSZArrayType(TypeInfo elementType) => new(elementType.Display + "[]", TypeSource.Other, GenericArgs: [elementType]);
}

/// <summary>同一个 ECMA-335 原语的签名关键字、元素代码和装箱后的 CLR 类型名。</summary>
/// <remarks>
/// TypeRef 和 ELEMENT_TYPE_* 可以指向同一种数值。绑定生成器与编译器共用此表。
/// object 和 string 有运行时标签，但命名引用在签名中保留原拼写以维持绑定键稳定。
/// </remarks>
internal static class PrimitiveSignature
{
    private static readonly Dictionary<PrimitiveTypeCode, TypeInfo> Types = new();
    private static readonly Dictionary<string, PrimitiveTypeCode> Tags = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, PrimitiveTypeCode> Keywords = new(StringComparer.Ordinal);

    static PrimitiveSignature()
    {
        Register(PrimitiveTypeCode.Boolean, "bool");
        Register(PrimitiveTypeCode.Char, "char");
        Register(PrimitiveTypeCode.SByte, "int8");
        Register(PrimitiveTypeCode.Byte, "uint8");
        Register(PrimitiveTypeCode.Int16, "int16");
        Register(PrimitiveTypeCode.UInt16, "uint16");
        Register(PrimitiveTypeCode.Int32, "int32");
        Register(PrimitiveTypeCode.UInt32, "uint32");
        Register(PrimitiveTypeCode.Int64, "int64");
        Register(PrimitiveTypeCode.UInt64, "uint64");
        Register(PrimitiveTypeCode.IntPtr, "native int");
        Register(PrimitiveTypeCode.UIntPtr, "native uint");
        Register(PrimitiveTypeCode.Single, "float32");
        Register(PrimitiveTypeCode.Double, "float64");
        Register(PrimitiveTypeCode.String, "string");
        Register(PrimitiveTypeCode.Object, "object");
        Register(PrimitiveTypeCode.Void, "void");
        Register(PrimitiveTypeCode.TypedReference, "typedref");
    }

    private static void Register(PrimitiveTypeCode code, string keyword)
    {
        Types.Add(code, new TypeInfo(keyword, TypeSource.Other));
        Keywords.Add(keyword, code);
        if (code is not (PrimitiveTypeCode.Void or PrimitiveTypeCode.TypedReference))
            Tags.Add("System." + code, code);
    }

    internal static TypeInfo Decode(PrimitiveTypeCode code) =>
        Types.TryGetValue(code, out var type) ? type : new TypeInfo(code.ToString(), TypeSource.Other);

    internal static PrimitiveTypeCode TagCode(string tag) => Tags.GetValueOrDefault(tag);

    internal static PrimitiveTypeCode Code(string display) =>
        Keywords.TryGetValue(display, out var code) ? code : TagCode(display);

    internal static bool IsKeyword(string name) => Keywords.ContainsKey(name);

    internal static bool IsValue(PrimitiveTypeCode code) =>
        code is not (0 or PrimitiveTypeCode.Void or PrimitiveTypeCode.TypedReference or
            PrimitiveTypeCode.String or PrimitiveTypeCode.Object);

    internal static string Normalize(string name) =>
        Tags.TryGetValue(name, out var code) && IsValue(code) ? Types[code].Display : name;

    internal static string RuntimeTag(string name) =>
        Keywords.TryGetValue(name, out var code) && code is not (PrimitiveTypeCode.Void or PrimitiveTypeCode.TypedReference)
            ? "System." + code : name;
}
