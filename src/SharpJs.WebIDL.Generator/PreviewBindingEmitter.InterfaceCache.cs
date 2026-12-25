using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private readonly Dictionary<string, IReadOnlyList<JsonElement>> _mixinMembersByKey = new(StringComparer.Ordinal);
    private readonly Dictionary<string, IReadOnlyDictionary<string, WebIdlMemberDocumentation>> _mixinMemberDocumentationByKey = new(StringComparer.Ordinal);
    private readonly Dictionary<string, InterfaceCache> _interfaceCachesByKey = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string[]> _interfaceKeysByName = new(StringComparer.Ordinal);

    private IReadOnlyDictionary<string, string[]> IndexMixins(WebIdlInventory inventory)
    {
        _mixinMembersByKey.Clear();
        _mixinMemberDocumentationByKey.Clear();
        foreach (var mixinGroup in GroupDeclarations(inventory, "interface mixin", includeExcluded: true))
        {
            var namespaceName = NormalizeNamespace(mixinGroup.Key.Namespace);
            var members = mixinGroup
                .SelectMany(declaration => declaration.Payload.GetArray("members"))
                .ToArray();
            var mixinKey = BuildTypeKey(mixinGroup.Key.Namespace, mixinGroup.Key.Name);
            _mixinMembersByKey[mixinKey] = DistinctMembers(members, namespaceName);
            _mixinMemberDocumentationByKey[mixinKey] = BuildMemberDocumentationByKey(mixinGroup, namespaceName);
        }

        return inventory.Files
            .SelectMany(file => file.Declarations
                .Where(static declaration => declaration.Kind == "includes")
                .Select(declaration => new
                {
                    Namespace = file.Namespace ?? string.Empty,
                    Target = declaration.Target ?? string.Empty,
                    Include = declaration.Includes ?? string.Empty,
                }))
            .GroupBy(item => BuildTypeKey(item.Namespace, item.Target), StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.Select(item => item.Include).Distinct(StringComparer.Ordinal).ToArray(),
                StringComparer.Ordinal);
    }

    private void BuildInterfaceCaches(WebIdlInventory inventory, IReadOnlyDictionary<string, string[]> includesByTarget)
    {
        _interfaceCachesByKey.Clear();
        _interfaceKeysByName.Clear();

        // 先登记全部接口名，再解析基类。基类可能出现在子类之后或另一个命名空间中。
        var groupedInterfaces = GroupDeclarations(inventory, "interface", includeExcluded: true).ToArray();

        foreach (var group in groupedInterfaces)
        {
            var key = BuildTypeKey(group.Key.Namespace, group.Key.Name);
            if (_interfaceKeysByName.TryGetValue(group.Key.Name, out var existingKeys))
            {
                _interfaceKeysByName[group.Key.Name] = [.. existingKeys, key];
            }
            else
            {
                _interfaceKeysByName[group.Key.Name] = [key];
            }
        }

        foreach (var group in groupedInterfaces)
        {
            var namespaceName = NormalizeNamespace(group.Key.Namespace);
            var declarations = group.ToArray();
            var effectiveMembers = GetEffectiveInterfaceMembers(declarations, namespaceName, includesByTarget);
            var parentName = declarations
                .Select(static declaration => declaration.Inheritance)
                .FirstOrDefault(static inheritance => !string.IsNullOrWhiteSpace(inheritance));
            var parentKey = ResolveInterfaceKey(namespaceName, parentName);
            var constructors = effectiveMembers
                .Where(static member => member.GetStringOrNull("type") == "constructor")
                .Select(member => BuildConstructorCache(member, group.Key.Name, namespaceName))
                .ToArray();
            var className = WebIdlNaming.ToTypeName(group.Key.Name);
            var properties = effectiveMembers
                .Where(static member => member.GetStringOrNull("type") == "attribute")
                .Select(member => BuildPropertyCache(member, group.Key.Name, className, namespaceName))
                .ToArray();
            var operations = effectiveMembers
                .Where(static member => member.GetStringOrNull("type") == "operation")
                .Select(member => BuildOperationCache(member, namespaceName))
                .ToArray();

            _interfaceCachesByKey[BuildTypeKey(group.Key.Namespace, group.Key.Name)] = new InterfaceCache(
                Constructors: constructors,
                Properties: properties,
                Operations: operations,
                ParentKey: parentKey);
        }
    }

    private IReadOnlyList<JsonElement> GetEffectiveInterfaceMembers(
        IReadOnlyList<WebIdlDeclarationInventory> declarations,
        string? namespaceName,
        IReadOnlyDictionary<string, string[]> includesByTarget)
    {
        var members = declarations
            .SelectMany(declaration => declaration.Payload.GetArray("members"))
            .ToArray();
        var effectiveMembers = DistinctMembers(members, namespaceName).ToList();
        var seen = new HashSet<string>(effectiveMembers.Select(member => BuildMemberKey(member, namespaceName)), StringComparer.Ordinal);
        var includeKey = BuildTypeKey(namespaceName, declarations[0].Name);
        if (!includesByTarget.TryGetValue(includeKey, out var includeMixins))
        {
            return effectiveMembers;
        }

        foreach (var mixinName in includeMixins)
        {
            var mixinKey = BuildTypeKey(namespaceName, mixinName);
            if (!_mixinMembersByKey.TryGetValue(mixinKey, out var mixinMembers))
            {
                continue;
            }

            foreach (var mixinMember in mixinMembers)
            {
                if (seen.Add(BuildMemberKey(mixinMember, namespaceName)))
                {
                    effectiveMembers.Add(mixinMember);
                }
            }
        }

        return effectiveMembers;
    }

    private string? ResolveInterfaceKey(string? namespaceName, string? typeName)
    {
        if (string.IsNullOrWhiteSpace(typeName))
        {
            return null;
        }

        var namespacedKey = BuildTypeKey(namespaceName, typeName);
        if (_interfaceKeysByName.Values.Any(keys => keys.Contains(namespacedKey, StringComparer.Ordinal)))
        {
            return namespacedKey;
        }

        if (_interfaceKeysByName.TryGetValue(typeName, out var keys) && keys.Length == 1)
        {
            return keys[0];
        }

        var typeNameProjection = WebIdlNaming.ToTypeName(typeName);
        var pascalMatches = _interfaceKeysByName
            .Where(pair => WebIdlNaming.ToTypeName(pair.Key) == typeNameProjection)
            .SelectMany(static pair => pair.Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        return pascalMatches.Length == 1 ? pascalMatches[0] : null;
    }

    private InheritanceDisposition GetPropertyInheritanceDisposition(InterfaceEmissionContext context, string propertyName, string propertyType)
    {
        var hasMatchingName = false;
        foreach (var ancestor in EnumerateAncestors(context.Cache))
        {
            if (ancestor.Properties.Any(property => property.Name == propertyName && property.Type == propertyType))
            {
                return InheritanceDisposition.Skip;
            }

            if (ancestor.Properties.Any(property => property.Name == propertyName))
            {
                hasMatchingName = true;
            }
        }

        return hasMatchingName ? InheritanceDisposition.New : InheritanceDisposition.None;
    }

    private InheritanceDisposition GetOperationInheritanceDisposition(
        InterfaceEmissionContext context,
        string special,
        string methodName,
        IReadOnlyList<JsonElement> arguments,
        string returnType)
    {
        var argumentSignature = string.Join("@", arguments.Select(argument =>
            $"{argument.GetStringOrNull("name")}:{GetStructuralCacheType(argument.GetProperty("idlType"), context.NamespaceName)}"));
        var hasMatchingNameAndParameters = false;
        foreach (var ancestor in EnumerateAncestors(context.Cache))
        {
            if (ancestor.Operations.Any(operation =>
                    operation.Special == special
                    && operation.Name == methodName
                    && operation.ArgumentSignature == argumentSignature
                    && operation.ReturnType == returnType))
            {
                return InheritanceDisposition.Skip;
            }

            if (ancestor.Operations.Any(operation =>
                    operation.Special == special
                    && operation.Name == methodName
                    && operation.ArgumentSignature == argumentSignature))
            {
                hasMatchingNameAndParameters = true;
            }
        }

        return hasMatchingNameAndParameters ? InheritanceDisposition.New : InheritanceDisposition.None;
    }

    private IEnumerable<InterfaceCache> EnumerateAncestors(InterfaceCache? cache)
    {
        var parentKey = cache?.ParentKey;
        while (!string.IsNullOrWhiteSpace(parentKey) && _interfaceCachesByKey.TryGetValue(parentKey, out var parentCache))
        {
            yield return parentCache;
            parentKey = parentCache.ParentKey;
        }
    }

    private ConstructorCache BuildConstructorCache(JsonElement constructor, string ownerName, string? namespaceName)
    {
        var arguments = constructor.GetArray("arguments");
        var parameterList = string.Join(", ", arguments.Select(argument =>
        {
            var originalArgName = argument.GetStringOrNull("name") ?? string.Empty;
            var argType = ResolveInlineType(
                argument.GetProperty("idlType"),
                namespaceName,
                CombineUnionBaseName(ownerName, WebIdlNaming.ToPascalCase(originalArgName)));
            var argName = WebIdlNaming.ToCamelCase(originalArgName);
            return $"{argType} {argName}";
        }));
        var argumentList = string.Join(", ", arguments.Select(argument => WebIdlNaming.ToCamelCase(argument.GetStringOrNull("name") ?? string.Empty)));
        var typeSignature = string.Join("@", arguments.Select(argument =>
        {
            var argName = argument.GetStringOrNull("name") ?? string.Empty;
            return GetStructuralCacheType(argument.GetProperty("idlType"), namespaceName);
        }));
        return new ConstructorCache(arguments.Count, parameterList, argumentList, typeSignature);
    }

    private PropertyCache BuildPropertyCache(JsonElement attribute, string ownerName, string className, string? namespaceName)
    {
        var originalName = attribute.GetStringOrNull("name") ?? string.Empty;
        return new PropertyCache(
            GetAttributePropertyName(originalName, ownerName, className),
            GetStructuralCacheType(attribute.GetProperty("idlType"), namespaceName));
    }

    private OperationCache BuildOperationCache(JsonElement operation, string? namespaceName)
    {
        var special = operation.GetStringOrNull("special") ?? string.Empty;
        var operationName = operation.GetStringOrNull("name");
        var methodName = string.IsNullOrWhiteSpace(operationName)
            ? string.Empty
            : GetOperationMethodName(operationName);
        var argumentSignature = string.Join("@", operation.GetArray("arguments").Select(argument =>
            $"{argument.GetStringOrNull("name")}:{GetStructuralCacheType(argument.GetProperty("idlType"), namespaceName)}"));
        var returnType = operation.TryGetProperty("idlType", out var operationType)
            ? GetStructuralCacheType(operationType, namespaceName, "void")
            : "void";
        return new OperationCache(special, methodName, argumentSignature, returnType);
    }

    private string GetStructuralCacheType(JsonElement idlType, string? namespaceName, string defaultValue = "object")
        => GetStructuralCacheType(idlType, namespaceName, "StructuralCache", defaultValue);

    private string GetStructuralCacheType(JsonElement idlType, string? namespaceName, string baseName, string defaultValue = "object")
        => idlType.GetBooleanOrNull("union") == true
            ? ResolveInlineType(idlType, namespaceName, baseName, defaultValue)
            : _typeMapper.ToInlineType(idlType, namespaceName, defaultValue, CreateUnionNameContext(baseName, idlType, preferRequestedNameForFirstUnion: false));

    private IReadOnlyList<JsonElement> DistinctMembers(IReadOnlyList<JsonElement> members, string? namespaceName)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var distinct = new List<JsonElement>();
        foreach (var member in members)
        {
            var key = BuildMemberKey(member, namespaceName);
            if (seen.Add(key))
            {
                distinct.Add(member);
            }
        }

        return distinct;
    }

    private string BuildMemberKey(JsonElement member, string? namespaceName)
    {
        var type = member.GetStringOrNull("type") ?? string.Empty;
        return type switch
        {
            "constructor" => $"{type}${string.Join("@", member.GetArray("arguments").Select(argument => $"{argument.GetStringOrNull("name")}:{GetStructuralCacheType(argument.GetProperty("idlType"), namespaceName)}"))}",
            "operation" => $"{type}${member.GetStringOrNull("name")}${string.Join("@", member.GetArray("arguments").Select(argument => $"{argument.GetStringOrNull("name")}:{GetStructuralCacheType(argument.GetProperty("idlType"), namespaceName)}"))}{(member.TryGetProperty("idlType", out var operationType) ? GetStructuralCacheType(operationType, namespaceName, "void") : "void")}${member.GetStringOrNull("special")}",
            "attribute" => $"{type}${member.GetStringOrNull("name")}${GetStructuralCacheType(member.GetProperty("idlType"), namespaceName)}",
            "const" => $"{type}${member.GetStringOrNull("name")}${GetStructuralCacheType(member.GetProperty("idlType"), namespaceName)}",
            "field" => $"{type}${member.GetStringOrNull("name")}${GetStructuralCacheType(member.GetProperty("idlType"), namespaceName)}",
            "iterable" or "maplike" or "setlike" => $"{type}${string.Join(":", member.GetArray("idlType").Select(idlType => GetStructuralCacheType(idlType, namespaceName)))}",
            _ => type,
        };
    }

    private sealed record InterfaceCache(
        IReadOnlyList<ConstructorCache> Constructors,
        IReadOnlyList<PropertyCache> Properties,
        IReadOnlyList<OperationCache> Operations,
        string? ParentKey);

    private sealed record ConstructorCache(
        int ParameterCount,
        string ParameterList,
        string ArgumentList,
        string TypeSignature);

    private sealed record PropertyCache(
        string Name,
        string Type);

    private sealed record OperationCache(
        string Special,
        string Name,
        string ArgumentSignature,
        string ReturnType);

    private enum InheritanceDisposition
    {
        None,
        New,
        Skip,
    }
}
