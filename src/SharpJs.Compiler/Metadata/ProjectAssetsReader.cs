using System.Text.Json;

namespace SharpJs.Compiler.Metadata;

/// <summary>
/// Reads NuGet <c>project.assets.json</c> to collect runtime dependency search directories for <see cref="AssemblySet"/>
/// without requiring MSBuild hosting (GOAL §9).
/// </summary>
public static class ProjectAssetsReader
{
    public static IReadOnlyList<string> GetRuntimeSearchDirectories(string assetsFilePath)
    {
        var result = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var full in GetRuntimeAssemblyPaths(assetsFilePath))
        {
            var dir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(dir)) result.Add(dir);
        }
        return [.. result];
    }

    public static IReadOnlyList<string> GetRuntimeAssemblyPaths(string assetsFilePath)
    {
        if (string.IsNullOrWhiteSpace(assetsFilePath) || !File.Exists(assetsFilePath))
            return [];

        using var stream = File.OpenRead(assetsFilePath);
        using var doc = JsonDocument.Parse(stream);
        var root = doc.RootElement;
        var result = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);

        var packageFolders = new List<string>();
        if (root.TryGetProperty("packageFolders", out var foldersElement) && foldersElement.ValueKind == JsonValueKind.Object)
        {
            foreach (var prop in foldersElement.EnumerateObject())
            {
                if (Directory.Exists(prop.Name))
                    packageFolders.Add(prop.Name);
            }
        }

        if (!root.TryGetProperty("libraries", out var libsElement) || libsElement.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("targets", out var targetsElement) || targetsElement.ValueKind != JsonValueKind.Object)
        {
            return [.. result];
        }

        var libPaths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var lib in libsElement.EnumerateObject())
        {
            if (lib.Value.TryGetProperty("path", out var pathProp) && pathProp.GetString() is { } relPath)
                libPaths[lib.Name] = relPath;
        }

        foreach (var target in targetsElement.EnumerateObject())
        {
            if (target.Value.ValueKind != JsonValueKind.Object) continue;
            foreach (var pkg in target.Value.EnumerateObject())
            {
                if (!libPaths.TryGetValue(pkg.Name, out var relPkgPath)) continue;
                if (!pkg.Value.TryGetProperty("runtime", out var runtimeProp) || runtimeProp.ValueKind != JsonValueKind.Object) continue;
                foreach (var asset in runtimeProp.EnumerateObject())
                {
                    if (!asset.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) continue;
                    foreach (var folder in packageFolders)
                    {
                        var full = Path.Combine(folder, relPkgPath.Replace('/', Path.DirectorySeparatorChar), asset.Name.Replace('/', Path.DirectorySeparatorChar));
                        if (!File.Exists(full)) continue;
                        result.Add(full);
                    }
                }
            }
        }

        return [.. result];
    }
}
