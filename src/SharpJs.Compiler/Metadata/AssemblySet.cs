using System.Reflection.Metadata;
using System.Runtime.InteropServices;

namespace SharpJs.Compiler.Metadata;

/// <summary>
/// The set of assemblies a compilation reads: the implementation assembly plus the dependencies it reaches.
/// References are loaded on demand from the search directories; resolution follows type forwarders
/// (GOAL §5.1: read implementation DLLs, never reference assemblies).
/// </summary>
public sealed class AssemblySet : IDisposable
{
    private readonly List<LoadedAssembly> _assemblies = [];
    private readonly Dictionary<string, int> _byName = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<MetadataReader, LoadedAssembly> _byReader = [];
    // ILSpy 的类型系统也借用这些映像。只有显式加载或元数据解析确认的依赖才进入 Assemblies。
    private readonly Dictionary<string, LoadedAssembly> _byPath = new(ModuleOutputPath.Comparer);
    private readonly Dictionary<(MetadataReader, TypeReferenceHandle), (LoadedAssembly Assembly, TypeDefinitionHandle Definition)> _resolvedTypes = [];
    private readonly Dictionary<(MetadataReader, AssemblyReferenceHandle), LoadedAssembly?> _resolvedAssemblies = [];
    private readonly string[] _searchDirectories;

    private AssemblySet(IEnumerable<string> searchDirectories) =>
        _searchDirectories = searchDirectories.Distinct(ModuleOutputPath.Comparer).ToArray();

    /// <summary>Directory of the shared framework hosting the current process; lets framework references resolve to real IL.</summary>
    public static string FrameworkDirectory => RuntimeEnvironment.GetRuntimeDirectory();

    /// <summary>打开入口映像。元数据解析和 ILSpy 共用调用方指定的依赖目录，按传入顺序查找。</summary>
    /// <remarks>调用方决定是否加入入口目录和共享框架。释放集合时统一关闭已登记和仅供类型系统借用的 PE。</remarks>
    public static AssemblySet Open(string mainPath, IEnumerable<string>? searchDirectories = null)
    {
        var set = new AssemblySet(searchDirectories ?? []);
        set.LoadFile(System.IO.Path.GetFullPath(mainPath));
        return set;
    }

    public LoadedAssembly Main => _assemblies[0];

    public IReadOnlyList<LoadedAssembly> Assemblies => _assemblies;

    internal IReadOnlyList<string> SearchDirectories => _searchDirectories;

    /// <summary>供反编译会话借用已打开的 PE，绝对路径必须指向本次编译选定的同一个文件。</summary>
    internal LoadedAssembly? FindByPath(string fullPath) => _byPath.GetValueOrDefault(fullPath);

    public LoadedAssembly this[MetadataReader reader] => _byReader[reader];

    public int IndexOf(LoadedAssembly assembly) => _byName[assembly.Name];

    public LoadedAssembly? Find(string simpleName) => _byName.TryGetValue(simpleName, out var index) ? _assemblies[index] : null;

    /// <summary>Finds a type by metadata full name across loaded assemblies, following type forwarders.</summary>
    public bool TryFindType(string fullName, out LoadedAssembly assembly, out TypeDefinitionHandle definition)
    {
        for (var i = 0; i < _assemblies.Count; i++)
        {
            if (TryFindWithForwarders(_assemblies[i], fullName, out assembly, out definition))
                return true;
        }
        assembly = null!;
        definition = default;
        return false;
    }

    public LoadedAssembly LoadFile(string path) => Register(OpenImage(path, null, null)!);

    // 在加入集合之前核实引用身份。同名但标记不同的映像不能占据后续合法引用的缓存项。
    private LoadedAssembly? OpenImage(string path, string? name, byte[]? token)
    {
        path = System.IO.Path.GetFullPath(path);
        if (_byPath.TryGetValue(path, out var existing)) return Matches(existing, name, token) ? existing : null;
        var loaded = LoadedAssembly.Open(path);
        if (!Matches(loaded, name, token))
        {
            loaded.Dispose();
            return null;
        }
        _byPath.Add(path, loaded);
        return loaded;
    }

    private LoadedAssembly Register(LoadedAssembly loaded)
    {
        if (Find(loaded.Name) is { } existing) return existing;
        _byName.Add(loaded.Name, _assemblies.Count);
        _byReader.Add(loaded.Metadata, loaded);
        _assemblies.Add(loaded);
        return loaded;
    }

