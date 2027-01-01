using System.Collections.Immutable;
using Acornima.Ast;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Diagnostics;

namespace SharpJs.Compiler.Emit;

/// <summary>A static import or re-export between output files, including compiler-generated modules.</summary>
public readonly record struct ModuleDependency(string FromModule, string ToModule);

/// <summary>从最终模块树提取静态依赖，检查导入绑定和循环初始化风险。</summary>
/// <remarks>依赖来自优化和裁剪后的实际导入。顶层 await 环是错误，同步初始化读边只产生警告。</remarks>
internal static partial class ModuleGraph
{
    /// <summary>从所有入口沿静态导入及再导出链接，只保留实际加载的文档。无绑定的副作用导入也产生边。</summary>
    public static ImmutableArray<ModuleDependency> Link(
        List<ModuleDocument> documents, List<Diagnostic> diagnostics, GeneratedModules generated)
    {
        var modules = documents.ToDictionary(m => m.Path, ModuleOutputPath.Comparer);
        var edges = new HashSet<ModuleDependency>();
        var pending = new Queue<ModuleDocument>(documents.Where(d => !generated.Contains(d.Path)));
        var paths = new Dictionary<string, string>(ModuleOutputPath.Comparer);
        while (pending.TryDequeue(out var document))
        {
            if (!paths.TryAdd(document.Path, document.Path)) continue;
            foreach (var statement in document.Program.Body)
            {
                var source = statement switch
                {
                    ImportDeclaration import => import.Source,
                    ExportNamedDeclaration named => named.Source,
                    ExportAllDeclaration all => all.Source,
                    _ => null,
                };
                if (source is null || Resolve(document.Path, source.Value) is not { } path) continue;
                if (modules.TryGetValue(path, out var target))
                {
                    if (edges.Add(new ModuleDependency(document.Path, target.Path))) pending.Enqueue(target);
                }
                else if (generated.Contains(path) &&
                    !diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error))
                    diagnostics.Add(new Diagnostic(DiagnosticIds.UnmappedApi, DiagnosticSeverity.Error,
                        $"模块 {document.Path} 引用了未生成的模块 {path}。"));
            }
        }
        documents.RemoveAll(document => !paths.ContainsKey(document.Path));
        if (edges.Count != 0 && !diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error))
        {
            var imports = CheckLinks(documents, paths, diagnostics);
            CheckInitialization(documents, edges, imports, diagnostics);
        }
        return [.. edges.OrderBy(e => e.FromModule, StringComparer.Ordinal).ThenBy(e => e.ToModule, StringComparer.Ordinal)];
    }

    // Resolve URL path segments once. Bare imports belong to the host, and paths
    // above the output root must not be folded back into the emitted graph.
    internal static string? Resolve(string from, string specifier)
    {
        if (!specifier.StartsWith("./", StringComparison.Ordinal) &&
            !specifier.StartsWith("../", StringComparison.Ordinal)) return null;
        var end = specifier.AsSpan().IndexOfAny('?', '#');
        if (end >= 0) specifier = specifier[..end];
        if (specifier.EndsWith('/')) return null;
        var parts = new List<string>(from.Split('/'));
        parts.RemoveAt(parts.Count - 1);
        foreach (var raw in specifier.Split('/'))
        {
            var part = Uri.UnescapeDataString(raw);
            if (part is "." or "") continue;
            if (part == "..")
            {
                if (parts.Count == 0) return null;
                parts.RemoveAt(parts.Count - 1);
            }
            else
            {
                if (part.AsSpan().ContainsAny('/', '\\')) return null;
                parts.Add(part);
            }
        }
        return string.Join('/', parts);
    }

    /// <summary>规划类的归属和校验最终模块初始化共用同一个强连通分量算法。类型键和文件路径采用各自的比较器。</summary>
    internal static Dictionary<string, List<string>> Components(IEnumerable<string> keys, IEnumerable<ModuleDependency> edges,
        StringComparer comparer) => Components(keys, edges.Select(e => (e.FromModule, e.ToModule)), comparer);

    /// <summary>在文件分配前也可按独立声明的身份构图，避免把类型键和模块路径合并到同一命名空间。</summary>
    internal static Dictionary<T, List<T>> Components<T>(IEnumerable<T> keys, IEnumerable<(T From, T To)> edges,
        IEqualityComparer<T>? comparer = null) where T : notnull
    {
        var forward = keys.ToDictionary(key => key, _ => new List<T>(), comparer);
        var reverse = forward.Keys.ToDictionary(key => key, _ => new List<T>(), comparer);
        foreach (var (from, to) in edges)
        {
            forward[from].Add(to);
            reverse[to].Add(from);
        }

        // Iterative Kosaraju. A long acyclic chain must not consume the CLR call stack.
        var finished = new Stack<T>();
        var visited = new HashSet<T>(comparer);
        var work = new Stack<(T Path, bool Exit)>();
        foreach (var root in forward.Keys)
        {
            work.Push((root, false));
            while (work.TryPop(out var item))
            {
                if (item.Exit) { finished.Push(item.Path); continue; }
                if (!visited.Add(item.Path)) continue;
                work.Push((item.Path, true));
                foreach (var next in forward[item.Path]) work.Push((next, false));
            }
        }

        var component = new Dictionary<T, List<T>>(comparer);
        var pending = new Stack<T>();
        while (finished.TryPop(out var root))
        {
            if (component.ContainsKey(root)) continue;
            var group = new List<T>();
            pending.Push(root);
            while (pending.TryPop(out var path))
            {
                if (!component.TryAdd(path, group)) continue;
                group.Add(path);
                foreach (var previous in reverse[path]) pending.Push(previous);
            }
        }

        return component;
    }

    private static void CheckInitialization(List<ModuleDocument> documents, HashSet<ModuleDependency> edges,
        Dictionary<ModuleSymbol, ModuleSymbol> imports, List<Diagnostic> diagnostics)
    {
        var component = Components(documents.Select(d => d.Path), edges, ModuleOutputPath.Comparer);
        InitializerTrace? trace = null;
        foreach (var document in documents)
        {
            var path = document.Path;
            var group = component[path];
            if (group.Count == 1 && !edges.Contains(new ModuleDependency(path, path))) continue;
            if (document.HasTopLevelAwait)
            {
                diagnostics.Add(new Diagnostic(DiagnosticIds.TlaInCycle, DiagnosticSeverity.Error,
                    $"模块 {path} 包含顶层 await，处于循环依赖中，已拒绝发射产物。循环分量包含 {string.Join("、", group.Order(StringComparer.Ordinal))}。"));
                continue;
            }
            trace ??= new InitializerTrace(documents, imports);
            bool SameComponent(string target) => ReferenceEquals(group, component.GetValueOrDefault(target));
            foreach (var target in trace.Reads(document, SameComponent).Order(StringComparer.Ordinal))
                diagnostics.Add(new Diagnostic(DiagnosticIds.SyncCycleCctorTdz, DiagnosticSeverity.Warning,
                    $"模块 {path} 的顶层初始化读取了循环依赖模块 {target} 的词法绑定，可能触发暂时性死区（TDZ）。"));
        }
        trace?.InitializeEarlyStorage(documents);
    }
}
