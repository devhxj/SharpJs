using System.Reflection.Metadata;
using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Ir;

/// <summary>The original verified CFG survives every speculative method transform.</summary>
internal sealed record RecoveredMethod(IrMethod Verified, ILAstMethodResult Tree, Instantiation Instantiation);

/// <summary>持有一次编译所需的映像、符号和分模块流水线。每个工作线程使用独立会话。</summary>
/// <remarks>会话拥有 PE 和 PDB 读取器。流水线及其检查视图必须在这些读取器释放前用完。</remarks>
internal sealed class ILAstSession : IDisposable
{
    private readonly AssemblySet set;
    private readonly ILSpyImageResolver resolver;
    private readonly bool symbols;
    private readonly bool execution;
    private readonly Dictionary<LoadedAssembly, ILAstPipeline> pipelines = [];
    private readonly Dictionary<LoadedAssembly, string> symbolWarnings = [];
    private readonly List<MetadataReaderProvider> readers = [];
    private bool disposed;

    public ILAstSession(AssemblySet set, bool symbols = false, bool execution = false)
    {
        this.set = set;
        resolver = new ILSpyImageResolver(set);
        this.symbols = symbols;
        this.execution = execution;
    }

    /// <summary>已创建流水线的映像数。引用模块可以共享主模块的类型系统。</summary>
    internal int PipelineCount => pipelines.Count;
    internal int ResolverOpenCount => resolver.OpenCount;
    internal int ResolverProbeCount => resolver.ProbeCount;

    /// <summary>只查询已有流水线，避免为检查或恢复候选隐式创建执行流水线。</summary>
    internal ILAstPipeline? GetPipeline(LoadedAssembly assembly) => pipelines.GetValueOrDefault(assembly);

    /// <summary>检查视图借用主映像的类型系统，调用方必须先释放视图再释放原会话。</summary>
    internal ILAstSession CreateInspectionView()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var view = new ILAstSession(set);
        foreach (var (assembly, pipeline) in pipelines)
            if (pipeline.ForInspection(assembly) is { } inspection)
                view.pipelines.Add(assembly, inspection);
        return view;
    }

    /// <summary>读取并变换方法体。成功返回 ILSpy 树并不保证目标访问器能翻译所有节点。</summary>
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
                if (!ILSpyImageResolver.Matches(image, assembly))
                    throw new BadImageFormatException("Input image changed during compilation.");
                var names = symbols ? OpenSymbols(assembly) : null;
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

    private ILSpyPortableSymbols? OpenSymbols(LoadedAssembly assembly)
    {
        try
        {
            if (!assembly.PE.TryOpenAssociatedPortablePdb(assembly.Path,
                static path => File.Exists(path) ? File.OpenRead(path) : null, out var provider, out _) || provider == null)
                return null;
            readers.Add(provider);
            return new ILSpyPortableSymbols(provider.GetMetadataReader(), assembly.Path);
        }
        catch (Exception ex) when (ex is BadImageFormatException or IOException or UnauthorizedAccessException)
        {
            // PDB 只影响调试信息。缓存警告使同一映像的后续方法也能报告降级原因。
            symbolWarnings[assembly] = "Portable PDB ignored - " + ex.Message;
            return null;
        }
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
}
