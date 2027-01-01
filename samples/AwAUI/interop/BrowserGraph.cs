using System.Text.Json;

/// <summary>从 esbuild 的实际输出计算启动和选页所需的 ESM。构建生成提示，浏览器检查逐次核对请求。</summary>
internal sealed class BrowserGraph
{
    private readonly Dictionary<string, JsonElement> outputs;
    private readonly Dictionary<string, string> entries;
    private readonly SortedSet<string> initial = new(StringComparer.Ordinal);
    private readonly SortedSet<string> all = new(StringComparer.Ordinal);

    internal BrowserGraph(string file)
    {
        outputs = JsonElement.Parse(File.ReadAllBytes(file)).GetProperty("outputs").EnumerateObject()
            .ToDictionary(output => output.Name, output => output.Value, StringComparer.Ordinal);
        Visit("dist/browser.js", all, true);
        Visit("dist/browser.js", initial, false);
        // 两个互操作模块的 init 都需要回调。其余动态边必须等真实选页。
        Visit(all.Single(path => outputs[path].TryGetProperty("entryPoint", out var entry) &&
            entry.GetString() == "callbacks.js"), initial, false);
        entries = initial.SelectMany(path => outputs[path].GetProperty("imports").EnumerateArray())
            .Where(IsDynamic)
            .Select(import => import.GetProperty("path").GetString()!)
            .Except(initial, StringComparer.Ordinal)
            .ToDictionary(path => outputs[path].GetProperty("entryPoint").GetString()!, StringComparer.Ordinal);
    }

    internal IReadOnlySet<string> All => all;
    internal IReadOnlySet<string> Initial => initial;
    internal IEnumerable<string> InitialInputs => initial.SelectMany(path => outputs[path].GetProperty("inputs").EnumerateObject())
        .Select(input => input.Name);

    internal static string PageEntry(string id) => "page-" + id + ".js";

    // 连接数受限时，先让大块开始下载。同尺寸保留集合中稳定的文件名顺序。
    private IOrderedEnumerable<string> PreloadOrder(SortedSet<string> files) =>
        files.OrderByDescending(path => outputs[path].GetProperty("bytes").GetInt32());

    /// <summary>入口和所有静态依赖，扣除启动时已执行的部分。共享块保留在每个使用方的集合里。</summary>
    internal (string Entry, SortedSet<string> Dependencies) Page(string id)
    {
        if (!entries.TryGetValue(PageEntry(id), out var path))
            throw new InvalidDataException("Missing dynamic page entry: " + id);
        var files = new SortedSet<string>(StringComparer.Ordinal);
        Visit(path, files, false);
        files.Remove(path);
        files.ExceptWith(initial);
        return (path, files);
    }

    /// <summary>只在宿主模板的 head 中附加启动提示。有路由时附加选页索引，不预取页面。</summary>
    internal string RenderIndex(string template, IEnumerable<string> ids)
    {
        if (!template.Contains("</head>", StringComparison.Ordinal))
            throw new InvalidDataException("Missing closing head in browser template.");
        var preload = PreloadOrder(initial).Where(path => !template.Contains($"href=\"{Path.GetFileName(path)}\"", StringComparison.Ordinal))
            .Select(path => $"  <link rel=\"modulepreload\" href=\"{Path.GetFileName(path)}\">");
        if (ids.Any())
            preload = preload.Append($"  <script type=\"application/json\" id=\"page-dependencies\">{PreloadIndex(ids)}</script>");
        return template.Replace("</head>", string.Join("\n", preload) + "\n</head>", StringComparison.Ordinal);
    }

    // 索引放在 HTML 中，避免额外的清单请求，也避免把分包后的哈希写回参与计算哈希的模块。
    private string PreloadIndex(IEnumerable<string> ids)
    {
        var chunks = new Dictionary<string, int>(StringComparer.Ordinal);
        var pages = new SortedDictionary<string, int[]>(StringComparer.Ordinal);
        foreach (var id in ids.Order(StringComparer.Ordinal))
        {
            var (_, dependencies) = Page(id);
            if (dependencies.Count == 0) continue;
            pages.Add(id, PreloadOrder(dependencies).Select(file =>
            {
                chunks.TryAdd(file, chunks.Count);
                return chunks[file];
            }).ToArray());
        }
        return JsonSerializer.Serialize(new
        {
            files = chunks.OrderBy(pair => pair.Value).Select(pair => Path.GetFileName(pair.Key)),
            pages
        });
    }

    private static bool IsDynamic(JsonElement import) => import.GetProperty("kind").GetString() == "dynamic-import";

    private void Visit(string path, ISet<string> visited, bool followDynamic)
    {
        if (!visited.Add(path)) return;
        foreach (var import in outputs[path].GetProperty("imports").EnumerateArray())
            if (followDynamic || !IsDynamic(import))
                Visit(import.GetProperty("path").GetString()!, visited, followDynamic);
    }
}
