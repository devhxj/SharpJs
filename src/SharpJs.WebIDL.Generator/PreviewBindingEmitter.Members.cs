using System.Text;
using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private string? EmitAttribute(
        JsonElement attribute,
        InterfaceEmissionContext context,
        WebIdlDocumentation? documentation)
    {
        var originalName = attribute.GetStringOrNull("name") ?? string.Empty;
        var propertyName = GetAttributePropertyName(originalName, context.OwnerName);
        var propertyType = ResolveInlineType(
            attribute.GetProperty("idlType"),
            context.NamespaceName,
            CombineUnionBaseName(context.OwnerName, propertyName));
        var inheritanceDisposition = context.EnableInheritance
            ? GetPropertyInheritanceDisposition(context, propertyName, propertyType)
            : InheritanceDisposition.None;
        if (inheritanceDisposition == InheritanceDisposition.Skip)
        {
            return null;
        }

        var isStatic = context.ForceStatic || attribute.GetStringOrNull("special") == "static";
        var isReadOnly = attribute.GetBooleanOrNull("readonly") == true;
        var inheritanceModifier = inheritanceDisposition == InheritanceDisposition.New ? "new " : string.Empty;
        var getterExpr = isStatic
            ? FormatMemberAccess(context.HostPath, originalName)
            : FormatMemberAccess("(__arg1)", originalName);
        var setterExpr = isStatic
            ? $"({FormatMemberAccess(context.HostPath, originalName)} = __arg1)"
            : $"({FormatMemberAccess("(__arg1)", originalName)} = __arg2)";
        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation);
        builder.AppendLine($"public {inheritanceModifier}{(isStatic ? "static " : string.Empty)}extern {propertyType} {propertyName}");
        builder.AppendLine("{");
        builder.AppendLine($"    [ESInline({EscapeInlineTemplate(getterExpr)})]");
        builder.AppendLine("    get;");
        if (!isReadOnly)
        {
            builder.AppendLine($"    [ESInline({EscapeInlineTemplate(setterExpr)})]");
            builder.AppendLine("    set;");
        }
        builder.Append('}');
        return builder.ToString();
    }

    private string EmitConstructor(
        JsonElement constructor,
        string ownerName,
        string hostPath,
        string? namespaceName,
        WebIdlMemberDocumentation? documentation)
    {
        var arguments = constructor.GetArray("arguments");
        var parameters = BuildMethodParameters(arguments, namespaceName, ownerName, documentation);

        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation?.Documentation);
        AppendParameterDocumentation(builder, parameters);
        var ctorExpr = $"new {hostPath}({BuildInlineArguments(1, parameters)})";
        builder.AppendLine($"[ESInline({EscapeInlineTemplate(ctorExpr)})]");
        builder.Append($"public extern {WebIdlNaming.ToTypeName(ownerName)}({string.Join(", ", parameters.Select(static parameter => parameter.Signature))});");
        return builder.ToString();
    }

    private string? EmitOperation(
        JsonElement operation,
        InterfaceEmissionContext context,
        AccessorInfo accessorInfo,
        WebIdlMemberDocumentation? documentation)
    {
        var special = operation.GetStringOrNull("special") ?? string.Empty;
        var operationName = operation.GetStringOrNull("name");
        var returnType = operation.TryGetProperty("idlType", out var operationType)
            ? ResolveInlineType(
                operationType,
                context.NamespaceName,
                CombineUnionBaseName(
                    CombineUnionBaseName(context.OwnerName, WebIdlNaming.ToPascalCase(operationName ?? special)),
                    "Result"),
                "void")
            : "void";
        var arguments = operation.GetArray("arguments");

        if (string.IsNullOrWhiteSpace(operationName))
        {
            var unnamedDisposition = GetOperationInheritanceDisposition(context, special, string.Empty, arguments, returnType);
            if (unnamedDisposition == InheritanceDisposition.Skip)
            {
                return null;
            }

            var unnamedInheritanceModifier = unnamedDisposition == InheritanceDisposition.New ? "new " : string.Empty;
            var unnamedParameters = BuildMethodParameters(
                arguments,
                context.NamespaceName,
                CombineUnionBaseName(context.OwnerName, WebIdlNaming.ToPascalCase(special)),
                documentation);
            return special switch
            {
                "stringifier" => null,
                "getter" => EmitIndexerGetter(arguments, returnType, accessorInfo, context.NamespaceName, unnamedInheritanceModifier, documentation),
                "setter" => EmitIndexerSetter(arguments, context.OwnerName, accessorInfo, context.NamespaceName, unnamedInheritanceModifier, documentation),
                "deleter" => EmitDeleter(unnamedParameters, unnamedInheritanceModifier, documentation?.Documentation),
                _ => null,
            };
        }

        var methodName = GetOperationMethodName(operationName);
        var inheritanceDisposition = context.EnableInheritance
            ? GetOperationInheritanceDisposition(context, special, methodName, arguments, returnType)
            : InheritanceDisposition.None;
        if (inheritanceDisposition == InheritanceDisposition.Skip)
        {
            return null;
        }

        var parameters = BuildMethodParameters(
            arguments,
            context.NamespaceName,
            CombineUnionBaseName(context.OwnerName, methodName),
            documentation);
        var isStatic = context.ForceStatic || special == "static";
        var inheritanceModifier = inheritanceDisposition == InheritanceDisposition.New ? "new " : string.Empty;
        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation?.Documentation);
        AppendParameterDocumentation(builder, parameters);

        if (returnType != "void" && !string.IsNullOrWhiteSpace(documentation?.Returns))
            builder.Append("/// <returns>").Append(EscapeXmlDocumentation(documentation.Returns)).AppendLine("</returns>");
        var callExpr = isStatic
            ? $"{FormatMemberAccess(context.HostPath, operationName)}({BuildInlineArguments(1, parameters)})"
            : $"{FormatMemberAccess("(__arg1)", operationName)}({BuildInlineArguments(2, parameters)})";
        builder.AppendLine($"[ESInline({EscapeInlineTemplate(callExpr)})]");
        builder.Append($"public {inheritanceModifier}{(isStatic ? "static " : string.Empty)}extern {returnType} {methodName}({string.Join(", ", parameters.Select(static parameter => parameter.Signature))});");

        var lastArgument = arguments.LastOrDefault();
        if (lastArgument.ValueKind != JsonValueKind.Undefined
            && lastArgument.TryGetProperty("idlType", out var lastIdlType)
            && lastIdlType.GetBooleanOrNull("union") == true
            && ShouldEmitUnionTailOverloads(
                lastIdlType,
                context.NamespaceName,
                methodName,
                WebIdlNaming.ToPascalCase(lastArgument.GetStringOrNull("name") ?? string.Empty)))
        {
            var overloads = EmitUnionTailOverloads(
                context.HostPath,
                operationName,
                methodName,
                returnType,
                isStatic,
                inheritanceModifier,
                arguments,
                context.NamespaceName,
                CombineUnionBaseName(context.OwnerName, methodName),
                documentation);
            if (overloads.Count > 0)
            {
                builder.AppendLine();
                builder.AppendLine();
                builder.Append(string.Join(Environment.NewLine + Environment.NewLine, overloads));
            }
        }

        return builder.ToString();
    }

    private bool ShouldEmitUnionTailOverloads(
        JsonElement unionIdlType,
        string? namespaceName,
        string methodName,
        string lastArgumentName)
    {
        var resolvedUnionType = ResolveInlineType(
            unionIdlType,
            namespaceName,
            CombineUnionBaseName(methodName, lastArgumentName));

        return !string.IsNullOrWhiteSpace(resolvedUnionType);
    }

    private string? EmitIndexerGetter(
        IReadOnlyList<JsonElement> arguments,
        string returnType,
        AccessorInfo accessorInfo,
        string? namespaceName,
        string inheritanceModifier,
        WebIdlMemberDocumentation? documentation)
    {
        var parameters = BuildMethodParameters(arguments, namespaceName, "Indexer", documentation);
        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation?.Documentation);
        AppendParameterDocumentation(builder, parameters);
        if (accessorInfo.HasSetter)
        {
            builder.AppendLine($"public extern {inheritanceModifier}{returnType} this[{string.Join(", ", parameters.Select(static parameter => parameter.Signature))}]");
            builder.AppendLine("{");
            builder.AppendLine($"    [ESInline({EscapeInlineTemplate("(__arg1)[__arg2]")})]");
            builder.AppendLine("    get;");
            builder.AppendLine($"    [ESInline({EscapeInlineTemplate("((__arg1)[__arg2] = __arg3)")})]");
            builder.AppendLine("    set;");
            builder.Append('}');
        }
        else
        {
            builder.AppendLine($"public extern {inheritanceModifier}{returnType} this[{string.Join(", ", parameters.Select(static parameter => parameter.Signature))}]");
            builder.AppendLine("{");
            builder.AppendLine($"    [ESInline({EscapeInlineTemplate("(__arg1)[__arg2]")})]");
            builder.AppendLine("    get;");
            builder.Append('}');
        }
        return builder.ToString();
    }

    private string? EmitIndexerSetter(
        IReadOnlyList<JsonElement> arguments,
        string ownerName,
        AccessorInfo accessorInfo,
        string? namespaceName,
        string inheritanceModifier,
        WebIdlMemberDocumentation? documentation)
    {
        if (accessorInfo.HasGetter)
        {
            return null;
        }

        if (arguments.Count != 2)
        {
            throw new InvalidOperationException($"Setter operation on '{ownerName}' must have exactly two arguments.");
        }

        var indexType = ResolveInlineType(arguments[0].GetProperty("idlType"), namespaceName, "IndexerKey");
        var indexName = WebIdlNaming.ToCamelCase(arguments[0].GetStringOrNull("name") ?? string.Empty);
        var valueType = ResolveInlineType(arguments[1].GetProperty("idlType"), namespaceName, "IndexerValue");
        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation?.Documentation);
        builder.AppendLine($"public extern {inheritanceModifier}{valueType} this[{indexType} {indexName}]");
        builder.AppendLine("{");
        builder.AppendLine($"    [ESInline({EscapeInlineTemplate("((__arg1)[__arg2] = __arg3)")})]");
        builder.AppendLine("    set;");
        builder.Append('}');
        return builder.ToString();
    }

    private static string EmitDeleter(
        IReadOnlyList<MethodParameterEmission> parameters,
        string inheritanceModifier,
        WebIdlDocumentation? documentation)
    {
        var builder = new StringBuilder();
        AppendDocumentation(builder, documentation);
        AppendParameterDocumentation(builder, parameters);
        builder.AppendLine($"[ESInline(\"{BuildDeleterInlineTemplate(parameters)}\")]");
        builder.Append($"public extern {inheritanceModifier}void Delete({string.Join(", ", parameters.Select(static parameter => parameter.Signature))});");
        return builder.ToString();
    }

    private static string BuildDeleterInlineTemplate(IReadOnlyList<MethodParameterEmission> parameters)
    {
        return parameters.Count switch
        {
            1 => "delete (__arg1)[__arg2]",
            _ => throw new InvalidOperationException($"Deleter operation must have exactly one key argument, but found {parameters.Count}."),
        };
    }

    private static string FormatMemberAccess(string target, string member)
    {
        if (IsSimpleJsIdentifier(member))
            return $"{target}.{member}";
        return $"{target}[{JsonSerializer.Serialize(member)}]";
    }

    private static bool IsSimpleJsIdentifier(string value)
    {
        if (string.IsNullOrEmpty(value)) return false;
        var first = value[0];
        if (!(char.IsAsciiLetter(first) || first is '_' or '$')) return false;
        for (var i = 1; i < value.Length; i++)
        {
            var c = value[i];
            if (!(char.IsAsciiLetterOrDigit(c) || c is '_' or '$')) return false;
        }
        return true;
    }

    private static string BuildInlineArguments(int startIndex, IReadOnlyList<MethodParameterEmission> parameters)
    {
        var parts = new string[parameters.Count];
        for (var i = 0; i < parameters.Count; i++)
            parts[i] = FormatInlineArgument(startIndex + i, parameters[i]);
        return string.Join(", ", parts);
    }

    private static string FormatInlineArgument(int argIndex, MethodParameterEmission parameter)
    {
        var token = $"__arg{argIndex}";
        if (parameter.Signature.StartsWith("params ", StringComparison.Ordinal))
            return $"...{token}";
        if (parameter.Signature.Contains(" = default", StringComparison.Ordinal))
            return $"({token} ?? undefined)";
        return token;
    }

    private static string EscapeInlineTemplate(string expression) => JsonSerializer.Serialize(expression);

    private static string GetAttributePropertyName(string originalName, string ownerName, string? className = null)
    {
        var propertyName = WebIdlNaming.ToPascalCase(originalName);
        var resolvedClassName = className ?? WebIdlNaming.ToTypeName(ownerName);
        if (propertyName == resolvedClassName)
        {
            propertyName += "_";
        }

        if (originalName.Contains('-', StringComparison.Ordinal))
        {
            propertyName = string.Join(
                "_",
                originalName.Split('-', StringSplitOptions.RemoveEmptyEntries)
                    .Select(WebIdlNaming.ToPascalCase));
        }

        return propertyName;
    }

    private static string GetOperationMethodName(string operationName)
    {
        var methodName = WebIdlNaming.ToPascalCase(operationName);
        return methodName == "Item" ? "GetItem" : methodName;
    }

    private static string EscapeIdentifier(string value)
    {
        return value switch
        {
            "abstract" or "as" or "base" or "bool" or "break" or "byte" or "case" or "catch" or "char" or "checked" or
            "class" or "const" or "continue" or "decimal" or "default" or "delegate" or "do" or "double" or "else" or
            "enum" or "event" or "explicit" or "extern" or "false" or "finally" or "fixed" or "float" or "for" or
            "foreach" or "goto" or "if" or "implicit" or "in" or "int" or "interface" or "internal" or "is" or "lock" or
            "long" or "namespace" or "new" or "null" or "object" or "operator" or "out" or "override" or "params" or
            "private" or "protected" or "public" or "readonly" or "ref" or "return" or "sbyte" or "sealed" or "short" or
            "sizeof" or "stackalloc" or "static" or "string" or "struct" or "switch" or "this" or "throw" or "true" or
            "try" or "typeof" or "uint" or "ulong" or "unchecked" or "unsafe" or "ushort" or "using" or "virtual" or
            "void" or "volatile" or "while" => $"@{value}",
            _ => value,
        };
    }
}
