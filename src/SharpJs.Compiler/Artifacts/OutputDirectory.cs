namespace SharpJs.Compiler;

/// <summary>编译结果写入和增量清理共用的输出目录边界。</summary>
/// <remarks>
/// 产物名采用正斜线，落盘时再转换为本地路径。必须在规范化后按目录分隔符检查前缀，
/// 避免把同名前缀的相邻目录当作子目录。写入遇到越界路径会报错，清理旧清单时则跳过它。
/// </remarks>
internal sealed class OutputDirectory
{
    private readonly string root;
    private readonly string prefix;
    private static readonly StringComparison Comparison = OperatingSystem.IsWindows()
        ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    internal OutputDirectory(string path)
    {
        root = Path.GetFullPath(path);
        prefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
    }

    internal bool TryResolve(string relativePath, out string destination)
    {
        destination = Path.GetFullPath(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        return destination.StartsWith(prefix, Comparison);
    }

    internal void RemoveEmptyParents(string file)
    {
        var directory = Path.GetDirectoryName(file);
        while (!string.IsNullOrEmpty(directory) && directory.StartsWith(prefix, Comparison) &&
               !directory.Equals(root, Comparison) && Directory.Exists(directory) &&
               !Directory.EnumerateFileSystemEntries(directory).Any())
        {
            Directory.Delete(directory);
            directory = Path.GetDirectoryName(directory);
        }
    }
}
