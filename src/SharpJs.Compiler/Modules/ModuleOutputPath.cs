namespace SharpJs;

// Compiled into both the metadata scanner and the standalone netstandard2.0 analyzer.
internal static class ModuleOutputPath
{
    internal const string CacheStamp = ".sharpjs.hash";

    internal static readonly StringComparer Comparer = Path.DirectorySeparatorChar == '\\'
        ? StringComparer.OrdinalIgnoreCase
        : StringComparer.Ordinal;

    internal static string DeclarationPath(string path)
    {
        if (path.EndsWith(".mjs", StringComparison.OrdinalIgnoreCase)) return path.Substring(0, path.Length - 4) + ".d.mts";
        if (path.EndsWith(".js", StringComparison.OrdinalIgnoreCase)) return path.Substring(0, path.Length - 3) + ".d.ts";
        return path + ".d.ts";
    }

    internal static bool TryNormalize(string? rawPath, out string normalized, out string? reason,
        IEnumerable<string>? generated = null)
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
        if (segments[0].Equals(CacheStamp, StringComparison.OrdinalIgnoreCase) ||
            (generated ?? []).Any(path => Overlaps(candidate, path) || Overlaps(DeclarationPath(candidate), path)))
        {
            reason = $"输出路径 '{candidate}' 与编译器保留产物文件名冲突";
            return false;
        }

        normalized = candidate;
        reason = null;
        return true;
    }

    private static bool Overlaps(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase) ||
        a.StartsWith(b + "/", StringComparison.OrdinalIgnoreCase) ||
        b.StartsWith(a + "/", StringComparison.OrdinalIgnoreCase);

    /// <summary>扫描入口时补上声明文件。发射完成后按实际文件集检查，包含按需生成的映射。</summary>
    internal static IEnumerable<(string Path, List<T> Owners)> FindConflicts<T>(IEnumerable<T> modules, Func<T, string> pathOf,
        bool includeDeclarations = true)
    {
        var files = new Dictionary<string, List<T>>(Comparer);
        var directories = new Dictionary<string, List<T>>(Comparer);
        foreach (var module in modules.OrderBy(pathOf, StringComparer.Ordinal))
        {
            var path = pathOf(module);
            if (path.Length == 0) continue;
            Add(files, path, module);
            if (includeDeclarations) Add(files, DeclarationPath(path), module);
            for (var slash = path.IndexOf('/'); slash >= 0; slash = path.IndexOf('/', slash + 1))
                Add(directories, path.Substring(0, slash), module);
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

        static void Add(Dictionary<string, List<T>> map, string key, T module)
        {
            if (!map.TryGetValue(key, out var owners)) map[key] = owners = new List<T>();
            owners.Add(module);
        }
    }
}
