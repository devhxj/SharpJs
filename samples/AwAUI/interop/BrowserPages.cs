using System.Collections;
using System.Reflection;
using System.Text;
using Acornima.Ast;

/// <summary>样例宿主的分包边界。只延迟同步工厂的构造器导入，应用和示例内部的依赖继续由 ESM 解析。</summary>
internal sealed class BrowserPages
{
    private sealed record Page(string Id, string[] Components, string[] Sources)
    {
        internal string Entry => BrowserGraph.PageEntry(Id);
    }
    private readonly string? folder;
    private readonly Page[] pages;
    private readonly HashSet<string> deferred;
    private readonly Dictionary<string, string> exports = new(StringComparer.Ordinal);

    internal BrowserPages(string assembly)
    {
        // 多页入口的初始页由上游默认参数确定。Gallery 启动时另有 TailwindPlayground.EnsureRegistered。
        (folder, pages) = Path.GetFileNameWithoutExtension(assembly) switch
        {
            "AwAUIBrowserApp" => (null, Array.Empty<Page>()),
            "WorkspaceApp" => ("WorkspaceApp/Pages/", new Page[]
            {
                new("projects", ["ProjectsPage"], []),
                new("schedule", ["SchedulePage"], []),
                new("settings", ["SettingsPage"], [])
            }),
            "ShadcnGallery" => ("ShadcnGallery/Examples/", ReadCatalog(assembly).ToArray()),
            _ => throw new InvalidDataException("Unrecognized sample assembly " + assembly)
        };
        deferred = pages.SelectMany(page => page.Components).ToHashSet(StringComparer.Ordinal);
        if ((folder != null && pages.Length == 0) || pages.Select(page => page.Id).Distinct().Count() != pages.Length)
            throw new InvalidDataException("Expected distinct page IDs.");
    }

    // 分包锚点选用入口实际依赖的公共模块。单页计数器不引用 Shadcn 或多页应用的生命周期。
    internal string[] SharedEntries => folder == null
        ? ["AwAUI/UI/UIHost.js", "AwAUI/Css/ComputedStyle.js"]
        : ["AwAUI/UI/Application.js", "AwAUI/Shadcn/Button.js"];

    // 在构建机读取官方项目刚生成的公开目录，不解析 .awaui 文本，也不在客户端执行 .NET。
    // 目录中的 SourceFile 同时标识组件和嵌入源码，UsageSourceFile 可能由多个 AI 页面共用。
    private static IEnumerable<Page> ReadCatalog(string assembly)
    {
        var catalog = Assembly.LoadFrom(assembly).GetType("ShadcnGallery.GalleryCatalog", throwOnError: true)!;
        var entries = (IEnumerable)catalog.GetProperty("Pages")!.GetValue(null)!;
        foreach (dynamic entry in entries)
        {
            string id = entry.Id;
            if (id == "installation") continue;
            if (id.Length == 0 || id.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-'))
                throw new InvalidDataException("Invalid page ID " + id);
            var files = new List<string> { entry.SourceFile };
            foreach (dynamic variant in entry.Variants) files.Add(variant.SourceFile);
            string[] components = files.Select(file => Path.GetFileNameWithoutExtension(file))
                .Where(name => name != "TailwindPlayground").Distinct().ToArray();
            files.Add(entry.UsageSourceFile);
            yield return new(id, components, files.Distinct().ToArray());
        }
    }

    /// <summary>原始导入的别名、引用和调用均保留。只在临时镜像中切换说明符，指向宿主的实时绑定。</summary>
    internal bool Redirect(string file, ImportDeclaration import)
    {
        if (folder == null || file.StartsWith(folder, StringComparison.Ordinal)) return false;
        var target = new Uri(new Uri("file:///" + file), import.Source.Value).AbsolutePath.TrimStart('/');
        if (!target.StartsWith(folder, StringComparison.Ordinal)) return false;
        if (import.Specifiers is not [ImportSpecifier { Imported: Identifier { Name: var name } }])
            throw new InvalidDataException($"Unexpected page import {file} -> {target}");
        if (!deferred.Contains(name))
        {
            if (name is "InstallationDoc" or "DashboardPage" or "TailwindPlayground") return false;
            throw new InvalidDataException("Missing route for " + target);
        }
        if (!exports.TryAdd(name, target) && exports[name] != target)
            throw new InvalidDataException("Ambiguous page export " + name);
        return true;
    }

    internal void Write(string stage, GalleryResources resources)
    {
        if (pages.Length == 0) return;
        var routes = new StringBuilder();
        routes.AppendLine($"export let {string.Join(", ", deferred.Order(StringComparer.Ordinal))};");
        routes.AppendLine("export const routes = new Map([");
        foreach (var page in pages)
        {
            // 把页面、全部变体和源码放在同一个动态入口。共享依赖由 esbuild 单独提取、只初始化一次。
            // 每个页面都在同一个已启动的宿主中执行。显式共享其入口，让首屏组件不再按后续
            // 页面引用组合被细分成大量小块。依赖方向仅从动态页指向入口。
            var unit = new StringBuilder().AppendLine("import './browser.js';");
            foreach (string name in page.Components)
                unit.AppendLine($"export {{ {name} }} from './{exports[name]}';");
            foreach (string file in page.Sources)
                unit.AppendLine($"import './{resources.Source(file)}';");
            File.WriteAllText(Path.Join(stage, page.Entry), unit.ToString());
            routes.Append($"    ['{page.Id}', () => import('./{page.Entry}')");
            if (page.Components.Length > 0)
                routes.Append($".then(m => {{ ({{ {string.Join(", ", page.Components)} }} = m); }})");
            routes.AppendLine("],");
        }
        routes.AppendLine("]);");
        File.WriteAllText(Path.Join(stage, "routes.js"), routes.ToString());
        Console.WriteLine($"Deferred {pages.Length} pages, {exports.Count} component exports.");
    }

    internal IEnumerable<string> Ids => pages.Select(page => page.Id);
    internal IEnumerable<string> DeferredModules => pages.Select(page => page.Entry).Concat(exports.Values);
}
