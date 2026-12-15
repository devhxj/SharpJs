using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace GraphProbe;

internal sealed class Unsupported(string site, string reason) : Exception($"{site} {reason}");
internal enum CallMode { Inline, Ordered, Refined }
internal sealed record CallStats(int Built, int Applied, int Expanded);
internal sealed record FaultSnapshot(string Site, Snapshot Graph);
internal sealed record CleanupSnapshot(int Source, string Reason, string? ThrowSite, Snapshot Graph);
internal sealed record CalleeCleanup(string Context, CleanupSnapshot Cleanup, string Route, bool InFilter);
internal sealed record SearchStep(string Origin, string Filter, string Result, int? Handler);
internal sealed record Report(Snapshot[] Exits, Snapshot? Joined, CallStats Calls,
    FaultSnapshot[] Throws, CleanupSnapshot[] Cleanups, SearchStep[] Search, CalleeCleanup[] CalleeCleanups,
    CalleeCleanup[] ResumeCleanups);

internal sealed partial class Analysis(Compilation compilation, string directory, AllocationMode allocation, CallMode calls)
{
    private readonly HashSet<IMethodSymbol> active = new(SymbolEqualityComparer.Default);
    private readonly Dictionary<IMethodSymbol, ControlFlowGraph> graphs = new(SymbolEqualityComparer.Default);
    private readonly Dictionary<ISymbol, string> variables = new(SymbolEqualityComparer.Default);
    private readonly Dictionary<string, ITypeSymbol> exceptionTypes = new(StringComparer.Ordinal);
    private readonly List<SearchStep> search = [];

    private string At(SyntaxNode syntax)
    {
        var span = syntax.GetLocation().GetLineSpan();
        var start = span.StartLinePosition;
        return $"{Path.GetRelativePath(directory, span.Path)}:{start.Line + 1}:{start.Character + 1}";
    }

    // Both references in x.Next.Next start at x. Use the member name
    // to distinguish a failing read from a failing store after its RHS.
    private string FieldSite(IFieldReferenceOperation field) =>
        At(field.Syntax is MemberAccessExpressionSyntax access ? access.Name : field.Syntax);

    private string Variable(ISymbol symbol)
    {
        if (!variables.TryGetValue(symbol, out var key))
        {
            key = symbol.Name + "@" + At(symbol.DeclaringSyntaxReferences.Single().GetSyntax());
            variables.Add(symbol, key);
        }
        return key;
    }

    private static bool Scalar(ITypeSymbol type) =>
        type.SpecialType is SpecialType.System_Int32 or SpecialType.System_Boolean;

    private void CheckType(INamedTypeSymbol type, SyntaxNode site)
    {
        if (type.IsGenericType || type.BaseType?.SpecialType != SpecialType.System_Object ||
            !SymbolEqualityComparer.Default.Equals(type.ContainingAssembly, compilation.Assembly) ||
            type.GetMembers().OfType<IMethodSymbol>().Any(m =>
                m.MethodKind is MethodKind.StaticConstructor or MethodKind.Destructor ||
                m.MethodKind == MethodKind.Constructor && !m.IsImplicitlyDeclared) ||
            type.GetMembers().OfType<IFieldSymbol>().Any(f => !f.IsConst &&
                (f.IsImplicitlyDeclared || (!f.Type.IsReferenceType && !Scalar(f.Type)) ||
                f.DeclaringSyntaxReferences.Any(r =>
                    r.GetSyntax() is not VariableDeclaratorSyntax { Initializer: null }))))
        {
            throw new Unsupported(At(site), $"unmodelled storage or initialization of {type}");
        }
    }

