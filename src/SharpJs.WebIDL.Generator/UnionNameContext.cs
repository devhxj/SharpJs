using System.Text.Json;

namespace SharpJs.WebIDL.Generator;

/// <summary>按签名内联合类型的遇见顺序分配候选名，序列元素使用单独计数。</summary>
internal sealed class UnionNameContext
{
    private readonly string _baseName;
    private readonly bool _useBaseNameForFirstUnion;
    private readonly bool _preferRequestedNameForFirstUnion;
    private int _unionCount;

    public UnionNameContext(string baseName, bool useBaseNameForFirstUnion, bool preferRequestedNameForFirstUnion)
    {
        _baseName = baseName;
        _useBaseNameForFirstUnion = useBaseNameForFirstUnion;
        _preferRequestedNameForFirstUnion = preferRequestedNameForFirstUnion;
    }

    public string NextName(out bool preferRequestedName)
    {
        _unionCount++;
        preferRequestedName = _unionCount == 1 && _preferRequestedNameForFirstUnion;
        if (_baseName.EndsWith("Value", StringComparison.Ordinal))
        {
            return _unionCount == 1
                ? _baseName
                : $"{_baseName}{_unionCount}";
        }

        if (_useBaseNameForFirstUnion)
        {
            return _unionCount switch
            {
                1 => _baseName,
                2 => $"{_baseName}Value",
                _ => $"{_baseName}Value{_unionCount - 1}",
            };
        }

        return _unionCount switch
        {
            1 => $"{_baseName}Value",
            _ => $"{_baseName}Value{_unionCount}",
        };
    }

    public UnionNameContext CreateSequenceElementContext()
    {
        const string suffix = "Value";
        var nestedBaseName = _baseName.EndsWith(suffix, StringComparison.Ordinal)
            ? _baseName[..^suffix.Length]
            : _baseName;
        return new UnionNameContext(nestedBaseName, useBaseNameForFirstUnion: true, preferRequestedNameForFirstUnion: false);
    }
}

/// <summary>类型映射器向发射器请求联合类型名。全局别名需要带命名空间的结果。</summary>
internal readonly record struct NamedUnionRequest(
    string Name,
    JsonElement IdlType,
    string? NamespaceName,
    bool QualifyForAlias,
    bool PreferRequestedName);
