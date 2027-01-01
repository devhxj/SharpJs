using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Reachability;

/// <summary>A method reached from a module root. <see cref="Inst"/> carries the generic arguments of this instantiation; empty for non-generic code.</summary>
public sealed record ReachedMethod(LoadedAssembly Assembly, MethodDefinitionHandle Handle, int Token, string DisplayName, Instantiation Inst, string Reason);

/// <summary>A field reached from a module root, with the type arguments of its declaring type: one row per (field, type-args).</summary>
public sealed record ReachedField(LoadedAssembly Assembly, FieldDefinitionHandle Handle, int Token, string DisplayName, Instantiation Inst);

/// <summary>闭包中的一个类型实例。发射阶段使用 TypeArgs 解码成员，InstantiationKey 只用于区分实例和排序。</summary>
public sealed record ReachedType(LoadedAssembly Assembly, TypeDefinitionHandle Handle, int Token, string DisplayName, string InstantiationKey, ImmutableArray<TypeInfo> TypeArgs = default)
{
    internal string RuntimeTag => TypeFacts.RuntimeTypeTag(Assembly.DefinitionType(Handle) with { GenericArgs = TypeArgs });
}

/// <summary>A member the set could not resolve to IL: an unreferenced assembly, a missing member, or an extern method without a body.</summary>
public sealed record ExternalReference(string Assembly, string Kind, string FullName);

/// <summary>由基础声明接管的调用。自举实现仍按需进入同一份闭包。</summary>
public sealed record BoundReference(string FullSignature, BindingEntry Binding);

/// <summary>可达成员之间的跨模块引用。最终模块依赖由优化后的实际引用决定。</summary>
public sealed record ModuleEdge(string FromModule, string ToModule, string Member);

/// <summary>从导出根展开的成员闭包、跨模块依赖及分析诊断。</summary>
/// <remarks>成员按实例去重，模块边保留各自的来源。发射器还需要隐式调用和分派桥，单独遍历 IL 无法重建这些依赖。</remarks>
public sealed class ReachabilityResult
{
    internal FrameworkBodies FrameworkBodies { get; init; } = new();
    internal IReadOnlyDictionary<string, List<JsonGetter>> JsonGetters { get; init; } = new Dictionary<string, List<JsonGetter>>();
    internal IReadOnlyDictionary<string, StructComparison> StructComparisons { get; init; } = new Dictionary<string, StructComparison>();
    internal IReadOnlyDictionary<string, string[]> DelegateConversions { get; init; } = new Dictionary<string, string[]>();
    internal IReadOnlyDictionary<string, TypeInfo> TypeTests { get; init; } = ImmutableDictionary<string, TypeInfo>.Empty;
    internal IReadOnlyCollection<TypeInfo> ReflectionTypes { get; init; } = [];
    internal ILookup<(LoadedAssembly, MethodDefinitionHandle), string>? DynamicTargets { get; init; }
    internal IReadOnlyCollection<TypeInfo> DynamicArguments { get; init; } = [];
    internal IReadOnlySet<string>? DynamicTypes { get; init; }
    internal ILookup<MethodDispatch.Owner, DynamicDeclaration>? DynamicMembers { get; init; }
    internal ImmutableArray<DispatchBridge> DispatchBridges { get; init; } = [];
    internal IReadOnlySet<string>? StaticInterfaceTypes { get; init; }
    internal IReadOnlySet<string>? IteratorImplementations { get; init; }
    internal IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? UncheckedReceivers { get; init; }
    /// <summary>按程序集和类型名排序的根模块。</summary>
    public required ImmutableArray<ModuleRecord> Modules { get; init; }
    /// <summary>每个方法实例首次到达的原因及其元数据身份。</summary>
    public required ImmutableArray<ReachedMethod> Methods { get; init; }
    /// <summary>按声明类型实参区分的字段。</summary>
    public required ImmutableArray<ReachedField> Fields { get; init; }
    /// <summary>包含仅在签名或类型操作中出现的类型。</summary>
    public required ImmutableArray<ReachedType> Types { get; init; }
    /// <summary>未能在当前程序集集合中取得定义或方法体的引用。</summary>
    public required ImmutableArray<ExternalReference> ExternalReferences { get; init; }
    /// <summary>由绑定接管的签名及对应实现。</summary>
    public required ImmutableArray<BoundReference> BoundReferences { get; init; }
    /// <summary>入口之间的 CIL 引用。包含自举模块在内的实际导入见 CompilationResult.ModuleDependencies。</summary>
    public required ImmutableArray<ModuleEdge> Edges { get; init; }
    /// <summary>传入的诊断在前，随后是按发现顺序追加的分析诊断。</summary>
    public required ImmutableArray<Diagnostic> Diagnostics { get; init; }
    /// <summary>可达块中的用户字符串引用次数，重复引用分别计数。</summary>
    public required int StringLiterals { get; init; }
    /// <summary>成功读取的方法实例的 IL 指令总数。</summary>
    public required int Instructions { get; init; }
    internal bool HasExceptionFilters { get; init; }

