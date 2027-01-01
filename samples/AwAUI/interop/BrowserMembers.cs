using System.Diagnostics;
using System.Text.Json;
using Acornima;
using Acornima.Ast;

/// <summary>示例站点只对类内部使用的成员做属性压缩。所有入口和共享块必须在一次 esbuild 调用中命名。</summary>
/// <remarks>站点的公开边界是入口函数和宿主回调。保留对象字面量、按字符串查找的字段和分派槽，
/// 包括只由延迟页引用的名称。原始 SharpJs 模块及其声明不参与改名。</remarks>
internal sealed class BrowserMembers
{
    // 缩短范围限于生成名、内部字段和访问器。仅匹配拼写不够，必须同时找到类成员声明，
    // 且在整个站点都没有发现作为数据使用的同名键。
    private const string Pattern = @"\$|^_[a-zA-Z]|^(get|set)_";
    private const string Cache = "members.json";
    private readonly HashSet<string> declared = new(StringComparer.Ordinal);
    private readonly HashSet<string> referenced = new(StringComparer.Ordinal);
    private readonly HashSet<string> reserved = new(StringComparer.Ordinal);

    internal void Inspect(Node node)
    {
        switch (node)
        {
            case MethodDefinition { Computed: false, Key: Identifier method }:
                declared.Add(method.Name);
                break;
            case PropertyDefinition { Computed: false, Key: Identifier field }:
                declared.Add(field.Name);
                break;
            case MemberExpression { Computed: false, Property: Identifier member }:
                referenced.Add(member.Name);
                break;
            case ObjectProperty { Key: Identifier property }:
                reserved.Add(property.Name);
                break;
            default:
                ReserveLiteral(node);
                break;
        }
    }

    // 浏览器脚本还会读写 DOM 和全局对象。其名字不能与托管类一起压缩。
    internal void InspectHost(string source) => new Parser(new ParserOptions
    {
        EcmaVersion = EcmaVersion.ES2022,
        OnNode = (Node node, in OnNodeContext _) =>
        {
            if (node is Identifier id) reserved.Add(id.Name);
            else ReserveLiteral(node);
        }
    }).ParseModule(source);

    private void ReserveLiteral(Node node)
    {
        string? text = node switch
        {
            StringLiteral token => token.Value,
            TemplateElement part => part.Value.Cooked,
            _ => null
        };
        // 只排除含非法 ASCII 字符的键，避免把 Base64 和 URL 送入缓存。
        // 完整保留非 ASCII 码元，组合标记、连接符和代理对也可能是合法标识符的一部分。
        if (!string.IsNullOrEmpty(text) && text.All(c => !char.IsAscii(c) || char.IsAsciiLetterOrDigit(c) || c is '_' or '$'))
            reserved.Add(text);
    }

    /// <summary>对完整的站点一次分包和改名。返回经检查的原名集合，供跨入口的浏览器测试核对。</summary>
    internal async Task<IReadOnlySet<string>> Bundle(string binary, string stage, IEnumerable<string> entries)
    {
        var info = new ProcessStartInfo(Path.GetFullPath(binary)) { WorkingDirectory = stage };
        foreach (var entry in entries) info.ArgumentList.Add(entry);
        foreach (var option in new[] { "--bundle", "--splitting", "--format=esm", "--target=es2022",
            "--minify", "--charset=utf8", "--outdir=dist", "--metafile=graph.json",
            "--chunk-names=[name]-[hash]", "--log-level=warning" })
            info.ArgumentList.Add(option);
        reserved.UnionWith(referenced.Except(declared, StringComparer.Ordinal));
        var keep = reserved.Order(StringComparer.Ordinal).ToDictionary(key => key, _ => false, StringComparer.Ordinal);
        File.WriteAllText(Path.Join(stage, Cache), JsonSerializer.Serialize(keep));
        info.ArgumentList.Add("--mangle-props=" + Pattern);
        info.ArgumentList.Add("--mangle-cache=" + Cache);
        using var process = Process.Start(info)!;
        await process.WaitForExitAsync();
        if (process.ExitCode != 0) throw new InvalidOperationException("esbuild failed.");
        return Verify(stage);
    }

    /// <summary>检查 esbuild 实际分配的每对名称，避免新脚本或分包器生成的属性越过站点边界。</summary>
    private IReadOnlySet<string> Verify(string stage)
    {
        var renamed = new HashSet<string>(StringComparer.Ordinal);
        var cache = JsonElement.Parse(File.ReadAllBytes(Path.Join(stage, Cache)));
        foreach (var pair in cache.EnumerateObject())
        {
            if (pair.Value.ValueKind == JsonValueKind.False) continue;
            string name = pair.Value.GetString()!;
            if (!declared.Contains(pair.Name) || reserved.Contains(pair.Name) || reserved.Contains(name))
                throw new InvalidDataException($"Unexpected browser property rename: {pair.Name} -> {name}");
            renamed.Add(pair.Name);
        }
        return renamed;
    }
}
