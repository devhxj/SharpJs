using System.Text;
using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private Dictionary<string, WebIdlDeclarationInventory[]> _dictionaryGroups = new(StringComparer.Ordinal);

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
        var parent = declarations.Select(d => d.Inheritance).FirstOrDefault(n => !string.IsNullOrEmpty(n));
        var inherited = parent == null ? [] : DictionaryParameters(parent, namespaceName);
        var inheritanceClause = inheritances.Length > 0
            ? $" : {inheritances.Single()}({string.Join(", ", inherited.Select(p => p.PascalName))})" : string.Empty;

        var parameterGroups = declarations
            .Select(declaration => declaration.Payload.GetArray("members")
                .Select((member, memberIndex) => EmitDictionaryParameter(
                    member,
                    recordName,
                    namespaceName,
                    GetMemberDocumentation(declaration, memberIndex)?.Documentation))
                .ToArray())
            .ToArray();

        var builder = new StringBuilder();
        AppendDocumentation(builder, SelectDocumentation(declarations));
        var parameters = parameterGroups.SelectMany(g => g).Concat(inherited)
            .DistinctBy(p => p.PascalName).OrderByDescending(p => p.Required).ToArray();
        AppendDictionaryParameterDocumentation(builder, parameters);
        builder.AppendLine($"public record {recordName}(");
        builder.Append("    ");
        builder.Append(string.Join("," + Environment.NewLine + "    ", parameters.Select(p => p.PropertyDeclaration)));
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

            var original = parameterGroups[index];
            var group = original.Concat(parameters.Where(p => p.Required)).DistinctBy(p => p.PascalName)
                .OrderByDescending(p => p.Required).ToArray();
            var methodNameSuffix = original.Length > 3
                ? $"{string.Concat(original.Take(3).Select(static item => item.PascalName))}{original.Length}"
                : string.Concat(original.Select(static item => item.PascalName));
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

    // 派生记录转发基类参数。属性与原键仍由基类声明，避免在派生类型上生成同名存储。
    private DictionaryParameterEmission[] DictionaryParameters(string name, string? namespaceName)
    {
        var declarations = _dictionaryGroups[name];
        var parent = declarations.Select(d => d.Inheritance).FirstOrDefault(n => !string.IsNullOrEmpty(n));
        return declarations.SelectMany(d => d.Payload.GetArray("members").Select((m, i) =>
                EmitDictionaryParameter(m, WebIdlNaming.ToTypeName(name), namespaceName, GetMemberDocumentation(d, i)?.Documentation)))
            .Concat(parent == null ? [] : DictionaryParameters(parent, namespaceName))
            .DistinctBy(p => p.PascalName).OrderByDescending(p => p.Required)
            .Select(p => p with { Inherited = true }).ToArray();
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

        if (isRequired)
        {
            var requiredType = isNullable ? ToOptionalType(type) : typeKey;
            return new DictionaryParameterEmission(memberName, requiredType == "bool", false, pascalName, pascalName.TrimStart('@'),
                $"{requiredType} {pascalName}",
                $"[ESName({JsonSerializer.Serialize(memberName)})] {requiredType} {pascalName}", documentation, Required: true);
        }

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
                $"{type} {pascalName} = {value}",
                $"[ESName({JsonSerializer.Serialize(memberName)})] {type} {argumentName} = {value}",
                documentation);
        }

        var propertyType = ToOptionalType(typeKey);
        return new DictionaryParameterEmission(
            memberName, propertyType == "bool", !isNullable && propertyType.EndsWith('?'),
            pascalName,
            pascalName.TrimStart('@'),
            $"{propertyType} {pascalName} = default",
            $"[ESName({JsonSerializer.Serialize(memberName)})] {propertyType} {pascalName} = default",
            documentation);
    }

    private sealed record DictionaryParameterEmission(
        string WireName,
        bool IsBoolean,
        bool OmitNull,
        string PascalName,
        string ArgumentName,
        string Parameter,
        string ArgumentCode,
        WebIdlDocumentation? Documentation,
        bool Required = false,
        bool Inherited = false)
    {
        public string PropertyDeclaration => Inherited ? Parameter :
            $"[property: ESName({JsonSerializer.Serialize(WireName)})] {Parameter}";
    }
}
