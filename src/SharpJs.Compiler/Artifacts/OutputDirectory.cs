using SharpJs.Compiler.Emit;

namespace SharpJs.Compiler;

/// <summary>编译结果写入、缓存核对和清单回收共用的输出目录边界。</summary>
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
        destination = root;
        // 清单必须原样记录规范路径。修剪空白、折叠目录或替换分隔符会让无效记录指向另一文件。
        if (!ModuleOutputPath.TryNormalize(relativePath, out var normalized, out _) || normalized != relativePath)
            return false;
        foreach (var segment in relativePath.Split('/'))
        {
            destination = Path.Combine(destination, segment);
            if (IsLink(destination)) return false;
        }
        destination = Path.GetFullPath(destination);
        return destination.StartsWith(prefix, Comparison);
    }

    internal static bool IsLink(string path)
    {
        var attributes = new FileInfo(path).Attributes;
        return attributes != (FileAttributes)(-1) && (attributes & FileAttributes.ReparsePoint) != 0;
    }

    internal void Write(IEnumerable<EmittedFile> files)
    {
        foreach (var file in files)
        {
            if (!TryResolve(file.RelativePath, out var destination))
                throw new InvalidOperationException($"Invalid or linked output path: '{file.RelativePath}'.");
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.WriteAllText(destination, file.Content);
        }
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
