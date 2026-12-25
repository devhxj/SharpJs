using System.Text.Json;

namespace SharpJs.Compiler.Tests.Infrastructure;

/// <summary>让独立差分驱动与映射测试在筛选前核对相同的程序集清单和边界输入。</summary>
internal static class LanguageCorpus
{
    private sealed record Group(string Prefix, int Count, int[] Inputs);

    /// <summary>按路径返回输入。最具体的前缀优先，空前缀仅匹配未分组的样本。</summary>
    internal static IReadOnlyDictionary<string, int[]> Load(string root)
    {
        var paths = Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/')).Order(StringComparer.Ordinal);
        var manifest = File.ReadAllLines(Path.Combine(root, "cases.txt"));
        if (!paths.SequenceEqual(manifest) ||
            manifest.Select(Path.GetFileNameWithoutExtension).Distinct(StringComparer.OrdinalIgnoreCase).Count() != manifest.Length)
            throw new InvalidDataException("Review cases.txt and ensure each language case has a unique assembly name.");

        var groups = JsonSerializer.Deserialize<Group[]>(File.ReadAllText(Path.Combine(root, "inputs.json")));
        if (groups is not { Length: > 0 } || groups.Any(g => g.Count <= 0 || g.Inputs is not { Length: > 0 }) ||
            groups.Select(g => g.Prefix).Distinct(StringComparer.Ordinal).Count() != groups.Length)
            throw new InvalidDataException("Expected unique prefixes with positive counts and nonempty inputs.");

        var ordered = groups.OrderByDescending(group => group.Prefix.Length).ToArray();
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var cases = new SortedDictionary<string, int[]>(StringComparer.Ordinal);
        foreach (var path in manifest)
        {
            var group = ordered.FirstOrDefault(g => path.StartsWith(g.Prefix, StringComparison.Ordinal))
                ?? throw new InvalidDataException($"Missing input group for {path}.");
            cases.Add(path, group.Inputs);
            counts[group.Prefix] = counts.GetValueOrDefault(group.Prefix) + 1;
        }
        foreach (var group in groups)
        {
            int actual = counts.GetValueOrDefault(group.Prefix);
            if (actual != group.Count)
                throw new InvalidDataException($"Expected {group.Count} cases under '{group.Prefix}', found {actual}.");
        }
        return cases;
    }
}