    /// <summary>带有类型实参或方法实参的方法实例数。</summary>
    public int InstantiatedMethods => Methods.Count(method => !method.Inst.IsEmpty);
}

/// <summary>指示发射器将接收类上的调用槽转发到实现槽。默认接口体由 DefaultOwner 提供，调用仍使用原接收者。</summary>
internal readonly record struct DispatchBridge(ReceiverLimit Receiver, string Class, string Slot, string Method, int Arity, string? DefaultOwner)
{
    internal DispatchBridge(MethodDispatch.Owner owner, string slot, string method, int arity, string? defaultOwner)
        : this(new(owner.Assembly, owner.Type, true, owner.Inst.TypeArgs), owner.ClassKey, slot, method, arity, defaultOwner) { }

    /// <summary>宿主主动调用的虚槽保留闭合声明。桥接参数和返回值须按该边界签名转换。</summary>
    internal MethodDispatch.Method? HostDeclaration { get; init; }
}

/// <summary>从模块导出展开闭合方法实例，按已分配类型与虚槽补齐运行时可调用的实现。</summary>
internal static partial class ReachabilityAnalyzer
{
    /// <summary>目标定义及其泛型上下文。与分派层互转时必须同时保留类型实参和方法实参。</summary>
    private readonly record struct ResolvedMethod(LoadedAssembly Assembly, MethodDefinitionHandle Handle, Instantiation Inst, TypeDefinitionHandle DeclaringType)
    {
        internal MethodDispatch.Method Declaration => new(new(Assembly, DeclaringType, Inst), Handle);

        internal static ResolvedMethod From(MethodDispatch.Method method) =>
            new(method.Owner.Assembly, method.Handle, method.Owner.Inst, method.Owner.Type);
    }

    /// <summary>待展开的方法实例及其依赖归属模块。普通辅助类继承调用方的归属。</summary>
    private readonly record struct MethodItem(LoadedAssembly Assembly, MethodDefinitionHandle Handle, TypeDefinitionHandle DeclaringType, Instantiation Inst, ModuleRecord Module);

    /// <summary>调用指令和本次闭合实例的约束。普通调用和白名单接管的调用共用接收者来源。</summary>
    private readonly record struct CallSite(ILOpCode OpCode, TypeInfo? Constraint, ReceiverLimit[]? Sources)
    {
        internal ILAstSites.ReceiverOrigin Receiver { get; init; }
        internal int? Offset { get; init; }
    }

    /// <summary>接口和有白名单实现的框架虚方法需要独立转发桥。普通用户类复用原型上的虚槽。</summary>
    private readonly record struct VirtualSlot(MethodDispatch.Method Declaration, string? Bridge, ReceiverLimit? Limit,
        RuntimeOp? Operation);

