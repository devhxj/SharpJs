using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir.ILAst;
using IL = ICSharpCode.Decompiler.IL;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>在一次编译中复用 ILSpy 会话，协调方法绑定、结构恢复和语义验证。</summary>
/// <remarks>
/// 依赖发现和翻译共用同一个 ILFunction。局部函数归属确定后，只有发生捕获投影的方法需要重新绑定。
/// 恢复失败时重新读取保守配置，两个配置均失败则返回诊断，禁止用栈槽代码代替。
/// </remarks>
internal sealed class StructuredMethodPipeline(AssemblySet set, BindingTable? bindings = null,
    SourceSymbols? symbols = null, OptimizationIndex? declarations = null) : IDisposable
{
    internal SourceSymbols? Symbols => symbols;
    internal Action<StructuredMethodIr>? ObserveBaseline { get; init; }
    // 索引可以跨编译复用，已改写的方法和工厂证明属于当前会话。
    private readonly WhitelistOptimization whitelist = new(declarations ?? OptimizationIndex.BuiltIns);
    internal IReadOnlySet<(string Owner, string Method)> RewrittenMethods => whitelist.RewrittenMethods;
    /// <summary>最终调用图证明引用结果非空或 i4 结果已经规范化。单方法预览保留原检查和转换。</summary>
    internal Func<BoundCall, bool>? HasKnownResult { get; private set; }
    private DirectCallFacts? directCalls;
    internal void AnalyzeResults()
    {
        HasKnownResult = (directCalls ?? new()).Analyze(finalized.Select(pair => (pair.Key, pair.Value.Tree)));
        directCalls = null;
    }

    /// <summary>依赖和归属都确定后，按最终方法体检查所有分配点，包含前一轮已完成的调用方。</summary>
    internal void AnalyzeInstances(InstanceUsage instances)
    {
        foreach (var (method, body) in finalized)
            if (method.Assembly is { } image && !method.IsInstance && !method.IsConstructor &&
                !pointers.Contains((image, method.MethodHandle)) &&
                typeCalls.TryGetValue((image, method.MethodHandle), out var sites))
                instances.TrackStatic(method, body.Tree, sites);
        foreach (var (method, body) in finalized) instances.Observe(method, body.Tree);
        instances.Complete(directCalls ??= new());
    }

    /// <summary>只标记已经用恢复正文替代入口的 MoveNext。它若另有调用者，链接时仍会保留声明。</summary>
    internal HashSet<IrMethod> RecoveredResumes()
    {
        var methods = new HashSet<IrMethod>(ReferenceEqualityComparer.Instance);
        foreach (var (method, body) in finalized)
            if (body.Tree.Suspension == StateMachineKind.Async && registered[method].Resume is { } resume)
                methods.Add(resume);
        return methods;
    }

    internal IReadOnlyDictionary<string, string[]>? DelegateConversions { get; set; }
    private readonly ILAstSession session = new(set, execution: true, bindings: bindings);
    internal HashSet<IrMethod> NativeIterators { get; } = new(ReferenceEqualityComparer.Instance);
    public void Dispose() => session.Dispose();
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), HashSet<IrModuleCallTarget>> called = [];
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), HashSet<IrInternalStaticCallTarget>> typeCalls = [];
    private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle)> pointers = [];
    internal void ObservePointer(LoadedAssembly image, MethodDefinitionHandle method) => pointers.Add((image, method));
    internal void ObserveCall(IrInternalStaticCallTarget call, bool addressTaken)
    {
        if (addressTaken) { ObservePointer(call.Assembly, call.Handle); return; }
        if (!call.Instance.IsEmpty) return;
        var key = (call.Assembly, call.Handle);
        if (!typeCalls.TryGetValue(key, out var sites)) typeCalls.Add(key, sites = new(ReferenceEqualityComparer.Instance));
        sites.Add(call);
    }
    internal void ObserveCall(IrModuleCallTarget call, bool addressTaken)
    {
        var key = (call.Assembly, call.Handle);
        if (addressTaken) { ObservePointer(call.Assembly, call.Handle); return; }
        if (!called.TryGetValue(key, out var sites)) called.Add(key, sites = new(ReferenceEqualityComparer.Instance));
        sites.Add(call);
    }
    internal bool HasManagedCaller(IrMethod method) => method.Assembly != null &&
        (called.ContainsKey((method.Assembly, method.MethodHandle)) || pointers.Contains((method.Assembly, method.MethodHandle)));
    internal bool UsesTaskSources { get; set; }

    // 只对没有托管调用者的导出使用原生 async。JS await 不能接管一次性源的注册，
    // 也不能隔离跨挂起点的 AsyncLocal，嵌套任务更不能被 Promise 自动展开。
    internal bool RequiresManagedAsync(IrMethod input, bool export) =>
        !export || input.IsInstance || HasManagedCaller(input) || UsesTaskSources ||
        Bindings.Runtime?.RequiresContext != false || input.ReturnMarshal.PromiseResult?.PromiseResult != null ||
        input.Blocks.Any(b => b.Ops.Any(op => op is IrRuntimeCall { NotificationSlot: not null }));
    /// <summary>先验证 MoveNext 中每个挂起点，再根据所有调用方选择原生 async 或托管任务协议。
    /// 托管入口复用直接异步 CIL 的生成器和完成记录，保留同步完成、取消和嵌套任务身份。</summary>
    internal StateMachineBindings? PrepareAsync(IrMethod input, bool export, TypeNameFormatter formatter, IrBuilder.LoweringScope scope,
        IReadOnlyDictionary<(LoadedAssembly, MethodDefinitionHandle, string), IrMethod> verified)
    {
        if (input.StateMachine is not { Kind: StateMachineKind.Async } machine || input.Assembly is not { } image ||
            input.IsInstance && input.Parameters[0].IsValueType || input.GenericParameterCount != 0 ||
            !input.Instantiation.IsEmpty || !input.ExceptionRegions.IsEmpty || !YieldProtocol.IsIntact(bindings) ||
            SuspensionShape.Classify(input.ReturnType).Kind != StateMachineKind.Async ||
            image.Metadata.GetTypeDefinition(machine.Type).GetGenericParameters().Count != 0) return null;
        var method = registered[input];
        // 新增依赖可能带来另一模块的调用者。MoveNext 的绑定可以复用，挂起协议要在
        // 闭包稳定后才固定，否则先访问导出的一轮会漏掉后发现的托管调用或上下文。
        var managed = RequiresManagedAsync(input, export);
        if (managed && bindings?.Operations.ContainsKey(RuntimeOp.StartAsync) != true) return null;
        if (method.AsyncBody is { } existing)
        {
            if (!method.Translated) existing.ManagedAsync = managed;
            return existing;
        }
        if (session.RecoverStateMachine(image, input.MethodHandle, machine) is not { } body ||
            !verified.TryGetValue((image, body.MoveNext, Instantiation.Empty.Key), out var source) ||
            !body.Body.Function!.Descendants.OfType<IL.Await>().Any())
            return null;
        var projection = IrBuilder.BindStateMachineBody(set, image, formatter, Instantiation.Empty, scope, this, input, machine, body);
        if (projection == null || !TaskAwaitProtocol.Bind(projection, source, registered[source].Tree)) return null;
        projection.ManagedAsync = managed;
        foreach (var part in body.Regions)
        {
            if (part.Method != body.MoveNext) return null;
            projection.Include(part, source);
        }
        method.Resume = source;
        return method.AsyncBody = projection;
    }

    internal ILAstMethodResult? RecoverBody(IrMethod input, StateMachineKind kind, StateMachineBindings? projection)
    {
        if (projection == null || input.StateMachine?.Kind != kind ||
            input.Parameters.Any(p => p.IsByRef && !(input.IsInstance && p.Index == 0))) return null;
        if (kind != StateMachineKind.Iterator && !YieldProtocol.IsIntact(bindings)) return null;
        if (kind == StateMachineKind.Async && !projection.ManagedAsync && HasManagedCaller(input)) return null;
        var result = projection.Body;
        return result with { CompletedStages = result.CompletedStages.Add("StateMachineRecovery") };
    }

    private BindingFacts? bindingFacts;
    internal BindingFacts Bindings => bindingFacts ??= new(new RuntimeCallFacts(bindings), set);
    private readonly List<MethodTranslation> translations = [];
    internal IReadOnlyList<MethodTranslation> Translations => translations;

    // 依赖和翻译必须看到完全相同的树和绑定。捕获投影在局部函数归属确定后单独处理。
    private sealed class RegisteredMethod(IrMethod input, ILAstMethodResult tree, StateMachineBindings? iterator)
    {
        internal ILAstMethodResult Tree { get; } = iterator?.Body ?? tree;
        internal StateMachineBindings? Iterator { get; } = iterator;
        internal StateMachineBindings? AsyncBody { get; set; }
        internal IrMethod? Resume { get; set; }
        internal BoundMethod Bound => field ??= new(input, null);
        // 恢复的入口只保留签名。包装器中的 newobj、捕获写入和正文不共享依赖。
        internal IEnumerable<BoundOperation[]> Sites => Iterator?.Operations ?? Bound.AllSites;
        internal bool Translated { get; set; }
    }

    // 依赖扩张可以重读绑定、站点和状态机协议，但可变的 ILSpy 树只能翻译一次。
    private readonly Dictionary<IrMethod, RegisteredMethod> registered = new(ReferenceEqualityComparer.Instance);

    internal ILAstSession Session => session;
    internal StateMachineBindings? IteratorBody(IrMethod input) => registered[input].Iterator;

    internal void Register(IrMethod method, ILAstMethodResult tree, StateMachineBindings? iterator = null)
    {
        registered.Add(method, new(method, tree, iterator));
        if (iterator != null) Bindings.ObserveIterator(method, iterator);
    }

    /// <summary>只在自举模块已通过验证且没有初始化副作用时，向调用方提供实参与结果表示的证明。</summary>
    internal void ObserveImplementation(IrMethod method)
    {
        if (method.Assembly is { } assembly && !method.IsInstance && !method.Parameters.IsEmpty)
            Bindings.Runtime?.Observe(assembly, method.MethodHandle, registered[method].Tree);
    }

    /// <summary>导入规划读取已登记的绑定和 ILSpy 合成操作，不重读方法或再次遍历函数。</summary>
    internal (IEnumerable<BoundOperation[]> Sites, IReadOnlyList<RuntimeOp> Helpers,
        IEnumerable<IrLocal> Locals) Dependencies(IrMethod input)
    {
        var method = registered[input];
        return (method.Sites,
            method.Tree.Dependencies.Helpers(new(set, input.Instantiation)), method.Iterator?.Locals ?? input.Locals);
    }

    /// <summary>类型归属已确定后核对全体已登记站点。只读现有绑定，无需重算各方法的运行时辅助依赖。</summary>
    internal void VerifyMethodGroupCaches() =>
        Bindings.MethodGroups.Verify(registered.Values.SelectMany(static method => method.Sites));

    internal sealed class TranslationFailure(string message) : Exception(message);

    /// <summary>独立格式化已经离开原编译会话的验证结果。每次预览拥有独立的可变树。</summary>
    internal StructuredMethodIr Preview(IrMethod input)
    {
        var preview = new RegisteredMethod(input, session.Read(input.Assembly!, input.MethodHandle), null);
        var plan = input.ExceptionRegions.IsEmpty ? null : MethodStructurer.PlanExceptionScopes(input, true);
        var (tree, trace) = TranslateMethod(input, plan, null, false, preview);
        return Publish(Complete(input, tree, trace));
    }

    private readonly Dictionary<IrMethod, (StructuredMethodIr Tree, TranslationTrace Trace)> prepared = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<IrMethod, (StructuredMethodIr Tree, MethodTranslation Report)> finalized =
        new(ReferenceEqualityComparer.Instance);

    /// <summary>导入规划先完成白名单改写。重复规划和 ESTree 发射读取同一棵树与对应的翻译记录。</summary>
    internal StructuredMethodIr FinalizeBody(IrMethod input, MethodStructurer.ExceptionPlan? plan,
        LocalFunctions.Projection? projection, bool isExport)
    {
        if (finalized.TryGetValue(input, out var existing)) return existing.Tree;
        var body = TranslateOnce(input, plan, projection, isExport);
        finalized.Add(input, body);
        return body.Tree;
    }

    internal (StructuredMethodIr Tree, MethodTranslation Report) Body(IrMethod input) => finalized[input];

    /// <summary>独立翻译在返回时登记，模块发射在每个 ESTree 方法体完成时登记。
    /// 依赖规划会提前访问局部函数及可能被消去的转发器，不能用其访问顺序发布报告。</summary>
    internal StructuredMethodIr Publish((StructuredMethodIr Tree, MethodTranslation Report) body)
    {
        translations.Add(body.Report);
        return body.Tree;
    }

    /// <summary>恢复成结构化正文的入口接管 MoveNext 中的局部函数。显式状态机仍从类方法调用。</summary>
    internal LocalFunctions.ResumedOwner? PrepareOwner(IrMethod owner, MethodStructurer.ExceptionPlan? plan)
    {
        if (registered[owner].Resume is not { } resume) return null;
        var tree = finalized.TryGetValue(owner, out var result) ? result.Tree : Prepare(owner, plan, null, true);
        return tree.Suspension == StateMachineKind.Async ? new(resume, tree) : null;
    }

    /// <summary>所有模块先准备被托管代码直接调用的静态异步入口，再翻译只供 JS 使用的调用方。
    /// 两类入口互斥，证明不依赖文件或方法声明顺序。后续局部函数分析和发射复用同一棵树。</summary>
    internal void PrepareAsyncResult(IrMethod method, MethodStructurer.ExceptionPlan? plan, bool isExport)
    {
        if (method is not { IsInstance: false, GenericParameterCount: 0, Instantiation.IsEmpty: true, Assembly: { } image } ||
            method.AsyncResult == null && registered[method].AsyncBody == null ||
            UsesTaskSources || Bindings.Runtime?.RequiresContext != false || !called.ContainsKey((image, method.MethodHandle))) return;
        var tree = finalized.TryGetValue(method, out var result) ? result.Tree : Prepare(method, plan, null, isExport);
        Bindings.ObserveAsync(method, tree);
    }

    private StructuredMethodIr Prepare(IrMethod ir, MethodStructurer.ExceptionPlan? plan,
        LocalFunctions.Projection? projection, bool export)
    {
        if (!prepared.TryGetValue(ir, out var item))
            prepared.Add(ir, item = TranslateMethod(ir, plan, projection, export));
        return item.Tree;
    }

    /// <summary>模块内有可证明实参表示的私有调用或可写捕获时，让跨方法分析看到已完成局部变换的真实调用。
    /// 分析完成后再执行白名单改写，发射阶段按方法体完成顺序登记报告。</summary>
    internal void PrepareModule(List<(IrMethod Ir, bool IsExport)> methods, IReadOnlyList<IrMethod> initializers,
        IReadOnlySet<string>? required, LocalFunctions nested, IReadOnlyDictionary<IrMethod, MethodStructurer.ExceptionPlan?> plans)
    {
        foreach (var frame in nested.Frames)
            if (finalized.TryGetValue(frame.Owner, out var owner)) nested.ApplyCaptures(frame, owner.Tree);
        if (methods.All(m => finalized.ContainsKey(m.Ir)) && initializers.All(finalized.ContainsKey)) return;
        var analysis = new DirectArguments(set);
        foreach (var (ir, export) in methods)
        {
            if (export || ir.Assembly is not { } image || ir.IsInstance || !ir.Instantiation.IsEmpty ||
                ir.StateMachine != null || ir.GenericParameterCount != 0 || required?.Contains(ir.JsName) == true ||
                pointers.Contains((image, ir.MethodHandle)) ||
                !called.TryGetValue((image, ir.MethodHandle), out var sites) ||
                (image.Metadata.GetMethodDefinition(ir.MethodHandle).Attributes & System.Reflection.MethodAttributes.MemberAccessMask) !=
                    System.Reflection.MethodAttributes.Private) continue;
            analysis.Candidate(image, ir.MethodHandle, ir.Parameters, sites);
        }
        if (analysis.IsEmpty && nested.Frames.Count == 0) return;
        if (!analysis.IsEmpty)
            foreach (var ir in initializers) Prepare(ir, false);
        var groups = analysis.IsEmpty ? nested.Frames.SelectMany(f => nested.Descendants(f.Owner).Append(f.Owner))
            .ToHashSet(ReferenceEqualityComparer.Instance) : null;
        foreach (var (ir, export) in methods)
            if (!nested.Forwarders.Contains(ir) && (groups == null || groups.Contains(ir))) Prepare(ir, export);
        analysis.Run(directCalls ??= new());
        foreach (var frame in nested.Frames)
            if (!finalized.ContainsKey(frame.Owner)) nested.ProjectCaptures(frame, ir => prepared[ir].Tree);

        void Prepare(IrMethod ir, bool export)
        {
            var tree = this.Prepare(ir, plans.GetValueOrDefault(ir), nested.Projections.GetValueOrDefault(ir), export);
            if (!analysis.IsEmpty) analysis.Observe(ir.Assembly!, ir.MethodHandle, tree, export);
        }
    }

    public StructuredMethodIr Run(IrMethod input, MethodStructurer.ExceptionPlan? plan, LocalFunctions.Projection? projection,
        bool isExport = false) => Publish(TranslateOnce(input, plan, projection, isExport));

    private (StructuredMethodIr Tree, MethodTranslation Report) TranslateOnce(IrMethod input,
        MethodStructurer.ExceptionPlan? plan, LocalFunctions.Projection? projection, bool isExport)
    {
        var (tree, trace) = prepared.Remove(input, out var item) ? item : TranslateMethod(input, plan, projection, isExport);
        return Complete(input, tree, trace);
    }

    private (StructuredMethodIr Tree, MethodTranslation Report) Complete(IrMethod input, StructuredMethodIr tree,
        TranslationTrace trace)
    {
        ObserveBaseline?.Invoke(tree);
        whitelist.Run(tree, input, session);
        Bindings.Lambdas.Observe(input, tree);
        return (tree, trace.Complete(input, tree));
    }

    private (StructuredMethodIr Tree, TranslationTrace Trace) TranslateMethod(IrMethod input,
        MethodStructurer.ExceptionPlan? plan, LocalFunctions.Projection? projection, bool isExport,
        RegisteredMethod? preview = null)
    {
        var trace = new TranslationTrace();
        var method = preview ?? registered.GetValueOrDefault(input);
        if (method == null || method.Translated || input.Assembly == null)
            throw new TranslationFailure($"{input.DisplayName} — 当前会话没有待翻译的方法树。");
        method.Translated = true;
        StructuredMethodIr tree;
        var iterator = input.StateMachine?.Kind is StateMachineKind.Iterator or StateMachineKind.AsyncIterator;
        if ((method.Iterator ?? method.AsyncBody) is { } machine &&
            ILAstTranslation.Recover(input, this, machine, plan, out var recovered) is { } native)
        {
            tree = native;
            if (tree.Suspension != StateMachineKind.Async) NativeIterators.Add(input);
            trace.Profile = ILAstPipeline.ExecutionProfile;
            trace.Stages = recovered!.CompletedStages;
            trace.Warnings.AddRange(recovered.Warnings);
        }
        else
        {
            if (iterator)
            {
                // 迭代器不能按普通方法发射包装器。指出未获证明的环节，便于区分闭合签名、
                // 状态机站点来源及控制流恢复问题。保留具体的访问器错误由 Recover 负责。
                string reason = input.StateMachine?.Instance == null ? "未能核实入口构造的闭合状态机" :
                    method.Iterator == null ? "无法关联 MoveNext 或清理方法中的原始指令" :
                    SuspensionShape.Classify(input.ReturnType).Kind != input.StateMachine?.Kind ? "返回类型与迭代协议不一致" :
                    input.Parameters.Any(p => p.IsByRef && !(input.IsInstance && p.Index == 0)) ? "存在不能跨挂起点的引用参数" :
                    "无法恢复保留 yield 和清理顺序的结构化控制流";
                throw new TranslationFailure($"{input.DisplayName} — 迭代器恢复失败，{reason}。");
            }
            var bound = projection == null ? method.Bound : new BoundMethod(input, projection);
            bool? managedAsync = input.AsyncResult == null ? null : RequiresManagedAsync(input, isExport);
            // 拒绝后的访问器可能已消费部分节点。重试时复用绑定证明，单独读取保守配置的树。
            tree = Translate(method.Tree, bound, plan, trace, ILAstPipeline.ExecutionProfile, managedAsync)
                ?? Translate(session.Read(input.Assembly, input.MethodHandle, conservative: true, instance: input.Instantiation),
                    bound, plan, trace, ILAstPipeline.ExecutionProfile + "-conservative", managedAsync)
                ?? throw new TranslationFailure($"{input.DisplayName} (0x{MetadataTokens.GetToken(input.MethodHandle):X8}) — " +
                    string.Join(" | ", trace.Decisions));
        }
        return (tree, trace);
    }

    private StructuredMethodIr? Translate(ILAstMethodResult result, BoundMethod bound,
        MethodStructurer.ExceptionPlan? plan, TranslationTrace trace, string profile, bool? managedAsync)
    {
        trace.Profile = profile;
        trace.Warnings.AddRange(result.Warnings);
        trace.Stages = result.CompletedStages;
        if (result.Failure is { } failure)
        {
            trace.Offset = failure.Offset;
            trace.Decisions.Add($"{profile} {failure.Stage}: {failure.Reason}");
            return null;
        }
        var visitor = new ILAstTranslation(result, bound, Bindings, plan, session, managedAsync);
        try
        {
            return visitor.Translate();
        }
        catch (ILAstTranslation.Rejected error)
        {
            trace.Offset = error.Offset;
            trace.Decisions.Add($"{profile} @IL_{trace.Offset:X4} {error.Message}");
            return null;
        }
    }
}
