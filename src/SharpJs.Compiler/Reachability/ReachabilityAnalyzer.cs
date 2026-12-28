using System.Collections.Immutable;
using System.Reflection.Metadata;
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
public sealed record ReachedType(LoadedAssembly Assembly, TypeDefinitionHandle Handle, int Token, string DisplayName, string InstantiationKey, ImmutableArray<TypeInfo> TypeArgs = default);

/// <summary>A member the set could not resolve to IL: an unreferenced assembly, a missing member, or an extern method without a body.</summary>
public sealed record ExternalReference(string Assembly, string Kind, string FullName);

/// <summary>A call intercepted by the binding table (GOAL §5.3, §8): IL traversal stops here.</summary>
public sealed record BoundReference(string FullSignature, BindingEntry Binding);

/// <summary>A cross-module reference; together the edges must be isomorphic to the emitted import graph (GOAL §7.1, §10.4).</summary>
public sealed record ModuleEdge(string FromModule, string ToModule, string Member);

/// <summary>从导出根展开的成员闭包、跨模块依赖及分析诊断。</summary>
/// <remarks>成员按实例去重，模块边保留各自的来源。发射器还需要隐式调用和分派桥，单独遍历 IL 无法重建这些依赖。</remarks>
public sealed class ReachabilityResult
{
    internal FrameworkBodies FrameworkBodies { get; init; } = new();
    internal IReadOnlyDictionary<string, List<JsonGetter>> JsonGetters { get; init; } = new Dictionary<string, List<JsonGetter>>();
    internal IReadOnlySet<string> FieldEquality { get; init; } = new HashSet<string>();
    internal IReadOnlyDictionary<string, string[]> DelegateConversions { get; init; } = new Dictionary<string, string[]>();
    internal ILookup<(LoadedAssembly, MethodDefinitionHandle), string>? DynamicTargets { get; init; }
    internal IReadOnlySet<string>? DynamicTypes { get; init; }
    internal ImmutableArray<DispatchBridge> DispatchBridges { get; init; } = [];
    internal IReadOnlySet<string>? StaticInterfaceTypes { get; init; }
    internal IReadOnlySet<string>? IteratorImplementations { get; init; }
    internal IReadOnlySet<(LoadedAssembly, MethodDefinitionHandle)>? UncheckedReceivers { get; init; }
    /// <summary>按调用方输入顺序保留的根模块。</summary>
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
    /// <summary>用于核对发射器 import 图的跨模块引用。</summary>
    public required ImmutableArray<ModuleEdge> Edges { get; init; }
    /// <summary>传入的诊断在前，随后是按发现顺序追加的分析诊断。</summary>
    public required ImmutableArray<Diagnostic> Diagnostics { get; init; }
    /// <summary>扫描到的用户字符串 token 次数，重复引用分别计数。</summary>
    public required int StringLiterals { get; init; }
    /// <summary>成功读取的方法实例的 IL 指令总数。</summary>
    public required int Instructions { get; init; }
    internal bool HasExceptionFilters { get; init; }

    /// <summary>带有类型实参或方法实参的方法实例数。</summary>
    public int InstantiatedMethods => Methods.Count(method => !method.Inst.IsEmpty);
}

/// <summary>指示发射器将接收类上的调用槽转发到实现槽。默认接口体由 DefaultOwner 提供，调用仍使用原接收者。</summary>
internal readonly record struct DispatchBridge(string Class, string Slot, string Method, int Arity, string? DefaultOwner);

/// <summary>
/// Pipeline stage [3] (GOAL §5.3, D7): closed-world reachability from the modules' export surfaces.
/// Generic instantiations are enumerated per (method, type-args, method-args); binding-table hits stop IL traversal;
/// remaining unresolved references become <see cref="ExternalReference"/> rows for diagnostics (GOAL §8). Output order is deterministic.
/// </summary>
public static partial class ReachabilityAnalyzer
{
    /// <summary>从模块导出、静态构造器和公开静态字段开始，展开绑定截断后的可达闭包。</summary>
    /// <remarks>启用 <paramref name="enableRta"/> 后，已分配类型与虚槽共同决定还需保留的实现。</remarks>
    public static ReachabilityResult Analyze(AssemblySet set, IReadOnlyList<ModuleRecord> modules, IEnumerable<Diagnostic>? priorDiagnostics = null, BindingTable? bindings = null, bool enableRta = false)
    {
        using var session = new ILAstSession(set);
        return AnalyzeInScope(set, modules, priorDiagnostics, bindings, enableRta, session);
    }

    /// <summary>完整编译时沿用绑定与翻译的执行会话。独立扫描只读取变换前的树。</summary>
    internal static ReachabilityResult AnalyzeInScope(AssemblySet set, IReadOnlyList<ModuleRecord> modules,
        IEnumerable<Diagnostic>? priorDiagnostics, BindingTable? bindings, bool enableRta, ILAstSession session)
    {
        var state = new State(set, modules, [.. priorDiagnostics ?? []], bindings, enableRta, session);
        state.Run();
        return state.BuildResult();
    }