    private ControlFlowGraph Graph(IMethodSymbol method, SyntaxNode site)
    {
        if (graphs.TryGetValue(method, out var graph))
        {
            return graph;
        }
        if (!method.IsStatic || method.IsGenericMethod || method.IsAsync || method.RefKind != RefKind.None ||
            method.Parameters.Any(p => p.RefKind != RefKind.None) || method.DeclaringSyntaxReferences.Length != 1 ||
            method.DeclaringSyntaxReferences[0].GetSyntax() is not MethodDeclarationSyntax body ||
            !compilation.ContainsSyntaxTree(body.SyntaxTree) ||
            (body.Body == null && body.ExpressionBody == null))
        {
            throw new Unsupported(At(site), $"unmodelled call {method}");
        }
        CheckType(method.ContainingType, site);
        graph = ControlFlowGraph.Create(body, compilation.GetSemanticModel(body.SyntaxTree))
            ?? throw new Unsupported(At(site), "no control flow graph");
        if (graph.Root.NestedRegions.Any(UnsupportedRegion))
        {
            throw new Unsupported(At(body), "unsupported handler or filter region");
        }
        graphs.Add(method, graph);
        return graph;

        static bool UnsupportedRegion(ControlFlowRegion region)
        {
            if (region.Kind == ControlFlowRegionKind.TryAndCatch)
            {
                for (var parent = region.EnclosingRegion; parent != null; parent = parent.EnclosingRegion)
                {
                    if (parent.Kind == ControlFlowRegionKind.Finally)
                    {
                        return true;
                    }
                }
            }
            return region.Kind is not (ControlFlowRegionKind.LocalLifetime or ControlFlowRegionKind.TryAndFinally or
                ControlFlowRegionKind.Try or ControlFlowRegionKind.Finally or ControlFlowRegionKind.TryAndCatch or
                ControlFlowRegionKind.Catch or ControlFlowRegionKind.Filter or ControlFlowRegionKind.FilterAndHandler)
                || region.NestedRegions.Any(UnsupportedRegion);
        }
    }

    public Report Analyze(IMethodSymbol entry)
    {
        var site = entry.DeclaringSyntaxReferences.Single().GetSyntax();
        var frame = new Frame(this, entry, site, "");
        var initial = new Heap();
        foreach (var parameter in entry.Parameters)
        {
            if (parameter.Type is INamedTypeSymbol { TypeKind: TypeKind.Class, IsSealed: true } type &&
                SymbolEqualityComparer.Default.Equals(type.ContainingAssembly, compilation.Assembly))
            {
                CheckType(type, site);
                initial.Write(new Slot(Variable(parameter)), [initial.Outside()]);
            }
            else if (!Scalar(parameter.Type))
            {
                throw new Unsupported(At(site), $"unknown caller value {parameter.Name}");
            }
        }
        var exits = frame.Run(initial);
        return new([.. exits.OrderBy(p => p.Key).Select(p => p.Value.Project(p.Key, frame.Result))],
            exits.Count == 0 ? null : Merge(exits).Project(-1, frame.Result), new(built, applied, expanded),
            [.. frame.Faults.OrderBy(p => p.Key.Block).ThenBy(p => p.Key.Site, StringComparer.Ordinal)
                .Select(p => new FaultSnapshot(p.Key.Site, p.Value.Project(p.Key.Block, frame.Result)))],
            frame.Cleanups, [.. search], ProjectCallees(false), ProjectCallees(true));
    }

    private static bool PreservesReference(IConversionOperation conversion) =>
        conversion.OperatorMethod == null &&
        (conversion.Conversion.IsIdentity || conversion.Conversion is { IsReference: true, IsImplicit: true } ||
         conversion.Type?.IsReferenceType == true &&
         SymbolEqualityComparer.Default.Equals(conversion.Type, conversion.Operand.Type) ||
         conversion.Operand.ConstantValue is { HasValue: true, Value: null });

    private ILocalSymbol? Capture(IFlowAnonymousFunctionOperation lambda)
    {
        if (lambda.Syntax is LambdaExpressionSyntax { Body: IdentifierNameSyntax name } &&
            lambda.Symbol.Parameters.IsEmpty && !lambda.Symbol.IsAsync)
        {
            var model = compilation.GetSemanticModel(name.SyntaxTree);
            if (model.GetSymbolInfo(name).Symbol is ILocalSymbol { RefKind: RefKind.None } captured &&
                model.AnalyzeDataFlow(lambda.Syntax) is { Succeeded: true } data &&
                data.CapturedInside.Contains(captured, SymbolEqualityComparer.Default) &&
                SymbolEqualityComparer.Default.Equals(lambda.Symbol.ReturnType, captured.Type))
            {
                return captured;
            }
        }
        return null;
    }

    private static Heap Merge(Dictionary<int, Heap> exits)
    {
        var merged = exits.Values.First().Copy();
        foreach (var exit in exits.Values.Skip(1))
        {
            merged.Join(exit);
        }
        return merged;
    }

