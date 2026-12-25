using System.Collections.Immutable;
using System.Globalization;
using System.Reflection.Metadata;
using ICSharpCode.Decompiler;
using ICSharpCode.Decompiler.CSharp;
using ICSharpCode.Decompiler.DebugInfo;
using ICSharpCode.Decompiler.IL;
using ICSharpCode.Decompiler.IL.ControlFlow;
using ICSharpCode.Decompiler.IL.Transforms;
using ICSharpCode.Decompiler.Metadata;
using ICSharpCode.Decompiler.TypeSystem;
using Metrics = SharpJs.Compiler.Ir.ILAst.StructuredMethodIr;

namespace SharpJs.Compiler.Ir;

/// <summary>A failed transform must never expose a partially rewritten function as a valid tree.</summary>
internal sealed record ILAstFailure(string Stage, int? Offset, string Reason);

/// <summary>The method token and warnings are preserved even if reconstruction fails.</summary>
internal sealed record ILAstMethodResult(MethodDefinitionHandle Method, ILFunction? Function,
    ImmutableArray<string> CompletedStages, ImmutableArray<string> Warnings, ILAstFailure? Failure)
{
    internal RecoverySites? Recovery { get; init; }
    internal IReadOnlyDictionary<int, IMember> OriginalMembers { get; init; } = new Dictionary<int, IMember>();
    internal Dictionary<ILInstruction, (int Start, int End)> OriginalRanges { get; init; } = new(ReferenceEqualityComparer.Instance);

    internal static IMember? ReferencedMember(ILInstruction node) => node switch
    {
        CallInstruction call => call.Method,
        LdFtn pointer => pointer.Method,
        LdVirtFtn pointer => pointer.Method,
        LdFlda address => address.Field,
        LdsFlda address => address.Field,
        LdObj load => ReferencedMember(load.Target),
        StObj store => ReferencedMember(store.Target),
        _ => null
    };

    public string Format(bool ranges = false)
    {
        if (Failure is { } failure)
        {
            var location = failure.Offset is int offset ? $" @IL_{offset:X4}" : "";
            return $"// failed {failure.Stage}{location} - {failure.Reason}";
        }
        using var buffer = new StringWriter(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using var output = new PlainTextOutput(buffer);
        Function!.WriteTo(output, new ILAstWritingOptions {
            UseLogicOperationSugar = true, UseFieldSugar = true, ShowILRanges = ranges
        });
        return buffer.ToString();
    }
}

/// <summary>
/// One type system and transform pipeline per input image. Transform instances
/// are reused sequentially, matching ILSpy's CSharpDecompiler, while every read
/// still receives a freshly decoded and transformed tree.
/// </summary>
internal sealed class ILAstPipeline
{
    internal const string ExecutionProfile = "ilspy-estree-v3";
    private readonly bool execution;
    private readonly DecompilerSettings settings = new() { UseRefLocalsForAccurateOrderOfEvaluation = true };
    private readonly DecompilerTypeSystem types;
    private readonly MetadataModule module;
    internal DecompilerTypeSystem TypeSystem => types;

    // Execution can read a referenced module through the existing compilation.
    // ILReader and transforms remain specific to each module and profile.
    internal ILAstPipeline(DecompilerTypeSystem types, MetadataModule module, IDebugInfoProvider? debugInfo, bool execution)
    {
        this.types = types;
        this.module = module;
        this.debugInfo = debugInfo;
        this.execution = execution;
        Configure(debugInfo);
    }

    private void Configure(IDebugInfoProvider? names)
    {
        settings.UseDebugSymbols = names != null;
        if (!execution) return;
        // Preserve ordinary lifted arithmetic at its verified sites. The
        // nullable boolean return pattern has a separate three-valued pass.
        settings.LiftNullables = false;
        settings.NullPropagation = true;
        settings.ObjectOrCollectionInitializers = true;
        settings.ArrayInitializers = true;
        settings.NamedArguments = true;
        settings.RemoveDeadStores = false;
        // A ref struct cursor is disposed through its managed address.
        // Keep that finally explicit instead of recovering a reference guard.
        settings.IntroduceRefModifiersOnStructs = false;
        settings.AsyncUsingAndForEachStatement = false;
    }

    internal ILAstPipeline? ForReference(PEFile file, IDebugInfoProvider? names)
    {
        foreach (var candidate in types.Modules)
            if (candidate is MetadataModule reference && ReferenceEquals(reference.MetadataFile, file))
                return new ILAstPipeline(types, reference, names, execution: true);
        return null;
    }
    private readonly IDebugInfoProvider? debugInfo;
    private readonly Dictionary<bool, TransformPlan> transformPlans = [];
    private ILReader? reader;
    private CSharpDecompiler? inspectionDecompiler;

    internal int TransformPlanBuildCount { get; private set; }
    internal int ContextFactoryBuildCount { get; private set; }

    public ILAstPipeline(PEFile image, IAssemblyResolver resolver, IDebugInfoProvider? debugInfo = null, bool execution = false)
    {
        this.debugInfo = debugInfo;
        this.execution = execution;
        Configure(debugInfo);
        var start = Metrics.StartMeasurement();
        types = new DecompilerTypeSystem(image, resolver, settings);
        module = types.MainModule;
        Metrics.RecordMeasurement("DecompilerTypeSystem", start);
    }

    /// <summary>Library pipeline order including block groups and repeated passes. Statement groups remain opaque.</summary>
    public static ImmutableArray<string> Stages { get; } = [.. CSharpDecompiler.GetILTransforms().SelectMany(Describe)];

    private static IEnumerable<string> Describe(object transform)
    {
        yield return transform is EarlyExpressionTransforms ? nameof(EarlyExpressionTransforms) : transform.GetType().Name;
        if (transform is BlockILTransform block)
            foreach (var child in block.PreOrderTransforms.Concat(block.PostOrderTransforms).SelectMany(Describe)) yield return child;
    }

    // Use the upstream comparison and decimal rules, while retaining verified
    // memory operations and explicit async protocol calls at their CIL sites.
    private sealed class EarlyValues : EarlyExpressionTransforms
    {
        protected override void VisitStObj(StObj inst) => Default(inst);
        protected override void VisitLdObj(LdObj inst) => Default(inst);
        protected override void VisitCall(Call inst) => Default(inst);

        protected override void VisitNewObj(NewObj inst)
        {
            if (inst.ILRangeIsEmpty || inst.Method.DeclaringType?.FullName != "System.Decimal")
            {
                Default(inst);
                return;
            }
            var parent = inst.Parent;
            var index = inst.ChildIndex;
            base.VisitNewObj(inst);
            if (parent?.Children[index] is LdcDecimal literal) literal.AddILRange(inst);
        }
    }

    private sealed record TransformStep(IILTransform Transform, string Stage);
    private sealed record TransformPlan(ImmutableArray<TransformStep> Steps);

    // Keep each executable call, storage boundary and state-machine entry. In
    // particular, C# delegate caches, object initializers and nullable lifting
    // can erase operations whose binding or exception timing matters to JS.
    private readonly HighLevelStatements recovery = new();
    internal static StatementTransform Initializers() => new(new ArrayWrites(new TransformArrayInitializers()),
        new TransformCollectionAndObjectInitializers(), new TransformExpressionTrees(), new NamedArgumentTransform());

    // ILSpy creates a fresh newarr and fresh stores, including padding for
    // missing elements. Only the RHS objects survive the transformation.
    // Reattach each verified site by identity and discard synthetic padding.
    private sealed class ArrayWrites(IStatementTransform transform) : IStatementTransform
    {
        public void Run(Block block, int pos, StatementTransformContext context)
        {
            var instructions = block.Instructions;
            if (instructions[pos] is not StLoc { Value: NewArr { Indices.Count: 1 } array } allocation ||
                pos + 1 >= instructions.Count || instructions[pos + 1] is not StObj first) return;
            List<StObj> stores = [];
            for (int i = pos + 1; i < instructions.Count &&
                instructions[i] is StObj { Target: LdElema { Array: LdLoc read } } store &&
                read.Variable == allocation.Variable; i++) stores.Add(store);
            // A separate address temporary plus stind has distinct reference
            // semantics and cannot be substituted by an element store.
            if (stores.Count == 0 || pos + 1 + stores.Count < instructions.Count &&
                instructions[pos + 1 + stores.Count] is StLoc { Value: LdElema { Array: LdLoc address } } &&
                address.Variable == allocation.Variable) return;
            transform.Run(block, pos, context);
            if (first.Value.Parent is not StObj { Parent: Block { Kind: BlockKind.ArrayInitializer } group } ||
                group.Instructions[0] is not StLoc { Value: NewArr replacement }) return;
            replacement.AddILRange(array);
            int next = 0;
            for (int i = 1; i < group.Instructions.Count; i++)
            {
                if (group.Instructions[i] is not StObj write) return;
                if (next < stores.Count && ReferenceEquals(write.Value, stores[next].Value))
                    write.AddILRange(stores[next++]);
                else if (write.Value.ILRangeIsEmpty && write.Value is
                    LdcI4 { Value: 0 } or LdcI8 { Value: 0 } or LdcF4 { Value: 0 } or LdcF8 { Value: 0 } or LdNull or DefaultValue)
                    group.Instructions.RemoveAt(i--);
            }
        }
    }
    internal static IEnumerable<string> PlanStages(bool conservative) =>
        BuildTransformPlan(true, conservative, new HighLevelStatements()).SelectMany(step => Describe(step.Transform));

    private static ImmutableArray<TransformStep> BuildTransformPlan(bool execution, bool conservative, HighLevelStatements recovery)
    {
        var steps = ImmutableArray.CreateBuilder<TransformStep>();
        foreach (var transform in CSharpDecompiler.GetILTransforms())
        {
            if (execution)
            {
                if (transform is EarlyExpressionTransforms)
                {
                    if (!conservative) steps.Add(new TransformStep(new EarlyValues(), nameof(EarlyExpressionTransforms)));
                    continue;
                }
                if (conservative && transform is DetectPinnedRegions) continue;
                if (transform.GetType().Name is "DetectCatchWhenConditionBlocks" or "YieldReturnDecompiler" or
                    "AsyncAwaitDecompiler" or "SwitchOnNullableTransform" or
                    "ProxyCallReplacer" or "FixRemainingIncrements" or
                    "DelegateConstruction" or "LocalFunctionDecompiler" or "TransformDisplayClassUsage" or
                    "LdLocaDupInitObjTransform" or
                    "CopyPropagation" or "AssignVariableNames" or "IntroduceDynamicTypeOnLocals" or
                    "IntroduceNativeIntTypeOnLocals" or "IntroduceScopedModifierOnLocals" or
                    "IntroduceRefReadOnlyModifierOnLocals") continue;
                if (conservative && transform.GetType().Name is "RemoveDeadVariableInit" or "PatternMatchingTransform" or "SwitchOnStringTransform" or "SwitchDetection"
                    or "HighLevelLoopTransform" or "ReduceNestingTransform" or "ExpandNestedConditionals") continue;
                if (transform is BlockILTransform group && group.PostOrderTransforms.Any(t => t is StatementTransform))
                {
                    var conditions = group.PostOrderTransforms.Single(t => t.GetType().Name == "ConditionDetection");
                    var resources = group.PostOrderTransforms.OfType<UsingTransform>().Single();
                    var locks = group.PostOrderTransforms.OfType<LockTransform>().Single();
                    recovery.Upstream ??= group.PostOrderTransforms.OfType<StatementTransform>().Single();
                    group.PostOrderTransforms.Clear();
                    group.PostOrderTransforms.Add(conditions);
                    if (!conservative) group.PostOrderTransforms.Add(locks);
                    if (!conservative) group.PostOrderTransforms.Add(resources);
                    group.PostOrderTransforms.Add(conservative ? new StatementTransform(new ILInlining())
                        : new StatementTransform(new ILInlining(), new NullCoalescingTransform(),
                            new NullableLiftingStatementTransform(), new NullPropagationStatementTransform()));
                    if (!conservative) group.PostOrderTransforms.Add(recovery);
                }
            }
            var stage = transform is BlockILTransform block ? block.ToString() : transform.GetType().Name;
            steps.Add(new TransformStep(transform, stage));
        }
        return steps.ToImmutable();
    }

    // Roslyn can emit the complement of ILSpy's three-valued pattern.
    // Both arguments must already be locals. Only the side-effect-free
    // Nullable<bool> reads may disappear with the branch.
    private static void RecoverInvertedBooleanOperators(ILFunction function)
    {
        foreach (var branch in function.Descendants.OfType<IfInstruction>().ToArray())
        {
            var exit = branch.TrueInst as Leave;
            var fallthrough = exit != null && branch.FalseInst is Nop && branch.Parent is Block block &&
                branch.ChildIndex + 1 < block.Instructions.Count && block.Instructions[branch.ChildIndex + 1] is Leave next &&
                next.TargetContainer == exit.TargetContainer ? next : null;
            if ((exit?.Value ?? branch.TrueInst) is not LdLoc yes || (fallthrough?.Value ?? branch.FalseInst) is not LdLoc no ||
                !branch.Condition.MatchLogicAnd(out var negated, out var right) ||
                !negated.MatchLogicNot(out var left) || !right.MatchLogicOr(out var second, out var present) ||
                Read(left, "GetValueOrDefault") is not { } a || Read(second, "GetValueOrDefault") is not { } b ||
                Read(present, "get_HasValue") != a) continue;
            ILInstruction? operation = (yes.Variable, no.Variable) switch
            {
                var (x, y) when x == a && y == b => new ThreeValuedBoolAnd(yes.Clone(), no.Clone()),
                var (x, y) when x == b && y == a => new ThreeValuedBoolOr(no.Clone(), yes.Clone()),
                _ => null
            };
            if (operation == null) continue;
            operation.AddILRange(branch);
            if (fallthrough != null)
            {
                fallthrough.Value = operation;
                ((Block)branch.Parent!).Instructions.RemoveAt(branch.ChildIndex);
            }
            else branch.ReplaceWith(operation);
        }

        static ILVariable? Read(ILInstruction input, string method) =>
            input is Call { Method: var callee, Arguments: [LdLoca address] } &&
            callee.Name == method && callee.DeclaringType is ParameterizedType type &&
            type.IsKnownType(KnownTypeCode.NullableOfT) && type.TypeArguments[0].IsKnownType(KnownTypeCode.Boolean)
                ? address.Variable : null;
    }

    private TransformPlan GetTransformPlan(bool conservative)
    {
        // Inspection mode ignores conservative; execution mode keeps separate
        // transform instances because its selected transform set differs.
        var key = execution && conservative;
        if (transformPlans.TryGetValue(key, out var plan)) return plan;
        plan = new TransformPlan(BuildTransformPlan(execution, conservative, recovery));
        TransformPlanBuildCount++;
        transformPlans.Add(key, plan);
        return plan;
    }

    private ILTransformContext CreateTransformContext(ILFunction function, CancellationToken cancellationToken)
    {
        if (execution)
            return new ILTransformContext(function, types, debugInfo, settings) { CancellationToken = cancellationToken };
        if (inspectionDecompiler is null)
        {
            ContextFactoryBuildCount++;
            inspectionDecompiler = new CSharpDecompiler(types, settings) { DebugInfoProvider = debugInfo };
        }
        inspectionDecompiler.CancellationToken = cancellationToken;
        return inspectionDecompiler.CreateILTransformContext(function);
    }

    public ILAstMethodResult Read(MethodDefinitionHandle method, bool raw = false, CancellationToken cancellationToken = default,
        bool conservative = false)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var completed = ImmutableArray.CreateBuilder<string>();
        var stage = "ILReader";
        ILFunction? function = null;
        try
        {
            var start = Metrics.StartMeasurement();
            var image = module.MetadataFile;
            var definition = image.Metadata.GetMethodDefinition(method);
            if (definition.RelativeVirtualAddress == 0) return Fail("Method has no CIL body.");
            // ILReader resets its per-method buffers on ReadIL, but appends
            // warnings and sequence-point candidates to persistent lists. Keep
            // one reader per pipeline and detach those lists after each read so
            // the returned tree never aliases state reused by a later method.
            reader ??= new ILReader(module) {
                UseDebugSymbols = settings.UseDebugSymbols,
                UseRefLocalsForAccurateOrderOfEvaluation = settings.UseRefLocalsForAccurateOrderOfEvaluation,
                DebugInfo = debugInfo
            };
            reader.Warnings.Clear();
            reader.SequencePointCandidates.Clear();
            try
            {
                function = reader.ReadIL(method, image.GetMethodBody(definition.RelativeVirtualAddress), cancellationToken: cancellationToken);
                function.SequencePointCandidates = [.. reader.SequencePointCandidates];
            }
            finally
            {
                // The reader is kept for the next method, but no returned tree
                // may alias its mutable lists. Clear even when decoding fails.
                reader.Warnings.Clear();
                reader.SequencePointCandidates.Clear();
            }
            // A single acyclic IL block has no joins, handlers or loop
            // boundaries to recover. Still run the library's inliner and
            // split reused locals. Never shortcut the inspection profile.
            bool straight = execution && !conservative &&
                function.Body is BlockContainer { Blocks.Count: 1, EntryPoint.IncomingEdgeCount: 1 };
            Dictionary<ILInstruction, (int, int)> ranges = new(execution ? Math.Clamp(function.CodeSize, 0, 2048) : 0, ReferenceEqualityComparer.Instance);
            Dictionary<int, IMember> members = [];
            RecoverySites? evidence = null;
            bool arithmetic = false, writes = false, hasDeconstruction = false, initializer = false;
            int calls = 0;
            HashSet<int>? conflicts = null;
            foreach (var node in function.Descendants)
            {
                if (node is InvalidBranch or InvalidExpression) return Invalid(function)!;
                if (straight && (node is Branch or IfInstruction or SwitchInstruction or TryInstruction ||
                    node is BlockContainer && node != function.Body)) straight = false;
                if (execution && !conservative && !raw)
                {
                    if (node is BinaryNumericInstruction or Call { Method.IsOperator: true }) arithmetic = true;
                    if (node is NewArr or NewObj || node is CallInstruction && ++calls >= 2) initializer = true;
                    if (node is CallInstruction { Method.Name: "Deconstruct" }) hasDeconstruction = true;
                    if (node is StObj or CallInstruction { Method.IsAccessor: true, Method.ReturnType.FullName: "System.Void" }) writes = true;
                    if (initializer || node is LdVirtFtn or CallInstruction { Method.Name: "Deconstruct" or "op_False" or "op_True" } ||
                        arithmetic && writes)
                        evidence ??= new RecoverySites();
                }
                if (node.ILRangeIsEmpty) continue;
                int offset = node.StartILOffset;
                if (execution) ranges[node] = (offset, node.EndILOffset);
                if (ILAstMethodResult.ReferencedMember(node) is not { } member) continue;
                if (!members.TryAdd(offset, member) && !members[offset].Equals(member))
                    (conflicts ??= []).Add(offset);
            }
            if (conflicts != null) foreach (var offset in conflicts) members.Remove(offset);
            if (evidence != null) evidence.Initializers = initializer;
            completed.Add(stage);
            Metrics.RecordMeasurement(stage, start);
            if (!raw)
            {
                start = Metrics.StartMeasurement();
                stage = "ResolveContext";
                // Only the full C# inspection profile needs using scopes and
                // namespace collection. The execution profile binds by metadata.
                var context = CreateTransformContext(function, cancellationToken);
                if (execution && !conservative && function.ReturnType is ParameterizedType boolean &&
                    boolean.IsKnownType(KnownTypeCode.NullableOfT) && boolean.TypeArguments[0].IsKnownType(KnownTypeCode.Boolean))
                {
                    var lifted = settings.Clone();
                    lifted.LiftNullables = true;
                    context = new ILTransformContext(function, types, debugInfo, lifted) { CancellationToken = cancellationToken };
                }
                Metrics.RecordMeasurement(stage, start);
                var plan = GetTransformPlan(conservative);
                recovery.Current = evidence;
                try
                {
                    function.RunTransforms(Track(plan, straight, hasDeconstruction), context);
                    if (straight && evidence != null)
                    {
                        var block = ((BlockContainer)function.Body).EntryPoint;
                        stage = nameof(HighLevelStatements);
                        recovery.Run(block, new BlockTransformContext(context)
                        {
                            Block = block, IndexOfFirstAlreadyTransformedInstruction = block.Instructions.Count
                        });
                        completed.Add(stage);
                    }
                }
                finally { recovery.Current = null; }
                if (execution && !conservative && context.Settings.LiftNullables)
                    RecoverInvertedBooleanOperators(function);
                stage = "ValidateILAst";
                if (Invalid(function) is { } issue) return issue;
            }
            return new(method, function, completed.ToImmutable(), [.. function.Warnings], null)
                { OriginalMembers = members, OriginalRanges = ranges, Recovery = evidence };
        }
        catch (Exception ex) when (ex is not (OperationCanceledException or OutOfMemoryException or AccessViolationException))
        {
            return Fail(ex.GetType().Name + " - " + ex.Message);
        }

        IEnumerable<IILTransform> Track(TransformPlan plan, bool linear, bool deconstruction)
        {
            bool inlined = false;
            foreach (var step in plan.Steps)
            {
                // ILSpy counts the implicit default as a store until definite
                // assignment proves an out argument overwritten before use.
                if (step.Transform is RemoveDeadVariableInit)
                {
                    if (execution && !deconstruction) continue;
                }
                else if (linear && step.Transform is not (EarlyValues or DetectPinnedRegions) &&
                    (inlined || step.Transform is not (SplitVariables or ILInlining))) continue;
                stage = step.Stage;
                var start = Metrics.StartMeasurement();
                yield return step.Transform;
                if (start != 0) Metrics.RecordMeasurement("ILSpy." + stage, start);
                completed.Add(stage);
                if (linear && step.Transform is ILInlining) inlined = true;
                if (linear && step.Transform is EarlyValues && !deconstruction) yield break;
                if (linear && step.Transform is RemoveDeadVariableInit) yield break;
            }
        }

        ILAstMethodResult? Invalid(ILFunction tree)
        {
            foreach (var node in tree.Descendants)
            {
                if (node is InvalidBranch branch)
                    return Fail($"{nameof(InvalidBranch)}: {branch.Message ?? "Invalid branch"}", node.StartILOffset);
                if (node is InvalidExpression expression)
                    return Fail($"{nameof(InvalidExpression)}: {expression.Message ?? "Invalid expression"}", node.StartILOffset);
            }
            return null;
        }

        ILAstMethodResult Fail(string reason, int? offset = null) => new(method, null, completed.ToImmutable(),
            function is null ? [] : [.. function.Warnings], new ILAstFailure(stage, offset, reason));
    }
}
