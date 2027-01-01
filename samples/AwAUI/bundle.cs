#!/usr/bin/env dotnet
#:package Acornima@1.9.7
#:property PublishAot=false
#:include interop/BrowserPages.cs
#:include interop/GalleryResources.cs
using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Acornima;
using Acornima.Ast;

// Browser.targets 在 SharpJsEmit 成功后调用。清单之外的旧模块和 .NET 的引导器不参与分包。
if (args is not [var binary, var modules, var manifest, var assembly, var web, var list, var html, .. var interop] || interop.Length == 0)
    throw new ArgumentException("Expected esbuild, module root, manifest, sample assembly, output, list, HTML and host scripts.");
string stage = Directory.CreateTempSubdirectory("awaui-pages-").FullName;
try
{
    var pages = new BrowserPages(assembly);
    var resources = new GalleryResources(stage);
    var edits = new List<(int Start, int End, string Value)>();
    void Replace(Node node, string value) => edits.Add((node.Start, node.End, value));
    var members = new List<MemberExpression>();
    string name = "";
    var parser = new Parser(new ParserOptions
    {
        EcmaVersion = EcmaVersion.ES2022,
        OnNode = (Node node, in OnNodeContext _) =>
        {
            // Register 和 Initialize 按模块 URL 区分静态存储。所有输出块同目录，只变更语法节点，
            // 保留原始模块身份，字符串、模板文本和注释中的相同文本不参与替换。
            if (node is MemberExpression { Computed: false, Object: MetaProperty { Meta.Name: "import", Property.Name: "meta" },
                Property: Identifier { Name: "url" } })
                Replace(node, $"(new URL('./{name}', import.meta.url).href)");
            if (name == "metadata.js" && node is ObjectProperty { Key: StringLiteral { Value: "ShadcnGallery" }, Value: ArrayExpression rows })
                resources.Split(rows, Replace);
            if (name == GalleryResources.Images && node is MethodDefinition method)
                resources.ReadImage(method);
            if (node is MemberExpression member && name.StartsWith("ShadcnGallery/Examples/", StringComparison.Ordinal))
                members.Add(member);
        }
    });
    var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
    foreach (string file in File.ReadLines(manifest))
    {
        string relative = Path.GetRelativePath(modules, file);
        if (Path.IsPathRooted(relative) || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidDataException("Unexpected SharpJs module " + file);

        // ESM 在 URL 中转义路径段，esbuild 按磁盘文件名查找。镜像到临时目录以保留原始说明符。
        files.Add(string.Join('/', relative.Split(Path.DirectorySeparatorChar).Select(Uri.EscapeDataString)), file);
    }
    foreach (var pair in files.OrderBy(p => p.Key switch { "metadata.js" => 0, GalleryResources.Images => 1, _ => 2 }))
    {
        name = pair.Key;
        string output = Path.Join(stage, name);
        Directory.CreateDirectory(Path.GetDirectoryName(output)!);
        string source = File.ReadAllText(pair.Value);
        edits.Clear();
        members.Clear();
        var module = parser.ParseModule(source);
        string root = string.Concat(Enumerable.Repeat("../", name.Count(c => c == '/')));
        foreach (var import in module.Body.OfType<ImportDeclaration>())
            if (pages.Redirect(name, import))
                Replace(import.Source, $"'{root}routes.js'");

        var result = new StringBuilder(source.Length);
        foreach (string resource in resources.Imports(module, members))
            result.AppendLine($"import '{root}{resource}';");
        int start = 0;
        foreach (var edit in edits.OrderBy(e => e.Start))
        {
            result.Append(source, start, edit.Start - start);
            result.Append(edit.Value);
            start = edit.End;
        }
        File.WriteAllText(output, result.Append(source, start, source.Length - start).ToString());
    }
    pages.Write(stage, resources);
    foreach (string file in interop) File.Copy(file, Path.Join(stage, Path.GetFileName(file)));

    // 一个图统一计算共享块，保持应用、互操作回调和延迟页的构造器与静态存储身份。
    var info = new ProcessStartInfo(Path.GetFullPath(binary))
    {
        WorkingDirectory = stage,
        ArgumentList = { "browser.js", "metadata.js", "bcl/RuntimeModule.js", "AwAUI/UI/Application.js",
            "AwAUI/Shadcn/Button.js", "--bundle", "--splitting",
            "--format=esm", "--target=es2022", "--minify", "--outdir=dist", "--metafile=graph.json",
            "--chunk-names=[name]-[hash]", "--log-level=warning" }
    };
    using var process = Process.Start(info)!;
    await process.WaitForExitAsync();
    if (process.ExitCode != 0) throw new InvalidOperationException("esbuild failed.");
    using var graph = JsonDocument.Parse(File.ReadAllText(Path.Join(stage, "graph.json")));
    var outputs = graph.RootElement.GetProperty("outputs");
    var initial = new SortedSet<string>(StringComparer.Ordinal);
    var all = new SortedSet<string>(StringComparer.Ordinal);
    void Visit(string path, ISet<string> visited, bool followDynamic)
    {
        if (!visited.Add(path)) return;
        foreach (var import in outputs.GetProperty(path).GetProperty("imports").EnumerateArray())
        {
            if (followDynamic || import.GetProperty("kind").GetString() != "dynamic-import")
                Visit(import.GetProperty("path").GetString()!, visited, followDynamic);
        }
    }
    Visit("dist/browser.js", all, true);
    Visit("dist/browser.js", initial, false);
    // 两个互操作模块的 init 都需要回调。仅预取启动闭包，页面必须等真实导航。
    string callbacks = all.Single(path => outputs.GetProperty(path).TryGetProperty("entryPoint", out var entry) &&
        entry.GetString() == "callbacks.js");
    Visit(callbacks, initial, false);
    var eagerInputs = initial.SelectMany(path => outputs.GetProperty(path).GetProperty("inputs").EnumerateObject())
        .Select(input => input.Name).ToHashSet(StringComparer.Ordinal);
    var leaks = pages.DeferredModules.Concat(resources.DeferredModules).Where(eagerInputs.Contains).ToArray();
    if (leaks.Length != 0) throw new InvalidDataException("Initial graph imports deferred modules: " + string.Join(", ", leaks));
    // 每个选页工厂都应由启动图上的动态导入独立触发。只查文件名无法识别被静态导入的共享块。
    var dynamicEntries = initial.SelectMany(path => outputs.GetProperty(path).GetProperty("imports").EnumerateArray())
        .Where(import => import.GetProperty("kind").GetString() == "dynamic-import")
        .Select(import => import.GetProperty("path").GetString()!)
        .Where(path => !initial.Contains(path))
        .Select(path => outputs.GetProperty(path).GetProperty("entryPoint").GetString()!)
        .ToHashSet(StringComparer.Ordinal);
    var missing = pages.Entries.Except(dynamicEntries, StringComparer.Ordinal).ToArray();
    if (missing.Length != 0) throw new InvalidDataException("Missing dynamic page entries: " + string.Join(", ", missing));
    Console.WriteLine($"Initial graph {initial.Count}/{all.Count} JS files, {dynamicEntries.Count} dynamic entries.");
    string template = File.ReadAllText(html);
    var preload = initial.Where(path => !template.Contains($"href=\"{Path.GetFileName(path)}\"", StringComparison.Ordinal))
        .Select(path => $"  <link rel=\"modulepreload\" href=\"{Path.GetFileName(path)}\">");
    string index = template.Replace("</head>", string.Join("\n", preload) + "\n</head>", StringComparison.Ordinal);
    File.WriteAllText(Path.Join(stage, "dist/index.html"), index);
    Directory.CreateDirectory(web);
    var publish = new List<string>();
    foreach (string path in all)
    {
        string file = Path.Join(stage, path);
        using (var source = File.OpenRead(file))
        using (var output = File.Create(file + ".br"))
        using (var brotli = new BrotliStream(output, CompressionLevel.Optimal))
            source.CopyTo(brotli);
        publish.Add(file);
        publish.Add(file + ".br");
    }
    publish.Add(Path.Join(stage, "dist/index.html"));
    foreach (string file in publish) File.Copy(file, Path.Join(web, Path.GetFileName(file)), overwrite: true);
    // File.Copy 会保留 esbuild 生成图时的时间（早于压缩块）。两份增量输出必须晚于所有站点文件。
    File.WriteAllBytes(list + ".json", File.ReadAllBytes(Path.Join(stage, "graph.json")));
    File.WriteAllLines(list, publish.Select(file => Path.Join(web, Path.GetFileName(file))));
}
finally
{
    Directory.Delete(stage, recursive: true);
}
