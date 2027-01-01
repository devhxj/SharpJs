#!/usr/bin/env dotnet
#:package Acornima@1.9.7
#:property PublishAot=false
#:include interop/BrowserPages.cs
#:include interop/BrowserGraph.cs
#:include interop/BrowserMembers.cs
#:include interop/GalleryResources.cs
using System.IO.Compression;
using System.Text;
using Acornima;
using Acornima.Ast;

// BrowserBundle.targets 在 SharpJsEmit 成功后调用。清单之外的旧模块和 .NET 的引导器不参与分包。
if (args is not [var binary, var modules, var manifest, var assembly, var web, var list, var html, .. var interop] || interop.Length == 0)
    throw new ArgumentException("Expected esbuild, module root, manifest, sample assembly, output, list, HTML and host scripts.");
string stage = Directory.CreateTempSubdirectory("awaui-pages-").FullName;
try
{
    var pages = new BrowserPages(assembly);
    var resources = new GalleryResources(stage);
    var names = new BrowserMembers();
    var edits = new List<(int Start, int End, string Value)>();
    void Replace(Node node, string value) => edits.Add((node.Start, node.End, value));
    var members = new List<MemberExpression>();
    string name = "";
    var parser = new Parser(new ParserOptions
    {
        EcmaVersion = EcmaVersion.ES2022,
        OnNode = (Node node, in OnNodeContext _) =>
        {
            names.Inspect(node);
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
    foreach (string file in interop)
    {
        names.InspectHost(File.ReadAllText(file));
        File.Copy(file, Path.Join(stage, Path.GetFileName(file)));
    }

    // 一个图统一计算共享块，保持应用、互操作回调和延迟页的构造器与静态存储身份。
    await names.Bundle(binary, stage, ["browser.js", "metadata.js", "bcl/RuntimeModule.js", .. pages.SharedEntries]);
    var graph = new BrowserGraph(Path.Join(stage, "graph.json"));
    var eagerInputs = graph.InitialInputs.ToHashSet(StringComparer.Ordinal);
    var leaks = pages.DeferredModules.Concat(resources.DeferredModules).Where(eagerInputs.Contains).ToArray();
    if (leaks.Length != 0) throw new InvalidDataException("Initial graph imports deferred modules: " + string.Join(", ", leaks));
    Console.WriteLine($"Initial graph {graph.Initial.Count}/{graph.All.Count} JS files, {pages.Ids.Count()} dynamic entries.");
    string index = graph.RenderIndex(File.ReadAllText(html), pages.Ids);
    File.WriteAllText(Path.Join(stage, "dist/index.html"), index);
    Directory.CreateDirectory(web);
    var publish = new List<string>();
    // 预压缩在构建时完成。质量 9 在两个示例上比默认值减少约一成传输量，
    // 再提高到 10 会让大块的压缩时间增加一个数量级。
    var compression = new BrotliCompressionOptions { Quality = 9 };
    foreach (string path in graph.All)
    {
        string file = Path.Join(stage, path);
        using (var source = File.OpenRead(file))
        using (var output = File.Create(file + ".br"))
        using (var brotli = new BrotliStream(output, compression))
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
