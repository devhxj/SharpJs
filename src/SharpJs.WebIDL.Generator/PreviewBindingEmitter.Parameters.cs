using System.Text;
using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private string BuildParameterList(IReadOnlyList<JsonElement> arguments, string? namespaceName)
    {
        return string.Join(", ", arguments.Select(argument =>
        {
            var argumentName = argument.GetStringOrNull("name") ?? string.Empty;
            var type = ResolveInlineType(
                argument.GetProperty("idlType"),
                namespaceName,
                CombineUnionBaseName("Parameter", WebIdlNaming.ToPascalCase(argumentName)));
            var name = WebIdlNaming.ToCamelCase(argumentName);
            return $"{type} {name}";
        }));
    }

    private static string NormalizeEnumValue(string value)
    {
        var unwrapped = value.Trim('"');
        return WebIdlNaming.ToPascalCase(string.IsNullOrEmpty(unwrapped) ? "Empty" : unwrapped);
    }

    private static string AddNumericSuffix(string type, string value)
    {
        return type switch
        {
            "double" => $"{value}d",
            "float" => $"{value}f",
            _ => value,
        };
    }

    // 方法参数还可使用字符串和枚举常量。字典属性的可空性只依赖基础值类型集。
    private bool CanUseLiteralOptionalParameterDefault(string typeKey, bool isEnumType)
        => isEnumType || typeKey == "string" || _typeMapper.IsOptionalPrimitive(typeKey);

    private IReadOnlyList<MethodParameterEmission> BuildMethodParameters(
        IReadOnlyList<JsonElement> arguments,
        string? namespaceName,
        string ownerBaseName,
        WebIdlMemberDocumentation? documentation = null)
    {
        var parameters = new List<MethodParameterEmission>();
        var hasOptionalParameter = false;

        for (var argumentIndex = 0; argumentIndex < arguments.Count; argumentIndex++)
        {
            var argument = arguments[argumentIndex];
            var argumentDocumentation = GetArgumentDocumentation(documentation, argumentIndex);
            var originalName = argument.GetStringOrNull("name") ?? string.Empty;
            var name = WebIdlNaming.ToCamelCase(originalName);
            var idlType = argument.GetProperty("idlType");
            var type = ResolveInlineType(
                idlType,
                namespaceName,
                CombineUnionBaseName(ownerBaseName, WebIdlNaming.ToPascalCase(originalName)));
            var typeKey = type.EndsWith("?", StringComparison.Ordinal) ? type[..^1] : type;
            var isOptional = argument.GetBooleanOrNull("optional") == true;
            var isVariadic = argument.GetBooleanOrNull("variadic") == true;
            string? defaultValue = null;

            if (isVariadic)
            {
                var variadicType = type.EndsWith("[]", StringComparison.Ordinal) ? type : $"{type}[]";
                parameters.Add(new MethodParameterEmission(
                    OriginalName: originalName,
                    CommentName: name.TrimStart('@'),
                    Signature: $"params {variadicType} {name}",
                    Type: variadicType,
                    Name: name,
                    Documentation: argumentDocumentation));
                continue;
            }

            if (argument.TryGetProperty("default", out var argumentDefault) && argumentDefault.ValueKind != JsonValueKind.Null)
            {
                var value = _typeMapper.FormatValue(argumentDefault, idlType, namespaceName);
                var isEnumType = _typeMapper.IsEnumType(typeKey);
                if (isEnumType && (idlType.GetBooleanOrNull("nullable") != true || (value.Length > 0 && value is not "default" and not "null")))
                {
                    value = $"{typeKey}.{NormalizeEnumValue(value)}";
                }

                // 无法编入 C# 可选参数的默认值使用可空签名，以 default 表示省略。
                if (value == "null" || !CanUseLiteralOptionalParameterDefault(typeKey, isEnumType))
                {
                    type = ToOptionalType(type);
                    defaultValue = "default";
                }
                else
                {
                    value = AddNumericSuffix(type, value);
                    defaultValue = value;
                }

                hasOptionalParameter = true;
            }
            // C# 要求可选参数之后的普通参数也提供默认值。
            else if (isOptional || hasOptionalParameter)
            {
                type = ToOptionalType(type);
                defaultValue = "default";
                hasOptionalParameter = true;
            }

            parameters.Add(new MethodParameterEmission(
                OriginalName: originalName,
                CommentName: name.TrimStart('@'),
                Signature: $"{type} {name}{(defaultValue is null ? string.Empty : $" = {defaultValue}")}",
                Type: type,
                Name: name,
                Documentation: argumentDocumentation));
        }

        return parameters;
    }

    private IReadOnlyList<string> EmitUnionTailOverloads(
        string ownerName,
        string originalOperationName,
        string methodName,
        string returnType,
        bool isStatic,
        string inheritanceModifier,
        IReadOnlyList<JsonElement> arguments,
        string? namespaceName,
        string ownerBaseName,
        WebIdlMemberDocumentation? documentation)
    {
        var lastArgument = arguments[^1];
        var lastArgumentName = WebIdlNaming.ToCamelCase(lastArgument.GetStringOrNull("name") ?? string.Empty);
        var priorArguments = arguments.Take(arguments.Count - 1).ToArray();
        var priorParameters = BuildMethodParameters(priorArguments, namespaceName, ownerBaseName, documentation);
        var overloads = new List<string>();

        foreach (var unionType in lastArgument.GetProperty("idlType").GetArray("idlType"))
        {
            var type = ResolveInlineType(
                unionType,
                namespaceName,
                CombineUnionBaseName(methodName, WebIdlNaming.ToPascalCase(lastArgumentName)));
            var typeKey = type.EndsWith("?", StringComparison.Ordinal) ? type[..^1] : type;
            var parameterType = _typeMapper.IsDictionaryType(typeKey) ? $"{typeKey}?" : type;
            var signatureParts = priorParameters.Select(static parameter => parameter.Signature).ToList();
            signatureParts.Add(_typeMapper.IsDictionaryType(typeKey)
                ? $"{parameterType} {lastArgumentName} = default"
                : $"{parameterType} {lastArgumentName}");

            var builder = new StringBuilder();
            AppendDocumentation(builder, documentation?.Documentation);
            AppendParameterDocumentation(builder, priorParameters);
            var lastArgumentDocumentation = GetArgumentDocumentation(documentation, arguments.Count - 1);
            if (lastArgumentDocumentation is not null)
            {
                builder.Append("/// <param name=\"")
                    .Append(EscapeXmlDocumentation(lastArgumentName.TrimStart('@')))
                    .Append("\">");
                if (!string.IsNullOrWhiteSpace(lastArgumentDocumentation.Prose))
                {
                    builder.Append(EscapeXmlDocumentation(lastArgumentDocumentation.Prose)).Append(' ');
                }

                AppendDocumentationLink(builder, lastArgumentDocumentation);
                builder.AppendLine("</param>");
            }

            var startIdx = isStatic ? 1 : 2;
            var overloadArgs = new List<string>(priorParameters.Count + 1);
            for (var i = 0; i < priorParameters.Count; i++)
                overloadArgs.Add(FormatInlineArgument(startIdx + i, priorParameters[i]));
            var lastToken = $"__arg{startIdx + priorParameters.Count}";
            overloadArgs.Add(_typeMapper.IsDictionaryType(typeKey) ? $"({lastToken} ?? undefined)" : lastToken);
            var callTarget = isStatic ? ownerName : "(__arg1)";
            builder.AppendLine($"[ESInline({EscapeInlineTemplate($"{FormatMemberAccess(callTarget, originalOperationName)}({string.Join(", ", overloadArgs)})")})]");
            builder.Append($"public {inheritanceModifier}{(isStatic ? "static " : string.Empty)}extern {returnType} {methodName}({string.Join(", ", signatureParts)});");
            overloads.Add(builder.ToString());
        }

        return overloads;
    }

    private static string ToOptionalType(string type)
        => type.EndsWith("?", StringComparison.Ordinal) ? type : $"{type}?";

    private sealed record MethodParameterEmission(
        string OriginalName,
        string CommentName,
        string Signature,
        string Type,
        string Name,
        WebIdlDocumentation? Documentation);
}
