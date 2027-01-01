using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>按当前编译的实际绑定行记录已验证的语义，供 ILAst 变换使用。</summary>
/// <remarks>
/// 先核对程序集和方法句柄，再把证明附到当前绑定行。消费者按行身份匹配，
/// 否则不同映像中同签名的实现可能错误地复用证明并消去一次调用。
/// </remarks>
internal sealed class BindingFacts(RuntimeCallFacts? runtime = null, AssemblySet? assemblies = null)
{
    internal RuntimeCallFacts? Runtime { get; } = runtime;
    internal AssemblySet? Assemblies { get; } = assemblies;
    // 字符串字面量没有构造指令。仅在需要核对类型测试时解析一次当前编译的核心库定义。
    internal string? StringTypeKey => field ??= Assemblies != null &&
        FrameworkTypeInfo.TryFindCoreType(Assemblies, typeof(string).FullName!, out var image, out var definition)
        ? Emit.TypePlan.InternalTypeKey(image, definition, default) : null;
    internal LambdaBodies Lambdas { get; } = new();
    internal MethodGroupCaches MethodGroups { get; } = new();
    internal ObjectComponents Components { get; } = new();
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), StackType> pendingResults = [];

    /// <summary>入口必经一次微任务且后续只计算同表示的标量时，直接等待可读取原 Promise。
    /// 不透传可能为 null 的拒绝原因，也不能让 JS 采纳嵌套 Task 或读取投影后的 char、uint 等。</summary>
    internal void ObserveAsync(IrMethod method, StructuredMethodIr tree)
    {
        if (tree is not { InitialYield: not null, Body: { } body, Method.ReturnMarshal.ProjectsValue: false } ||
            FlowSequence.Returned(body) is not { ResultType: StackType.Int32 or StackType.Int64 or StackType.Float64 } value ||
            !SemanticHelper.IsPure(value.Flags)) return;
        pendingResults[(method.Assembly!, method.MethodHandle)] = value.ResultType.Value;
    }

    internal StackType? PendingResult(Instruction input) =>
        input.Operation is BoundCall { DispatchSlot: null, SlotArity: 0, SpreadLast: false, CloneReturn: false,
            Target: IrModuleCallTarget target } &&
        pendingResults.TryGetValue((target.Assembly, target.Handle), out var result) ? result : null;

    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), IteratorSource> iterators = [];
    internal readonly record struct IteratorSource(AsyncIterationProtocol? Async, bool HasCleanup);

    internal void ObserveIterator(IrMethod method, StateMachineBindings body)
    {
        if (method.StateMachine?.Kind is not (StateMachineKind.Iterator or StateMachineKind.AsyncIterator) || method.IsInstance ||
            !method.Instantiation.IsEmpty || method.ReturnType.Args is not [var element] ||
            !SuspensionShape.Classify(method.ReturnType).Reusable) return;
        var code = TypeShapeInfo.PrimitiveCode(element);
        if (PrimitiveSignature.IsValue(code) || code == PrimitiveTypeCode.String)
            iterators[(method.Assembly!, method.MethodHandle)] = new(method.StateMachine?.Kind == StateMachineKind.AsyncIterator
                ? new AsyncIterationProtocol(method.Context!, element) : null, body.HasCleanup);
    }

    internal IteratorSource? Iterator(IrModuleCallTarget call) =>
        !call.IsBoundary && iterators.TryGetValue((call.Assembly, call.Handle), out var source) ? source : null;
    private readonly Dictionary<BindingEntry, VerifiedBindingFacts> implementations = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<(LoadedAssembly, System.Reflection.Metadata.MethodDefinitionHandle), VerifiedBindingFacts> managed = [];
    internal VerifiedBindingFacts Managed(IrInternalStaticCallTarget target) =>
        managed.GetValueOrDefault((target.Assembly, target.Handle));

    // 归约和布局转换可能跨越多个 CoreLib 方法。只记录不需要泛型上下文、无异常区域且直接返回
    // 的已验证方法。证明按实际被调用的定义读取，无需重新反编译，也不依赖发射顺序。
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), VerifiedOperationList> coreBodies = [];
    internal VerifiedOperationList? CoreBody(LoadedAssembly image, MethodDefinitionHandle handle) =>
        coreBodies.TryGetValue((image, handle), out var body) ? body : null;

    /// <summary>从普通托管方法提取事实。初始化器可能抛出异常，不能随调用一起省略。</summary>
    internal void ObserveManaged(IrMethod implementation)
    {
        if (implementation.Assembly is not { } assembly || !implementation.Instantiation.IsEmpty) return;
        var reader = assembly.Metadata;
        var owner = reader.GetMethodDefinition(implementation.MethodHandle).GetDeclaringType();
        if (TypeFacts.HasPreciseInitializer(reader, reader.GetTypeDefinition(owner))) return;
        var body = VerifiedMethodSemantics.Read(implementation);
        if (implementation.IsSingleBlock && FrameworkAssembly.IsCoreDefinition(assembly))
            coreBodies[(assembly, implementation.MethodHandle)] = body.Blocks[0].Operations;
        if (implementation.IsInstance) return;
        var facts = body.ReadBindingFacts();
        if (facts.Rewrite != ScalarRewrite.None)
            managed[(assembly, implementation.MethodHandle)] = facts;
    }
    internal VerifiedBindingFacts For(BindingEntry entry) => implementations.GetValueOrDefault(entry);
    internal bool HasConcatenation { get; private set; }
    internal bool HasOrdinalEquality { get; private set; }

    public void Observe(BindingEntry entry, IrMethod implementation)
    {
        if (entry.SelfHosted is not { } source || implementation.Assembly != source.Assembly ||
            implementation.MethodHandle != source.Handle) return;
        var method = VerifiedMethodSemantics.Read(implementation);
        var facts = method.ReadBindingFacts();
        if (facts == default) return;
        implementations[entry] = facts;
        HasConcatenation |= facts.Concatenation;
        HasOrdinalEquality |= facts.OrdinalEquality;
    }
}
