using System.Text.Json;

namespace SharpJs.Compiler.Metadata;

/// <summary>
/// Reads NuGet <c>project.assets.json</c> to collect runtime dependency search directories for <see cref="AssemblySet"/>
/// without requiring MSBuild hosting (GOAL §9).
/// </summary>
public static class ProjectAssetsReader
{
    /// <summary>使用所选目标的搜索顺序。平台实现必须在同名的可移植实现之前。</summary>
    public static IReadOnlyList<string> GetRuntimeSearchDirectories(string assetsFilePath,
        string? targetFramework = null, string? runtimeIdentifier = null) =>
        [.. GetRuntimeAssemblyPaths(assetsFilePath, targetFramework, runtimeIdentifier)
            .Select(static path => Path.GetDirectoryName(path)!).Distinct(ModuleOutputPath.Comparer)];

    /// <summary>只读取一个 NuGet 目标。存在多个 TFM 时要求调用方指定，不能按文件名排序合并。</summary>
    public static IReadOnlyList<string> GetRuntimeAssemblyPaths(string assetsFilePath,
        string? targetFramework = null, string? runtimeIdentifier = null)
    {
        if (string.IsNullOrWhiteSpace(assetsFilePath) || !File.Exists(assetsFilePath)) return [];

        using var stream = File.OpenRead(assetsFilePath);
        using var doc = JsonDocument.Parse(stream);
        var root = doc.RootElement;
        if (!root.TryGetProperty("packageFolders", out var folders) ||
            !root.TryGetProperty("libraries", out var libraries) ||
            !root.TryGetProperty("targets", out var targets)) return [];

        var packageFolders = folders.EnumerateObject().Select(static folder => folder.Name)
            .Where(Directory.Exists).ToArray();
        var target = SelectTarget(targets, targetFramework, runtimeIdentifier);
        var platform = new SortedSet<string>(ModuleOutputPath.Comparer);
        var portable = new SortedSet<string>(ModuleOutputPath.Comparer);
        foreach (var package in target.EnumerateObject())
        {
            if (!libraries.TryGetProperty(package.Name, out var library) ||
                !library.TryGetProperty("path", out var path) || path.GetString() is not { } directory) continue;
            if (package.Value.TryGetProperty("runtime", out var assets))
                foreach (var asset in assets.EnumerateObject())
                    Add(portable, directory, asset.Name);

            // RID 专属 target 已由 NuGet 应用回退图。可移植 target 则只认明确匹配的托管实现。
            if (runtimeIdentifier != null && package.Value.TryGetProperty("runtimeTargets", out assets))
                foreach (var asset in assets.EnumerateObject())
                    if (asset.Value.TryGetProperty("assetType", out var type) && type.ValueEquals("runtime") &&
                        asset.Value.TryGetProperty("rid", out var rid) && rid.ValueEquals(runtimeIdentifier))
                        Add(platform, directory, asset.Name);
        }
        var overrides = platform.Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return [.. platform, .. portable.Where(path => !overrides.Contains(Path.GetFileName(path)))];

        void Add(SortedSet<string> output, string directory, string asset)
        {
            if (!asset.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) return;
            foreach (var folder in packageFolders)
            {
                var full = Path.GetFullPath(Path.Combine(folder, directory, asset).Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(full)) continue;
                output.Add(full);
                break;
            }
        }
    }

    private static JsonElement SelectTarget(JsonElement targets, string? framework, string? rid)
    {
        var names = targets.EnumerateObject().Select(static target => target.Name).ToArray();
        if (framework == null)
        {
            var frameworks = names.Select(static name => name.Split('/')[0]).Distinct(StringComparer.Ordinal).ToArray();
            if (frameworks.Length != 1)
                throw new InvalidDataException($"Specify the target framework to select one of the restored frameworks: {string.Join(", ", frameworks)}.");
            framework = frameworks[0];
        }
        if (rid != null && targets.TryGetProperty(framework + "/" + rid, out var platform)) return platform;
        if (targets.TryGetProperty(framework, out var portable)) return portable;
        throw new InvalidDataException($"No restored assets for {framework} (RID: {rid ?? "portable"}). Available targets: {string.Join(", ", names)}.");
    }
}
