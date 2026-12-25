using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>Per-method recovery evidence. Spills count shared evaluations and depth limits.</summary>
public sealed record MethodTranslation(string Method, string Assembly, int Token, string Instantiation,
    bool Structured, string? FallbackReason, int? Offset, int Locals, int Merges, int Spills,
    ImmutableArray<string> CompletedStages)
{
    public ImmutableArray<ProtocolSite> Protocols { get; init; } = [];
    public ImmutableArray<string> SourceLocals { get; init; } = [];
    public int Blocks { get; init; }
    public int Revisited { get; init; }
    public int Rewrites { get; init; }
    public int IterationBindings { get; init; }
    public ImmutableArray<string> Decisions { get; init; } = [];
    public string Provider { get; init; } = "";
    public string EngineVersion { get; init; } = "";
    public string Profile { get; init; } = "";
    public ImmutableArray<string> VisitedNodes { get; init; } = [];
    public ImmutableArray<string> Warnings { get; init; } = [];
}

internal sealed class StructuredMethodPipeline(AssemblySet set, Bindings.BindingTable? bindings = null,
    SourceSymbols? symbols = null) : IDisposable
{
    internal SourceSymbols? Symbols => symbols;
    internal IReadOnlyDictionary<string, string[]>? DelegateConversions { get; init; }
    private readonly ILAstSession session = new(set, execution: true);
    private static readonly string Version = typeof(ICSharpCode.Decompiler.IL.ILFunction).Assembly.GetName().Version!.ToString();
    private StateMachineRecovery? recovery;
    private ILAstSession? inspection;
    internal ILAstSession Inspect() => inspection ??= session.CreateInspectionView();
    internal HashSet<IrMethod> NativeIterators { get; } = new(ReferenceEqualityComparer.Instance);
    public void Dispose()
    {
        inspection?.Dispose();
        recovery?.Dispose();
        session.Dispose();
    }
    private readonly HashSet<(LoadedAssembly, System.Reflection.Metadata.MethodDefinitionHandle)> called = [];
    private readonly HashSet<string> pointers = new(StringComparer.Ordinal);
    internal void ObserveCall(IrModuleCallTarget call) => called.Add((call.Assembly, call.Handle));
    internal bool HasManagedCaller(IrMethod method) => method.Assembly != null && called.Contains((method.Assembly, method.MethodHandle));
    internal void ObservePointer(BoundLoadFunction pointer) => pointers.Add(pointer.MethodJsName);
    internal ILAstMethodResult? RecoverExport(IrMethod input, StateMachineKind kind)
    {
        // Native await elides these calls. A user binding on any of them
        // must still run, even when the recovered IL looks like Task.Yield.
        if (kind != StateMachineKind.Iterator && !HasYieldProtocol()) return null;
        if (input.Assembly == null || input.IsInstance || input.GenericParameterCount != 0 ||
            kind == StateMachineKind.Async && HasManagedCaller(input) ||
            pointers.Contains(input.JsName) ||
            input.Parameters.Any(p => p.IsByRef || p.Type.Display is not
                ("int32" or "string" or "int64" or "float64" or "bool"))) return null;
        return (recovery ??= new StateMachineRecovery(set, session)).TryRecover(input.Assembly, input.MethodHandle, kind);
    }
    private bool HasYieldProtocol()
    {
        const string type = "System.Runtime.CompilerServices.YieldAwaitable";
        return Matches(type + " System.Threading.Tasks.Task::Yield()", RuntimeOp.TaskYield) &&
            Matches("instance " + type + "/YieldAwaiter " + type + "::GetAwaiter()", RuntimeOp.TaskGetAwaiter) &&
            Matches("instance bool " + type + "/YieldAwaiter::get_IsCompleted()", RuntimeOp.AwaiterIsCompleted) &&
            Matches("instance void " + type + "/YieldAwaiter::GetResult()", RuntimeOp.AwaiterGetResult);

        bool Matches(string signature, RuntimeOp op) =>
            bindings != null && bindings.TryGet(signature, out var entry) && entry.CompileOperation == op;
    }

    internal BindingFacts Bindings { get; } = new();
    public List<MethodTranslation> Translations { get; } = [];

    // Dependency discovery and translation share a single binding pass.
    // A captured local is projected after discovery, once its owner is known.
    private readonly Dictionary<IrMethod, BoundMethod> prepared = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<IrMethod, ILAstMethodResult> recoveredTrees = new(ReferenceEqualityComparer.Instance);

    // Some ILSpy transforms synthesize operations with no one-to-one CIL site.
    // Discover their imports before module names are reserved, and consume
    // exactly the same transformed tree during translation.
    internal IEnumerable<RuntimeOp> RecoveredHelpers(IrMethod input)
    {
        if (input.Assembly == null) yield break;
        if (!recoveredTrees.TryGetValue(input, out var tree))
            recoveredTrees.Add(input, tree = session.Read(input.Assembly, input.MethodHandle));
        if (tree.Function == null) yield break;
        foreach (var node in tree.Function.Descendants)
        {
            if (node is ICSharpCode.Decompiler.IL.DynamicInstruction or ICSharpCode.Decompiler.IL.DynamicCompoundAssign
                or ICSharpCode.Decompiler.IL.ExpressionTreeCast)
                foreach (var helper in ILAstTranslation.DynamicHelpers(node)) yield return helper;
            switch (node)
            {
                case ICSharpCode.Decompiler.IL.ILFunction { Kind: ICSharpCode.Decompiler.IL.ILFunctionKind.ExpressionTree } lambda:
                    foreach (var binary in lambda.Descendants.OfType<ICSharpCode.Decompiler.IL.BinaryNumericInstruction>())
                    {
                        var operation = ILAstTranslation.TreeArithmetic(binary);
                        if (operation.RequiredHelper is { } helper) yield return helper;
                    }
                    yield return RuntimeOp.NullCheck; break;
                case ICSharpCode.Decompiler.IL.Box { ILRangeIsEmpty: true }: yield return RuntimeOp.Box; break;
                case ICSharpCode.Decompiler.IL.LockInstruction: yield return RuntimeOp.MonitorAcquire; break;
                case ICSharpCode.Decompiler.IL.LocAllocSpan: yield return RuntimeOp.MemoryLocAllocSpan; break;
                case ICSharpCode.Decompiler.IL.LdStrUtf8: yield return RuntimeOp.MemoryUtf8; break;
                case ICSharpCode.Decompiler.IL.PinnedRegion: yield return RuntimeOp.MemoryPinnedReference; break;
                case ICSharpCode.Decompiler.IL.GetPinnableReference: yield return RuntimeOp.MemoryGetPinnableReference; break;
                case ICSharpCode.Decompiler.IL.NullableUnwrap: yield return RuntimeOp.NullableRead; break;
                case ICSharpCode.Decompiler.IL.ThreeValuedBoolAnd: yield return RuntimeOp.LiftedAnd; break;
                case ICSharpCode.Decompiler.IL.ThreeValuedBoolOr: yield return RuntimeOp.LiftedOr; break;
                case ICSharpCode.Decompiler.IL.DefaultValue { Type.FullName: "System.Decimal" }:
                case ICSharpCode.Decompiler.IL.LdcDecimal: yield return RuntimeOp.DecimalConstant; break;
            }
        }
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
        StructuredMethodIr? tree = null;
        const string provider = "ILSpy";
        string profile = "verified";
        List<string> decisions = [];
        List<string> warnings = [];
        ImmutableArray<string> stages = [], visited = [];
        int? offset = null;
        if (input.Assembly != null)
        {
            var bound = prepared.Remove(input, out var existing) && projection == null
                ? existing : new BoundMethod(input, projection);
            for (int attempt = 0; attempt < 2 && tree == null; attempt++)
            {
                profile = ILAstPipeline.ExecutionProfile + (attempt == 0 ? "" : "-conservative");
                var result = attempt == 0 && recoveredTrees.Remove(input, out var cachedTree) ? cachedTree :
                    session.Read(input.Assembly, input.MethodHandle, conservative: attempt != 0);
                warnings.AddRange(result.Warnings);
                stages = result.CompletedStages;
                if (result.Failure is { } failure)
                {
                    offset = failure.Offset;
                    decisions.Add($"{profile} {failure.Stage}: {failure.Reason}");
                    continue;
                }
                var visitor = new ILAstTranslation(result, bound, Bindings, plan);
                try
                {
                    tree = visitor.Translate();
                }
                catch (ILAstTranslation.Rejected error)
                {
                    offset = error.Offset;
                    decisions.Add($"{profile} @IL_{offset:X4} {error.Message}");
                }
            }
        }
        else decisions.Add("missing input image");
        if (tree == null)
            throw new TranslationFailure($"{input.DisplayName} (0x{MetadataTokens.GetToken(input.MethodHandle):X8}) — " +
                string.Join(" | ", decisions));
        var iterator = input.Assembly != null && StateMachineAdoption.Classify(input.Assembly.Metadata, input.MethodHandle)
            is { Accepted: true, Kind: StateMachineKind.Iterator or StateMachineKind.AsyncIterator };
        if ((isExport || iterator) && ILAstTranslation.Recover(input, this, out var recovered) is { } native)
        {
            tree = native;
            if (tree.Suspension != StateMachineKind.Async) NativeIterators.Add(input);
            stages = [.. stages, .. recovered!.CompletedStages];
            warnings.AddRange(recovered.Warnings);
        }
        else if (iterator)
            throw new TranslationFailure($"{input.DisplayName} — iterator export requires an equivalent yield and disposal protocol.");
        visited = [.. tree.TranslatedNodes];
        var reason = tree.Fallback;
        Translations.Add(new(input.DisplayName, input.Assembly?.Name ?? "", MetadataTokens.GetToken(input.MethodHandle),
            input.Instantiation.Key, reason is null, reason, reason is null ? null : tree.FallbackOffset ?? offset ?? input.Blocks[0].StartOffset,
            tree.Locals.Count(v => v.LoadCount + v.StoreCount + v.AddressCount != 0), tree.Merges.Count,
            tree.Temporaries.Count(v => !v.IsIterationVariable), [.. stages, .. tree.Stages])
        {
            Blocks = input.Blocks.Length,
            Protocols = ProtocolAnalysis.Collect(input),
            SourceLocals = input.Symbols == null ? [] : [.. input.Symbols.Locals
                .Where(l => l.Index < input.Locals.Length && l.Start < l.End)
                .Select(l => $"V_{l.Index} {l.Name} IL_{l.Start:X4}..IL_{l.End:X4}")],
            Revisited = tree.Revisited, Rewrites = tree.Rewrites,
            IterationBindings = tree.Temporaries.Count(v => v.IsIterationVariable),
            Provider = provider, Profile = profile, EngineVersion = Version, VisitedNodes = visited,
            Warnings = [.. warnings], Decisions = [.. decisions, .. tree.Decisions]
        });
        return tree;
    }
}
