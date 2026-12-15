using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace GraphProbe;

internal sealed partial class Analysis
{
    private readonly Dictionary<IMethodSymbol, CallSummary?> summaries = new(SymbolEqualityComparer.Default);
    private int built, applied, expanded;

    private CallSummary? SummaryFor(IMethodSymbol method, ControlFlowGraph graph)
    {
        if (calls == CallMode.Inline)
        {
            return null;
        }
        if (!summaries.TryGetValue(method, out var summary))
        {
            summary = new SummaryBuilder(this, method).Build(graph);
            summaries.Add(method, summary);
            if (summary != null)
            {
                built++;
            }
        }
        return summary;
    }

    // A repeated read of one variable is stronger evidence than equal may-sets.
    // Reject the whole binding if any argument or receiver could reassign it.
    private Dictionary<string, ISymbol>? StableArguments(IInvocationOperation call)
    {
        if (calls != CallMode.Refined)
        {
            return null;
        }
        Dictionary<string, ISymbol> sources = [];
        if (call.Instance != null && !IsReferenceFree(call.Instance.Type))
        {
            ISymbol? receiverSource = call.Instance switch
            {
                ILocalReferenceOperation { Local.RefKind: RefKind.None } local => local.Local,
                IParameterReferenceOperation { Parameter.RefKind: RefKind.None } parameter => parameter.Parameter,
                _ => null
            };
            if (receiverSource == null)
            {
                return null;
            }
            sources.Add("this", receiverSource);
        }
        foreach (var argument in call.Arguments)
        {
            if (argument.Parameter == null)
            {
                return null;
            }
            if (IsReferenceFree(argument.Parameter.Type))
            {
                if (argument.Value is not (ILocalReferenceOperation { Local.RefKind: RefKind.None } or
                    IParameterReferenceOperation { Parameter.RefKind: RefKind.None } or ILiteralOperation))
                {
                    return null;
                }
                continue;
            }
            ISymbol? source = argument.Value switch
            {
                ILocalReferenceOperation { Local.RefKind: RefKind.None } local => local.Local,
                IParameterReferenceOperation { Parameter.RefKind: RefKind.None } parameter => parameter.Parameter,
                _ => null
            };
            if (source == null)
            {
                return null;
            }
            sources.Add(Variable(argument.Parameter), source);
        }
        return sources;
    }

    // Per-call slots store intermediate references in Heap so Allocate can rename
    // them when a loop revisits a site. No caller vertices enter the cached plan.
    private abstract record Effect;
    private sealed record Fresh(string Type, string Site, string? Capture = null) : Effect;
    private sealed record Load(string? Receiver, string Field, string Site) : Effect;
    private sealed record Store(string? Receiver, string Field, string Value, string Site) : Effect;
    private sealed record Export(string Variable, string Value) : Effect;

    private static string Register(int index) => $"effect:{index}";

    private sealed record CallSummary(Effect[] Effects, string Result)
    {
        public bool ChecksReceiver { get; } =
            Effects.Any(effect => effect is Load { Receiver: not null } or Store { Receiver: not null });
    }

    private sealed partial class Frame
    {
        private References Replay(CallSummary summary, string prefix, Dictionary<string, ISymbol>? sources)
        {
            var effects = summary.Effects;
            References Read(string value) => heap.Value(new(prefix + value));

            // Only the final store contributes to the normal post-state. Leave the
            // allocation, all intervening observations and prior weak edges intact.
            bool Overwritten(int index, Store store) =>
                sources != null && store.Field.Length != 0 && index + 1 < effects.Length &&
                effects[index + 1] is Store { Receiver: { } receiver } next && next.Field == store.Field &&
                sources.TryGetValue(store.Receiver!, out var first) && sources.TryGetValue(receiver, out var second) &&
                SymbolEqualityComparer.Default.Equals(first, second);

            Heap? beforeOverwrite = null;
            for (int i = 0; i < effects.Length; i++)
            {
                var slot = new Slot(prefix + Register(i));
                switch (effects[i])
                {
                    case Fresh fresh:
                        string? capture = fresh.Capture == null ? null : prefix + fresh.Capture;
                        var node = new Vertex($"{fresh.Type}@{prefix}{fresh.Site}", Capture: capture);
                        heap.Allocate(node, analysis.Allocation);
                        heap.Set(slot, References.One(node));
                        break;
                    case Load { Receiver: null } load:
                        heap.Set(slot, heap.ReadReference(new(load.Field)));
                        break;
                    case Load load:
                        var source = Read(load.Receiver!);
                        RequireReceiver(source, prefix + load.Site);
                        heap.Set(slot, heap.LoadField(source.Targets, load.Field));
                        break;
                    case Store { Receiver: null } store:
                        heap.WriteStatic(new(store.Field), Read(store.Value));
                        break;
                    case Store store:
                        var receiver = Read(store.Receiver!);
                        RequireReceiver(receiver, prefix + store.Site);
                        // A fault must see the complete prefix. Discard the first
                        // store only after the second null check has succeeded.
                        heap = beforeOverwrite ?? heap;
                        beforeOverwrite = Overwritten(i, store) ? heap.Copy() : null;
                        if (store.Field.Length != 0)
                        {
                            heap.StoreField(receiver.Targets, store.Field, Read(store.Value));
                        }
                        break;
                    case Export export:
                        heap.Set(new(prefix + export.Variable), Read(export.Value));
                        break;
                }
            }
            var result = Read(summary.Result);
            for (int i = 0; i < effects.Length; i++)
            {
                heap.Write(new(prefix + Register(i)), []);
            }
            return result;
        }
    }