    private static bool Matches(LoadedAssembly image, string? name, byte[]? token) => name == null ||
        StringComparer.OrdinalIgnoreCase.Equals(name, image.Name) &&
        (token is not { Length: > 0 } || image.PublicKeyToken.SequenceEqual(token));

    public LoadedAssembly? ResolveAssembly(MetadataReader from, AssemblyReferenceHandle handle)
    {
        // Missing names may become loadable after a later LoadFile call; cache
        // only hits. A second reference to the same image still resolves via Find.
        var key = (from, handle);
        if (_resolvedAssemblies.TryGetValue(key, out var cached)) return cached;
        var reference = from.GetAssemblyReference(handle);
        var name = from.GetString(reference.Name);
        var token = reference.PublicKeyOrToken.IsNil ? null : reference.GetAssemblyName().GetPublicKeyToken();
        if (ResolveImage(name, token) is not { } resolved) return null;
        return _resolvedAssemblies[key] = Register(resolved);
    }

    /// <summary>按工程输入顺序解析映像。ILSpy 可借用同一份 PE，只有调用 ResolveAssembly 时才登记依赖。</summary>
    internal LoadedAssembly? ResolveImage(string name, byte[]? token)
    {
        if (Find(name) is { } loaded) return Matches(loaded, name, token) ? loaded : null;
        if (!IsSimpleName(name)) return null;
        foreach (var directory in _searchDirectories)
        {
            var candidate = System.IO.Path.Combine(directory, name + ".dll");
            if (!File.Exists(candidate)) continue;
            try
            {
                if (OpenImage(candidate, name, token) is { } resolved) return resolved;
            }
            catch (BadImageFormatException)
            {
                return null;
            }
        }
        return null;
    }

    internal static bool IsSimpleName(string name) => name.Length > 0 && name is not "." and not ".." &&
        name.IndexOfAny(['/', '\\', ':', '\0']) < 0;

    /// <summary>Resolves a type reference, following type forwarders, to a definition inside the set.</summary>
    public bool TryResolveType(MetadataReader from, TypeReferenceHandle handle, out LoadedAssembly assembly, out TypeDefinitionHandle definition)
    {
        // A missing reference can become available after another image is loaded.
        if (_resolvedTypes.TryGetValue((from, handle), out var cached))
        {
            (assembly, definition) = cached;
            return true;
        }
        if (!TryResolveUncached(from, handle, out assembly, out definition)) return false;
        _resolvedTypes.Add((from, handle), (assembly, definition));
        return true;
    }

    private bool TryResolveUncached(MetadataReader from, TypeReferenceHandle handle, out LoadedAssembly assembly, out TypeDefinitionHandle definition)
    {
        var reference = from.GetTypeReference(handle);
        if (reference.ResolutionScope.Kind == HandleKind.TypeReference)
        {
            if (!TryResolveType(from, (TypeReferenceHandle)reference.ResolutionScope, out assembly, out definition))
            {
                assembly = null!;
                definition = default;
                return false;
            }
            var nested = assembly.FindNestedType(definition, from.GetString(reference.Name));
            if (nested is { } found)
            {
                definition = found;
                return true;
            }
            assembly = null!;
            definition = default;
            return false;
        }

        var fullName = Naming.Join(from.GetString(reference.Namespace), from.GetString(reference.Name));
        var scope = reference.ResolutionScope;
        var target = scope.Kind == HandleKind.AssemblyReference
            ? ResolveAssembly(from, (AssemblyReferenceHandle)scope)
            : this[from];
        if (target is null)
        {
            assembly = null!;
            definition = default;
            return false;
        }
        return TryFindWithForwarders(target, fullName, out assembly, out definition);
    }

    private bool TryFindWithForwarders(LoadedAssembly target, string fullName, out LoadedAssembly assembly, out TypeDefinitionHandle definition)
    {
        var current = target;
        HashSet<LoadedAssembly>? visited = null;
        while (true)
        {
            if (current.TryFindType(fullName, out definition))
            {
                assembly = current;
                return true;
            }
            var exported = current.FindExportedType(fullName);
            if (exported is null) break;
            var implementation = current.Metadata.GetExportedType(exported.Value).Implementation;
            if (implementation.Kind != HandleKind.AssemblyReference) break;
            visited ??= [];
            if (!visited.Add(current)) break;
            var next = ResolveAssembly(current.Metadata, (AssemblyReferenceHandle)implementation);
            if (next is null || ReferenceEquals(next, current)) break;
            current = next;
        }
        assembly = null!;
        definition = default;
        return false;
    }

    public void Dispose()
    {
        foreach (var assembly in _byPath.Values) assembly.Dispose();
    }
}
