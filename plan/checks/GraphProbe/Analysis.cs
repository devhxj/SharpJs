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
    private string MemberSite(IOperation member) =>
        At(member.Syntax is MemberAccessExpressionSyntax access ? access.Name : member.Syntax);

    private string Variable(ISymbol symbol)
    {
        if (!variables.TryGetValue(symbol, out var key))
        {
            var syntax = (symbol.DeclaringSyntaxReferences.Length > 0
                ? symbol.DeclaringSyntaxReferences.Single()
                : symbol.ContainingSymbol.DeclaringSyntaxReferences.Single()).GetSyntax();
            key = symbol.Name + "@" + At(syntax);
            variables.Add(symbol, key);
        }
        return key;
    }

    // Value representations without managed references or interior ref fields
    // contribute no heap edges. Non-unmanaged type parameters and ref structs remain excluded.
    private static bool IsReferenceFree(ITypeSymbol? type) => IsReferenceFree(type, null);

    private static bool IsReferenceFree(ITypeSymbol? type, HashSet<ITypeSymbol>? activeTypes)
    {
        if (type == null)
        {
            return false;
        }
        if (type.SpecialType is SpecialType.System_Void or SpecialType.System_Boolean or SpecialType.System_Char or
            SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16 or
            SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64 or
            SpecialType.System_IntPtr or SpecialType.System_UIntPtr or SpecialType.System_Single or
            SpecialType.System_Double or SpecialType.System_Decimal ||
            type.TypeKind == TypeKind.Enum ||
            type is ITypeParameterSymbol { HasUnmanagedTypeConstraint: true })
        {
            return true;
        }
        if (type is not INamedTypeSymbol { TypeKind: TypeKind.Struct, IsRefLikeType: false } structType)
        {
            return false;
        }
        activeTypes ??= new(SymbolEqualityComparer.Default);
        if (!activeTypes.Add(structType))
        {
            return true;
        }
        foreach (var field in structType.GetMembers().OfType<IFieldSymbol>())
        {
            if (!field.IsStatic && (field.RefKind != RefKind.None || !IsReferenceFree(field.Type, activeTypes)))
            {
                activeTypes.Remove(structType);
                return false;
            }
        }
        activeTypes.Remove(structType);
        return true;
    }

    private static IFieldSymbol? AutoBackingField(IPropertySymbol property)
    {
        if (!property.Parameters.IsEmpty)
        {
            return null;
        }
        foreach (var accessor in new[] { property.GetMethod, property.SetMethod })
        {
            if (accessor == null)
            {
                continue;
            }
            if (accessor.DeclaringSyntaxReferences.Length == 0)
            {
                return null;
            }
            foreach (var syntaxRef in accessor.DeclaringSyntaxReferences)
            {
                if (syntaxRef.GetSyntax() is not AccessorDeclarationSyntax { Body: null, ExpressionBody: null })
                {
                    return null;
                }
            }
        }
        return property.ContainingType.GetMembers().OfType<IFieldSymbol>()
            .FirstOrDefault(f => SymbolEqualityComparer.Default.Equals(f.AssociatedSymbol, property));
    }

    private bool CanCallInstance(INamedTypeSymbol type) =>
        !type.IsGenericType &&
        SymbolEqualityComparer.Default.Equals(type.ContainingAssembly, compilation.Assembly) &&
        (type is { TypeKind: TypeKind.Class, IsSealed: true } && type.BaseType?.SpecialType == SpecialType.System_Object ||
         type.TypeKind == TypeKind.Struct && IsReferenceFree(type));

    private void CheckType(INamedTypeSymbol type, SyntaxNode site)
    {
        bool validKind = type.TypeKind switch
        {
            TypeKind.Class => (type.IsSealed || type.IsStatic) && type.BaseType?.SpecialType == SpecialType.System_Object,
            TypeKind.Struct => IsReferenceFree(type),
            TypeKind.Interface or TypeKind.Enum => true,
            _ => false
        };
        if (type.IsGenericType || !validKind ||
            !SymbolEqualityComparer.Default.Equals(type.ContainingAssembly, compilation.Assembly) ||
            type.GetMembers().OfType<IMethodSymbol>().Any(m =>
                m.MethodKind is MethodKind.StaticConstructor or MethodKind.Destructor) ||
            type.GetMembers().OfType<IFieldSymbol>().Any(f => !f.IsConst &&
                (f.RefKind != RefKind.None || (!f.Type.IsReferenceType && !IsReferenceFree(f.Type)) ||
                (f.IsImplicitlyDeclared
                    ? type.TypeKind != TypeKind.Enum &&
                      (f.AssociatedSymbol is not IPropertySymbol prop || AutoBackingField(prop) == null ||
                       prop.DeclaringSyntaxReferences.Any(r => r.GetSyntax() is PropertyDeclarationSyntax { Initializer: not null }))
                    : f.DeclaringSyntaxReferences.Any(r =>
                        r.GetSyntax() is not VariableDeclaratorSyntax { Initializer: null })))))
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
        if (method.IsGenericMethod || method.IsAsync || method.IsAbstract || method.IsExtern ||
            method.RefKind != RefKind.None || method.Parameters.Any(p => p.RefKind != RefKind.None) ||
            !method.IsStatic && !CanCallInstance(method.ContainingType) ||
            method.DeclaringSyntaxReferences.Length != 1)
        {
            throw new Unsupported(At(site), $"unmodelled call {method}");
        }
        var syntax = method.DeclaringSyntaxReferences[0].GetSyntax();
        if (!compilation.ContainsSyntaxTree(syntax.SyntaxTree))
        {
            throw new Unsupported(At(site), $"unmodelled call {method}");
        }
        CheckType(method.ContainingType, site);
        var model = compilation.GetSemanticModel(syntax.SyntaxTree);
        graph = syntax switch
        {
            MethodDeclarationSyntax body when method.MethodKind == MethodKind.Ordinary &&
                (body.Body != null || body.ExpressionBody != null) => ControlFlowGraph.Create(body, model),
            ConstructorDeclarationSyntax ctor when method.MethodKind == MethodKind.Constructor &&
                ctor.Initializer == null && (ctor.Body != null || ctor.ExpressionBody != null) =>
                ControlFlowGraph.Create(ctor, model),
            AccessorDeclarationSyntax accessor when method.MethodKind is MethodKind.PropertyGet or MethodKind.PropertySet &&
                (accessor.Body != null || accessor.ExpressionBody != null) => ControlFlowGraph.Create(accessor, model),
            ArrowExpressionClauseSyntax arrow when method.MethodKind == MethodKind.PropertyGet =>
                ControlFlowGraph.Create(arrow, model),
            _ => throw new Unsupported(At(site), $"unmodelled call {method}")
        } ?? throw new Unsupported(At(site), "no control flow graph");
        if (graph.Root.NestedRegions.Any(UnsupportedRegion))
        {
            throw new Unsupported(At(syntax), "unsupported handler or filter region");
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
        if (!entry.IsStatic && CanCallInstance(entry.ContainingType))
        {
            CheckType(entry.ContainingType, site);
            if (!IsReferenceFree(entry.ContainingType))
            {
                initial.Set(frame.ThisSlot, References.One(initial.Outside()));
            }
        }
        foreach (var parameter in entry.Parameters)
        {
            if (parameter.RefKind != RefKind.None)
            {
                break;
            }
            if (parameter.Type is INamedTypeSymbol { TypeKind: TypeKind.Class, IsSealed: true } type &&
                SymbolEqualityComparer.Default.Equals(type.ContainingAssembly, compilation.Assembly))
            {
                CheckType(type, site);
                initial.Write(new Slot(Variable(parameter)), [initial.Outside()]);
            }
            else if (!IsReferenceFree(parameter.Type))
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
        private readonly Dictionary<CaptureId, IPropertyReferenceOperation> capturedProperties = [];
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
        public Slot ThisSlot => FrameSlot("this");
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
            // Only resolve locations with a single definition. A captured field or property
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
                else if (group.First().Value is IPropertyReferenceOperation property && property.Arguments.IsEmpty)
                {
                    capturedProperties.Add(group.Key, property);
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
                case IFlowCaptureOperation capture when capturedProperties.TryGetValue(capture.Id, out var property):
                    if (property.Instance != null)
                    {
                        var receiver = Evaluate(property.Instance);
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
                case IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } self:
                    return IsReferenceFree(self.Type) ? References.Empty : ReadLocal(ThisSlot);
                case ILocalReferenceOperation local when local.Local.RefKind == RefKind.None:
                    return IsReferenceFree(local.Type) ? References.Empty : ReadLocal(Local(local.Local));
                case IParameterReferenceOperation parameter when parameter.Parameter.RefKind == RefKind.None:
                    return IsReferenceFree(parameter.Type) ? References.Empty : ReadLocal(Local(parameter.Parameter));
                case ILiteralOperation literal when literal.ConstantValue.HasValue &&
                    (literal.ConstantValue.Value == null || IsReferenceFree(literal.Type)):
                    return References.Empty;
                case IDefaultValueOperation def when def.Type != null &&
                    (def.Type.IsReferenceType || IsReferenceFree(def.Type)):
                    return References.Empty;
                case ISizeOfOperation:
                    return References.Empty;
                case IConversionOperation conversion when PreservesReference(conversion):
                    return Evaluate(conversion.Operand);
                case IConversionOperation conversion when conversion.OperatorMethod == null &&
                    IsReferenceFree(conversion.Type) && IsReferenceFree(conversion.Operand.Type):
                    Evaluate(conversion.Operand);
                    return References.Empty;
                case IConversionOperation { Conversion.IsReference: true } cast:
                    return ExceptionCast(cast);
                case IObjectCreationOperation creation when analysis.IsException(creation):
                    var exception = Allocate(creation, creation.Type!.Name);
                    analysis.exceptionTypes[exception.Targets.Single().Site] = creation.Type;
                    return exception;
                case IObjectCreationOperation creation when creation.Type != null && IsReferenceFree(creation.Type) &&
                    creation.Initializer == null && creation.Constructor is { IsImplicitlyDeclared: true } &&
                    creation.Arguments.IsEmpty:
                    return References.Empty;
                case IObjectCreationOperation creation when creation.Constructor is { IsImplicitlyDeclared: true } ctor &&
                    creation.Type is { TypeKind: TypeKind.Class } && creation.Initializer == null && creation.Arguments.IsEmpty:
                    analysis.CheckType(ctor.ContainingType, op.Syntax);
                    return Allocate(op, ctor.ContainingType.Name);
                case IObjectCreationOperation creation when creation.Constructor is { IsImplicitlyDeclared: false } ctor &&
                    creation.Initializer == null &&
                    (creation.Type is { TypeKind: TypeKind.Class } || IsReferenceFree(creation.Type)):
                    return Construct(creation, ctor);
                case IDelegateCreationOperation { Target: IFlowAnonymousFunctionOperation lambda }:
                    if (analysis.Capture(lambda) is { } captured)
                    {
                        Use(Local(captured));
                        return Allocate(op, "delegate", Local(captured).Name);
                    }
                    throw new Unsupported(Location(op.Syntax), "unknown capture");
                case IFieldReferenceOperation field:
                    return ReadField(field);
                case IPropertyReferenceOperation property when property.Arguments.IsEmpty:
                    return ReadProperty(property);
                case ISimpleAssignmentOperation { IsRef: false } assignment:
                    return Assign(assignment.Target, assignment.Value);
                case IInvocationOperation call:
                    return Invoke(call);
                case IUnaryOperation unary when unary.OperatorMethod == null && IsReferenceFree(unary.Type):
                    Evaluate(unary.Operand);
                    return References.Empty;
                case IBinaryOperation binary when binary.OperatorMethod == null && IsReferenceFree(binary.Type):
                    EvaluatePair(binary.LeftOperand, binary.RightOperand);
                    return References.Empty;
                case ITupleOperation tuple when IsReferenceFree(tuple.Type):
                    foreach (var element in tuple.Elements)
                    {
                        Evaluate(element);
                    }
                    return References.Empty;
                case ICompoundAssignmentOperation update when update.OperatorMethod == null && IsReferenceFree(update.Type):
                    if (update.Target is IFieldReferenceOperation { Instance: { } instance } target &&
                        !IsReferenceFree(instance.Type))
                    {
                        var receiver = Evaluate(instance);
                        RequireReceiver(receiver, context + analysis.MemberSite(target));
                        WithSaved(receiver, target, update.Value);
                    }
                    else
                    {
                        Evaluate(update.Target);
                        Evaluate(update.Value);
                    }
                    return References.Empty;
                case IIncrementOrDecrementOperation update when update.OperatorMethod == null && IsReferenceFree(update.Type):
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

        private Slot StaticPropertySlot(IPropertySymbol property, SyntaxNode syntax)
        {
            analysis.CheckType(property.ContainingType, syntax);
            return new("static " + property.ToDisplayString());
        }

        private References ReadField(IFieldReferenceOperation field)
        {
            if (field.Field.IsConst && (field.ConstantValue.Value == null || IsReferenceFree(field.Type)))
            {
                return References.Empty;
            }
            if (field.Instance == null)
            {
                var slot = StaticSlot(field);
                return field.Field.Type.IsReferenceType ? heap.ReadReference(slot) : References.Empty;
            }
            if (IsReferenceFree(field.Instance.Type))
            {
                Evaluate(field.Instance);
                return References.Empty;
            }
            var receivers = Evaluate(field.Instance);
            RequireReceiver(receivers, context + analysis.MemberSite(field));
            return field.Field.Type.IsReferenceType
                ? heap.LoadField(receivers.Targets, field.Field.ToDisplayString()) : References.Empty;
        }

        private References ReadProperty(IPropertyReferenceOperation property)
        {
            if (AutoBackingField(property.Property) != null)
            {
                if (property.Instance == null)
                {
                    var slot = StaticPropertySlot(property.Property, property.Syntax);
                    return property.Property.Type.IsReferenceType ? heap.ReadReference(slot) : References.Empty;
                }
                if (IsReferenceFree(property.Instance.Type))
                {
                    Evaluate(property.Instance);
                    return References.Empty;
                }
                var receivers = Evaluate(property.Instance);
                RequireReceiver(receivers, context + analysis.MemberSite(property));
                return property.Property.Type.IsReferenceType
                    ? heap.LoadField(receivers.Targets, property.Property.ToDisplayString()) : References.Empty;
            }
            if (property.Property.GetMethod is not { } getter)
            {
                throw new Unsupported(Location(property.Syntax), $"property getter {property.Property}");
            }
            References? savedReceiver = null;
            if (property.Instance != null)
            {
                savedReceiver = Evaluate(property.Instance);
            }
            return CallTarget(getter, property.Instance?.Type, savedReceiver, [], property.Syntax, null);
        }

        private void WriteProperty(IPropertyReferenceOperation property, References? preEvaluatedReceiver, References value)
        {
            if (AutoBackingField(property.Property) != null)
            {
                if (property.Instance == null)
                {
                    heap.WriteStatic(StaticPropertySlot(property.Property, property.Syntax), value);
                    return;
                }
                if (IsReferenceFree(property.Instance.Type))
                {
                    return;
                }
                var receivers = preEvaluatedReceiver ?? throw new InvalidOperationException("Missing property receiver");
                RequireReceiver(receivers, context + analysis.MemberSite(property));
                heap.StoreField(receivers.Targets, property.Property.ToDisplayString(), value);
                return;
            }
            if (property.Property.SetMethod is not { Parameters.Length: 1 } setter)
            {
                throw new Unsupported(Location(property.Syntax), $"property setter {property.Property}");
            }
            var assigned = FrameSlot("assigned " + analysis.At(property.Syntax));
            WriteLocal(assigned, value);
            CallTarget(setter, property.Instance?.Type, preEvaluatedReceiver, [(setter.Parameters[0], value, null)],
                property.Syntax, null);
            WriteLocal(assigned, References.Empty);
        }

        private References Assign(IOperation target, IOperation source)
        {
            if (target is IDiscardOperation)
            {
                return Evaluate(source);
            }
            if (target is IFlowCaptureReferenceOperation tempField &&
                capturedFields.TryGetValue(tempField.Id, out var captured))
            {
                var value = Evaluate(source);
                if (captured.Instance == null)
                {
                    heap.WriteStatic(StaticSlot(captured), value);
                }
                else if (IsReferenceFree(captured.Instance.Type))
                {
                    WriteLocal(Temp(tempField.Id), References.Empty);
                }
                else
                {
                    var receiver = ReadLocal(Temp(tempField.Id));
                    WriteLocal(Temp(tempField.Id), References.Empty);
                    RequireReceiver(receiver, context + analysis.MemberSite(captured));
                    heap.StoreField(receiver.Targets, captured.Field.ToDisplayString(), value);
                }
                return value;
            }
            if (target is IFlowCaptureReferenceOperation tempProp &&
                capturedProperties.TryGetValue(tempProp.Id, out var capturedProp))
            {
                var assigned = FrameSlot("init " + analysis.At(capturedProp.Syntax));
                var value = Evaluate(source);
                WriteLocal(assigned, value);
                References? receiver = null;
                if (capturedProp.Instance != null)
                {
                    receiver = ReadLocal(Temp(tempProp.Id));
                    WriteLocal(Temp(tempProp.Id), References.Empty);
                }
                WriteProperty(capturedProp, receiver, value);
                var result = ReadLocal(assigned);
                WriteLocal(assigned, References.Empty);
                return result;
            }
            if (target is IFieldReferenceOperation { Instance: { } instance } field)
            {
                if (IsReferenceFree(instance.Type))
                {
                    Evaluate(instance);
                    return Evaluate(source);
                }
                // Keep the receiver in the state across RHS calls and recency renaming.
                var saved = FrameSlot("receiver " + analysis.MemberSite(field));
                var receiver = Evaluate(instance);
                WriteLocal(saved, receiver);
                var value = Evaluate(source);
                var receivers = ReadLocal(saved);
                WriteLocal(saved, References.Empty);
                RequireReceiver(receivers, context + analysis.MemberSite(field));
                heap.StoreField(receivers.Targets, field.Field.ToDisplayString(), value);
                return value;
            }
            if (target is IPropertyReferenceOperation property && property.Arguments.IsEmpty)
            {
                if (property.Instance == null)
                {
                    var staticValue = Evaluate(source);
                    WriteProperty(property, null, staticValue);
                    return staticValue;
                }
                if (IsReferenceFree(property.Instance.Type))
                {
                    Evaluate(property.Instance);
                    var structValue = Evaluate(source);
                    WriteProperty(property, References.Empty, structValue);
                    return structValue;
                }
                var saved = FrameSlot("receiver " + analysis.MemberSite(property));
                var receiver = Evaluate(property.Instance);
                WriteLocal(saved, receiver);
                var rhsValue = Evaluate(source);
                var assigned = FrameSlot("rhs " + analysis.MemberSite(property));
                WriteLocal(assigned, rhsValue);
                var receivers = ReadLocal(saved);
                WriteLocal(saved, References.Empty);
                WriteProperty(property, receivers, ReadLocal(assigned));
                var completed = ReadLocal(assigned);
                WriteLocal(assigned, References.Empty);
                return completed;
            }
            Slot slot = target switch
            {
                IFlowCaptureReferenceOperation temp when capturedLocations.TryGetValue(temp.Id, out var location)
                    => location,
                ILocalReferenceOperation local when local.Local.RefKind == RefKind.None => Local(local.Local),
                IParameterReferenceOperation parameter when parameter.Parameter.RefKind == RefKind.None => Local(parameter.Parameter),
                IFieldReferenceOperation member => StaticSlot(member),
                _ => throw new Unsupported(Location(target.Syntax), $"assignment target {target.Kind}")
            };
            var rhs = Evaluate(source);
            if (target is IFieldReferenceOperation)
            {
                heap.WriteStatic(slot, rhs);
            }
            else if (!IsReferenceFree(target.Type))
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

        private List<(IParameterSymbol Parameter, References Value, bool? Constant)> EvaluateArguments(
            System.Collections.Immutable.ImmutableArray<IArgumentOperation> callArguments, SyntaxNode callSyntax,
            Slot? savedReceiver, out References? restoredReceiver)
        {
            List<(Slot Saved, IParameterSymbol Parameter, bool? Constant)> evaluated = [];
            foreach (var arg in callArguments)
            {
                if (arg.Parameter == null || arg.ArgumentKind == ArgumentKind.ParamArray)
                {
                    throw new Unsupported(Location(arg.Syntax), "argument binding");
                }
                var argumentValue = Evaluate(arg.Value);
                var saved = FrameSlot($"argument {analysis.At(callSyntax)}/{arg.Parameter.Ordinal}");
                WriteLocal(saved, argumentValue);
                bool? constant = arg.Value.ConstantValue is { HasValue: true, Value: bool flag } ? flag : null;
                evaluated.Add((saved, arg.Parameter, constant));
            }
            restoredReceiver = null;
            if (savedReceiver is { } receiverSlot)
            {
                restoredReceiver = ReadLocal(receiverSlot);
                WriteLocal(receiverSlot, References.Empty);
            }
            List<(IParameterSymbol, References, bool?)> results = [];
            foreach (var (saved, parameter, constant) in evaluated)
            {
                var value = ReadLocal(saved);
                WriteLocal(saved, References.Empty);
                results.Add((parameter, value, constant));
            }
            return results;
        }

        private References Construct(IObjectCreationOperation creation, IMethodSymbol ctor)
        {
            analysis.CheckType(ctor.ContainingType, creation.Syntax);
            var graph = analysis.Graph(ctor, creation.Syntax);
            var bound = EvaluateArguments(creation.Arguments, creation.Syntax, null, out _);
            bool referenceType = !IsReferenceFree(creation.Type);
            References fresh = referenceType ? Allocate(creation, ctor.ContainingType.Name) : References.Empty;
            Slot? constructed = referenceType ? FrameSlot("constructed " + analysis.At(creation.Syntax)) : null;
            if (constructed is { } keep)
            {
                WriteLocal(keep, fresh);
            }
            string prefix = Location(creation.Syntax) + ">";
            var child = new Frame(analysis, ctor, creation.Syntax, prefix)
            {
                caller = filterException == null ? this : null,
                suspended = [.. suspended, this]
            };
            if (referenceType)
            {
                WriteLocal(child.ThisSlot, fresh);
            }
            foreach (var (parameter, value, constant) in bound)
            {
                if (!IsReferenceFree(parameter.Type))
                {
                    WriteLocal(child.Local(parameter), value);
                }
                if (constant is bool flag)
                {
                    child.constants.Add(parameter, flag);
                }
            }
            if (analysis.SummaryFor(ctor, graph) is { } summary &&
                (!summary.ChecksReceiver || !CanSearchFilter()))
            {
                analysis.applied++;
                var result = Replay(summary, prefix, null);
                if (constructed is { } doneSlot)
                {
                    WriteLocal(doneSlot, References.Empty);
                }
                return referenceType ? result : References.Empty;
            }
            analysis.expanded++;
            flow.Link(child.flow, defined);
            var exits = child.Run(heap);
            foreach (var (origin, state) in child.Faults)
            {
                if (filterException == null)
                {
                    state.Set(Pending, state.Value(child.Pending));
                }
                state.Write(child.Pending, []);
                if (constructed is { } abortedSlot)
                {
                    state.Write(abortedSlot, []);
                }
                Raise(origin.Site, state, origin.Selected, child.faultExits[origin]);
            }
            if (exits.Count == 0)
            {
                throw new NoContinuation();
            }
            flow = child.normalExit;
            defined.Clear();
            heap = Merge(exits);
            if (constructed is { } completedSlot)
            {
                var instance = ReadLocal(completedSlot);
                WriteLocal(completedSlot, References.Empty);
                return instance;
            }
            return References.Empty;
        }

        private References Invoke(IInvocationOperation call)
        {
            var target = call.TargetMethod;
            if (target.ContainingType.SpecialType == SpecialType.System_Object &&
                target.MethodKind == MethodKind.Constructor && call.Arguments.IsEmpty)
            {
                if (call.Instance != null)
                {
                    Evaluate(call.Instance);
                }
                return References.Empty;
            }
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
            // Validate callee before evaluating arguments so unsupported-call diagnostics match inline and summary modes.
            _ = analysis.Graph(target, call.Syntax);
            Slot? savedReceiver = null;
            if (call.Instance != null)
            {
                var initialReceiver = Evaluate(call.Instance);
                if (!IsReferenceFree(call.Instance.Type))
                {
                    savedReceiver = FrameSlot("receiver " + analysis.At(call.Syntax));
                    WriteLocal(savedReceiver.Value, initialReceiver);
                }
            }
            var bound = EvaluateArguments(call.Arguments, call.Syntax, savedReceiver, out var receiver);
            return CallTarget(target, call.Instance?.Type, receiver, bound, call.Syntax, analysis.StableArguments(call));
        }

        private References CallTarget(IMethodSymbol target, ITypeSymbol? instanceType, References? receiver,
            List<(IParameterSymbol Parameter, References Value, bool? Constant)> bound, SyntaxNode callSyntax,
            Dictionary<string, ISymbol>? stableArguments)
        {
            var graph = analysis.Graph(target, callSyntax);
            if (!target.IsStatic && instanceType != null && !IsReferenceFree(instanceType))
            {
                var checkedReceiver = receiver ?? throw new InvalidOperationException("Missing instance receiver");
                RequireReceiver(checkedReceiver, Location(callSyntax));
                receiver = new References(checkedReceiver.Targets, true);
            }
            string prefix = Location(callSyntax) + ">";
            var child = new Frame(analysis, target, callSyntax, prefix)
            {
                caller = filterException == null ? this : null,
                suspended = [.. suspended, this]
            };
            if (!target.IsStatic && instanceType != null && !IsReferenceFree(instanceType) && receiver is { } instanceValue)
            {
                WriteLocal(child.ThisSlot, instanceValue);
            }
            foreach (var (parameter, value, constant) in bound)
            {
                if (!IsReferenceFree(parameter.Type))
                {
                    WriteLocal(child.Local(parameter), value);
                }
                if (constant is bool flag)
                {
                    child.constants.Add(parameter, flag);
                }
            }
            if (analysis.SummaryFor(target, graph) is { } summary &&
                (!summary.ChecksReceiver || !CanSearchFilter()))
            {
                analysis.applied++;
                return Replay(summary, prefix, stableArguments);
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