    // Reduce copies and temporaries to symbolic values. Keep observable operations
    // in execution order, delaying all alias and singleton decisions until replay.
    private sealed class SummaryBuilder(Analysis analysis, IMethodSymbol method)
    {
        private const string Empty = "empty";
        private const string ThisKey = "this";
        private readonly List<Effect> effects = [];
        private readonly Dictionary<ISymbol, string> values = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<CaptureId, string> temps = [];
        private readonly HashSet<ILocalSymbol> captured = new(SymbolEqualityComparer.Default);

        public CallSummary? Build(ControlFlowGraph graph)
        {
            // Even a straight normal path can have a handler for an implicit fault.
            if (graph.Root.NestedRegions.Any(HasHandler))
            {
                return null;
            }
            var block = graph.Blocks[0];
            var visited = new HashSet<int>();
            string result = method.MethodKind == MethodKind.Constructor && !IsReferenceFree(method.ContainingType)
                ? ThisKey : Empty;
            while (block.Kind != BasicBlockKind.Exit)
            {
                if (!visited.Add(block.Ordinal) || block.ConditionalSuccessor != null ||
                    block.FallThroughSuccessor is not { Destination: { } next } branch ||
                    !branch.FinallyRegions.IsEmpty ||
                    branch.Semantics is not (ControlFlowBranchSemantics.Regular or ControlFlowBranchSemantics.Return))
                {
                    return null;
                }
                foreach (var op in block.Operations)
                {
                    if (Value(op) == null)
                    {
                        return null;
                    }
                }
                if (block.BranchValue is { } expression)
                {
                    if (branch.Semantics != ControlFlowBranchSemantics.Return || Value(expression) is not { } value)
                    {
                        return null;
                    }
                    result = value;
                }
                block = next;
            }
            return new([.. effects], result);
        }

        private static bool HasHandler(ControlFlowRegion region) =>
            region.Kind is ControlFlowRegionKind.TryAndCatch or ControlFlowRegionKind.TryAndFinally ||
            region.NestedRegions.Any(HasHandler);

        private string Emit(Effect effect)
        {
            string value = Register(effects.Count);
            effects.Add(effect);
            return value;
        }

