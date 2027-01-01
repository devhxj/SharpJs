using Acornima.Ast;

/// <summary>把 Gallery 的资源内容与其实际消费者一起加载。字体、主题和首屏示例继续随入口加载。</summary>
internal sealed class GalleryResources(string stage)
{
    private const string Example = "ShadcnGallery.Examples.";
    private const string Asset = "ShadcnGallery.Assets.";
    internal const string Images = "ShadcnGallery/GalleryImages.js";
    private readonly Dictionary<string, string> modules = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> getters = new(StringComparer.Ordinal);

    internal IEnumerable<string> DeferredModules => modules.Values;
    internal string Source(string file) => modules[Example + file];

    // 保留原始清单的顺序与资源名。若有遗漏的同步读取必须明确失败，不能让空内容进入上游缓存。
    internal void Split(ArrayExpression rows, Action<Node, string> replace)
    {
        for (int i = 0; i < rows.Elements.Count; ++i)
        {
            if (rows.Elements[i] is not ObjectExpression { Properties: [
                ObjectProperty { Key: Identifier { Name: "Name" }, Value: StringLiteral { Value: var name } },
                ObjectProperty { Key: Identifier { Name: "Data" }, Value: StringLiteral data } property] })
                throw new InvalidDataException("Unexpected gallery resource record.");
            if (name == Example + "InstallationDoc.awaui") continue;
            if (!name.StartsWith(Example, StringComparison.Ordinal) && !name.StartsWith(Asset, StringComparison.Ordinal))
                throw new InvalidDataException("Unknown gallery resource " + name);

            string file = $"resource-{i}.js";
            modules.Add(name, file);
            replace(property, "get Data() { throw new Error('Resource not loaded: ' + this.Name); }");
            File.WriteAllText(Path.Join(stage, file), $$"""
                import { ManifestResources } from './metadata.js';
                Object.defineProperty(ManifestResources.ShadcnGallery[{{i}}], "Data", { value: "{{data.Value}}", writable: true });
                """);
        }
    }

    // 由已编译 GalleryImages 的真实字面量取得资源名，例如 Avatar10 使用 avatar10-rgba.png。
    // 多个示例引用相同图片时，ESM 只执行一次资源模块。
    internal void ReadImage(MethodDefinition method)
    {
        if (method is not { Static: true, Key: Identifier key, Value.Body: BlockStatement { Body: [
            ReturnStatement { Argument: CallExpression call }] } }) return;
        foreach (var argument in call.Arguments)
            if (argument is StringLiteral file && modules.TryGetValue(Asset + file.Value, out var resource))
                getters.Add(key.Name, resource);
    }

    internal IEnumerable<string> Imports(Acornima.Ast.Module module, List<MemberExpression> members)
    {
        var images = module.Body.OfType<ImportDeclaration>()
            .Where(i => i.Source.Value.EndsWith("/GalleryImages.js", StringComparison.Ordinal))
            .SelectMany(i => i.Specifiers).SingleOrDefault();
        if (images == null) return [];
        var result = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var member in members)
            if (member is { Object: Identifier id, Property: Identifier property, Computed: false } && id.Name == images.Local.Name)
                result.Add(getters[property.Name]);
        if (result.Count == 0) throw new InvalidDataException("Missing gallery image dependencies.");
        return result;
    }
}
