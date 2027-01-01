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
using LoadedAssembly = SharpJs.Compiler.Metadata.LoadedAssembly;
using Metrics = SharpJs.Compiler.Ir.ILAst.StructuredMethodIr;
using StateMachineDeclaration = SharpJs.Compiler.Metadata.StateMachineDeclaration;
using StateMachineKind = SharpJs.Compiler.Metadata.StateMachineKind;

namespace SharpJs.Compiler.Ir;

/// <summary>A failed transform must never expose a partially rewritten function as a valid tree.</summary>
internal sealed record ILAstFailure(string Stage, int? Offset, string Reason);

/// <summary>保存一次读取的函数、原始成员身份和已完成阶段。</summary>
/// <remarks>失败时仍保留令牌和警告，Function 为空。成功时访问器按原始区间查找验证结果，
/// 同一偏移指向多个成员时不发布该偏移的成员身份。</remarks>
internal sealed record ILAstMethodResult(MethodDefinitionHandle Method, ILFunction? Function,
    ImmutableArray<string> CompletedStages, ImmutableArray<string> Warnings, ILAstFailure? Failure)
{
    internal RecoverySites? Recovery { get; init; }
    internal RecoveredDependencies Dependencies { get; init; }
    internal IReadOnlyDictionary<int, IMember> OriginalMembers { get; init; } = new Dictionary<int, IMember>();
    internal Dictionary<ILInstruction, (int Start, int End)> OriginalRanges { get; init; } = new(ReferenceEqualityComparer.Instance);

    /// <summary>按类型身份找回 ILSpy 合并到模式中的 isinst 和 unbox.any。它们可能已经没有独立范围。</summary>
    /// <remarks>状态机字段和方法体使用类型形参，恢复后的模式使用入口形参。只在原方法内做替换和查找，
    /// 后续仍须检查所有同类型候选的闭合绑定是否一致。</remarks>
    internal IEnumerable<(ILInstruction Node, int Start, int End)> PatternSites(MatchInstruction pattern,
        TypeParameterSubstitution substitution)
    {
        foreach (var (node, range) in OriginalRanges)
        {
            var type = node switch { IsInst test => test.Type, UnboxAny read => read.Type, _ => null };
            if (type != null && type.AcceptVisitor(substitution).Equals(pattern.Variable.Type))
                yield return (node, range.Start, range.End);
        }
    }

    /// <summary>校验 ILSpy 恢复的协议、映像和 MoveNext 所属类型，不能仅凭返回类型认领状态机。</summary>
    internal bool TryMoveNext(LoadedAssembly assembly, StateMachineDeclaration machine, out MethodDefinitionHandle move)
    {
        move = default;
        if (Function == null || Function.IsAsync != (machine.Kind != StateMachineKind.Iterator) ||
            Function.IsIterator != (machine.Kind != StateMachineKind.Async) ||
            Function.MoveNextMethod is not { MetadataToken: { Kind: HandleKind.MethodDefinition } token } method ||
            !ILSpyImageResolver.Matches(method.ParentModule?.MetadataFile, assembly) ||
            assembly.Metadata.GetMethodDefinition((MethodDefinitionHandle)token).GetDeclaringType() != machine.Type)
            return false;
        move = (MethodDefinitionHandle)token;
        return true;
    }

    internal static IMember? ReferencedMember(ILInstruction node) => node switch
    {
        // 提升运算符包装了原始方法，包装对象与 CIL 站点的方法不相等。保留闭合替换，
        // 同一定义的不同泛型实例仍须各自匹配，不能只比较方法名或 TypeDef。
        Call { IsLifted: true } call => call.Method.MemberDefinition.Specialize(call.Method.Substitution),
        CallInstruction call => call.Method,
        LdFtn pointer => pointer.Method,
        LdVirtFtn pointer => pointer.Method,
        LdFlda address => address.Field,
        LdsFlda address => address.Field,
        LdObj load => ReferencedMember(load.Target),
        StObj { Value: NewObj { ILRangeIsEmpty: true } constructor } => constructor.Method,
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

/// <summary>以模块和读取模式为单位，串联 ILSpy 解码、变换和结果校验。</summary>
/// <remarks>同一流水线串行复用读取器和变换实例，每次读取独立生成树。
/// 引用模块可以共享类型系统，但不能共享读取器、变换上下文或方法级恢复记录。</remarks>
internal sealed partial class ILAstPipeline
{
    internal const string ExecutionProfile = "ilspy-estree-v3";
    private readonly bool execution;
    private readonly DecompilerSettings settings = new() { UseRefLocalsForAccurateOrderOfEvaluation = true };
    private readonly DecompilerTypeSystem types;
    private readonly MetadataModule module;
    private readonly IDebugInfoProvider? debugInfo;
    private readonly Dictionary<(bool Conservative, bool Iterator), TransformPlan> transformPlans = [];
    private ILReader? reader;
    private CSharpDecompiler? inspectionDecompiler;

    internal int TransformPlanBuildCount { get; private set; }
    internal int ContextFactoryBuildCount { get; private set; }
    internal DecompilerTypeSystem TypeSystem => types;

    /// <summary>检查模式以主模块为上下文。引用映像需独立加载，读取器和变换实例始终隔离。</summary>
    internal ILAstPipeline? ForInspection(LoadedAssembly assembly) =>
        ILSpyImageResolver.Matches(types.MainModule.MetadataFile, assembly)
            ? new ILAstPipeline(types, types.MainModule, null, execution: false) : null;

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
        // ILSpy 的 C# 范围语法会把 a[a.Length - k] 改写成没有 IL 站点的 new Index(k, true)。
        // 保留已验证的长度读取与减法。真正构造的 Index 和 Range 仍由各自的绑定处理。
        settings.Ranges = false;
        settings.NamedArguments = true;
        settings.RemoveDeadStores = false;
        // A ref struct cursor is disposed through its managed address.
        // Keep that finally explicit instead of recovering a reference guard.
        settings.IntroduceRefModifiersOnStructs = false;
        settings.AsyncUsingAndForEachStatement = false;
    }

    internal ILAstPipeline? ForReference(PEFile file, IDebugInfoProvider? names, IAssemblyResolver resolver)
    {
        foreach (var candidate in types.Modules)
            if (candidate is MetadataModule reference && ReferenceEquals(reference.MetadataFile, file))
            {
                // 模块 A 引用 B，不代表 A 的类型系统包含 B 对 C 的直接引用。
                // 缺少 C 时 ILReader 会把 C 中的枚举读成 Unknown，甚至在 stloc 上生成
                // 无效转换。只有依赖使用同一份映像才共享，否则以 B 自身为主模块读取。
                foreach (var dependency in file.AssemblyReferences)
                    if (resolver.Resolve(dependency) is { } image && !types.Modules.Any(module =>
                        module is MetadataModule other && ReferenceEquals(other.MetadataFile, image))) return null;
                return new ILAstPipeline(types, reference, names, execution: true);
            }
        return null;
    }

    public ILAstPipeline(PEFile image, IAssemblyResolver resolver, IDebugInfoProvider? debugInfo = null, bool execution = false)
    {
        this.debugInfo = debugInfo;
        this.execution = execution;
        Configure(debugInfo);
        var start = Metrics.StartMeasurement();
        types = new DecompilerTypeSystem(image, resolver, settings);
        module = types.MainModule;
        Metrics.RecordMeasurement(nameof(DecompilerTypeSystem), start);
    }

    /// <summary>Library pipeline order including block groups and repeated passes. Statement groups remain opaque.</summary>
    public static ImmutableArray<string> Stages { get; } = [.. CSharpDecompiler.GetILTransforms().SelectMany(Describe)];

    private ILTransformContext CreateTransformContext(ILFunction function, bool conservative,
        bool foreignStorage, CancellationToken cancellationToken)
    {
        if (execution)
        {
            // 方法级设置不能污染会话中后续方法。
            var options = settings;
            var lift = !conservative && IsNullableBoolean(function.ReturnType);
            if (lift || foreignStorage)
            {
                options = settings.Clone();
                options.LiftNullables = lift;
                // ILSpy 按主映像解析 Span 初始化器的字段令牌。引用模块共享类型系统时，
                // 相同令牌可能指向无关数据。保留字段站点，由绑定器从所属映像读取 RVA。
                options.ArrayInitializers = !foreignStorage;
            }
            return new ILTransformContext(function, types, debugInfo, options) { CancellationToken = cancellationToken };
        }
        if (inspectionDecompiler is null)
        {
            ContextFactoryBuildCount++;
            inspectionDecompiler = new CSharpDecompiler(types, settings) { DebugInfoProvider = debugInfo };
        }
        inspectionDecompiler.CancellationToken = cancellationToken;
        return inspectionDecompiler.CreateILTransformContext(function);
    }

    public ILAstMethodResult Read(MethodDefinitionHandle method, bool raw = false, CancellationToken cancellationToken = default,
        bool conservative = false, ILAstSites? sites = null, bool recoverStateMachine = false,
        ClosedTypeBranches? closed = null)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var completed = ImmutableArray.CreateBuilder<string>();
        var stage = nameof(ILReader);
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
            if (!raw && !recoverStateMachine) closed?.Apply(function, sites);
            // A single acyclic IL block has no joins, handlers or loop
            // boundaries to recover. Still run the library's inliner and
            // split reused locals. Never shortcut the inspection profile.
            // 迭代器入口常为直线构造函数。恢复出的 MoveNext 可以有任意数量的分支和清理块。
            bool straight = execution && !conservative && !recoverStateMachine &&
                function.Body is BlockContainer { Blocks.Count: 1, EntryPoint.IncomingEdgeCount: 1 };
            Dictionary<ILInstruction, (int, int)> ranges = new(execution ? Math.Clamp(function.CodeSize, 0, 2048) : 0, ReferenceEqualityComparer.Instance);
            Dictionary<int, IMember> members = [];
            var candidates = new HighLevelStatements.Candidates();
            bool foreignStorage = false;
            HashSet<int>? conflicts = null;
            foreach (var node in function.Descendants)
            {
                if (node is InvalidBranch or InvalidExpression) return Invalid(node);
                sites?.Observe(node);
                if (straight && (node is Branch or IfInstruction or SwitchInstruction or TryInstruction ||
                    node is BlockContainer && node != function.Body)) straight = false;
                if (execution && !conservative && !raw)
                {
                    candidates.Observe(node);
                    if (node is LdsFlda address && address.Field.ParentModule != types.MainModule ||
                        node is LdMemberToken { Member: IField field } && field.ParentModule != types.MainModule)
                        foreignStorage = true;
                }
                if (node.ILRangeIsEmpty) continue;
                int offset = node.StartILOffset;
                if (execution) ranges[node] = (offset, node.EndILOffset);
                // ILReader 把 initobj 解成 stobj 和无独立范围的 default。
                // 内联后写入可能消失，默认值仍需绑定原站点验证过的工厂。
                if (execution && node is StObj { Value: DefaultValue { ILRangeIsEmpty: true } value })
                    ranges[value] = (offset, node.EndILOffset);
                if (ILAstMethodResult.ReferencedMember(node) is not { } member) continue;
                if (!members.TryAdd(offset, member) && !members[offset].Equals(member))
                    (conflicts ??= []).Add(offset);
            }
            sites?.Complete();
            if (conflicts != null) foreach (var offset in conflicts) members.Remove(offset);
            var evidence = candidates.CreateSites();
            var dependencies = new RecoveredDependencies();
            completed.Add(stage);
            Metrics.RecordMeasurement(stage, start);
            if (!raw)
            {
                start = Metrics.StartMeasurement();
                stage = "ResolveContext";
                // Only the full C# inspection profile needs using scopes and
                // namespace collection. The execution profile binds by metadata.
                var context = CreateTransformContext(function, conservative, foreignStorage, cancellationToken);
                Metrics.RecordMeasurement(stage, start);
                var plan = GetTransformPlan(conservative, recoverStateMachine);
                recovery.Current = evidence;
                try
                {
                    function.RunTransforms(Track(plan, straight, evidence, function), context);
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
                foreach (var node in function.Descendants)
                {
                    if (node is InvalidBranch or InvalidExpression) return Invalid(node);
                    if (execution && !conservative) dependencies.Observe(node);
                }
            }
            return new(method, function, completed.ToImmutable(), [.. function.Warnings], null)
                { OriginalMembers = members, OriginalRanges = ranges, Recovery = evidence, Dependencies = dependencies };
        }
        catch (Exception ex) when (ex is not (OperationCanceledException or OutOfMemoryException or AccessViolationException))
        {
            return Fail(ex.GetType().Name + " - " + ex.Message);
        }

        IEnumerable<IILTransform> Track(TransformPlan plan, bool linear, RecoverySites? evidence, ILFunction function)
        {
            bool definiteAssignment = evidence?.NeedsDefiniteAssignment == true;
            bool inlined = false;
            foreach (var step in plan.Steps)
            {
                // ILSpy counts the implicit default as a store until definite assignment proves
                // that a local, out argument or interpolation handler is overwritten before use.
                if (step.Transform is RemoveDeadVariableInit)
                {
                    if (execution && !definiteAssignment) continue;
                }
                else if (linear && step.Transform is not (EarlyValues or DetectPinnedRegions) &&
                    (inlined || step.Transform is not (SplitVariables or ILInlining))) continue;
                stage = step.Stage;
                var start = Metrics.StartMeasurement();
                // 只核实字符串 switch 消去的调用。选择器或分支内保留的调用（例如 Trim）
                // 仍按自己的绑定翻译，不能影响整个方法是否可以使用字符串分派。
                if (step.Transform is SwitchOnStringTransform && evidence != null)
                {
                    HashSet<CallInstruction>? consumed = null;
                    foreach (var node in function.Descendants)
                        if (node is CallInstruction call && call.Method.DeclaringType.IsKnownType(KnownTypeCode.String))
                            (consumed ??= new(ReferenceEqualityComparer.Instance)).Add(call);
                    yield return step.Transform;
                    if (consumed != null)
                    {
                        foreach (var node in function.Descendants)
                            if (node is CallInstruction call) consumed.Remove(call);
                        evidence.SwitchCalls = consumed;
                    }
                }
                else yield return step.Transform;
                if (start != 0) Metrics.RecordMeasurement("ILSpy." + stage, start);
                completed.Add(stage);
                if (linear && step.Transform is ILInlining) inlined = true;
                if (linear && step.Transform is EarlyValues && !definiteAssignment) yield break;
                if (linear && step.Transform is RemoveDeadVariableInit) yield break;
            }
        }

        ILAstMethodResult Invalid(ILInstruction node)
        {
            if (node is InvalidExpression expression)
                return Fail($"{nameof(InvalidExpression)}: {expression.Message ?? "Invalid expression"}", node.StartILOffset);
            // 缺省后继由 ILReader 合成，没有自己的范围。定位到产生该出口的指令。
            var branch = (InvalidBranch)node;
            ILInstruction? origin = branch;
            while (origin is { ILRangeIsEmpty: true })
                origin = origin.Parent is Block block
                    ? block.Instructions.LastOrDefault(i => !i.ILRangeIsEmpty) : origin.Parent;
            return Fail($"{nameof(InvalidBranch)}: {branch.Message ?? "Invalid branch"}", origin?.StartILOffset);
        }

        ILAstMethodResult Fail(string reason, int? offset = null) => new(method, null, completed.ToImmutable(),
            function is null ? [] : [.. function.Warnings], new ILAstFailure(stage, offset, reason));
    }
}