        // null means unsupported. Empty denotes a supported value with no strong edge.
        private string? Value(IOperation op)
        {
            switch (op)
            {
                case IExpressionStatementOperation statement:
                    return Value(statement.Operation);
                case IFlowCaptureOperation capture when Value(capture.Value) is { } value:
                    return temps[capture.Id] = value;
                case IFlowCaptureReferenceOperation temp:
                    return temps.GetValueOrDefault(temp.Id);
                case IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } instance:
                    return IsReferenceFree(instance.Type) ? Empty : ThisKey;
                case ILocalReferenceOperation local when local.Local.RefKind == RefKind.None:
                    return IsReferenceFree(local.Type) ? Empty : values.GetValueOrDefault(local.Local);
                case IParameterReferenceOperation parameter when parameter.Parameter.RefKind == RefKind.None:
                    return IsReferenceFree(parameter.Type) ? Empty : analysis.Variable(parameter.Parameter);
                case ILiteralOperation literal when literal.ConstantValue.HasValue &&
                    (literal.ConstantValue.Value == null || IsReferenceFree(literal.Type)):
                    return Empty;
                case IDefaultValueOperation def when def.Type != null &&
                    (def.Type.IsReferenceType || IsReferenceFree(def.Type)):
                    return Empty;
                case ISizeOfOperation:
                    return Empty;
                case IConversionOperation conversion when PreservesReference(conversion):
                    return Value(conversion.Operand);
                case IConversionOperation conversion when conversion.OperatorMethod == null &&
                    IsReferenceFree(conversion.Type) && IsReferenceFree(conversion.Operand.Type):
                    return Value(conversion.Operand) != null ? Empty : null;
                case IUnaryOperation unary when unary.OperatorMethod == null && IsReferenceFree(unary.Type):
                    return Value(unary.Operand) != null ? Empty : null;
                case IBinaryOperation binary when binary.OperatorMethod == null && IsReferenceFree(binary.Type):
                    return Value(binary.LeftOperand) != null && Value(binary.RightOperand) != null ? Empty : null;
                case IObjectCreationOperation creation when creation.Type != null && IsReferenceFree(creation.Type) &&
                    creation.Initializer == null && creation.Constructor is { IsImplicitlyDeclared: true } &&
                    creation.Arguments.IsEmpty:
                    return Empty;
                case IObjectCreationOperation creation when creation.Constructor is { IsImplicitlyDeclared: true } ctor &&
                    creation.Type is { TypeKind: TypeKind.Class } && creation.Initializer == null && creation.Arguments.IsEmpty:
                    analysis.CheckType(ctor.ContainingType, op.Syntax);
                    return Emit(new Fresh(ctor.ContainingType.Name, analysis.At(op.Syntax)));
                case IInvocationOperation call when call.TargetMethod.ContainingType.SpecialType == SpecialType.System_Object &&
                    call.TargetMethod.MethodKind == MethodKind.Constructor && call.Arguments.IsEmpty:
                    return call.Instance == null || Value(call.Instance) != null ? Empty : null;
                case IDelegateCreationOperation { Target: IFlowAnonymousFunctionOperation lambda }
                    when analysis.Capture(lambda) is { } variable:
                    if (!values.TryGetValue(variable, out var initial))
                    {
                        return null;
                    }
                    // Export before a later field access can throw, then keep
                    // the captured slot up to date on each reassignment.
                    captured.Add(variable);
                    effects.Add(new Export(analysis.Variable(variable), initial));
                    return Emit(new Fresh("delegate", analysis.At(op.Syntax), analysis.Variable(variable)));
                case IFieldReferenceOperation field:
                    return Field(field, null);
                case IPropertyReferenceOperation prop when prop.Arguments.IsEmpty && AutoBackingField(prop.Property) != null:
                    return Property(prop, null);
                case ISimpleAssignmentOperation { IsRef: false, Target: IDiscardOperation } write:
                    return Value(write.Value);
                case ISimpleAssignmentOperation { IsRef: false, Target: IFieldReferenceOperation field } write:
                    return Field(field, write.Value);
                case ISimpleAssignmentOperation { IsRef: false, Target: IPropertyReferenceOperation prop } write
                    when prop.Arguments.IsEmpty && AutoBackingField(prop.Property) != null:
                    return Property(prop, write.Value);
                case ISimpleAssignmentOperation { IsRef: false, Target: ILocalReferenceOperation local } write
                    when local.Local.RefKind == RefKind.None && Value(write.Value) is { } assigned:
                    if (IsReferenceFree(local.Type))
                    {
                        return Empty;
                    }
                    if (captured.Contains(local.Local))
                    {
                        effects.Add(new Export(analysis.Variable(local.Local), assigned));
                    }
                    return values[local.Local] = assigned;
                default:
                    return null;
            }
        }

        private string? Field(IFieldReferenceOperation field, IOperation? rhs)
        {
            if (rhs == null && field.Field.IsConst && (field.ConstantValue.Value == null || IsReferenceFree(field.Type)))
            {
                return Empty;
            }
            if (field.Instance != null && IsReferenceFree(field.Instance.Type))
            {
                if (Value(field.Instance) == null)
                {
                    return null;
                }
                return rhs == null ? Empty : Value(rhs) != null ? Empty : null;
            }
            return Member(field.Instance, field.Field.ContainingType, field.Field.ToDisplayString(),
                field.Field.Type.IsReferenceType, analysis.MemberSite(field), field.Syntax, rhs);
        }

        private string? Property(IPropertyReferenceOperation prop, IOperation? rhs)
        {
            if (prop.Instance != null && IsReferenceFree(prop.Instance.Type))
            {
                if (Value(prop.Instance) == null)
                {
                    return null;
                }
                return rhs == null ? Empty : Value(rhs) != null ? Empty : null;
            }
            return Member(prop.Instance, prop.Property.ContainingType, prop.Property.ToDisplayString(),
                prop.Property.Type.IsReferenceType, analysis.MemberSite(prop), prop.Syntax, rhs);
        }

        private string? Member(IOperation? instance, INamedTypeSymbol declaringType, string memberName,
            bool referenceType, string site, SyntaxNode syntax, IOperation? rhs)
        {
            string name = memberName;
            string? receiver = null;
            if (instance == null)
            {
                analysis.CheckType(declaringType, syntax);
                name = "static " + name;
            }
            else if ((receiver = Value(instance)) == null)
            {
                return null;
            }
            if (rhs == null)
            {
                if (!referenceType)
                {
                    if (receiver != null)
                    {
                        effects.Add(new Store(receiver, "", Empty, site));
                    }
                    return Empty;
                }
                return Emit(new Load(receiver, name, site));
            }
            if (Value(rhs) is not { } value)
            {
                return null;
            }
            if (receiver != null || referenceType)
            {
                effects.Add(new Store(receiver, referenceType ? name : "", value, site));
            }
            return value;
        }
    }
}
