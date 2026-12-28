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
    private readonly Dictionary<string, LoadedAssembly> _byPath = new(ModuleOutputPath.Comparer);
    private readonly Dictionary<(MetadataReader, TypeReferenceHandle), (LoadedAssembly Assembly, TypeDefinitionHandle Definition)> _resolvedTypes = [];
    private readonly Dictionary<(MetadataReader, AssemblyReferenceHandle), LoadedAssembly?> _resolvedAssemblies = [];
    private readonly string[] _searchDirectories;

    private AssemblySet(IEnumerable<string> searchDirectories) => _searchDirectories = searchDirectories.ToArray();

    /// <summary>Directory of the shared framework hosting the current process; lets framework references resolve to real IL.</summary>
    public static string FrameworkDirectory => RuntimeEnvironment.GetRuntimeDirectory();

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

    public LoadedAssembly LoadFile(string path)
    {
        path = System.IO.Path.GetFullPath(path);
        if (_byPath.TryGetValue(path, out var existing)) return existing;
        var loaded = LoadedAssembly.Open(path);
        if (_byName.TryGetValue(loaded.Name, out var index))
        {
            loaded.Dispose();
            return _assemblies[index];
        }
        _byName.Add(loaded.Name, _assemblies.Count);
        _byPath.Add(path, loaded);
        _byReader.Add(loaded.Metadata, loaded);
        _assemblies.Add(loaded);
        return loaded;
    }

    public LoadedAssembly? ResolveAssembly(MetadataReader from, AssemblyReferenceHandle handle)
    {
        // Missing names may become loadable after a later LoadFile call; cache
        // only hits. A second reference to the same image still resolves via Find.
        var key = (from, handle);
        if (_resolvedAssemblies.TryGetValue(key, out var cached)) return cached;
        var name = from.GetString(from.GetAssemblyReference(handle).Name);
        if (Find(name) is { } loaded)
        {
            _resolvedAssemblies[key] = loaded;
            return loaded;
        }
        foreach (var directory in _searchDirectories)
        {
            var candidate = System.IO.Path.Combine(directory, name + ".dll");
            if (!File.Exists(candidate)) continue;
            try
            {
                var resolved = LoadFile(candidate);
                _resolvedAssemblies[key] = resolved;
                return resolved;
            }
            catch (BadImageFormatException)
            {
                return null;
            }
        }
        return null;
    }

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
        foreach (var assembly in _assemblies) assembly.Dispose();
    }
}