    /// <summary>一次分析独占的工作队列与索引。所有发现路径都通过同一队列扩张闭包。</summary>
    internal sealed partial class State(AssemblySet set, ModuleCatalog catalog, List<Diagnostic> diagnostics,
        BindingTable bindings, TypeNameFormatter formatter, ILAstSession session)
    {
        private readonly TypeNameFormatter _formatter = formatter;
        private readonly FrameworkBodies _frameworkBodies = new();
        private readonly Queue<MethodItem> _queue = new();
        private readonly Dictionary<(int Assembly, int Token, string Inst), ReachedMethod> _methods = [];
        private readonly Dictionary<string, ReachedField> _fields = [];
        private readonly Dictionary<string, ReachedType> _types = [];
        private readonly Dictionary<string, ExternalReference> _external = [];
        private readonly Dictionary<string, BoundReference> _bound = [];
        private readonly HashSet<ModuleEdge> _edges = [];
        private readonly HashSet<string> _iteratorImplementations = new(StringComparer.Ordinal);
        private readonly HashSet<string> _staticInterfaceTypes = new(StringComparer.Ordinal);
        private readonly HashSet<string> _cctorsQueued = [];
        private int _stringLiterals;
        private int _instructions;
        private bool _hasExceptionFilters;

        private ReachabilityResult? current;

        public ReachabilityResult Analyze()
        {
            if (current != null) return current;
            // 目录已按程序集和类型排序。先登记所有根，再由工作队列展开它们的调用。
            foreach (var module in catalog.Roots)
            {
                var metadata = module.Assembly.Metadata;
                var definition = metadata.GetTypeDefinition(module.TypeHandle);
                MarkTypeInfo(new TypeInfo(module.TypeName, TypeSource.Definition, module.TypeHandle, module.Assembly), metadata);

                foreach (var handle in definition.GetMethods())
                {
                    var method = metadata.GetMethodDefinition(handle);
                    var target = new ResolvedMethod(module.Assembly, handle, Instantiation.Empty, module.TypeHandle);
                    if (ModuleRecord.IsExport(method))
                    {
                        var signature = method.DecodeSignature(_formatter, Instantiation.Empty);
                        CheckShapeSignature(signature.ReturnType);
                        foreach (var parameter in signature.ParameterTypes)
                            CheckShapeSignature(parameter);
                        if (method.GetGenericParameters().Count > 0)
                            diagnostics.Add(new Diagnostic(DiagnosticIds.ExportedGenericMethod, DiagnosticSeverity.Warning, $"{module.Assembly.Name}::{module.TypeName}::{metadata.GetString(method.Name)} 是公开泛型导出，所有调用共享一个擦除类型参数的 JS 函数，方法体须与具体类型无关。"));
                        EnqueueMethod(target, "export", module);
                    }
                    else if (metadata.GetString(method.Name) == ".cctor") EnqueueMethod(target, ".cctor", module);
                }

                foreach (var handle in definition.GetFields())
                {
                    var field = metadata.GetFieldDefinition(handle);
                    if (!field.Attributes.HasFlag(System.Reflection.FieldAttributes.Static)) continue;
                    if (!field.Attributes.HasFlag(System.Reflection.FieldAttributes.Literal))
                        RecordConstructedDefault(field.DecodeSignature(_formatter, Instantiation.Empty), module);
                    if (field.Attributes.HasFlag(System.Reflection.FieldAttributes.Public))
                    {
                        CheckShapeSignature(field.DecodeSignature(_formatter, Instantiation.Empty));
                        MarkField(module.Assembly, handle, Instantiation.Empty, module);
                    }
                }
            }

            return Complete();
        }

        /// <summary>降低后才确定的自举调用也交回原队列。已访问的方法、分派和初始化器保留原有身份。</summary>
        internal bool Include(IEnumerable<SelfHostedBinding> requests, IEnumerable<Emit.StructProjection.Layout> layouts,
            IEnumerable<TypeInfo> vectors)
        {
            var count = (_methods.Count, _types.Count, _testedTypes.Count);
            // AdoptArray 对已登记数组执行 castclass。嵌套字段、回调和普通入口的最终转换共用这套类型关系。
            foreach (var vector in vectors)
                _testedTypes.TryAdd(TypeFacts.RuntimeTypeTag(vector), vector);
            // 结构体只用于透传时没有显式 newobj。生成的边界转换仍需要完整字段布局。
            foreach (var layout in layouts)
                RecordType(layout.Assembly, layout.Definition, layout.Type.Args);
            foreach (var source in requests)
            {
                var assembly = source.Assembly;
                var owner = assembly.Metadata.GetMethodDefinition(source.Handle).GetDeclaringType();
                var module = catalog.ByType[(set.IndexOf(assembly), MetadataTokens.GetToken(owner))];
                EnqueueMethod(new(assembly, source.Handle, Instantiation.Empty, owner), "import", module);
            }
            if ((_methods.Count, _types.Count, _testedTypes.Count) == count) return false;
            Complete();
            return true;
        }

        private ReachabilityResult Complete()
        {
            // 动态调用的名称可能先于接收类型出现。每轮清空队列后重新匹配，直到没有新方法入队。
            while (_queue.Count > 0)
            {
                while (_queue.TryDequeue(out var item)) Process(item);
                if (_dynamicRequests.Count == 0) break;
                DiscoverDynamicMembers();
            }
            // 默认零值也需要嵌套的框架值类型声明。字段类型可能从未在可达指令中单独出现，
            // 如读取整个 Vector128<byte> 时的两个 Vector64<byte>。登记布局不应触发业务构造器。
            foreach (var layout in _frameworkBodies.Layouts)
                RecordType(layout.Assembly, layout.Type, layout.Inst.TypeArgs);
            PropagateUncheckedReceivers();
            VerifyTaskResults();
            session.MemberNames.DeclareInstances(_methods.Values
                .Where(m => !m.Inst.MethodArgs.IsDefaultOrEmpty)
                .Select(m => new MethodDispatch.Method(new(m.Assembly,
                    m.Assembly.Metadata.GetMethodDefinition(m.Handle).GetDeclaringType(), m.Inst), m.Handle))
                .Concat(_virtualSlots.Select(s => s.Declaration)));
            return current = Snapshot();
        }

        private ReachabilityResult Snapshot() => new()
        {
            FrameworkBodies = _frameworkBodies,
            DispatchBridges = [.. ResolveBridges().Distinct().OrderBy(b => b.Class, StringComparer.Ordinal)
                .ThenBy(b => b.Slot, StringComparer.Ordinal)],
            StaticInterfaceTypes = _staticInterfaceTypes.Count == 0 ? null : _staticInterfaceTypes,
            DynamicTargets = _registrations.Count == 0 ? null : _registrations.ToLookup(r => (r.Assembly, r.Method), r => r.Type),
            DynamicArguments = _dynamicArguments,
            DynamicTypes = _dynamicTypes.Count == 0 ? null : _dynamicTypes,
            DynamicMembers = _dynamicMembers.Count == 0 ? null : _dynamicMembers.ToLookup(
                entry => entry.Owner, entry => entry.Declaration),
            JsonGetters = _jsonGetters,
            StructComparisons = _structComparisons,
            DelegateConversions = DelegateConversions(),
            TypeTests = _testedTypes, ReflectionTypes = _reflectionTypes,
            UncheckedReceivers = _uncheckedReceivers,
            IteratorImplementations = _iteratorImplementations.Count == 0 ? null : _iteratorImplementations,
            Modules = [.. catalog.Roots],
            Methods = [.. _methods.Values.OrderBy(method => method.Assembly.Name, StringComparer.Ordinal).ThenBy(method => method.DisplayName, StringComparer.Ordinal).ThenBy(method => method.Inst.Key, StringComparer.Ordinal)],
            Fields = [.. _fields.Values.OrderBy(field => field.Assembly.Name, StringComparer.Ordinal).ThenBy(field => field.DisplayName, StringComparer.Ordinal).ThenBy(field => field.Inst.Key, StringComparer.Ordinal)],
            Types = [.. _types.Values.OrderBy(type => type.Assembly.Name, StringComparer.Ordinal).ThenBy(type => type.DisplayName, StringComparer.Ordinal).ThenBy(type => type.InstantiationKey, StringComparer.Ordinal)],
            ExternalReferences = [.. _external.Values.OrderBy(reference => reference.Assembly, StringComparer.Ordinal).ThenBy(reference => reference.Kind, StringComparer.Ordinal).ThenBy(reference => reference.FullName, StringComparer.Ordinal)],
            BoundReferences = [.. _bound.Values.OrderBy(reference => reference.FullSignature, StringComparer.Ordinal)],
            Edges = [.. _edges.OrderBy(edge => edge.FromModule, StringComparer.Ordinal).ThenBy(edge => edge.ToModule, StringComparer.Ordinal).ThenBy(edge => edge.Member, StringComparer.Ordinal)],
            Diagnostics = [.. diagnostics],
            StringLiterals = _stringLiterals,
            Instructions = _instructions,
            HasExceptionFilters = _hasExceptionFilters,
        };
    }
}
