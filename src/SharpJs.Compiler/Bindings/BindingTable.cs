using System.Reflection.Metadata;

namespace SharpJs.Compiler.Bindings;

/// <summary>
/// 按完整签名索引基础实现、必要适配和显式禁项。调用方结合元数据范围核实命中。
/// </summary>
public sealed class BindingTable
{
    /// <summary>加载时核实的声明映像。是否提供 Import、声明是否被选用都不改变其身份。</summary>
    internal IReadOnlyDictionary<Metadata.LoadedAssembly, LinkedProducer> Sources { get; init; } =
        System.Collections.Immutable.ImmutableDictionary<Metadata.LoadedAssembly, LinkedProducer>.Empty;
    internal bool IsProducer(Metadata.LoadedAssembly assembly) => Sources.ContainsKey(assembly);

    /// <summary>内部协议由已核实的自举映像直接声明。应用中的同名接口和转发声明不获得宿主能力。</summary>
    internal bool ImplementsBuiltIn<T>(Metadata.LoadedAssembly image, TypeDefinitionHandle type) =>
        Sources.TryGetValue(image, out var source) && source.IsBuiltIn &&
        image.TryFindType(typeof(T).FullName!, out var marker) &&
        image.Metadata.GetTypeDefinition(type).GetInterfaceImplementations().Any(
            h => image.Metadata.GetInterfaceImplementation(h).Interface == marker);

    /// <summary>无成员签名的 CIL 操作与需要调用点语义的协议共用自举导出。</summary>
    internal IReadOnlyDictionary<RuntimeOp, SelfHostedBinding> Operations { get; init; } =
        System.Collections.Immutable.ImmutableDictionary<RuntimeOp, SelfHostedBinding>.Empty;
    internal IReadOnlyDictionary<RuntimeOp, (InlineTemplate Template, int Arity)> InlineOperations { get; init; } =
        System.Collections.Immutable.ImmutableDictionary<RuntimeOp, (InlineTemplate, int)>.Empty;
    internal bool HasFieldBindings { get; }
    private readonly Dictionary<string, BindingEntry> _entries;
    private readonly Dictionary<string, string> _defaultValues = new(StringComparer.Ordinal);
    private readonly SignatureIndex<BindingEntry> _index;
    private readonly HashSet<string> _boundCtorTypes;
    private readonly HashSet<string> _explicitCtorTypes = new(StringComparer.Ordinal);
    private readonly HashSet<string> _exceptionBases = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<SelfHostedBinding>> _factoryResults = new(StringComparer.Ordinal);
    private readonly Dictionary<string, BindingTable> _scoped = new(StringComparer.OrdinalIgnoreCase);

    internal BindingTable(IEnumerable<BindingEntry> entries)
        : this(entries, partition: true) { }

