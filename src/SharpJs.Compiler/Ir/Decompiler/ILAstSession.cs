using System.Reflection.Metadata;
using ICSharpCode.Decompiler.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Il;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>持有一次编译所需的映像、符号和分模块流水线。每个工作线程使用独立会话。</summary>
/// <remarks>会话借用程序集集合持有的 PE，独立管理附属模块和 PDB。流水线及其检查视图必须在这些读取器释放前用完。</remarks>
internal sealed class ILAstSession : IDisposable
{
    private readonly AssemblySet set;
    private readonly ILSpyImageResolver resolver;
    private readonly bool symbols;
    private readonly bool execution;
    private readonly BindingTable? bindings;
    private readonly PrivateFieldFacts? privateFields;
    private readonly Dictionary<LoadedAssembly, ILAstPipeline> pipelines = [];
    private readonly Dictionary<(LoadedAssembly, TypeDefinitionHandle, Instantiation), MemberContext> contexts = [];
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), MethodInput> pending = [];
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle, Instantiation), MethodInput> closedInputs = [];
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), (IlMethodBody Body, ILAstSites Sites)> genericSites = [];
    private readonly Dictionary<LoadedAssembly, string> symbolWarnings = [];
    private readonly List<MetadataReaderProvider> readers = [];
    private ILAstSession? inspection;
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), RecoveredStateMachine?> stateMachines = [];
    private bool disposed;

    public ILAstSession(AssemblySet set, bool symbols = false, bool execution = false, BindingTable? bindings = null)
    {
        this.set = set;
        this.bindings = bindings;
        if (bindings != null) privateFields = new(this, set, bindings);
        Shapes = new ShapeProjection(this, set);
        MemberNames = new Emit.TypeMemberNames(set);
        Structs = new Emit.StructProjection(set, MemberNames);
        resolver = new ILSpyImageResolver(set);
        this.symbols = symbols;
        this.execution = execution;
    }

    /// <summary>已创建流水线的映像数。引用模块可以共享主模块的类型系统。</summary>
    internal int PipelineCount => pipelines.Count;
    internal ShapeProjection Shapes { get; }
    internal Emit.TypeMemberNames MemberNames { get; }

    /// <summary>合成取址和原始 CIL 访问共用字段名分配及闭合存储布局。</summary>
    internal BinaryStorage? Storage(TypeInfo type) => bindings == null ? null :
        BinaryStorage.Describe(set, type.Owner ?? set.Main, new TypeNameFormatter(set), MemberNames, bindings, type);

    internal Emit.StructProjection Structs { get; }
    internal int ResolverOpenCount => resolver.OpenCount;
    internal int ResolverProbeCount => resolver.ProbeCount;

    /// <summary>只查询已有流水线，避免为检查或恢复候选隐式创建执行流水线。</summary>
    internal ILAstPipeline? GetPipeline(LoadedAssembly assembly) => pipelines.GetValueOrDefault(assembly);

    /// <summary>在相同的元数据作用域内复用解码结果。泛型实参保留原始映像身份，不以显示名合并。</summary>
    internal MemberContext Members(LoadedAssembly assembly, TypeDefinitionHandle caller, Instantiation inst,
        TypeNameFormatter formatter)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var key = (assembly, caller, inst);
        if (!contexts.TryGetValue(key, out var members))
            contexts.Add(key, members = new MemberContext(assembly, caller, inst, formatter));
        return members;
    }

    /// <summary>站点属于方法定义。绑定时每个实例独占变换后的树。</summary>
    internal sealed record MethodInput(IlMethodBody Body, ILAstSites Sites, ILAstMethodResult Tree)
    {
        internal DispatchReceiver ReceiverAt(int end, MemberContext members) => Sites.ReceiverAt(end, Body, members);
    }

    /// <summary>依赖发现只读借用同一方法的站点和树，包括从树上恢复的动态调用。</summary>
    internal MethodInput BorrowInput(LoadedAssembly assembly, MethodDefinitionHandle method)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var key = (assembly, method);
        if (pending.TryGetValue(key, out var cached)) return cached;
        var input = ReadInput(assembly, method);
        pending.Add(key, input);
        return input;
    }

    /// <summary>闭合类型判断可能改变原始可达块。对应实例不能复用开放定义的指令范围。</summary>
    internal MethodInput BorrowInput(LoadedAssembly assembly, MethodDefinitionHandle method, Instantiation inst)
    {
        var input = BorrowInput(assembly, method);
        if (inst.IsEmpty || !input.Sites.RequiresClosedInput || input.Sites.Blocks.Count < 2) return input;
        var key = (assembly, method, inst);
        if (!closedInputs.TryGetValue(key, out var closed))
            closedInputs.Add(key, closed = ReadInput(assembly, method, inst));
        return closed;
    }

    /// <summary>首个绑定者取走分析阶段的树。同一定义的其他闭合实例只重建可变树，复用变换前记录的站点。</summary>
    internal MethodInput TakeInput(LoadedAssembly assembly, MethodDefinitionHandle method, Instantiation inst)
    {
        if (!inst.IsEmpty && closedInputs.Remove((assembly, method, inst), out var closed)) return closed;
        var key = (assembly, method);
        if (!inst.IsEmpty && genericSites.TryGetValue(key, out var shared))
            return new(shared.Body, shared.Sites, Read(assembly, method));

        var input = pending.Remove(key, out var cached) ? cached : ReadInput(assembly, method);
        // ILSpy 读取定义时尚未代入闭合实参。只保留已完成原始读取的站点，不缓存绑定栈和节点。
        if (!inst.IsEmpty && !input.Tree.CompletedStages.IsEmpty)
            genericSites.Add(key, (input.Body, input.Sites));
        return input;
    }

    private MethodInput ReadInput(LoadedAssembly assembly, MethodDefinitionHandle method, Instantiation? inst = null)
    {
        var sites = new ILAstSites(set, bindings);
        var tree = Read(assembly, method, sites: sites, instance: inst);
        // 读取失败时没有可靠的部分范围。原始解码仍可提供精确的坏令牌或截断位置。
        var body = new IlMethodBody(assembly, method, tree.CompletedStages.IsEmpty ? null : sites.Blocks);
        return new MethodInput(body, sites, tree);
    }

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

    internal ILAstSession Inspect() => inspection ??= CreateInspectionView();

    /// <summary>依赖分析和翻译共用同一次状态机恢复。入口与 MoveNext 属于两个独立的 IL 偏移空间。</summary>
    internal RecoveredStateMachine? RecoverStateMachine(LoadedAssembly assembly, MethodDefinitionHandle entry, StateMachineDeclaration machine)
    {
        var key = (assembly, entry);
        if (!stateMachines.TryGetValue(key, out var iterator))
            stateMachines[key] = iterator = RecoveredStateMachine.Read(this, assembly, entry, machine);
        return iterator;
    }

    /// <summary>读取并变换方法体。成功返回 ILSpy 树并不保证目标访问器能翻译所有节点。</summary>
    public ILAstMethodResult Read(LoadedAssembly assembly, MethodDefinitionHandle method, bool raw = false,
        CancellationToken cancellationToken = default, bool conservative = false, ILAstSites? sites = null,
        bool recoverStateMachine = false, Instantiation? instance = null)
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
                // ILSpy 在类型系统的主模块内查找状态机及其 MoveNext。普通引用即使完整解析
                // 了所有依赖，也可能只读到迭代器入口包装器。首次打开时确定归属，保证原方法、
                // 移入的清理方法和恢复后的成员共用同一套类型身份。
                if (execution && pipelines.Count != 0 && !StateMachineDeclaration.HasCandidates(assembly))
                    foreach (var existing in pipelines.Values)
                        if ((pipeline = existing.ForReference(image, names, resolver)) != null) break;
                pipeline ??= new ILAstPipeline(image, resolver, names, execution);
                pipelines.Add(assembly, pipeline);
            }
            catch (Exception ex) when (ex is BadImageFormatException or IOException or UnauthorizedAccessException or ResolutionException)
            {
                return new(method, null, [], [], new ILAstFailure("Metadata", null, ex.Message));
            }
        }
        var result = pipeline.Read(method, raw, cancellationToken, conservative, sites, recoverStateMachine,
            bindings == null && instance is not { IsEmpty: false } ? null :
                new ClosedTypeBranches(new ILSpySignature(set, instance ?? Instantiation.Empty), assembly, bindings, privateFields));
        return symbolWarnings.TryGetValue(assembly, out var warning)
            ? result with { Warnings = result.Warnings.Insert(0, warning) }
            : result;
    }

    private ILSpyPortableSymbols? OpenSymbols(LoadedAssembly assembly)
    {
        try
        {
            if (assembly.OpenPortablePdb() is not { } provider)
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

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        inspection?.Dispose();
        stateMachines.Clear();
        pending.Clear();
        genericSites.Clear();
        closedInputs.Clear();
        contexts.Clear();
        pipelines.Clear();
        symbolWarnings.Clear();
        foreach (var reader in readers) reader.Dispose();
        readers.Clear();
        resolver.Dispose();
    }
}
