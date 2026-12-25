using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

/// <summary>按命名空间和 WebIDL 结构复用联合类型的已生成名称。</summary>
/// <remarks>
/// 身份键包含请求名，结构键仅筛选候选。名称相同或新名称只多出 <c>Value</c> 后缀时
/// 才允许复用，以免相同结构的两个独立声明意外合并。
/// </remarks>
internal sealed class UnionShapeRegistry
{
    private readonly Dictionary<string, List<string>> _resolvedNamesByShape = new(StringComparer.Ordinal);

    public void Clear() => _resolvedNamesByShape.Clear();

    public static string BuildIdentityKey(string? namespaceName, string requestedName, JsonElement idlType)
        => $"{namespaceName ?? string.Empty}|{requestedName}|{JsonSerializer.Serialize(idlType)}";

    public bool TryGetRelatedName(
        string? namespaceName,
        JsonElement idlType,
        string requestedName,
        out string resolvedName)
    {
        var shapeKey = BuildShapeKey(namespaceName, idlType);
        if (_resolvedNamesByShape.TryGetValue(shapeKey, out var names))
        {
            foreach (var name in names.OrderBy(static item => item.Length))
            {
                if (!AreRelatedNames(name, requestedName)) continue;
                resolvedName = name;
                return true;
            }
        }

        resolvedName = string.Empty;
        return false;
    }

    public void Register(string? namespaceName, JsonElement idlType, string resolvedName)
    {
        var shapeKey = BuildShapeKey(namespaceName, idlType);
        if (!_resolvedNamesByShape.TryGetValue(shapeKey, out var names))
        {
            names = [];
            _resolvedNamesByShape[shapeKey] = names;
        }

        if (!names.Contains(resolvedName, StringComparer.Ordinal)) names.Add(resolvedName);
    }

    private static string BuildShapeKey(string? namespaceName, JsonElement idlType)
        => $"{namespaceName ?? string.Empty}|{JsonSerializer.Serialize(idlType)}";

    private static bool AreRelatedNames(string existingName, string requestedName)
    {
        if (string.Equals(existingName, requestedName, StringComparison.Ordinal)) return true;

        const string suffix = "Value";
        return requestedName.EndsWith(suffix, StringComparison.Ordinal)
            && string.Equals(existingName, requestedName[..^suffix.Length], StringComparison.Ordinal);
    }
}
