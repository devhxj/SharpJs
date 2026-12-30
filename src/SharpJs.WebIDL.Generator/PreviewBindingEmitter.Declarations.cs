using System.Text;
using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private string EmitTypedef(WebIdlDeclarationInventory declaration, string? namespaceName)
    {
        var name = WebIdlNaming.ToTypeName(declaration.Name ?? throw new InvalidOperationException("Typedef name is required."));
        var idlType = declaration.Payload.GetProperty("idlType");
        var aliasTarget = ResolveAliasTargetType(idlType, namespaceName, name, preferRequestedNameForFirstUnion: true);
        if (idlType.GetBooleanOrNull("union") == true
            && string.Equals(aliasTarget, GetQualifiedTypeName(namespaceName, name), StringComparison.Ordinal))
        {
            return string.Empty;
        }

        var exists = _typeMapper.TryResolveAliasValue(aliasTarget, out var existingValue);
        var value = exists ? existingValue : aliasTarget;
        if (value.EndsWith("?", StringComparison.Ordinal))
        {
            value = value[..^1];
        }

        _typeMapper.RegisterAlias(name, value);
        var mark = exists ? $"/*{aliasTarget}*/" : string.Empty;
        return $"global using {name} = {value};{mark}";
    }

    private string EmitEnum(WebIdlDeclarationInventory declaration)
    {
        var payload = declaration.Payload;
        var enumName = declaration.Name ?? throw new InvalidOperationException("Enum name is required.");
        var enumValues = payload.GetArray("values");
        var builder = new StringBuilder();
        AppendDocumentation(builder, declaration.Documentation);
        builder.AppendLine("[String]");
        builder.AppendLine($"[Wire({JsonSerializer.Serialize(enumName)})]");
        builder.AppendLine($"public enum {WebIdlNaming.ToTypeName(enumName)}");
        builder.AppendLine("{");

        for (var index = 0; index < enumValues.Count; index++)
        {
            var value = enumValues[index].GetStringOrNull("value") ?? string.Empty;
            var enumValueName = WebIdlNaming.ToPascalCase(string.IsNullOrEmpty(value) ? "Empty" : value);
            // WebIDL enum tokens are wire values. The C# name is only an authoring projection.
            AppendDocumentation(builder, GetMemberDocumentation(declaration, index)?.Documentation, 1);
            builder.AppendLine($"    [Wire({JsonSerializer.Serialize(value)})]");
            builder.Append($"    {enumValueName} = {index}");
            if (index < enumValues.Count - 1)
            {
                builder.AppendLine(",");
                builder.AppendLine();
            }
            else
            {
                builder.AppendLine();
            }
        }

        builder.Append('}');
        return builder.ToString();
    }

    private string EmitCallback(WebIdlDeclarationInventory declaration, string? namespaceName)
    {
        var payload = declaration.Payload;
        var callbackName = WebIdlNaming.ToTypeName(declaration.Name ?? throw new InvalidOperationException("Callback name is required."));
        var returnType = ResolveInlineType(payload.GetProperty("idlType"), namespaceName, callbackName, "void");
        var parameters = BuildParameterList(payload.GetArray("arguments"), namespaceName);

        var builder = new StringBuilder();
        AppendDocumentation(builder, declaration.Documentation);
        builder.Append($"public delegate {returnType} {callbackName}({parameters});");
        return builder.ToString();
    }

    private IReadOnlyList<string> EmitCallbackInterface(
        WebIdlDeclarationInventory declaration,
        string? namespaceName,
        ICollection<string> globalUsings)
    {
        var payload = declaration.Payload;
        var callbackInterfaceName = WebIdlNaming.ToTypeName(declaration.Name ?? throw new InvalidOperationException("Callback interface name is required."));
        var members = payload.GetArray("members");
        var operations = members.Where(static member => member.GetStringOrNull("type") == "operation").ToArray();
        if (operations.Length != 1)
        {
            throw new InvalidOperationException($"Callback interface '{declaration.Name}' must contain exactly one operation.");
        }

        var operationName = WebIdlNaming.ToPascalCase(operations[0].GetStringOrNull("name") ?? throw new InvalidOperationException("Operation name is required."));
        var aliasUnionType = ResolveInlineType(
            CreateUnionJson(
                CreateNamedTypeJson($"{callbackInterfaceName}Literal"),
                CreateNamedTypeJson($"{operationName}Callback")),
            namespaceName,
            callbackInterfaceName);
        globalUsings.Add($"global using {callbackInterfaceName} = {GetQualifiedTypeName(namespaceName, aliasUnionType)};");

        var operationIndex = Array.FindIndex(members.ToArray(), member => member.GetStringOrNull("type") == "operation");
        var emitted = new List<string>
        {
            EmitCallbackInterfaceDelegate(
                declaration.Name!,
                operations[0],
                namespaceName,
                declaration.Documentation,
                GetMemberDocumentation(declaration, operationIndex))
        };

        var partialKeyword = declaration.Partial == true ? " partial" : string.Empty;
        var builder = new StringBuilder();
        AppendDocumentation(builder, declaration.Documentation);
        builder.AppendLine("[Shape]");
        builder.AppendLine($"public{partialKeyword} sealed class {callbackInterfaceName}Literal");
        builder.AppendLine("{");

        var bodyMembers = new List<string>();
        for (var memberIndex = 0; memberIndex < members.Count; memberIndex++)
        {
            var member = members[memberIndex];
            var memberDocumentation = GetMemberDocumentation(declaration, memberIndex);
            var type = member.GetStringOrNull("type");
            if (type == "operation")
            {
                var memberName = member.GetStringOrNull("name") ?? throw new InvalidOperationException("Operation name is required.");
                var callbackName = WebIdlNaming.ToPascalCase(memberName);
                var callbackBuilder = new StringBuilder();
                AppendDocumentation(callbackBuilder, memberDocumentation?.Documentation);
                callbackBuilder.AppendLine($"[Wire({JsonSerializer.Serialize(memberName)})]");
                callbackBuilder.Append($"public {callbackName}Callback? {callbackName} {{ get; set; }}");
                bodyMembers.Add(Indent(callbackBuilder.ToString(), 1));
            }
            else if (type == "const")
            {
                bodyMembers.Add(Indent(EmitConst(member, declaration.Name!, namespaceName, memberDocumentation?.Documentation), 1));
            }
        }

        builder.Append(string.Join(Environment.NewLine + Environment.NewLine, bodyMembers));
        builder.AppendLine();
        builder.Append('}');

        emitted.Add(builder.ToString());
        return emitted;
    }

    private string EmitCallbackInterfaceDelegate(
        string interfaceName,
        JsonElement operation,
        string? namespaceName,
        WebIdlDocumentation? interfaceDocumentation,
        WebIdlMemberDocumentation? operationDocumentation)
    {
        var callbackName = WebIdlNaming.ToPascalCase(operation.GetStringOrNull("name") ?? throw new InvalidOperationException("Operation name is required."));
        var returnType = ResolveInlineType(operation.GetProperty("idlType"), namespaceName, callbackName, "void");
        var parameters = BuildParameterList(operation.GetArray("arguments"), namespaceName);

        var builder = new StringBuilder();
        AppendDocumentation(builder, operationDocumentation?.Documentation ?? interfaceDocumentation);
        builder.Append($"public delegate {returnType} {callbackName}Callback({parameters});");
        return builder.ToString();
    }

    private string EmitConst(JsonElement member, string owner, string? namespaceName, WebIdlDocumentation? documentation = null)
    {
        var memberName = member.GetStringOrNull("name") ?? throw new InvalidOperationException("Const name is required.");
        var type = ResolveInlineType(member.GetProperty("idlType"), namespaceName, WebIdlNaming.ToPascalCase(memberName));
        var propertyName = WebIdlNaming.ToPascalCase(member.GetStringOrNull("name") ?? throw new InvalidOperationException("Const name is required."));
        var value = _typeMapper.FormatValue(member.GetProperty("value"), member.GetProperty("idlType"), namespaceName);

        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation);
        // JavaScript Number/BigInt hosts are not C# const-compatible. Keep these constants
        // bound to the native interface object; CLR primitive WebIDL constants remain const.
        builder.Append(_typeMapper.IsNonConstHostType(type)
            ? $"public static extern {type} {propertyName} {{ [Snippet({EscapeInlineTemplate(FormatMemberAccess(owner, memberName))})] get; }}"
            : $"public const {type} {propertyName} = {value};");
        return builder.ToString();
    }
}
