namespace SharpJs.Compiler.Metadata;

/// <summary>同卷发布已写好的文件。最后原子替换清单，此前的 I/O 失败按操作的逆序恢复。</summary>
/// <remarks>每个输出目录只有一个发布者。旧清单中失效的文件先移入备份，
/// 以支持同一路径在文件和目录之间转换。未登记的相邻文件不参与目录搬移。</remarks>
internal sealed class OutputPublication(string directory, string previous)
{
    private readonly OutputDirectory _output = new(directory);
    private readonly List<(string Target, string? Backup)> _changes = [];

    internal bool NeedsRecovery { get; private set; }

    internal void Install(string payload, string[] paths, IEnumerable<string> oldPaths)
    {
        var stamp = Path.Combine(directory, IncrementalCache.StampFileName);
        if (OutputDirectory.IsLink(stamp)) throw new IOException("Linked output manifest.");
        Directory.CreateDirectory(previous);
        var current = paths.ToHashSet(ModuleOutputPath.Comparer);
        try
        {
            foreach (var path in oldPaths)
            {
                if (current.Contains(path) || !_output.TryResolve(path, out var target) || !File.Exists(target)) continue;
                var backup = Path.Combine(previous, path);
                Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
                File.Move(target, backup);
                _changes.Add((target, backup));
                _output.RemoveEmptyParents(target);
            }

            foreach (var path in paths)
            {
                if (!_output.TryResolve(path, out var target))
                    throw new InvalidOperationException($"Invalid or linked output path: '{path}'.");
                var source = Path.Combine(payload, path);
                if (File.Exists(target))
                {
                    var backup = Path.Combine(previous, path);
                    Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
                    File.Replace(source, target, backup);
                    _changes.Add((target, backup));
                }
                else
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    File.Move(source, target);
                    _changes.Add((target, null));
                }
            }
            File.Move(Path.Combine(payload, IncrementalCache.StampFileName), stamp, overwrite: true);
        }
        catch
        {
            // 回滚本身失败时不能销毁唯一的备份。
            NeedsRecovery = true;
            for (int i = _changes.Count - 1; i >= 0; i--)
            {
                var (target, backup) = _changes[i];
                if (backup != null)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    File.Move(backup, target, overwrite: true);
                }
                else
                {
                    File.Delete(target);
                    _output.RemoveEmptyParents(target);
                }
            }
            NeedsRecovery = false;
            throw;
        }
    }
}
