using System.Text;
using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private string EmitInterface(
        IReadOnlyList<WebIdlDeclarationInventory> declarations,
        string? namespaceName,
        bool isInheritedByOtherType,
        IReadOnlyDictionary<string, string[]> includesByTarget)
    {
        var originalName = declarations[0].Name ?? throw new InvalidOperationException("Interface name is required.");
        var className = WebIdlNaming.ToTypeName(originalName);
        var inheritances = declarations
            .Select(static declaration => declaration.Inheritance)
            .Where(static inheritance => !string.IsNullOrWhiteSpace(inheritance))
            .Select(static inheritance => WebIdlNaming.ToTypeName(inheritance!))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        if (inheritances.Length > 1)
        {
            throw new InvalidOperationException($"Interface '{originalName}' has multiple inheritance entries, which is not supported yet.");
        }

        var members = declarations
            .SelectMany(declaration => declaration.Payload.GetArray("members"))
            .ToArray();
        var distinctMembers = DistinctMembers(members, namespaceName);
        var memberDocumentationByKey = new Dictionary<string, WebIdlMemberDocumentation>(
            BuildMemberDocumentationByKey(declarations, namespaceName),
            StringComparer.Ordinal);
        var effectiveMembers = GetEffectiveInterfaceMembers(declarations, namespaceName, includesByTarget);
        var interfaceKey = BuildTypeKey(namespaceName, originalName);
        _interfaceCachesByKey.TryGetValue(interfaceKey, out var interfaceCache);
        var inheritanceParts = new List<string>();
        var primaryConstructor = string.Empty;
        if (inheritances.Length == 1)
        {
            var parentName = inheritances[0];
            var parentKey = ResolveInterfaceKey(
                namespaceName,
                declarations.Select(static declaration => declaration.Inheritance).FirstOrDefault(static inheritance => !string.IsNullOrWhiteSpace(inheritance)));
            if (parentKey is not null && _interfaceCachesByKey.TryGetValue(parentKey, out var parentCache))
            {
                var noParameterConstructors = parentCache.Constructors.Where(static ctor => ctor.ParameterCount == 0).ToArray();
                var childConstructors = distinctMembers
                    .Where(static member => member.GetStringOrNull("type") == "constructor")
                    .Select(member => BuildConstructorCache(member, originalName, namespaceName))
                    .ToArray();
                if (parentCache.Constructors.Count > 0 && noParameterConstructors.Length == 0)
                {
                    var hasSameParameterConstructor = childConstructors.Any(childCtor =>
                        parentCache.Constructors.Any(parentCtor => parentCtor.TypeSignature == childCtor.TypeSignature));
                    if (hasSameParameterConstructor)
                    {
                        inheritanceParts.Add(parentName);
                    }
                    else
                    {
                        var parentConstructor = parentCache.Constructors[0];
                        primaryConstructor = $"({parentConstructor.ParameterList})";
                        inheritanceParts.Add($"{parentName}({parentConstructor.ArgumentList})");
                    }
                }
                else
                {
                    inheritanceParts.Add(parentName);
                }
            }
            else
            {
                inheritanceParts.Add(parentName);
            }
        }

        var iterableInterface = distinctMembers.FirstOrDefault(static member => member.GetStringOrNull("type") == "iterable");
        if (iterableInterface.ValueKind != JsonValueKind.Undefined)
        {
            inheritanceParts.Add(GetIterableInterface(iterableInterface, namespaceName));
        }

        var maplikeInterface = distinctMembers.FirstOrDefault(static member => member.GetStringOrNull("type") == "maplike");
        if (maplikeInterface.ValueKind != JsonValueKind.Undefined)
        {
            inheritanceParts.Add(GetMaplikeInterface(maplikeInterface, namespaceName));
        }

        var setlikeInterface = distinctMembers.FirstOrDefault(static member => member.GetStringOrNull("type") == "setlike");
        if (setlikeInterface.ValueKind != JsonValueKind.Undefined)
        {
            inheritanceParts.Add(GetSetlikeInterface(setlikeInterface, namespaceName));
        }

        var inheritanceClause = inheritanceParts.Count > 0 ? $" : {string.Join(", ", inheritanceParts.Distinct(StringComparer.Ordinal))}" : string.Empty;
        var accessorInfo = BuildAccessorInfo(effectiveMembers);
        var emissionContext = new InterfaceEmissionContext(
            OwnerName: originalName,
            HostPath: HostPath(declarations, originalName),
            NamespaceName: namespaceName,
            InterfaceKey: interfaceKey,
            Cache: interfaceCache,
            ForceStatic: false,
            EnableInheritance: true,
            MemberDocumentationByKey: memberDocumentationByKey);
        var bodyMembers = distinctMembers
            .Select(member => EmitInterfaceMember(member, emissionContext, accessorInfo))
            .Where(static code => !string.IsNullOrWhiteSpace(code))
            .ToList();
        var emittedMemberKeys = new HashSet<string>(distinctMembers.Select(member => BuildMemberKey(member, namespaceName)), StringComparer.Ordinal);

        if (includesByTarget.TryGetValue(interfaceKey, out var includeMixins))
        {
            foreach (var mixinName in includeMixins)
            {
                var mixinKey = BuildTypeKey(namespaceName, mixinName);
                if (_mixinMembersByKey.TryGetValue(mixinKey, out var mixinMembers))
                {
                    if (_mixinMemberDocumentationByKey.TryGetValue(mixinKey, out var mixinDocumentation))
                    {
                        foreach (var (key, documentation) in mixinDocumentation)
                        {
                            memberDocumentationByKey.TryAdd(key, documentation);
                        }
                    }

                    var regionMembers = new List<JsonElement>();
                    foreach (var mixinMember in mixinMembers)
                    {
                        if (emittedMemberKeys.Add(BuildMemberKey(mixinMember, namespaceName)))
                        {
                            regionMembers.Add(mixinMember);
                        }
                    }

                    var mixinBody = string.Join(
                        Environment.NewLine + Environment.NewLine,
                        regionMembers
                            .Select(member => EmitInterfaceMember(member, emissionContext, accessorInfo))
                            .Where(static code => !string.IsNullOrWhiteSpace(code)));
                    if (!string.IsNullOrWhiteSpace(mixinBody))
                    {
                        bodyMembers.Add($"#region mixin {mixinName}{Environment.NewLine}{mixinBody}{Environment.NewLine}#endregion");
                    }
                }
            }
        }

        var partialKeyword = declarations.Any(static declaration => declaration.Partial == true) ? " partial" : string.Empty;
        var abstractKeyword = inheritances.Length == 0 && bodyMembers.Count == 0 && isInheritedByOtherType ? " abstract" : string.Empty;
        var builder = new StringBuilder();
        AppendDocumentation(builder, SelectDocumentation(declarations));
        // 引用 WebIDL 原名，避免把 C# 命名空间或转义后的类型名误作宿主路径。
        // 从 globalThis 寻址，只有该根需要预留为全局名。
        builder.AppendLine($"[Realm, Wire({JsonSerializer.Serialize("globalThis." + emissionContext.HostPath)})]");
        builder.AppendLine($"public{abstractKeyword}{partialKeyword} class {className}{primaryConstructor}{inheritanceClause}");
        builder.AppendLine("{");
        if (bodyMembers.Count > 0)
        {
            builder.AppendLine(string.Join(Environment.NewLine + Environment.NewLine, bodyMembers.OfType<string>().Select(static member => Indent(member, 1))));
        }

        builder.Append('}');
        return builder.ToString();
    }

    private string EmitNamespace(
        IReadOnlyList<WebIdlDeclarationInventory> declarations,
        string? namespaceName)
    {
        var originalName = declarations[0].Name ?? throw new InvalidOperationException("Namespace name is required.");
        var className = WebIdlNaming.ToTypeName(originalName);
        var members = declarations
            .SelectMany(declaration => declaration.Payload.GetArray("members"))
            .ToArray();
        var distinctMembers = DistinctMembers(members, namespaceName);
        var memberDocumentationByKey = BuildMemberDocumentationByKey(declarations, namespaceName);
        var accessorInfo = BuildAccessorInfo(distinctMembers);
        var emissionContext = new InterfaceEmissionContext(
            OwnerName: originalName,
            HostPath: HostPath(declarations, originalName),
            NamespaceName: namespaceName,
            InterfaceKey: BuildTypeKey(namespaceName, originalName),
            Cache: null,
            ForceStatic: true,
            EnableInheritance: false,
            MemberDocumentationByKey: memberDocumentationByKey);
        var bodyMembers = distinctMembers
            .Select(member => EmitNamespaceMember(member, emissionContext, accessorInfo))
            .Where(static code => !string.IsNullOrWhiteSpace(code))
            .ToList();

        var partialKeyword = declarations.Any(static declaration => declaration.Partial == true) ? " partial" : string.Empty;
        var builder = new StringBuilder();
        AppendDocumentation(builder, SelectDocumentation(declarations));
        builder.AppendLine("[Realm]");
        builder.AppendLine($"public static{partialKeyword} class {className}");
        builder.AppendLine("{");
        if (bodyMembers.Count > 0)
        {
            builder.AppendLine(string.Join(Environment.NewLine + Environment.NewLine, bodyMembers.OfType<string>().Select(static member => Indent(member, 1))));
        }

        builder.Append('}');
        return builder.ToString();
    }

    private static string EmitNamespaceAlias(string originalName, string? namespaceName)
    {
        var aliasName = EscapeIdentifier(originalName);
        var className = WebIdlNaming.ToTypeName(originalName);
        return $"global using {aliasName} = {GetQualifiedTypeName(namespaceName, className)};";
    }

    private string? EmitInterfaceMember(JsonElement member, InterfaceEmissionContext context, AccessorInfo accessorInfo)
    {
        var documentation = GetMemberDocumentation(context, member);
        var type = member.GetStringOrNull("type");
        return type switch
        {
            "constructor" => EmitConstructor(member, context.OwnerName, context.HostPath, context.NamespaceName, documentation),
            "attribute" => EmitAttribute(member, context, documentation?.Documentation),
            "const" => EmitConst(member, context.OwnerName, context.NamespaceName, documentation?.Documentation),
            "operation" => EmitOperation(member, context, accessorInfo, documentation),
            "iterable" => EmitIterableMember(member, context.NamespaceName, documentation?.Documentation),
            "async_iterable" => EmitAsyncIterableMember(member, context.NamespaceName, documentation?.Documentation),
            "maplike" => EmitMaplikeMember(member, context.NamespaceName, documentation?.Documentation),
            "setlike" => EmitSetlikeMember(member, context.NamespaceName, documentation?.Documentation),
            _ => null,
        };
    }

    private string? EmitNamespaceMember(JsonElement member, InterfaceEmissionContext context, AccessorInfo accessorInfo)
    {
        var documentation = GetMemberDocumentation(context, member);
        var type = member.GetStringOrNull("type");
        return type switch
        {
            "attribute" => EmitAttribute(member, context, documentation?.Documentation),
            "const" => EmitConst(member, context.OwnerName, context.NamespaceName, documentation?.Documentation),
            "operation" => EmitOperation(member, context, accessorInfo, documentation),
            _ => null,
        };
    }

    private static AccessorInfo BuildAccessorInfo(IReadOnlyList<JsonElement> members)
    {
        return new AccessorInfo(
            HasGetter: members.Any(static member => member.GetStringOrNull("type") == "operation" && member.GetStringOrNull("special") == "getter"),
            HasSetter: members.Any(static member => member.GetStringOrNull("type") == "operation" && member.GetStringOrNull("special") == "setter"));
    }

    private sealed record AccessorInfo(
        bool HasGetter,
        bool HasSetter);

    // WebRef 文件的分组名只用于 C# 命名空间。只有 IDL 的 LegacyNamespace 引入 JS 路径段。
    private static string HostPath(IReadOnlyList<WebIdlDeclarationInventory> declarations, string name)
    {
        foreach (var attribute in declarations.SelectMany(d => d.Payload.GetArray("extAttrs")))
            if (attribute.GetStringOrNull("name") == "LegacyNamespace" &&
                attribute.GetProperty("rhs").GetStringOrNull("value") is { Length: > 0 } owner)
                return $"{owner}.{name}";
        return name;
    }

    private sealed record InterfaceEmissionContext(
        string OwnerName,
        string HostPath,
        string? NamespaceName,
        string InterfaceKey,
        InterfaceCache? Cache,
        bool ForceStatic,
        bool EnableInheritance,
        IReadOnlyDictionary<string, WebIdlMemberDocumentation> MemberDocumentationByKey);
}
