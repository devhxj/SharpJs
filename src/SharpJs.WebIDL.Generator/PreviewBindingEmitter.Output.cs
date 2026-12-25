namespace SharpJs.WebIDL.Generator;

internal sealed partial class PreviewBindingEmitter
{
    private static readonly string[] CommonUsings =
    [
        "global using System;",
        "global using System.ComponentModel;",
        "global using System.Collections;",
        "global using System.Collections.Generic;",
        "global using System.Collections.ObjectModel;",
        "global using System.Numerics;",
        "global using System.Collections.Frozen;",
        "global using System.Threading.Tasks;",
        "global using System.Diagnostics.CodeAnalysis;",
        "global using SharpJs.Web;",
        "global using SharpJs.Web.CSS;",
        "global using SharpJs.Web.GPUBufferUsage;",
        "global using SharpJs.Web.WebAssembly;",
        // SVG 2 retains these legacy names in several signatures while its
        // extracted IDL no longer declares the equivalent interfaces.
        "global using SVGPoint = SharpJs.Web.DOMPoint;",
        "global using SVGRect = SharpJs.Web.DOMRect;",
        "global using SVGMatrix = SharpJs.Web.DOMMatrix;"
    ];

    /// <summary>收集同一种声明，按命名空间分别写入同名源文件。没有声明时不创建空文件。</summary>
    private sealed class BindingFile(string fileName)
    {
        private readonly SortedDictionary<string, List<string>> _byNamespace = new(StringComparer.Ordinal);

        public void Add(string? namespaceName, string code)
        {
            var key = namespaceName ?? string.Empty;
            if (!_byNamespace.TryGetValue(key, out var list))
                _byNamespace[key] = list = [];
            list.Add(code);
        }

        public async Task WriteAsync(string previewRoot, CancellationToken cancellationToken)
        {
            foreach (var (key, declarations) in _byNamespace)
            {
                var directory = string.IsNullOrWhiteSpace(key)
                    ? previewRoot
                    : Path.Combine(previewRoot, WebIdlNaming.ToPascalCase(key));
                Directory.CreateDirectory(directory);

                var separator = Environment.NewLine + Environment.NewLine;
                var content = $"namespace {WebIdlNaming.GetNamespacePrefix(key)};"
                    + separator
                    + string.Join(separator, declarations.OrderBy(DeclarationSortKey, StringComparer.Ordinal))
                    + Environment.NewLine;
                await File.WriteAllTextAsync(Path.Combine(directory, fileName), NormalizeLineEndings(content), cancellationToken);
            }
        }

        // 上游文案的变化不应改变声明顺序。仅在计算排序键时忽略 XML 注释。
        private static string DeclarationSortKey(string code)
            => string.Join("\n", code.Split('\n').Where(line => !line.TrimStart().StartsWith("///", StringComparison.Ordinal)));
    }

    private static string NormalizeLineEndings(string text) => text.ReplaceLineEndings("\n");

    private static string Indent(string text, int level)
    {
        var prefix = new string(' ', level * 4);
        var normalized = text
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n');
        // Keep separator lines truly empty. Prefixing them would create trailing whitespace in
        // every generated member block, especially now that XML documentation adds blank lines.
        // 空的分隔行必须保持为空；否则 XML 文档生成后会在每个成员块之间产生行尾空白。
        return string.Join(Environment.NewLine, normalized.Split('\n').Select(line => line.Length == 0 ? string.Empty : prefix + line));
    }
}
