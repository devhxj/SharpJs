using System.Reflection;
using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Metadata;

/// <summary>同一枚举的 CIL 常量与 JS 文本一一配对。未标记的枚举保留数值表示。</summary>
internal sealed record EnumProjection(IReadOnlyList<(object Number, string Text)> Values)
{
    internal static EnumProjection? Read(TypeInfo type, TypeNameFormatter formatter)
    {
        if (formatter.ResolveDefinition(type) is not { Owner: { } image, Handle: { Kind: HandleKind.TypeDefinition } handle })
            return null;
        var metadata = image.Metadata;
        var definition = metadata.GetTypeDefinition((TypeDefinitionHandle)handle);
        if (!AttributeDecoder.Decode(image, definition.GetCustomAttributes(), formatter, ContractNames.StringAttribute).Any())
            return null;
        var values = new List<(object, string)>();
        foreach (var fieldHandle in definition.GetFields())
        {
            var field = metadata.GetFieldDefinition(fieldHandle);
            if (!field.Attributes.HasFlag(FieldAttributes.Literal) || field.GetDefaultValue().IsNil) continue;
            var constant = metadata.GetConstant(field.GetDefaultValue());
            var value = metadata.GetBlobReader(constant.Value).ReadConstant(constant.TypeCode)!;
            values.Add((value, AttributeDecoder.WireName(image, fieldHandle, formatter) ?? metadata.GetString(field.Name)));
        }
        return new(values);
    }
}