    private sealed partial class Frame(Analysis analysis, IMethodSymbol method, SyntaxNode site, string context)
    {
        private readonly Dictionary<CaptureId, int> temporaries = [];
        private readonly Dictionary<CaptureId, Slot> capturedLocations = [];
        private readonly Dictionary<CaptureId, IFieldReferenceOperation> capturedFields = [];
        private Heap heap = new();
        // Keep storage keys, not copied values. A filter can still write to
        // a suspended frame, and a loop allocation can rename a saved value.
        private HashSet<Slot> slots = [];
        private Frame[] suspended = [];
        private Slot FrameSlot(string name)
        {
            var slot = new Slot(context + name);
            slots.Add(slot);
            return slot;
        }

        public Slot Result => FrameSlot("result");
        private string Location(SyntaxNode syntax) => context + analysis.At(syntax);
        private Slot Local(ISymbol symbol) => FrameSlot(analysis.Variable(symbol));
        private Slot Temp(CaptureId id)
        {
            temporaries.TryAdd(id, temporaries.Count);
            return FrameSlot("temp:" + temporaries[id]);
        }

        public Dictionary<int, Heap> Run(Heap input)
        {
            if (!analysis.active.Add(method))
            {
                throw new Unsupported(Location(site), "recursive call");
            }
            var cfg = analysis.Graph(method, site);
            // An assignment with an initializer may capture its LHS before evaluating the RHS.
            // Only resolve locations with a single definition. A captured field
            // receiver is evaluated before the RHS, even if its local is rebound.
            var operations = cfg.Blocks.SelectMany(b => b.BranchValue == null
                    ? b.Operations.AsEnumerable() : b.Operations.Append(b.BranchValue))
                .SelectMany(o => o.DescendantsAndSelf()).ToArray();
            foreach (var write in operations.OfType<IAssignmentOperation>())
            {
                if (write.Target is IParameterReferenceOperation parameter)
                {
                    constants.Remove(parameter.Parameter);
                }
            }
            var targets = operations.OfType<ISimpleAssignmentOperation>()
                .Select(a => a.Target).OfType<IFlowCaptureReferenceOperation>().Select(r => r.Id).ToHashSet();
            foreach (var group in operations.OfType<IFlowCaptureOperation>().GroupBy(c => c.Id))
            {
                if (!targets.Contains(group.Key) || group.Count() != 1)
                {
                    continue;
                }
                if (group.First().Value is ILocalReferenceOperation { Local.RefKind: RefKind.None } variable)
                {
                    capturedLocations.Add(group.Key, Local(variable.Local));
                }
                else if (group.First().Value is IFieldReferenceOperation field)
                {
                    capturedFields.Add(group.Key, field);
                }
            }
            var exits = Propagate(cfg, input);
            analysis.active.Remove(method);
            if (exits.Count == 0 && Faults.Count == 0)
            {
                throw new Unsupported(Location(site), "no modelled exit");
            }
            return exits;
        }

