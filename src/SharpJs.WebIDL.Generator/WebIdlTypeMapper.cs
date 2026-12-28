using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

/// <summary>根据已登记的别名、枚举和字典，将 WebIDL 类型及其默认值映射为 C# 表达式。</summary>
/// <remarks>联合类型的名称和声明由发射器统一分配，别名与成员签名共享同一解析结果。</remarks>
internal sealed class WebIdlTypeMapper
{
    private readonly Dictionary<string, string> _typedefValueByName = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string[]> _enumTokens = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HashSet<string>> _enumValuesByTypeName = new(StringComparer.Ordinal);
    private readonly HashSet<string> _dictionaryTypeNames = new(StringComparer.Ordinal);
    public Func<NamedUnionRequest, string>? NamedUnionResolver { get; set; }
    public Func<JsonElement, string?, string, string>? NamedUnionTypeFormatter { get; set; }

    public string ToInlineType(
        JsonElement idlType,
        string? namespaceName,
        string defaultValue = "object",
        UnionNameContext? unionNameContext = null)
    {
        return ToSharpType(idlType, namespaceName, qualifyForAlias: false, defaultValue, unionNameContext);
    }

    public string ToAliasTargetType(
        JsonElement idlType,
        string? namespaceName,
        string defaultValue = "object",
        UnionNameContext? unionNameContext = null)
    {
        return ToSharpType(idlType, namespaceName, qualifyForAlias: true, defaultValue, unionNameContext);
    }

    public void RegisterAlias(string aliasName, string value)
    {
        _typedefValueByName[aliasName] = value;
    }

    public void RegisterEnum(string enumName, IEnumerable<string> values)
    {
        _enumTokens[enumName] = [.. values];
        if (!_enumValuesByTypeName.TryGetValue(enumName, out var enumValues))
        {
            enumValues = new HashSet<string>(StringComparer.Ordinal);
            _enumValuesByTypeName.Add(enumName, enumValues);
        }

        foreach (var value in _enumTokens[enumName])
        {
            enumValues.Add(WebIdlNaming.ToPascalCase(string.IsNullOrEmpty(value) ? "Empty" : value));
        }
    }

    public void RegisterDictionary(string dictionaryName)
    {
        _dictionaryTypeNames.Add(dictionaryName);
    }

    public bool TryResolveAliasValue(string aliasName, out string value)
    {
        return _typedefValueByName.TryGetValue(aliasName, out value!);
    }

    public bool IsNonConstHostType(string typeName)
    {
        var current = typeName.EndsWith("?", StringComparison.Ordinal)
            ? typeName[..^1]
            : typeName;
        var visited = new HashSet<string>(StringComparer.Ordinal);
        while (visited.Add(current))
        {
            if (WebIdlTypeCatalog.IsNonConstHostTypeName(current))
            {
                return true;
            }

            if (!_typedefValueByName.TryGetValue(current, out var aliasValue))
            {
                return false;
            }

            current = aliasValue.EndsWith("?", StringComparison.Ordinal)
                ? aliasValue[..^1]
                : aliasValue;
        }

        return false;
    }

    public bool IsEnumType(string typeName)
    {
        return _enumTokens.ContainsKey(typeName);
    }

    public IReadOnlyList<string> EnumTokens(string typeName) => _enumTokens[typeName];

    public bool HasEnumValue(string enumTypeName, string enumValue)
    {
        return _enumValuesByTypeName.TryGetValue(enumTypeName, out var values)
            && values.Contains(enumValue);
    }

    public bool IsOptionalPrimitive(string typeName)
    {
        return WebIdlTypeCatalog.IsOptionalPrimitive(typeName);
    }

    public bool IsDictionaryType(string typeName)
    {
        return _dictionaryTypeNames.Contains(typeName);
    }

    public string FormatValue(JsonElement value, JsonElement? parentIdlType, string? namespaceName)
    {
        var kind = value.GetStringOrNull("type");
        return kind switch
        {
            "string" => $"\"{value.GetStringOrNull("value")}\"",
            "number" => value.GetStringOrNull("value") ?? "0",
            "boolean" => value.GetStringOrNull("value") ?? "false",
            "null" => "null",
            "Infinity" => value.GetBooleanOrNull("negative") == true ? "double.NegativeInfinity" : "double.PositiveInfinity",
            "NaN" => "null",
            "sequence" when parentIdlType is JsonElement idlType => $"new {FormatSequenceParentType(idlType, namespaceName)}()",
            "dictionary" => "new()",
            _ => string.Empty,
        };
    }

    private string FormatSequenceParentType(JsonElement idlType, string? namespaceName)
    {
        if (idlType.GetBooleanOrNull("union") == true && NamedUnionTypeFormatter is not null)
        {
            return NamedUnionTypeFormatter(idlType, namespaceName, "DefaultValue");
        }

        return ToInlineType(idlType, namespaceName);
    }

