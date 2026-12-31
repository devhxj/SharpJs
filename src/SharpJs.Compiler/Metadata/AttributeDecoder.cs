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
    /// <summary>普通 extern 调用和自举指令的模板取自同一份 Snippet 声明。</summary>
    internal static bool TryReadSnippet(LoadedAssembly assembly, MethodDefinition method,
        TypeNameFormatter formatter, out string template)
    {
        foreach (var attr in Decode(assembly, method.GetCustomAttributes(), formatter, Bindings.ContractNames.SnippetAttribute))
            if (attr is { ArgumentsComplete: true, Arguments: [string expression] })
            {
                template = expression;
                return true;
            }
        template = string.Empty;
        return false;
    }

    /// <summary>读取声明指定的 JS 拼写。保留空串以区别于未命名的枚举项。</summary>
    internal static string? WireName(LoadedAssembly image, EntityHandle member, TypeNameFormatter formatter) =>
        Decode(image, image.Metadata.GetCustomAttributes(member), formatter, Bindings.ContractNames.WireAttribute)
            .FirstOrDefault() is { ArgumentsComplete: true, Arguments: [string name] } ? name : null;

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
                var decoded = attribute.DecodeValue(new AttributeTypes(assembly, formatter));
                arguments = [.. decoded.FixedArguments.Select(a => Value(a.Value))];
                if (!decoded.NamedArguments.IsEmpty)
                {
                    var members = named.ToBuilder();
                    foreach (var argument in decoded.NamedArguments)
                        members[argument.Name ?? throw new BadImageFormatException()] = Value(argument.Value);
                    named = members.ToImmutable();
                }
                complete = true;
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

    // SRM 返回带元素类型的不可变数组。声明层消费的是实际参数值，需保留 null 与空数组的区别。
    private static object? Value(object? value) =>
        value is ImmutableArray<CustomAttributeTypedArgument<TypeInfo>> items
            ? items.Select(item => Value(item.Value)).ToArray() : value;
}

/// <summary>让 SRM 按所属映像和签名解码特性，生成器与编译器共用类型解析和枚举布局。</summary>
internal sealed class AttributeTypes(LoadedAssembly assembly, TypeNameFormatter formatter) : ICustomAttributeTypeProvider<TypeInfo>
{
    public TypeInfo GetPrimitiveType(PrimitiveTypeCode code) => formatter.GetPrimitiveType(code);
    public TypeInfo GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte kind) =>
        formatter.GetTypeFromDefinition(reader, handle, kind);
    public TypeInfo GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte kind) =>
        formatter.GetTypeFromReference(reader, handle, kind);
    public TypeInfo GetSZArrayType(TypeInfo element) => formatter.GetSZArrayType(element);
    public TypeInfo GetSystemType() => new(typeof(Type).FullName!, TypeSource.Other);
    public bool IsSystemType(TypeInfo type) => type.Display == typeof(Type).FullName &&
        (type.Source == TypeSource.Other || FrameworkAssembly.IsCoreScope(type));

    public TypeInfo GetTypeFromSerializedName(string name)
    {
        // 反射名使用 + 表示嵌套。显式指定其他程序集时，不能套用当前映像里的同名类型。
        if (!TypeName.TryParse(name, out var parsed)) throw new BadImageFormatException();
        if (parsed.IsSimple && (parsed.AssemblyName == null ||
                string.Equals(parsed.AssemblyName.Name, assembly.Name, StringComparison.OrdinalIgnoreCase)) &&
            assembly.TryFindType(parsed.FullName.Replace('+', '/'), out var type))
            return assembly.DefinitionType(type);
        return new TypeInfo(name, TypeSource.Other);
    }

    public PrimitiveTypeCode GetUnderlyingEnumType(TypeInfo type)
    {
        // 猜测枚举宽度会让后面的字符串和命名参数错位。缺少定义时整条特性不可用。
        // 命名实参的枚举类型以程序集限定名编码，构造器实参则来自已解码的 TypeDef 或 TypeRef。
        if (type.Source == TypeSource.Other)
            type = formatter.SerializedEnum(assembly, type.Display) ?? throw new BadImageFormatException();
        if (formatter.EnumStorage(type) is { } storage &&
            PrimitiveSignature.Code(storage.Display) is >= PrimitiveTypeCode.SByte and <= PrimitiveTypeCode.UInt64 and var code)
            return code;
        throw new BadImageFormatException();
    }
}