        private References Evaluate(IOperation op)
        {
            switch (op)
            {
                case IExpressionStatementOperation statement:
                    return Evaluate(statement.Operation);
                case IFlowCaptureOperation capture when capturedFields.TryGetValue(capture.Id, out var field):
                    if (field.Instance != null)
                    {
                        var receiver = Evaluate(field.Instance);
                        WriteLocal(Temp(capture.Id), receiver);
                    }
                    return References.Empty;
                case IFlowCaptureOperation capture when capturedLocations.ContainsKey(capture.Id):
                    return References.Empty;
                case IFlowCaptureOperation capture:
                    var capturedValue = Evaluate(capture.Value);
                    WriteLocal(Temp(capture.Id), capturedValue);
                    return References.Empty;
                case IFlowCaptureReferenceOperation reference:
                    return ReadLocal(Temp(reference.Id));
                case ICaughtExceptionOperation:
                    return filterException is { } pending ? heap.Value(pending) : ReadLocal(CurrentCatch());
                case ILocalReferenceOperation local when local.Local.RefKind == RefKind.None:
                    return ReadLocal(Local(local.Local));
                case IParameterReferenceOperation parameter:
                    return ReadLocal(Local(parameter.Parameter));
                case ILiteralOperation literal when literal.ConstantValue.Value is null or int or bool:
                    return References.Empty;
                case IConversionOperation conversion when PreservesReference(conversion):
                    return Evaluate(conversion.Operand);
                case IConversionOperation { Conversion.IsReference: true } cast:
                    return ExceptionCast(cast);
                case IObjectCreationOperation creation when analysis.IsException(creation):
                    var exception = Allocate(creation, creation.Type!.Name);
                    analysis.exceptionTypes[exception.Targets.Single().Site] = creation.Type;
                    return exception;
                case IObjectCreationOperation creation when creation.Constructor is { IsImplicitlyDeclared: true } ctor &&
                    creation.Type is { TypeKind: TypeKind.Class } && creation.Initializer == null && creation.Arguments.IsEmpty:
                    analysis.CheckType(ctor.ContainingType, op.Syntax);
                    return Allocate(op, ctor.ContainingType.Name);
                case IDelegateCreationOperation { Target: IFlowAnonymousFunctionOperation lambda }:
                    if (analysis.Capture(lambda) is { } captured)
                    {
                        Use(Local(captured));
                        return Allocate(op, "delegate", Local(captured).Name);
                    }
                    throw new Unsupported(Location(op.Syntax), "unknown capture");
                case IFieldReferenceOperation field:
                    return ReadField(field);
                case ISimpleAssignmentOperation { IsRef: false } assignment:
                    return Assign(assignment.Target, assignment.Value);
                case IInvocationOperation call:
                    return Invoke(call);
                case IBinaryOperation binary when binary.OperatorMethod == null && Scalar(binary.Type!):
                    EvaluatePair(binary.LeftOperand, binary.RightOperand);
                    return References.Empty;
                case ICompoundAssignmentOperation update when update.OperatorMethod == null && Scalar(update.Type!):
                    if (update.Target is IFieldReferenceOperation { Instance: { } instance } target)
                    {
                        var receiver = Evaluate(instance);
                        RequireReceiver(receiver, context + analysis.FieldSite(target));
                        WithSaved(receiver, target, update.Value);
                    }
                    else
                    {
                        Evaluate(update.Target);
                        Evaluate(update.Value);
                    }
                    return References.Empty;
                case IIncrementOrDecrementOperation update when update.OperatorMethod == null && Scalar(update.Type!):
                    Evaluate(update.Target);
                    return References.Empty;
                case IIsPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } test:
                    Evaluate(test.Value);
                    return References.Empty;
                default:
                    throw new Unsupported(Location(op.Syntax), $"operation {op.Kind}");
            }
        }

        private References Allocate(IOperation op, string kind, string? captured = null)
        {
            var id = new Vertex($"{kind}@{Location(op.Syntax)}", Capture: captured);
            heap.Allocate(id, analysis.Allocation);
            return References.One(id);
        }

        private Slot StaticSlot(IFieldReferenceOperation field)
        {
            analysis.CheckType(field.Field.ContainingType, field.Syntax);
            return new("static " + field.Field.ToDisplayString());
        }

        private References ReadField(IFieldReferenceOperation field)
        {
            if (field.Instance == null)
            {
                var slot = StaticSlot(field);
                return field.Field.Type.IsReferenceType ? heap.ReadReference(slot) : References.Empty;
            }
            var receivers = Evaluate(field.Instance);
            RequireReceiver(receivers, context + analysis.FieldSite(field));
            return field.Field.Type.IsReferenceType
                ? heap.LoadField(receivers.Targets, field.Field.ToDisplayString()) : References.Empty;
        }

        private References Assign(IOperation target, IOperation source)
        {
            if (target is IFlowCaptureReferenceOperation tempField &&
                capturedFields.TryGetValue(tempField.Id, out var captured))
            {
                var value = Evaluate(source);
                if (captured.Instance == null)
                {
                    heap.WriteStatic(StaticSlot(captured), value);
                }
                else
                {
                    var receiver = ReadLocal(Temp(tempField.Id));
                    RequireReceiver(receiver, context + analysis.FieldSite(captured));
                    heap.StoreField(receiver.Targets, captured.Field.ToDisplayString(), value);
                }
                return value;
            }
            if (target is IFieldReferenceOperation { Instance: { } instance } field)
            {
                // Keep the receiver in the state across RHS calls and recency renaming.
                var saved = FrameSlot("receiver " + analysis.FieldSite(field));
                var receiver = Evaluate(instance);
                WriteLocal(saved, receiver);
                var value = Evaluate(source);
                var receivers = ReadLocal(saved);
                WriteLocal(saved, References.Empty);
                RequireReceiver(receivers, context + analysis.FieldSite(field));
                heap.StoreField(receivers.Targets, field.Field.ToDisplayString(), value);
                return value;
            }
            Slot slot = target switch
            {
                IFlowCaptureReferenceOperation temp when capturedLocations.TryGetValue(temp.Id, out var location)
                    => location,
                ILocalReferenceOperation local when local.Local.RefKind == RefKind.None => Local(local.Local),
                IParameterReferenceOperation parameter => Local(parameter.Parameter),
                IFieldReferenceOperation member => StaticSlot(member),
                _ => throw new Unsupported(Location(target.Syntax), $"assignment target {target.Kind}")
            };
            var rhs = Evaluate(source);
            if (target is IFieldReferenceOperation)
            {
                heap.WriteStatic(slot, rhs);
            }
            else
            {
                WriteLocal(slot, rhs);
            }
            return rhs;
        }

