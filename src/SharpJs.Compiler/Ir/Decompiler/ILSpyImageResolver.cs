using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>为一个会话解析 ILSpy 的 PE 映像，不向导出扫描器注册传递依赖。</summary>
/// <remarks>成功解析的映像在会话内复用。查找失败只缓存到最外层快照结束，
/// 以便下次读取能发现新加入的引用。模块按所属目录隔离。</remarks>
internal sealed class ILSpyImageResolver(AssemblySet set) : IAssemblyResolver, IDisposable
{
    // ILSpy 在 MetadataFile 上构建类型与命名空间索引。只让宿主自身的只读核心库
    // 与加载上下文同寿命，其他映像从本次编译借用，反编译状态归各自会话。
    private static PEFile? hostCore;
    private readonly Dictionary<string, PEFile> images = new(ModuleOutputPath.Comparer);
    private readonly List<PEFile> owned = [];
    private readonly Dictionary<string, PEFile> resolvedAssemblies = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<(string Directory, string Name), PEFile> resolvedModules = [];
    private readonly HashSet<string> missingAssemblies = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<(string Directory, string Name)> missingModules = [];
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
        // PEFile.Dispose 会关闭传入的 PEReader。借用当前编译的读取器时只创建会话独享的
        // 元数据视图，底层流仍由 LoadedAssembly 释放。独立探测到的引用才归本会话释放。
        if (ModuleOutputPath.Comparer.Equals(path, typeof(object).Assembly.Location))
        {
            image = OpenHostCore(path);
            if (!ReferenceEquals(image, Volatile.Read(ref hostCore))) owned.Add(image);
        }
        else if (set.FindByPath(path) is { } assembly)
            image = new PEFile(path, assembly.PE);
        else
            owned.Add(image = new PEFile(path));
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
        // 同名引用可能携带不同的公钥标记，不能按简单名复用另一个引用的命中或缺失结果。
        var key = reference.FullName;
        if (set.Find(reference.Name) == null)
        {
            if (resolvedAssemblies.TryGetValue(key, out var resolved)) return resolved;
            if (missingAssemblies.Contains(key)) return null;
            probeCount++;
        }
        if (set.ResolveImage(reference.Name, reference.PublicKeyToken) is { } image)
            return resolvedAssemblies[key] = Open(image.Path);
        if (snapshotDepth > 0) missingAssemblies.Add(key);
        return null;
    }

    public MetadataFile? ResolveModule(MetadataFile mainModule, string moduleName)
    {
        if (!AssemblySet.IsSimpleName(moduleName)) return null;
        var directory = Path.GetDirectoryName(mainModule.FileName)!;
        var key = (directory, moduleName);
        if (resolvedModules.TryGetValue(key, out var resolved)) return resolved;
        if (missingModules.Contains(key)) return null;
        probeCount++;
        var path = Path.Combine(directory, moduleName);
        if (File.Exists(path)) return resolvedModules[key] = Open(path);
        if (snapshotDepth > 0) missingModules.Add(key);
        return null;
    }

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
        missingAssemblies.Clear();
        missingModules.Clear();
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
        foreach (var image in owned) image.Dispose();
        owned.Clear();
        images.Clear();
        resolvedAssemblies.Clear();
        resolvedModules.Clear();
        missingAssemblies.Clear();
        missingModules.Clear();
    }
}