    private BindingTable(IEnumerable<BindingEntry> entries, bool partition)
    {
        // 最后声明的项覆盖同签名的旧项。泛型匹配、构造器和默认值必须
        // 一起看到最终决定，否则被拒绝的开放签名仍可通过闭合调用命中旧实现。
        _entries = new Dictionary<string, BindingEntry>(entries.TryGetNonEnumeratedCount(out var size) ? size : 0,
            StringComparer.Ordinal);
        Dictionary<string, List<BindingEntry>> scoped = new(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in entries)
        {
            if (partition && entry.TargetAssembly is { } target)
            {
                if (!scoped.TryGetValue(target, out var rows)) scoped.Add(target, rows = []);
                rows.Add(entry);
                continue;
            }
            // 默认值只索引目标签名。保留被禁用工厂的签名，否则隐式初始化会静默退回 JS 零值。
            if (entry.DefaultValueFor is { Length: > 0 } type)
                _defaultValues[type] = entry.FullSignature;
            // 声明顺序不能解除禁用，同一重载的所有索引都必须保留 Reject。
            if (entry.Kind == BindingKind.Reject ||
                !_entries.TryGetValue(entry.FullSignature, out var prior) || prior.Kind != BindingKind.Reject)
                _entries[entry.FullSignature] = entry;
        }
        foreach (var (target, rows) in scoped)
        {
            var members = new BindingTable(rows, partition: false);
            _scoped.Add(target, members);
            HasFieldBindings |= members.HasFieldBindings;
        }
        _index = new(_entries, static e => e.FullSignature, static e => e.Kind == BindingKind.Reject);
        _boundCtorTypes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in _entries.Values)
        {
            if (entry is { Status: BindingStatus.Bound, ExceptionConstructor: { } constructor })
                _exceptionBases.Add(constructor.Types[0]);
            if (FieldBindings.FromSignature(entry.FullSignature) != null) HasFieldBindings = true;

            if (entry.Status != BindingStatus.Bound ||
                SignatureIndex<BindingEntry>.Declaration(entry.FullSignature) is not { } template) continue;
            if (template.MethodName == ".ctor")
            {
                _boundCtorTypes.Add(template.DeclaringType.DefinitionName);
                if (entry.Scope == BindingScope.Explicit) _explicitCtorTypes.Add(template.DeclaringType.DefinitionName);
            }
            if (entry is { ExtraArguments.Payload: ImportPayload.ResultType, ResultDefinition: null,
                SelfHosted: { IsBuiltIn: true } factory })
            {
                var definition = (template.MethodName == ".ctor" ? template.DeclaringType : template.ReturnType).DefinitionName;
                if (!_factoryResults.TryGetValue(definition, out var list)) _factoryResults.Add(definition, list = []);
                if (!list.Contains(factory)) list.Add(factory);
            }
        }
    }

    /// <summary>构造器和普通工厂保留声明的结果类型身份，接口实现却可能来自自举工厂返回的托管类。
    /// 这里只给出可能的实现上界，是否分配及是否实现目标接口仍由可达性分析确认。</summary>
    internal IEnumerable<Metadata.TypeInfo> FactoryResults(Metadata.LoadedAssembly image, TypeDefinitionHandle type,
        Metadata.TypeNameFormatter formatter)
    {
        if (!Metadata.FrameworkAssembly.IsFramework(image)) yield break;
        var name = image.TypeName(type);
        foreach (var table in new[] { this, _scoped.GetValueOrDefault(image.Name) })
        {
            if (table == null || !table._factoryResults.TryGetValue(name, out var factories)) continue;
            foreach (var factory in factories)
            {
                var method = factory.Assembly.Metadata.GetMethodDefinition(factory.Handle);
                var result = method.DecodeSignature(formatter, Metadata.Instantiation.Empty).ReturnType;
                if (result.Owner == factory.Assembly && result.Source == Metadata.TypeSource.Definition)
                    yield return result;
            }
        }
    }

    /// <summary>隐式初始化按实际签名复用普通调用的范围及禁项裁决。禁项也是命中，须在验证时报告。</summary>
    internal bool TryGetDefaultValue(Metadata.AssemblySet set, Metadata.TypeInfo type, out BindingEntry entry)
    {
        var local = Scoped(set, type);
        var signature = local?._defaultValues.GetValueOrDefault(type.Display) ?? _defaultValues.GetValueOrDefault(type.Display);
        entry = null!;
        if (!type.Args.IsEmpty && signature == null &&
            (local?._defaultValues.ContainsKey(type.DefinitionName) == true || _defaultValues.ContainsKey(type.DefinitionName)))
        {
            // 使用闭合构造器签名重查，显式禁项也能约束未写出 newobj 的隐式初始化。
            var header = new SignatureHeader(SignatureKind.Method, SignatureCallingConvention.Default, SignatureAttributes.Instance);
            var ctor = new MethodSignature<Metadata.TypeInfo>(header, Metadata.TypeInfo.Void, type.Args.Length, 0, type.Args);
            var name = Metadata.Naming.TypeWithArgs(type.DefinitionName, type.Args);
            var closed = Metadata.Naming.MethodSignatureText(ctor, name + "::.ctor");
            return TryGet(set, type, closed, out entry) &&
                (entry.Status == BindingStatus.Refused || entry.DefaultValueFor == type.DefinitionName);
        }
        return signature != null && TryGet(set, type, signature, out entry) &&
            (entry.Status == BindingStatus.Refused || entry.DefaultValueFor == type.Display);
    }

    private BindingTable? Scoped(Metadata.AssemblySet set, Metadata.TypeInfo owner) =>
        _scoped.Count != 0 && WhiteListLookup.Scope(set, owner).TargetAssembly is { } name ? _scoped.GetValueOrDefault(name) : null;

    /// <summary>宿主实现由原生声明决定。该入口只检查适用于该声明的显式限制。</summary>
    internal BindingEntry? Restriction(Metadata.AssemblySet set, Metadata.RawCall call) =>
        TryGet(set, call.Parent, call.FullSignature, out var entry) && entry.Status == BindingStatus.Refused ? entry : null;

    /// <summary>用实际声明映像选择注册范围。任一适用的显式禁项均优先于实现，包括更具体的实现。</summary>
    internal bool TryGet(Metadata.AssemblySet set, Metadata.TypeInfo owner, string signature, out BindingEntry entry)
    {
        var scoped = Scoped(set, owner);
        BindingEntry? specific = null;
        if (scoped != null && scoped.TryGet(signature, out var local) && WhiteListLookup.Applies(set, owner, local)) specific = local;
        if (TryGet(signature, out entry!) && WhiteListLookup.Applies(set, owner, entry))
        {
            if (entry.Status != BindingStatus.Refused && specific != null) entry = specific;
            return true;
        }
        entry = specific!;
        return entry != null;
    }

    /// <summary>仅已登记的核心库异常构造器允许在用户类上初始化 JS Error。类发射与基构造调用共用此判断。</summary>
    internal bool IsExceptionBase(Metadata.TypeInfo type) =>
        _exceptionBases.Contains(type.DefinitionName) && Metadata.FrameworkAssembly.IsCoreScope(type);

    // GetEnumerator 的返回值由集合协议创建。可达性和验证必须共享这个事实，
    // 否则会在自举游标上编译读取 CLR _version、_list 等字段的 MoveNext 实现。
    private static readonly Lazy<HashSet<string>> CollectionCursors = new(() =>
        WhiteList.Bcl.CollectionCursors().ToHashSet(StringComparer.Ordinal));

    internal static bool IsCollectionCursor(string definition) => CollectionCursors.Value.Contains(definition);

    /// <summary>只有具体游标的字段由自举协议持有。接口仍须登记虚槽，允许托管实现和自举游标在同一站点分派。</summary>
    internal bool IsRuntimeInterceptedType(Metadata.LoadedAssembly assembly, TypeDefinitionHandle handle)
    {
        var name = assembly.TypeName(handle);
        bool framework = Metadata.FrameworkAssembly.IsFramework(assembly);
        return IsRuntimeInterceptedType(name, framework, assembly.Name) ||
            framework && IsCollectionCursor(name) && !Metadata.TypeFacts.IsInterfaceDefinition(assembly, handle);
    }

    /// <summary>判断类型是否已由运行时投影、绑定构造器或显式类型声明接管。</summary>
    public bool IsRuntimeInterceptedType(string fullTypeName)
        => IsRuntimeInterceptedType(fullTypeName, framework: true);

    /// <summary>只判断内部声明接管的类型。JS 原生类型另由实际 Web 声明确定。</summary>
    internal bool IsRuntimeInterceptedType(string fullTypeName, bool framework, string? assembly = null)
    {
        var baseName = fullTypeName.Contains('<') && SignatureTemplate.TypeNode.TryParse(fullTypeName, out var type)
            ? type.DefinitionName : fullTypeName;
        return new SignatureScope(assembly, framework).TargetAssembly is { } name && _scoped.TryGetValue(name, out var scoped) &&
                   scoped._boundCtorTypes.Contains(baseName) ||
               framework && WhiteList.Bcl.Types.ContainsKey(baseName) ||
               (framework ? _boundCtorTypes : _explicitCtorTypes).Contains(baseName);
    }

    /// <summary>无内部声明时的空表。正常编译使用白名单生成的索引。</summary>
    public static BindingTable Default { get; } = new([]);

    internal static bool IsRuntimeProjection(Metadata.AssemblySet set, Metadata.TypeInfo type) =>
        WhiteList.Bcl.Types.ContainsKey(type.DefinitionName) && Metadata.FrameworkAssembly.IsFramework(set, type);

    /// <summary>从受信框架声明取得实际 JS 存储。实例模板和类型声明必须使用同一个载体，用户同名类型不参与。</summary>
    internal static ValueCarrier? Carrier(Metadata.AssemblySet set, Metadata.TypeInfo type) =>
        WhiteList.Bcl.Carriers.TryGetValue(type.DefinitionName, out var carrier) && Metadata.FrameworkAssembly.IsFramework(set, type)
            ? carrier : null;

    /// <summary>精确签名优先。开放模板依次按具体匹配数降序、变量数升序、签名字典序选择。</summary>
    /// <remarks>显式拒绝也是命中，调用方需检查 <see cref="BindingEntry.Status"/>。</remarks>
    public bool TryGet(string fullSignature, out BindingEntry entry)
    {
        entry = _index.Find(fullSignature)!;
        return entry != null;
    }

    public IEnumerable<BindingEntry> Entries => _scoped.Count == 0 ? _entries.Values :
        _entries.Values.Concat(_scoped.Values.SelectMany(static table => table.Entries));
}