        private (References Left, References Right) EvaluatePair(IOperation left, IOperation right) =>
            WithSaved(Evaluate(left), left, right);

        private (References Left, References Right) WithSaved(References left, IOperation source, IOperation right)
        {
            var saved = FrameSlot("operand " + analysis.At(source.Syntax));
            WriteLocal(saved, left);
            var next = Evaluate(right);
            var previous = ReadLocal(saved);
            WriteLocal(saved, References.Empty);
            return (previous, next);
        }

        private References Invoke(IInvocationOperation call)
        {
            var target = call.TargetMethod;
            if (target.ContainingType.SpecialType == SpecialType.System_Object && target.Name == nameof(ReferenceEquals))
            {
                EvaluatePair(call.Arguments[0].Value, call.Arguments[1].Value);
                return References.Empty;
            }
            if (target.MethodKind == MethodKind.DelegateInvoke && call.Instance != null && call.Arguments.IsEmpty)
            {
                var delegates = Evaluate(call.Instance);
                RequireReceiver(delegates, Location(call.Syntax));
                if (delegates.Targets.Any(d => d.Capture == null))
                {
                    throw new Unsupported(Location(call.Syntax), "unknown delegate target");
                }
                return Heap.UnionValues(delegates.Targets.Select(d => ReadLocal(new(d.Capture!))));
            }
            var graph = analysis.Graph(target, call.Syntax);
            string prefix = Location(call.Syntax) + ">";
            var child = new Frame(analysis, target, call.Syntax, prefix)
            {
                caller = filterException == null ? this : null,
                suspended = [.. suspended, this]
            };
            // An earlier argument must survive a cleanup in a later one.
            List<(Slot Saved, Slot Parameter)> arguments = [];
            foreach (var arg in call.Arguments)
            {
                if (arg.Parameter == null || arg.ArgumentKind == ArgumentKind.ParamArray)
                {
                    throw new Unsupported(Location(arg.Syntax), "argument binding");
                }
                var argumentValue = Evaluate(arg.Value);
                var saved = FrameSlot($"argument {analysis.At(call.Syntax)}/{arg.Parameter.Ordinal}");
                WriteLocal(saved, argumentValue);
                arguments.Add((saved, child.Local(arg.Parameter)));
                if (arg.Value.ConstantValue is { HasValue: true, Value: bool flag })
                {
                    child.constants.Add(arg.Parameter, flag);
                }
            }
            foreach (var (saved, parameter) in arguments)
            {
                WriteLocal(parameter, ReadLocal(saved));
                WriteLocal(saved, References.Empty);
            }
            if (analysis.SummaryFor(target, graph) is { } summary &&
                (!summary.ChecksReceiver || !CanSearchFilter()))
            {
                analysis.applied++;
                return Replay(summary, prefix, analysis.StableArguments(call));
            }
            analysis.expanded++;
            flow.Link(child.flow, defined);
            var exits = child.Run(heap);
            // Save only the effects completed when the callee threw. The caller
            // has not yet assigned the result or evaluated later operands.
            foreach (var (origin, state) in child.Faults)
            {
                // A failed filter resumes the old search. Otherwise only an
                // escaping fault can replace a suspended caller's exception.
                if (filterException == null)
                {
                    state.Set(Pending, state.Value(child.Pending));
                }
                state.Write(child.Pending, []);
                Raise(origin.Site, state, origin.Selected, child.faultExits[origin]);
            }
            if (exits.Count == 0)
            {
                throw new NoContinuation();
            }
            flow = child.normalExit;
            defined.Clear();
            heap = Merge(exits);
            return heap.Value(child.Result);
        }
    }

    private AllocationMode Allocation => allocation;
}
