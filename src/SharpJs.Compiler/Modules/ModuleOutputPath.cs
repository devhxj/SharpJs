using System.Runtime.InteropServices;

namespace SharpJs;

// Compiled into both the metadata scanner and the standalone netstandard2.0 analyzer.
internal static class ModuleOutputPath
{
    internal const string CacheStamp = ".sharpjs.hash";

    // 分析器尚不知道输出卷。Windows 与 macOS 统一使用可移植的大小写不敏感路径约束。
    internal static readonly StringComparison Comparison =
        RuntimeInformation.IsOSPlatform(OSPlatform.Windows) || RuntimeInformation.IsOSPlatform(OSPlatform.OSX)
            ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
    internal static readonly StringComparer Comparer = Comparison == StringComparison.OrdinalIgnoreCase
        ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    internal static string DeclarationPath(string path)
    {
        if (path.EndsWith(".mjs", StringComparison.OrdinalIgnoreCase)) return path.Substring(0, path.Length - 4) + ".d.mts";
        if (path.EndsWith(".js", StringComparison.OrdinalIgnoreCase)) return path.Substring(0, path.Length - 3) + ".d.ts";
        return path + ".d.ts";
    }

    /// <summary>原始文档名只在同一份编译中判等，不能进入 JS 名称、稳定键或输出目录。</summary>
    internal sealed class SourceFile(string document, string path)
    {
        internal string Document { get; } = document;
        internal string Path { get; } = path;
    }

    /// <summary>源文件只提供文件名，目录来自声明的命名空间。绝对路径和构建机目录不进入产物。</summary>
    /// <remarks>partial 类型优先归入同名文件。跨文件的声明顺序不稳定，按文件名进行第二次选择。</remarks>
    internal static SourceFile? FromSource(string ns, string typeName, IEnumerable<string> documents)
    {
        string? selected = null;
        string? origin = null;
        SortedSet<string>? tied = null;
        foreach (var document in documents)
        {
            var file = document.Substring(Math.Max(document.LastIndexOf('/'), document.LastIndexOf('\\')) + 1);
            var extension = file.LastIndexOf('.');
            var stem = extension > 0 ? file.Substring(0, extension) : file;
            if (stem.Length == 0 || stem == "." || stem == "..") continue;
            if (stem == selected)
            {
                // 同名 partial 可分布在不同目录。仅当候选文档集合相同时才能合并，不能任取首个 PDB 行。
                (tied ??= new(StringComparer.Ordinal) { origin! }).Add(document);
            }
            else if (selected == null || stem == typeName || selected != typeName && string.CompareOrdinal(stem, selected) < 0)
            {
                selected = stem;
                origin = document;
                tied = null;
            }
        }
        if (origin == null) return null;
        var directory = ns.Length == 0 ? "" : ns.Replace('.', '/') + "/";
        return new SourceFile(tied == null ? origin : string.Join("\0", tied), directory + selected + ".js");
    }

    /// <summary>仅合并同一程序集、同一文档和命名空间的隐式入口。显式路径各自占用一个文件。</summary>
    internal static IEnumerable<T[]> GroupFiles<T>(IEnumerable<T> declarations,
        Func<T, (string Path, string? Document)> key)
    {
        foreach (var group in declarations.GroupBy(key))
        {
            if (group.Key.Document != null) yield return group.ToArray();
            else foreach (var declaration in group) yield return [declaration];
        }
    }

    internal static bool TryNormalize(string? rawPath, out string normalized, out string? reason)
    {
        normalized = string.Empty;
        reason = "输出路径为空";
        if (rawPath is null || string.IsNullOrWhiteSpace(rawPath)) return false;
        if (rawPath.Any(char.IsControl))
        {
            reason = "输出路径包含非法控制字符";
            return false;
        }

        var path = rawPath.Trim().Replace('\\', '/');
        if (path[0] == '/' || path.IndexOf(':') >= 0)
        {
            reason = $"输出路径 '{rawPath}' 必须是相对路径，不能是绝对路径或包含盘符";
            return false;
        }

        var segments = new List<string>();
        foreach (var segment in path.Split('/'))
        {
            if (segment.Length == 0 || segment == ".") continue;
            if (segment == "..")
            {
                reason = $"输出路径 '{rawPath}' 包含不允许的 '..' 路径穿越段";
                return false;
            }
            segments.Add(segment);
        }
        if (segments.Count == 0) return false;

        var candidate = string.Join("/", segments);
        if (candidate.Length != candidate.Trim().Length)
        {
            reason = "规范化后的输出路径首尾不能含有空白字符";
            return false;
        }
        if (segments[0].Equals(CacheStamp, StringComparison.OrdinalIgnoreCase))
        {
            reason = $"输出路径 '{candidate}' 与编译器保留产物文件名冲突";
            return false;
        }

        normalized = candidate;
        reason = null;
        return true;
    }

    /// <summary>扫描入口时补上声明文件。发射完成后按实际文件集检查，包含按需生成的映射。</summary>
    internal static IEnumerable<(string Path, List<T> Owners)> FindConflicts<T>(IEnumerable<T> modules, Func<T, string> pathOf,
        bool includeDeclarations = true, IEnumerable<T>? external = null)
    {
        var files = new Dictionary<string, List<T>>(Comparer);
        var directories = new Dictionary<string, List<T>>(Comparer);
        foreach (var module in modules.OrderBy(pathOf, StringComparer.Ordinal))
        {
            var path = pathOf(module);
            if (path.Length == 0) continue;
            Register(path, module);
            // 声明文件与 JS 共用父目录，重复登记目录会让同一声明收到两次冲突诊断。
            if (includeDeclarations) Add(files, DeclarationPath(path), module);
        }
        // 多份声明可指向同一外部实现。外部路径只占用文件名，不占用相邻的声明文件。
        if (external != null)
        {
            var seen = new HashSet<string>(Comparer);
            foreach (var item in external)
                if (seen.Add(pathOf(item))) Register(pathOf(item), item);
        }

        foreach (var file in files.OrderBy(static pair => pair.Key, StringComparer.Ordinal))
        {
            var owners = file.Value;
            if (directories.TryGetValue(file.Key, out var users))
                owners.AddRange(users);
            else if (owners.Count == 1)
                continue;
            // Identical module paths also share a declaration. Report the primary conflict once.
            else if (!Comparer.Equals(file.Key, pathOf(owners[0])) && owners.All(m => Comparer.Equals(pathOf(m), pathOf(owners[0]))))
                continue;
            yield return (file.Key, owners);
        }

        void Register(string path, T module)
        {
            Add(files, path, module);
            for (var slash = path.IndexOf('/'); slash >= 0; slash = path.IndexOf('/', slash + 1))
                Add(directories, path.Substring(0, slash), module);
        }

        static void Add(Dictionary<string, List<T>> map, string key, T module)
        {
            if (!map.TryGetValue(key, out var owners)) map[key] = owners = new List<T>();
            owners.Add(module);
        }
    }
}
