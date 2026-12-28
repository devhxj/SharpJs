using System.Text;
using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private string EmitDictionary(IReadOnlyList<WebIdlDeclarationInventory> declarations, string? namespaceName)
    {
        var name = declarations[0].Name ?? throw new InvalidOperationException("Dictionary name is required.");
        var recordName = WebIdlNaming.ToTypeName(name);
        var inheritances = declarations
            .Select(static declaration => declaration.Inheritance)
            .Where(static inheritance => !string.IsNullOrWhiteSpace(inheritance))
            .Select(static inheritance => WebIdlNaming.ToTypeName(inheritance!))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var inheritanceClause = inheritances.Length > 0 ? $" : {string.Join(", ", inheritances)}" : string.Empty;

        var parameterGroups = declarations
            .Select(declaration => declaration.Payload.GetArray("members")
                .Select((member, memberIndex) => EmitDictionaryParameter(
                    member,
                    recordName,
                    namespaceName,
                    GetMemberDocumentation(declaration, memberIndex)?.Documentation))
                .ToArray())
            .ToArray();

        if (parameterGroups.Length == 1 && parameterGroups[0].Length == 0)
        {
            var emptyDictionary = new StringBuilder();
            AppendDocumentation(emptyDictionary, SelectDocumentation(declarations));
            emptyDictionary.Append($"public abstract record {recordName}();");
            return emptyDictionary.ToString();
        }

        var builder = new StringBuilder();
        AppendDocumentation(builder, SelectDocumentation(declarations));
        AppendDictionaryParameterDocumentation(builder, parameterGroups.SelectMany(static group => group));
        // Multi-group dictionaries expose the existing extern Optional* construction protocol.
        // Ordinary data records need no host marker merely to participate in compilation.
        if (parameterGroups.Length > 1)
            builder.AppendLine("[ESHost]");
        builder.AppendLine($"public record {recordName}(");
        builder.Append("    ");
        builder.Append(string.Join("," + Environment.NewLine + "    ", parameterGroups.SelectMany(static group => group).Select(static parameter => parameter.Code)));
        builder.Append($"){inheritanceClause}");

        if (parameterGroups.Length == 1)
        {
            builder.Append(';');
            return builder.ToString();
        }

        builder.AppendLine();
        builder.AppendLine("{");
        for (var index = 0; index < parameterGroups.Length; index++)
        {
            if (index > 0)
            {
                builder.AppendLine();
            }

            var group = parameterGroups[index];
            var methodNameSuffix = group.Length > 3
                ? $"{string.Concat(group.Take(3).Select(static item => item.PascalName))}{group.Length}"
                : string.Concat(group.Select(static item => item.PascalName));
            AppendBridgeDocumentation(builder, "仅使用本组参数构造 WebIDL 字典。其他扩展组成员保持未指定；运行时按相应 Web API 的默认规则处理。", 1);
            AppendDictionaryParameterDocumentation(builder, group, 1, factory: true);
            builder.AppendLine("    /// <returns>包含本组已指定成员的字典对象。</returns>");
            // 分组工厂只构造当前组。使用原始 WebIDL 键，避免把 C# 的转义、重命名带给宿主。
            var fields = group.Select((p, i) =>
            {
                var value = $"__arg{i + 1}";
                if (p.IsBoolean) value = "!!" + value;
                if (p.OmitNull) value += " ?? void 0";
                return $"{JsonSerializer.Serialize(p.WireName)}: {value}";
            });
            builder.AppendLine($"    [ESInline({EscapeInlineTemplate("({ " + string.Join(", ", fields) + " })")})]");
            builder.Append($"    public extern static {recordName} Optional{methodNameSuffix}(");
            if (group.Length == 0)
            {
                builder.AppendLine(");");
                continue;
            }

            builder.AppendLine();
            builder.Append("        ");
            builder.Append(string.Join("," + Environment.NewLine + "        ", group.Select(static parameter => parameter.ArgumentCode)));
            builder.AppendLine(");");
        }

        builder.Append('}');
        return builder.ToString();
    }

    private DictionaryParameterEmission EmitDictionaryParameter(
        JsonElement member,
        string ownerName,
        string? namespaceName,
        WebIdlDocumentation? documentation)
    {
        var memberName = member.GetStringOrNull("name") ?? throw new InvalidOperationException("Dictionary member name is required.");
        var pascalName = WebIdlNaming.ToPascalCase(memberName);
        var idlType = member.GetProperty("idlType");
        var type = ResolveInlineType(idlType, namespaceName, CombineUnionBaseName(ownerName, pascalName));
        var typeKey = type.EndsWith("?", StringComparison.Ordinal) ? type[..^1] : type;
        var hasDefault = member.TryGetProperty("default", out var defaultValue) && defaultValue.ValueKind != JsonValueKind.Null;
        var isEnumType = _typeMapper.IsEnumType(typeKey);
        var isNullable = idlType.GetBooleanOrNull("nullable") == true;
        var isRequired = member.GetBooleanOrNull("required") == true;

        if (hasDefault)
        {
            var value = _typeMapper.FormatValue(defaultValue, idlType, namespaceName);
            if (isEnumType)
            {
                var enumValue = NormalizeEnumValue(value);
                // Specs occasionally retain an older wire-token default after
                // removing that token from the enum. Preserve compilability and
                // let the all-zero C# default represent the omitted value.
                value = _typeMapper.HasEnumValue(typeKey, enumValue)
                    ? $"{typeKey}.{enumValue}"
                    : "default";
            }

            if (idlType.GetBooleanOrNull("union") == true)
            {
                value = isNullable ? "default" : $"new()/*{value}*/";
            }

            value = AddNumericSuffix(type, value);

            if (!isRequired && !isNullable && !_typeMapper.IsOptionalPrimitive(typeKey) && !isEnumType)
            {
                type = $"{typeKey}?";
                value = "default";
            }

            var argumentName = WebIdlNaming.ToCamelCase(memberName);
            return new DictionaryParameterEmission(
                memberName, type == "bool", value == "default" && !isNullable && type.EndsWith('?'),
                pascalName,
                argumentName.TrimStart('@'),
                $"[property: ESName({JsonSerializer.Serialize(memberName)})] {type} {pascalName} = {value}",
                $"[ESName({JsonSerializer.Serialize(memberName)})] {type} {argumentName} = {value}",
                documentation);
        }

        var propertyType = _typeMapper.IsOptionalPrimitive(typeKey) ? typeKey : $"{typeKey}?";
        return new DictionaryParameterEmission(
            memberName, propertyType == "bool", !isNullable && propertyType.EndsWith('?'),
            pascalName,
            pascalName.TrimStart('@'),
            $"[property: ESName({JsonSerializer.Serialize(memberName)})] {propertyType} {pascalName} = default",
            $"[ESName({JsonSerializer.Serialize(memberName)})] {propertyType} {pascalName} = default",
            documentation);
    }

    private sealed record DictionaryParameterEmission(
        string WireName,
        bool IsBoolean,
        bool OmitNull,
        string PascalName,
        string ArgumentName,
        string Code,
        string ArgumentCode,
        WebIdlDocumentation? Documentation);
}
