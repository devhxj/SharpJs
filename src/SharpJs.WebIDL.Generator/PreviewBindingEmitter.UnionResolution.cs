using System.Text;
using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private readonly Dictionary<string, GeneratedUnionDefinition> _generatedUnionDefinitionsByQualifiedName = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HashSet<string>> _occupiedTypeNamesByNamespace = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _resolvedUnionTypeNameByIdentity = new(StringComparer.Ordinal);
    private readonly UnionShapeRegistry _unionShapes = new();

    private string ResolveAliasTargetType(
        JsonElement idlType,
        string? namespaceName,
        string unionBaseName,
        string defaultValue = "object",
        bool preferRequestedNameForFirstUnion = false)
        => _typeMapper.ToAliasTargetType(idlType, namespaceName, defaultValue, CreateUnionNameContext(unionBaseName, idlType, preferRequestedNameForFirstUnion));

    private string ResolveInlineType(
        JsonElement idlType,
        string? namespaceName,
        string unionBaseName,
        string defaultValue = "object",
        bool preferRequestedNameForFirstUnion = false)
        => _typeMapper.ToInlineType(idlType, namespaceName, defaultValue, CreateUnionNameContext(unionBaseName, idlType, preferRequestedNameForFirstUnion));

    private string ResolveNamedUnionType(NamedUnionRequest request)
    {
        var analysis = AnalyzeUnion(request);

        var identity = UnionShapeRegistry.BuildIdentityKey(request.NamespaceName, request.Name, request.IdlType);
        if (!_resolvedUnionTypeNameByIdentity.TryGetValue(identity, out var resolvedName))
        {
            // 同一结构可以由不同位置请求。仅复用名称相关的声明，避免无关 API 共用一个公开类型名。
            if (!_unionShapes.TryGetRelatedName(request.NamespaceName, request.IdlType, request.Name, out resolvedName))
            {
                resolvedName = GetAvailableUnionTypeName(request.NamespaceName, request.Name, analysis.Branches, request.PreferRequestedName);
            }
            _resolvedUnionTypeNameByIdentity[identity] = resolvedName;
            _unionShapes.Register(request.NamespaceName, request.IdlType, resolvedName);
        }

        var qualifiedTypeName = GetQualifiedTypeName(request.NamespaceName, resolvedName);
        if (!_generatedUnionDefinitionsByQualifiedName.ContainsKey(qualifiedTypeName))
        {
            _generatedUnionDefinitionsByQualifiedName[qualifiedTypeName] = new GeneratedUnionDefinition(
                resolvedName,
                request.NamespaceName,
                qualifiedTypeName,
                analysis.Branches,
                analysis.CollectionBranch,
                analysis.CollectionElementType);
            RegisterOccupiedTypeName(request.NamespaceName, resolvedName);
        }

        return request.QualifyForAlias ? qualifiedTypeName : resolvedName;
    }

    private UnionAnalysis AnalyzeUnion(NamedUnionRequest request)
    {
        var rawBranchParts = request.IdlType.GetArray("idlType");
        var nestedContext = new UnionNameContext(request.Name, useBaseNameForFirstUnion: false, preferRequestedNameForFirstUnion: false);
        var branches = rawBranchParts
            .Select(part =>
            {
                var mappedType = _typeMapper.ToInlineType(part, request.NamespaceName, "object", nestedContext);
                return new { Part = part, MappedType = mappedType };
            })
            .Where(item => !WebIdlTypeMapper.IsVoidLikeType(item.Part, item.MappedType))
            .GroupBy(item => item.MappedType, StringComparer.Ordinal)
            .Select(group => group.First())
            .ToArray();

        var branchDefinitions = branches
            .Select((item, index) => new GeneratedUnionBranch(
                item.MappedType,
                $"As{BuildTypeMemberSuffix(item.MappedType)}",
                index + 1,
                SupportsImplicitConversion(item.MappedType)))
            .ToArray();

        var collectionBranch = branchDefinitions.FirstOrDefault(static branch => branch.Type.EndsWith("[]", StringComparison.Ordinal));
        var collectionElementType = collectionBranch is null
            ? null
            : collectionBranch.Type[..^2];
        return new UnionAnalysis(branchDefinitions, collectionBranch, collectionElementType);
    }

    private static string CombineUnionBaseName(string baseName, string segment)
    {
        if (string.IsNullOrWhiteSpace(baseName))
        {
            return segment;
        }

        if (string.IsNullOrWhiteSpace(segment) || baseName.EndsWith(segment, StringComparison.Ordinal))
        {
            return baseName;
        }

        return baseName + segment;
    }

    private static UnionNameContext CreateUnionNameContext(string baseName, JsonElement idlType, bool preferRequestedNameForFirstUnion)
        => new(
            WebIdlNaming.ToPascalCase(string.IsNullOrWhiteSpace(baseName) ? "Union" : baseName),
            idlType.GetBooleanOrNull("union") == true,
            preferRequestedNameForFirstUnion);

    private static string BuildTypeMemberSuffix(string typeName)
    {
        // The qualification prevents the WebCrypto typedef named BigInteger from capturing
        // the primitive mapping, but it is an implementation detail in a public union projection.
        var displayTypeName = typeName.Replace("System.Numerics.", string.Empty, StringComparison.Ordinal);
        var builder = new StringBuilder();
        for (var index = 0; index < displayTypeName.Length; index++)
        {
            if (index + 1 < displayTypeName.Length && displayTypeName[index] == '[' && displayTypeName[index + 1] == ']')
            {
                builder.Append("Array");
                index++;
                continue;
            }

            if (!char.IsLetterOrDigit(displayTypeName[index]))
            {
                continue;
            }

            var start = index;
            while (index < displayTypeName.Length && char.IsLetterOrDigit(displayTypeName[index]))
            {
                index++;
            }

            var segment = displayTypeName[start..index];
            var pascalSegment = WebIdlNaming.ToPascalCase(segment);
            builder.Append(WebIdlTypeCatalog.GetUnionAccessorTypeName(pascalSegment));
            index--;
        }

        return builder.Length == 0 ? "Value" : builder.ToString();
    }

    private void RegisterOccupiedDeclarationName(string? namespaceName, WebIdlDeclarationInventory declaration)
    {
        if (!string.IsNullOrWhiteSpace(declaration.Name))
        {
            RegisterOccupiedTypeName(namespaceName, WebIdlNaming.ToTypeName(declaration.Name));
        }
    }

    private void RegisterOccupiedTypeName(string? namespaceName, string typeName)
    {
        var key = namespaceName ?? string.Empty;
        if (!_occupiedTypeNamesByNamespace.TryGetValue(key, out var set))
        {
            set = new HashSet<string>(StringComparer.Ordinal);
            _occupiedTypeNamesByNamespace[key] = set;
        }

        set.Add(typeName);
    }

    private string GetAvailableUnionTypeName(string? namespaceName, string requestedName, IReadOnlyList<GeneratedUnionBranch> branches, bool preferRequestedName)
    {
        var key = namespaceName ?? string.Empty;
        _occupiedTypeNamesByNamespace.TryGetValue(key, out var occupiedNames);
        occupiedNames ??= [];

        var candidate = requestedName;
        var suffix = 0;
        while (((!preferRequestedName) || suffix > 0) && occupiedNames.Contains(candidate)
               || branches.Any(branch => string.Equals(GetSimpleTypeName(branch.Type), candidate, StringComparison.Ordinal)))
        {
            suffix++;
            candidate = suffix == 1 ? $"{requestedName}Value" : $"{requestedName}Value{suffix}";
        }

        return candidate;
    }

    private static string GetSimpleTypeName(string typeName)
    {
        var span = typeName.AsSpan().TrimEnd('?');
        var genericIndex = span.IndexOf('<');
        if (genericIndex >= 0)
        {
            span = span[..genericIndex];
        }

        var arrayIndex = span.IndexOf('[');
        if (arrayIndex >= 0)
        {
            span = span[..arrayIndex];
        }

        var lastDotIndex = span.LastIndexOf('.');
        if (lastDotIndex >= 0)
        {
            span = span[(lastDotIndex + 1)..];
        }

        return span.ToString();
    }

    private sealed record GeneratedUnionDefinition(
        string Name,
        string? NamespaceName,
        string QualifiedTypeName,
        IReadOnlyList<GeneratedUnionBranch> Branches,
        GeneratedUnionBranch? CollectionBranch,
        string? CollectionElementType)
    {
        public bool SupportsSystemUnionContract { get; } = PreviewBindingEmitter.SupportsSystemUnionContract(Branches);
    }

    private sealed record GeneratedUnionBranch(
        string Type,
        string AccessorName,
        int Kind,
        bool SupportsImplicitConversion);

    private sealed record UnionAnalysis(
        IReadOnlyList<GeneratedUnionBranch> Branches,
        GeneratedUnionBranch? CollectionBranch,
        string? CollectionElementType);

    private static JsonElement CreateUnionJson(params JsonElement[] branches)
    {
        using var document = JsonDocument.Parse($$"""
            {
              "union": true,
              "idlType": [
                {{string.Join("," + Environment.NewLine, branches.Select(static branch => branch.GetRawText()))}}
              ]
            }
            """);
        return document.RootElement.Clone();
    }

    private static JsonElement CreateNamedTypeJson(string typeName)
    {
        using var document = JsonDocument.Parse($$"""
            {
              "idlType": "{{typeName}}"
            }
            """);
        return document.RootElement.Clone();
    }
}
