using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>为一个会话解析并持有 ILSpy 的 PE 映像，不向导出扫描器注册传递依赖。</summary>
/// <remarks>成功解析的映像在会话内复用。查找失败只缓存到最外层快照结束，
/// 以便下次读取能发现新加入的引用。模块按所属目录隔离。</remarks>
internal sealed class ILSpyImageResolver(AssemblySet set) : IAssemblyResolver, IDisposable
{
    private static readonly StringComparer PathComparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
    // ILSpy 在 MetadataFile 上构建类型与命名空间索引。只让宿主自身的只读核心库
    // 与加载上下文同寿命，所有引用目录中的替代映像和反编译状态仍归各自会话。
    private static PEFile? hostCore;
    private readonly string[] directories = set.SearchDirectories
        .Append(Path.GetDirectoryName(set.Main.Path)!).Append(AssemblySet.FrameworkDirectory)
        .Distinct(PathComparer).ToArray();
    private readonly Dictionary<string, PEFile> images = new(PathComparer);
    private readonly Dictionary<string, PEFile> resolvedAssemblies = new(PathComparer);
    private readonly Dictionary<(string Directory, string Name), PEFile> resolvedModules = [];
    private readonly Dictionary<string, PEFile?> snapshotAssemblies = new(PathComparer);
    private readonly Dictionary<(string Directory, string Name), PEFile?> snapshotModules = [];
    private int snapshotDepth;
    private int probeCount;

    internal int OpenCount => images.Count;
    internal int ProbeCount => probeCount;

    /// <summary>只有模块版本相同，ILSpy 的元数据令牌才能用于查询验证阶段的映像。</summary>
    internal static bool Matches(MetadataFile? file, LoadedAssembly assembly) =>
        file?.Metadata is { } metadata && metadata.GetGuid(metadata.GetModuleDefinition().Mvid) ==
            assembly.Metadata.GetGuid(assembly.Metadata.GetModuleDefinition().Mvid);

    public PEFile Open(string path)
    {
        path = Path.GetFullPath(path);
        if (images.TryGetValue(path, out var image)) return image;
        image = PathComparer.Equals(path, typeof(object).Assembly.Location) ? OpenHostCore(path) : new PEFile(path);
        images.Add(path, image);
        return image;
    }

    private static PEFile OpenHostCore(string path)
    {
        if (Volatile.Read(ref hostCore) is { } cached) return cached;
        var image = new PEFile(path);
        var reader = image.Metadata;
        if (reader.GetGuid(reader.GetModuleDefinition().Mvid) != typeof(object).Module.ModuleVersionId ||
            Interlocked.CompareExchange(ref hostCore, image, null) is not { } winner)
            return image;
        image.Dispose();
        return winner;
    }

    public MetadataFile? Resolve(IAssemblyReference reference)
    {
        var name = reference.Name;
        if (set.Find(name) is { } known) return Open(known.Path);
        if (!SimpleName(name)) return null;
        if (resolvedAssemblies.TryGetValue(name, out var resolved)) return resolved;
        if (snapshotDepth > 0 && snapshotAssemblies.TryGetValue(name, out var cached)) return cached;

        probeCount++;
        PEFile? found = null;
        foreach (var directory in directories)
        {
            var path = Path.Combine(directory, name + ".dll");
            if (File.Exists(path))
            {
                found = Open(path);
                resolvedAssemblies[name] = found;
                break;
            }
        }
        if (snapshotDepth > 0) snapshotAssemblies[name] = found;
        return found;
    }

    public MetadataFile? ResolveModule(MetadataFile mainModule, string moduleName)
    {
        if (!SimpleName(moduleName)) return null;
        var directory = Path.GetDirectoryName(mainModule.FileName)!;
        var key = (directory, moduleName);
        if (resolvedModules.TryGetValue(key, out var resolved)) return resolved;
        if (snapshotDepth > 0 && snapshotModules.TryGetValue(key, out var cached)) return cached;
        probeCount++;
        var path = Path.Combine(directory, moduleName);
        var found = File.Exists(path) ? Open(path) : null;
        if (found is not null) resolvedModules[key] = found;
        if (snapshotDepth > 0) snapshotModules[key] = found;
        return found;
    }

    private static bool SimpleName(string name) => name.Length > 0 && name is not "." and not ".." &&
        name.IndexOfAny(['/', '\\', ':', '\0']) < 0;
    public Task<MetadataFile?> ResolveAsync(IAssemblyReference reference) => Task.FromResult(Resolve(reference));
    public Task<MetadataFile?> ResolveModuleAsync(MetadataFile mainModule, string moduleName) => Task.FromResult(ResolveModule(mainModule, moduleName));

    public IDisposable? BeginSnapshot()
    {
        // Overlapping snapshots share the outer cache until the last scope
        // ends, matching ILSpy's resolver contract and keeping misses cached.
        snapshotDepth++;
        return new Snapshot(this);
    }

    private void EndSnapshot()
    {
        if (--snapshotDepth != 0) return;
        snapshotAssemblies.Clear();
        snapshotModules.Clear();
    }

    private sealed class Snapshot(ILSpyImageResolver owner) : IDisposable
    {
        private bool disposed;
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            owner.EndSnapshot();
        }
    }

    public void Dispose()
    {
        foreach (var image in images.Values)
            if (!ReferenceEquals(image, Volatile.Read(ref hostCore))) image.Dispose();
        images.Clear();
        resolvedAssemblies.Clear();
        resolvedModules.Clear();
        snapshotAssemblies.Clear();
        snapshotModules.Clear();
    }
}