    private string ToSharpType(
        JsonElement idlType,
        string? namespaceName,
        bool qualifyForAlias,
        string defaultValue,
        UnionNameContext? unionNameContext)
    {
        var generic = idlType.GetStringOrNull("generic") ?? string.Empty;
        var nullable = idlType.GetBooleanOrNull("nullable") == true;
        string sharpType;

        switch (generic)
        {
            case "":
            {
                if (idlType.GetBooleanOrNull("union") == true)
                {
                    var parts = idlType.GetArray("idlType")
                        .Select(part => new
                        {
                            Type = part,
                            MappedType = ToSharpType(part, namespaceName, qualifyForAlias, defaultValue, unionNameContext),
                        })
                        .ToArray();

                    var concreteParts = parts
                        .Where(part => !IsVoidLikeType(part.Type, part.MappedType))
                        .Select(static part => part.MappedType)
                        .Distinct(StringComparer.Ordinal)
                        .ToArray();
                    var hasVoidLikePart = parts.Length != concreteParts.Length;
                    sharpType = concreteParts.Length switch
                    {
                        0 => defaultValue,
                        1 when hasVoidLikePart => concreteParts[0].EndsWith("?", StringComparison.Ordinal)
                            ? concreteParts[0]
                            : $"{concreteParts[0]}?",
                        _ when unionNameContext is not null && NamedUnionResolver is not null
                            => NamedUnionResolver(new NamedUnionRequest(
                                unionNameContext.NextName(out var preferRequestedName),
                                idlType,
                                namespaceName,
                                qualifyForAlias,
                                preferRequestedName)),
                        _ => throw new InvalidOperationException("Union type emission requires a named union resolver."),
                    };
                }
                else
                {
                    var idlTypeName = idlType.GetStringOrNull("idlType") ?? defaultValue;
                    var defaultType = WebIdlTypeCatalog.TryGetIdlTypeName(idlTypeName, out var mappedType)
                        ? mappedType
                        // `undefined` is a lowering sentinel that becomes the caller's
                        // default type below; it is not an authoring type name.
                        // `undefined` 是下方回退到调用方默认类型的 lowering 哨兵，
                        // 并不是作者侧类型名，不能参与命名投影。
                        : idlTypeName == "undefined"
                            ? idlTypeName
                            : WebIdlNaming.ToTypeName(idlTypeName);

                    if (qualifyForAlias)
                    {
                        if (_typedefValueByName.TryGetValue(defaultType, out var aliasValue))
                        {
                            sharpType = $"{aliasValue}/*{defaultType}*/";
                        }
                        else if (WebIdlTypeCatalog.TryGetQualifiedTypeName(defaultType, out var fullyQualifiedType))
                        {
                            sharpType = fullyQualifiedType;
                        }
                        else if (WebIdlTypeCatalog.TryGetIdlTypeName(idlTypeName, out var primitiveType)
                                 && WebIdlTypeCatalog.TryGetQualifiedTypeName(primitiveType, out var qualifiedPrimitive))
                        {
                            sharpType = qualifiedPrimitive;
                        }
                        else if (WebIdlTypeCatalog.TryGetIdlTypeName(idlTypeName, out var primitiveInline))
                        {
                            sharpType = primitiveInline;
                        }
                        else
                        {
                            sharpType = $"{WebIdlNaming.GetNamespacePrefix(namespaceName)}.{defaultType}";
                        }
                    }
                    else
                    {
                        sharpType = defaultType;
                    }
                }

                break;
            }
            case "sequence":
            {
                var subType = ToSharpType(
                    idlType.GetArray("idlType")[0],
                    namespaceName,
                    qualifyForAlias,
                    defaultValue,
                    unionNameContext?.CreateSequenceElementContext());
                sharpType = $"{subType}[]";
                break;
            }
            case "Promise":
            {
                var promiseResultType = idlType.GetArray("idlType")[0];
                var subType = ToSharpType(promiseResultType, namespaceName, qualifyForAlias, defaultValue, unionNameContext);
                var prefix = qualifyForAlias ? "SharpJs.Web.PromiseResult" : "PromiseResult";
                sharpType = IsVoidLikeType(promiseResultType, subType) ? prefix : $"{prefix}<{subType}>";
                break;
            }
            case "record":
            {
                var keyType = ToSharpType(idlType.GetArray("idlType")[0], namespaceName, qualifyForAlias, defaultValue, unionNameContext);
                var valueType = ToSharpType(idlType.GetArray("idlType")[1], namespaceName, qualifyForAlias, defaultValue, unionNameContext);
                sharpType = qualifyForAlias
                    ? $"System.Collections.Generic.Dictionary<{keyType}, {valueType}>"
                    : $"Dictionary<{keyType}, {valueType}>";
                break;
            }
            case "FrozenArray":
            {
                var subType = ToSharpType(
                    idlType.GetArray("idlType")[0],
                    namespaceName,
                    qualifyForAlias,
                    defaultValue,
                    unionNameContext?.CreateSequenceElementContext());
                sharpType = $"FrozenSet<{subType}>";
                break;
            }
            case "ObservableArray":
            {
                var subType = ToSharpType(
                    idlType.GetArray("idlType")[0],
                    namespaceName,
                    qualifyForAlias,
                    defaultValue,
                    unionNameContext?.CreateSequenceElementContext());
                sharpType = $"ObservableCollection<{subType}>";
                break;
            }
            default:
                sharpType = defaultValue;
                break;
        }

        if (nullable)
        {
            sharpType += "?";
        }

        return sharpType == "undefined" ? defaultValue : sharpType;
    }

    internal static bool IsVoidLikeType(JsonElement idlType, string mappedType)
    {
        if (mappedType is "void" or "undefined")
        {
            return true;
        }

        if ((idlType.GetStringOrNull("generic") ?? string.Empty) != string.Empty
            || idlType.GetBooleanOrNull("union") == true)
        {
            return false;
        }

        return idlType.GetStringOrNull("idlType") is "void" or "undefined";
    }
}
