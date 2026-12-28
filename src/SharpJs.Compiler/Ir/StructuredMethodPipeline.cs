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
    private ILAstSession? inspection;
    internal ILAstSession Inspect() => inspection ??= session.CreateInspectionView();
    internal HashSet<IrMethod> NativeIterators { get; } = new(ReferenceEqualityComparer.Instance);
    public void Dispose()
    {
        inspection?.Dispose();
        session.Dispose();
    }
    private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle)> called = [];
    private readonly HashSet<(LoadedAssembly, MethodDefinitionHandle)> pointers = [];
    internal void ObserveCall(IrModuleCallTarget call, bool addressTaken) =>
        (addressTaken ? pointers : called).Add((call.Assembly, call.Handle));
    internal bool HasManagedCaller(IrMethod method) => method.Assembly != null && called.Contains((method.Assembly, method.MethodHandle));
    internal ILAstMethodResult? RecoverExport(IrMethod input, StateMachineKind kind)
    {
        // 原生 await 会省去等待器调用。若内部声明改变了协议，必须保留调用及其副作用。
        if (kind != StateMachineKind.Iterator && !YieldProtocol.IsIntact(bindings)) return null;
        if (input.Assembly == null || input.StateMachine is not { } declaration || declaration.Kind != kind ||
            input.IsInstance || input.GenericParameterCount != 0 ||
            kind == StateMachineKind.Async && HasManagedCaller(input) ||
            pointers.Contains((input.Assembly, input.MethodHandle)) ||
            input.Parameters.Any(p => p.IsByRef || p.Type.Display is not
                ("int32" or "string" or "int64" or "float64" or "bool"))) return null;
        // 与局部函数共用独立的完整检查视图。执行树仍保留显式调用以供恢复失败时使用。
        var result = Inspect().Read(input.Assembly, input.MethodHandle);
        if (result.Function is not { } function || function.IsAsync != (kind != StateMachineKind.Iterator) ||
            function.IsIterator != (kind != StateMachineKind.Async) ||
            function.MoveNextMethod is not { MetadataToken: { Kind: HandleKind.MethodDefinition } move } moveNext ||
            !ILSpyImageResolver.Matches(moveNext.ParentModule?.MetadataFile, input.Assembly) ||
            input.Assembly.Metadata.GetMethodDefinition((MethodDefinitionHandle)move).GetDeclaringType() != declaration.Type)
            return null;
        return result with { CompletedStages = result.CompletedStages.Add("StateMachineRecovery") };
    }

    internal BindingFacts Bindings { get; } = new();
    public List<MethodTranslation> Translations { get; } = [];

    // Dependency discovery and translation share a single binding pass.
    // A captured local is projected after discovery, once its owner is known.
    private readonly Dictionary<IrMethod, BoundMethod> prepared = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<IrMethod, ILAstMethodResult> recoveredTrees = new(ReferenceEqualityComparer.Instance);

    internal ILAstSession Session => session;

    internal void Register(IrMethod method, ILAstMethodResult tree) => recoveredTrees.Add(method, tree);

    // Some ILSpy transforms synthesize operations with no one-to-one CIL site.
    // Discover their imports before module names are reserved, and consume
    // exactly the same transformed tree during translation.
    internal IEnumerable<RuntimeOp> RecoveredHelpers(IrMethod input)
    {
        if (input.Assembly == null) return [];
        if (!recoveredTrees.TryGetValue(input, out var tree))
            recoveredTrees.Add(input, tree = session.Read(input.Assembly, input.MethodHandle));
        return tree.Function == null ? [] : RecoveredDependencies.Collect(tree.Function);
    }

    internal BoundMethod Prepare(IrMethod input)
    {
        if (!prepared.TryGetValue(input, out var bound))
            prepared.Add(input, bound = new BoundMethod(input, null));
        return bound;
    }

    internal sealed class TranslationFailure(string message) : Exception(message);

    public StructuredMethodIr Run(IrMethod input, MethodStructurer.ExceptionPlan? plan, LocalFunctions.Projection? projection,
        bool isExport = false)
    {
        var trace = new TranslationTrace();
        if (input.Assembly == null)
            throw new TranslationFailure($"{input.DisplayName} (0x{MetadataTokens.GetToken(input.MethodHandle):X8}) — missing input image");

        var bound = prepared.Remove(input, out var existing) && projection == null
            ? existing : new BoundMethod(input, projection);
        var recoveredTree = recoveredTrees.Remove(input, out var cached)
            ? cached : session.Read(input.Assembly, input.MethodHandle);

        // A rejected visitor may have consumed parts of its ILFunction. Retry on a
        // fresh tree but preserve the binding proof and the first rejection reason.
        var tree = Translate(recoveredTree, bound, plan, trace, ILAstPipeline.ExecutionProfile)
            ?? Translate(session.Read(input.Assembly, input.MethodHandle, conservative: true),
                bound, plan, trace, ILAstPipeline.ExecutionProfile + "-conservative")
            ?? throw new TranslationFailure($"{input.DisplayName} (0x{MetadataTokens.GetToken(input.MethodHandle):X8}) — " +
                string.Join(" | ", trace.Decisions));

        var iterator = input.StateMachine?.Kind is StateMachineKind.Iterator or StateMachineKind.AsyncIterator;
        if ((isExport || iterator) && ILAstTranslation.Recover(input, this, out var recovered) is { } native)
        {
            tree = native;
            if (tree.Suspension != StateMachineKind.Async) NativeIterators.Add(input);
            trace.Stages = [.. trace.Stages, .. recovered!.CompletedStages];
            trace.Warnings.AddRange(recovered.Warnings);
        }
        else if (iterator)
            throw new TranslationFailure($"{input.DisplayName} — iterator export requires an equivalent yield and disposal protocol.");
        // 状态机恢复也可能换掉整棵树。只在最终选中的词法树上执行可选改写。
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
