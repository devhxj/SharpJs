using System.Reflection.Metadata;
using System.Collections.Immutable;
using ICSharpCode.Decompiler.DebugInfo;
using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;
using DebugPoint = ICSharpCode.Decompiler.DebugInfo.SequencePoint;

namespace SharpJs.Compiler.Ir;

/// <summary>The original verified CFG survives every speculative method transform.</summary>
internal sealed record RecoveredMethod(IrMethod Verified, ILAstMethodResult Tree, Instantiation Instantiation);


/// <summary>Owns metadata for one ILAst compilation. Use one session per worker.</summary>
internal sealed class ILAstSession : IDisposable
{
    private readonly AssemblySet set;
    private readonly ImageResolver resolver;
    private readonly bool symbols;
    private readonly bool execution;
    private readonly Dictionary<LoadedAssembly, ILAstPipeline> pipelines = [];
    private readonly Dictionary<LoadedAssembly, string> symbolWarnings = [];
    private readonly List<MetadataReaderProvider> readers = [];
    private bool disposed;

    public ILAstSession(AssemblySet set, bool symbols = false, bool execution = false)
    {
        this.set = set;
        resolver = new ImageResolver(set);
        this.symbols = symbols;
        this.execution = execution;
    }

    /// <summary>Number of per-image type systems created so far. Each image owns exactly one.</summary>
    internal int PipelineCount => pipelines.Count;
    /// <summary>Test/diagnostic access to the cached pipeline without creating one.</summary>
    internal ILAstPipeline? GetPipeline(LoadedAssembly assembly) => pipelines.GetValueOrDefault(assembly);
    // The caller owns both sessions and disposes the inspection view first.
    // Reuse only the exact main image. Transform state and ILReaders must
    // remain private to each execution/inspection profile.
    internal ILAstSession CreateInspectionView()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var view = new ILAstSession(set);
        foreach (var (assembly, pipeline) in pipelines)
        {
            var types = pipeline.TypeSystem;
            if (types.MainModule.MetadataFile.Metadata.GetGuid(types.MainModule.MetadataFile.Metadata.GetModuleDefinition().Mvid)
                == assembly.Metadata.GetGuid(assembly.Metadata.GetModuleDefinition().Mvid))
                view.pipelines.Add(assembly, new ILAstPipeline(types, types.MainModule, null, execution: false));
        }
        return view;
    }
    internal int ResolverOpenCount => resolver.OpenCount;
    internal int ResolverProbeCount => resolver.ProbeCount;

    /// <summary>Inspection only. This entry point does not certify support for execution.</summary>
    public ILAstMethodResult Read(LoadedAssembly assembly, MethodDefinitionHandle method, bool raw = false,
        CancellationToken cancellationToken = default, bool conservative = false)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        cancellationToken.ThrowIfCancellationRequested();
        if (!ReferenceEquals(set.Find(assembly.Name), assembly)) throw new ArgumentException("Image outside the assembly set.", nameof(assembly));
        if (!pipelines.TryGetValue(assembly, out var pipeline))
        {
            try
            {
                var image = resolver.Open(assembly.Path);
                if (image.Metadata.GetGuid(image.Metadata.GetModuleDefinition().Mvid) !=
                    assembly.Metadata.GetGuid(assembly.Metadata.GetModuleDefinition().Mvid))
                    throw new BadImageFormatException("Input image changed during compilation.");
                PortableSymbols? names = null;
                try
                {
                    if (symbols && assembly.PE.TryOpenAssociatedPortablePdb(assembly.Path,
                        static path => File.Exists(path) ? File.OpenRead(path) : null, out var provider, out _) && provider is not null)
                    {
                        readers.Add(provider);
                        names = new PortableSymbols(provider.GetMetadataReader(), assembly.Path);
                    }
                }
                catch (Exception ex) when (ex is BadImageFormatException or IOException or UnauthorizedAccessException)
                {
                    symbolWarnings[assembly] = "Portable PDB ignored - " + ex.Message;
                }
                // A reference can share metadata caches only within this session.
                // Never alias type systems by simple name across image changes.
                if (execution)
                    foreach (var existing in pipelines.Values)
                        if ((pipeline = existing.ForReference(image, names)) != null) break;
                pipeline ??= new ILAstPipeline(image, resolver, names, execution);
                pipelines.Add(assembly, pipeline);
            }
            catch (Exception ex) when (ex is BadImageFormatException or IOException or UnauthorizedAccessException or ResolutionException)
            {
                return new(method, null, [], [], new ILAstFailure("Metadata", null, ex.Message));
            }
        }
        var result = pipeline.Read(method, raw, cancellationToken, conservative);
        return symbolWarnings.TryGetValue(assembly, out var warning)
            ? result with { Warnings = result.Warnings.Insert(0, warning) }
            : result;
    }

    /// <summary>Validation errors stay diagnostic. A failed recovery returns the verified method with a reason.</summary>
    public RecoveredMethod? Recover(ModuleRecord? ownerModule, LoadedAssembly assembly,
        IReadOnlyDictionary<(int Assembly, int Type), ModuleRecord> modules, MethodDefinitionHandle method,
        TypeNameFormatter formatter, BindingTable bindings, List<Diagnostic> diagnostics,
        Instantiation? instantiation = null, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        cancellationToken.ThrowIfCancellationRequested();
        var inst = instantiation ?? Instantiation.Empty;
        var verified = IrBuilder.Build(set, ownerModule, assembly, modules, method, formatter, bindings, diagnostics, inst);
        return verified is null ? null : new RecoveredMethod(verified, Read(assembly, method, cancellationToken: cancellationToken), inst);
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        pipelines.Clear();
        symbolWarnings.Clear();
        foreach (var reader in readers) reader.Dispose();
        readers.Clear();
        resolver.Dispose();
    }

    // Keep resolution isolated from scanning. Loading a type system must not add
    // transitive references to the set of export roots or change binding priority.
    private sealed class ImageResolver(AssemblySet set) : IAssemblyResolver, IDisposable
    {
        private readonly Dictionary<string, PEFile> images = new(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        private readonly Dictionary<string, PEFile> resolvedAssemblies = new(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        private readonly Dictionary<(string Directory, string Name), PEFile> resolvedModules = [];
        private readonly Dictionary<string, PEFile?> snapshotAssemblies = new(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        private readonly Dictionary<(string Directory, string Name), PEFile?> snapshotModules = [];
        private int snapshotDepth;
        private int probeCount;

        internal int OpenCount => images.Count;
        internal int ProbeCount => probeCount;

        public PEFile Open(string path)
        {
            path = Path.GetFullPath(path);
            if (!images.TryGetValue(path, out var image)) images.Add(path, image = new PEFile(path));
            return image;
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
            foreach (var directory in new[] { Path.GetDirectoryName(set.Main.Path)!, AssemblySet.FrameworkDirectory })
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

        private sealed class Snapshot(ImageResolver owner) : IDisposable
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
            foreach (var image in images.Values) image.Dispose();
            images.Clear();
            resolvedAssemblies.Clear();
            resolvedModules.Clear();
            snapshotAssemblies.Clear();
            snapshotModules.Clear();
        }
    }

    private sealed class PortableSymbols(MetadataReader pdb, string path) : IDebugInfoProvider
    {
        public string Description => "Portable PDB";
        public string SourceFileName => path;
        public IList<DebugPoint> GetSequencePoints(MethodDefinitionHandle method)
        {
            var info = pdb.GetMethodDebugInformation(method);
            var points = new List<DebugPoint>();
            foreach (var point in info.GetSequencePoints())
            {
                var document = point.Document.IsNil ? info.Document : point.Document;
                points.Add(new DebugPoint {
                    Offset = point.Offset, StartLine = point.StartLine, StartColumn = point.StartColumn,
                    EndLine = point.EndLine, EndColumn = point.EndColumn,
                    DocumentUrl = document.IsNil ? string.Empty : pdb.GetString(pdb.GetDocument(document).Name)
                });
            }
            return points;
        }

        private IEnumerable<LocalVariableHandle> Variables(MethodDefinitionHandle method) =>
            pdb.GetLocalScopes(method).SelectMany(h => pdb.GetLocalScope(h).GetLocalVariables());

        public IList<Variable> GetVariables(MethodDefinitionHandle method) => Variables(method)
            .Select(pdb.GetLocalVariable).Select(v => new Variable(v.Index, pdb.GetString(v.Name))).ToArray();

        public bool TryGetName(MethodDefinitionHandle method, int index, out string name)
        {
            name = string.Empty;
            foreach (var handle in Variables(method))
            {
                var local = pdb.GetLocalVariable(handle);
                if (local.Index != index || local.Attributes.HasFlag(LocalVariableAttributes.DebuggerHidden)) continue;
                var candidate = pdb.GetString(local.Name);
                if (name.Length != 0 && name != candidate) return false;
                name = candidate;
            }
            return name.Length > 0;
        }

        public bool TryGetExtraTypeInfo(MethodDefinitionHandle method, int index, out PdbExtraTypeInfo extraTypeInfo)
        {
            extraTypeInfo = default;
            foreach (var handle in Variables(method))
            {
                if (pdb.GetLocalVariable(handle).Index != index) continue;
                foreach (var entry in pdb.GetCustomDebugInformation(handle))
                {
                    var info = pdb.GetCustomDebugInformation(entry);
                    var kind = pdb.GetGuid(info.Kind);
                    var bytes = pdb.GetBlobBytes(info.Value);
                    if (kind == new Guid("83c563c4-b4f3-47d5-b824-ba5441477ea8"))
                        extraTypeInfo.DynamicFlags = [.. new System.Collections.BitArray(bytes).Cast<bool>()];
                    if (kind == new Guid("ed9fdf71-8879-4747-8ed3-fe5ede3ce710"))
                        extraTypeInfo.TupleElementNames = System.Text.Encoding.UTF8.GetString(bytes).Split('\0')[..^1];
                }
                return extraTypeInfo.TupleElementNames != null || extraTypeInfo.DynamicFlags != null;
            }
            return false;
        }
    }
}
