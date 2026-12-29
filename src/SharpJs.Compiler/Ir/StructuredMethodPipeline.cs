using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>在一次编译中复用 ILSpy 会话，协调方法绑定、结构恢复和语义验证。</summary>
/// <remarks>
/// 依赖发现和翻译共用同一个 ILFunction。局部函数归属确定后，只有发生捕获投影的方法需要重新绑定。
/// 恢复失败时重新读取保守配置，两个配置均失败则返回诊断，禁止用栈槽代码代替。
/// </remarks>
internal sealed class StructuredMethodPipeline(AssemblySet set, Bindings.BindingTable? bindings = null,
    SourceSymbols? symbols = null) : IDisposable
{
    internal SourceSymbols? Symbols => symbols;
    internal Action<StructuredMethodIr>? ObserveBaseline { get; init; }
    internal WhitelistOptimization? Optimizations { get; init; }
    internal IReadOnlyDictionary<string, string[]>? DelegateConversions { get; set; }
    private readonly ILAstSession session = new(set, execution: true);
    internal HashSet<IrMethod> NativeIterators { get; } = new(ReferenceEqualityComparer.Instance);
    public void Dispose() => session.Dispose();
    private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle)> called = [];
    private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle)> pointers = [];
    internal void ObserveCall(IrModuleCallTarget call, bool addressTaken) =>
        (addressTaken ? pointers : called).Add((call.Assembly, call.Handle));
    internal bool HasManagedCaller(IrMethod method) => method.Assembly != null &&
        (called.Contains((method.Assembly, method.MethodHandle)) || pointers.Contains((method.Assembly, method.MethodHandle)));
    internal ILAstMethodResult? RecoverExport(IrMethod input, StateMachineKind kind, IteratorBindings? bindingsForIterator)
    {
        // 原生 await 会省去等待器调用。若内部声明改变了协议，必须保留调用及其副作用。
        if (input.Assembly == null || input.StateMachine is not { } declaration || declaration.Kind != kind) return null;
        ILAstMethodResult result;
        if (kind == StateMachineKind.Iterator)
        {
            // 同步迭代器在直接调用和委托调用时都返回同一协议。结构体隐含的 this 在入口按值捕获。
            if (bindingsForIterator == null || input.Parameters.Any(p => p.IsByRef && !(input.IsInstance && p.Index == 0)))
                return null;
            result = bindingsForIterator.Body;
        }
        else
        {
            if (!YieldProtocol.IsIntact(bindings) || input.IsInstance || input.GenericParameterCount != 0 ||
                kind == StateMachineKind.Async && HasManagedCaller(input) ||
                pointers.Contains((input.Assembly, input.MethodHandle)) ||
                input.Parameters.Any(p => p.IsByRef || p.Type.Display is not
                    ("int32" or "string" or "int64" or "float64" or "bool"))) return null;
            result = session.Inspect().Read(input.Assembly, input.MethodHandle);
            if (!result.TryMoveNext(input.Assembly, declaration, out _)) return null;
        }
        return result with { CompletedStages = result.CompletedStages.Add("StateMachineRecovery") };
    }

    private BindingFacts? bindingFacts;
    internal BindingFacts Bindings => bindingFacts ??= new(new RuntimeReferenceReads(bindings));
    public List<MethodTranslation> Translations { get; } = [];

    // 依赖和翻译必须看到完全相同的树和绑定。捕获投影在局部函数归属确定后单独处理。
    private sealed class PendingMethod(IrMethod input, ILAstMethodResult tree, IteratorBindings? iterator)
    {
        internal ILAstMethodResult Tree { get; } = iterator?.Body ?? tree;
        internal IteratorBindings? Iterator { get; } = iterator;
        internal BoundMethod Bound => field ??= new(input, null);
    }

    private readonly Dictionary<IrMethod, PendingMethod> pending = new(ReferenceEqualityComparer.Instance);

    internal ILAstSession Session => session;

    internal void Register(IrMethod method, ILAstMethodResult tree, IteratorBindings? iterator = null) =>
        pending.Add(method, new(method, tree, iterator));

    /// <summary>只在自举模块已通过验证且没有初始化副作用时，向调用方提供按值传递的证明。</summary>
    internal void ObserveReferenceRead(IrMethod method)
    {
        if (method.Assembly is { } assembly && !method.IsInstance && !method.Parameters.IsEmpty)
            Bindings.ReferenceReads?.Observe(assembly, method.MethodHandle, pending[method].Tree);
    }

    /// <summary>导入规划读取已登记的绑定和 ILSpy 合成操作，不重读方法或再次遍历函数。</summary>
    internal (IEnumerable<BoundOperation[]> Sites, IReadOnlyList<RuntimeOp> Helpers,
        IEnumerable<IrLocal> Locals) Dependencies(IrMethod input)
    {
        var method = pending[input];
        // 恢复的入口只保留签名。包装器中的 newobj、捕获写入和正文不共享依赖。
        return (method.Iterator?.Operations ?? method.Bound.Sites.Values,
            method.Tree.Dependencies.Helpers, method.Iterator?.Locals ?? input.Locals);
    }

    internal sealed class TranslationFailure(string message) : Exception(message);

    /// <summary>独立格式化已经离开原编译会话的验证结果。每次预览拥有独立的可变树。</summary>
    internal StructuredMethodIr Preview(IrMethod input)
    {
        Register(input, session.Read(input.Assembly!, input.MethodHandle));
        return Run(input, input.ExceptionRegions.IsEmpty ? null : MethodStructurer.PlanExceptionScopes(input, true), null);
    }

    public StructuredMethodIr Run(IrMethod input, MethodStructurer.ExceptionPlan? plan, LocalFunctions.Projection? projection,
        bool isExport = false)
    {
        var trace = new TranslationTrace();
        if (!pending.Remove(input, out var method) || input.Assembly == null)
            throw new TranslationFailure($"{input.DisplayName} — 当前会话没有待翻译的方法树。");
        StructuredMethodIr tree;
        var iterator = input.StateMachine?.Kind is StateMachineKind.Iterator or StateMachineKind.AsyncIterator;
        if ((isExport || iterator) && ILAstTranslation.Recover(input, this, method.Iterator, out var recovered) is { } native)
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
                throw new TranslationFailure($"{input.DisplayName} — iterator export requires an equivalent yield and disposal protocol.");
            var bound = projection == null ? method.Bound : new BoundMethod(input, projection);
            // 拒绝后的访问器可能已消费部分节点。重试时复用绑定证明，单独读取保守配置的树。
            tree = Translate(method.Tree, bound, plan, trace, ILAstPipeline.ExecutionProfile)
                ?? Translate(session.Read(input.Assembly, input.MethodHandle, conservative: true),
                    bound, plan, trace, ILAstPipeline.ExecutionProfile + "-conservative")
                ?? throw new TranslationFailure($"{input.DisplayName} (0x{MetadataTokens.GetToken(input.MethodHandle):X8}) — " +
                    string.Join(" | ", trace.Decisions));
        }
        ObserveBaseline?.Invoke(tree);
        Optimizations?.Run(tree, isExport);
        Translations.Add(trace.Complete(input, tree));
        return tree;
    }

    private StructuredMethodIr? Translate(ILAstMethodResult result, BoundMethod bound,
        MethodStructurer.ExceptionPlan? plan, TranslationTrace trace, string profile)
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
        var visitor = new ILAstTranslation(result, bound, Bindings, plan);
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