    /// <summary>目标定义及其泛型上下文。与分派层互转时必须同时保留类型实参和方法实参。</summary>
    private readonly record struct ResolvedMethod(LoadedAssembly Assembly, MethodDefinitionHandle Handle, Instantiation Inst, TypeDefinitionHandle DeclaringType)
    {
        internal MethodDispatch.Method Declaration => new(new(Assembly, DeclaringType, Inst), Handle);

        internal static ResolvedMethod From(MethodDispatch.Method method) =>
            new(method.Owner.Assembly, method.Handle, method.Owner.Inst, method.Owner.Type);
    }

    /// <summary>待扫描的方法实例及其依赖归属模块。普通辅助类继承调用方的归属。</summary>
    private readonly record struct MethodItem(LoadedAssembly Assembly, MethodDefinitionHandle Handle, TypeDefinitionHandle DeclaringType, Instantiation Inst, ModuleRecord Module);

    /// <summary>接口和有白名单实现的框架虚方法需要独立转发桥。普通用户类复用原型上的虚槽。</summary>
    private readonly record struct VirtualSlot(MethodDispatch.Method Declaration, string? Bridge);

    /// <summary>一次分析独占的工作队列与索引。所有发现路径都通过同一队列扩张闭包。</summary>
    private sealed partial class State(AssemblySet set, IReadOnlyList<ModuleRecord> modules, List<Diagnostic> diagnostics,
        BindingTable? bindings, bool enableRta, ILAstSession session)
    {
        private readonly TypeNameFormatter _formatter = new(set);
        private readonly FrameworkBodies _frameworkBodies = new();
        private readonly Dictionary<(int Assembly, int Type), ModuleRecord> _moduleByType = [];
        private readonly Queue<MethodItem> _queue = new();
        private readonly Dictionary<(int Assembly, int Token, string Inst), ReachedMethod> _methods = [];
        private readonly Dictionary<string, ReachedField> _fields = [];
        private readonly Dictionary<string, ReachedType> _types = [];
        private readonly Dictionary<string, ExternalReference> _external = [];
        private readonly Dictionary<string, BoundReference> _bound = [];
        private readonly HashSet<ModuleEdge> _edges = [];
        private readonly HashSet<string> _iteratorImplementations = new(StringComparer.Ordinal);
        private readonly HashSet<string> _staticInterfaceTypes = new(StringComparer.Ordinal);
        private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle)> _uncheckedReceivers = [];
        private readonly HashSet<string> _cctorsQueued = [];
        private int _stringLiterals;
        private int _instructions;
        private bool _hasExceptionFilters;

        public void Run()
        {
            foreach (var module in modules.OrderBy(module => module.Assembly.Name, StringComparer.Ordinal).ThenBy(module => module.TypeName, StringComparer.Ordinal))
            {
                _moduleByType[(set.IndexOf(module.Assembly), module.TypeToken)] = module;
                var metadata = module.Assembly.Metadata;
                var definition = metadata.GetTypeDefinition(module.TypeHandle);
                MarkTypeInfo(new TypeInfo(module.TypeName, TypeSource.Definition, module.TypeHandle, module.Assembly), metadata);

                foreach (var handle in definition.GetMethods())
                {
                    var method = metadata.GetMethodDefinition(handle);
                    var target = new ResolvedMethod(module.Assembly, handle, Instantiation.Empty, module.TypeHandle);
                    if (ModuleRecord.IsExport(method))
                    {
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
                        RecordDefaultFactory(field.DecodeSignature(_formatter, Instantiation.Empty), module);
                    if (field.Attributes.HasFlag(System.Reflection.FieldAttributes.Public))
                        MarkField(module.Assembly, handle, Instantiation.Empty, module);
                }
            }

            // 动态调用的名称可能先于接收类型出现。每轮清空队列后重新匹配，直到没有新方法入队。
            while (_queue.Count > 0)
            {
                while (_queue.TryDequeue(out var item)) Process(item);
                if (_dynamicSites.Count == 0 && _dynamicNames.Count == 0 && _dynamicTypes.Count == 0) break;
                DiscoverDynamicMembers();
            }
        }

        public ReachabilityResult BuildResult() => new()
        {
            FrameworkBodies = _frameworkBodies,
            DispatchBridges = [.. _bridges.OrderBy(b => b.Class, StringComparer.Ordinal).ThenBy(b => b.Slot, StringComparer.Ordinal)],
            StaticInterfaceTypes = _staticInterfaceTypes.Count == 0 ? null : _staticInterfaceTypes,
            DynamicTargets = _registrations.Count == 0 ? null : _registrations.ToLookup(r => (r.Assembly, r.Method), r => r.Type),
            DynamicTypes = _dynamicTypes.Count == 0 ? null : _dynamicTypes,
            JsonGetters = _jsonGetters,
            FieldEquality = _fieldEquality,
            DelegateConversions = DelegateConversions(),
            UncheckedReceivers = enableRta ? _uncheckedReceivers : null,
            IteratorImplementations = _iteratorImplementations.Count == 0 ? null : _iteratorImplementations,
            Modules = [.. modules],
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
