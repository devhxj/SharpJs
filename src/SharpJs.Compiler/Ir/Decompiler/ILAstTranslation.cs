using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;
using IL = ICSharpCode.Decompiler.IL;

namespace SharpJs.Compiler.Ir;

// The input and ILSpy tree remain immutable throughout target planning. A
// rejected plan owns no imports, declarations, module names or ESTree nodes.
internal sealed partial class ILAstTranslation
{
    internal sealed class Rejected(IL.ILInstruction node, string reason)
        : Exception($"{node.GetType().Name}: {reason}")
    {
        internal int? Offset { get; } = node.ILRangeIsEmpty ? null : node.StartILOffset;
    }

    private readonly ILAstMethodResult source;
    private readonly MethodStructurer.ExceptionPlan? plan;
    private readonly StructuredMethodIr target;
    private readonly BoundMethod projection;
    private Dictionary<int, BoundOperation[]> Sites => projection.Sites;
    private readonly Dictionary<IL.ILVariable, ILVariable> variables = [];
    private readonly HashSet<int> locals = [];
    private IReadOnlySet<int> Addressed => projection.Addressed;
    private readonly Expressions expressions;
    private readonly Statements statements;
    private readonly HashSet<string> visited = new(StringComparer.Ordinal);
    internal IEnumerable<string> Visited => visited.Order(StringComparer.Ordinal);
    private MethodSignature Method => target.Method;

    internal ILAstTranslation(ILAstMethodResult source, BoundMethod projection, BindingFacts bindings,
        MethodStructurer.ExceptionPlan? plan)
    {
        this.plan = plan;
        this.source = source;
        this.projection = projection;
        target = new StructuredMethodIr(projection.Signature) { Bindings = bindings, CapturedLocal = projection.RemovedLocal };
        expressions = new Expressions(this);
        statements = new Statements(this);
    }

    internal StructuredMethodIr Translate()
    {
        var root = source.Function!;
        target.Body = statements.Visit(root);
        if (statements.Clauses.Count != Method.ExceptionRegions.Length) throw new Rejected(root, "missing handler");
        target.Complete("ILSpyStatements");
        MethodStructurer.FinishTranslation(target);
        target.TranslatedNodes = [.. Visited];
        return target;
    }

    private SourcePosition? Origin(IL.ILInstruction node) =>
        node.ILRangeIsEmpty ? null : Method.Symbols?.At(source.OriginalRanges.TryGetValue(node, out var range)
            ? range.Start : node.StartILOffset);

    // Match the original member, range and operation kind. A constrained
    // prefix may start the range before the call instruction itself.
    private BoundOperation[] Site(IL.ILInstruction node)
    {
        if (recoveredInput != null) return RecoveredSite(node);
        if (node.ILRangeIsEmpty) return [];
        // An inlined ldflda is a separate instruction for initobj/ldind/stind.
        // Only combined field reads and writes share a member at this offset.
        var member = ILAstMethodResult.ReferencedMember(node);
        if (node is IL.LdObj or IL.StObj && source.OriginalRanges.TryGetValue(node, out var memory) &&
            !source.OriginalMembers.ContainsKey(memory.Start)) member = null;
        BoundOperation[]? found = null;
        var (start, end) = source.OriginalRanges.TryGetValue(node, out var range) && node is not IL.LdLen
            ? range : (node.StartILOffset, node.EndILOffset);
        for (var offset = start; offset < end; offset++)
        {
            if (!Sites.TryGetValue(offset, out var site)) continue;
            if (node is IL.BinaryNumericInstruction && site.LastOrDefault() is not (BoundBinary or BoundUnary)) continue;
            if (node is IL.CallInstruction && site.LastOrDefault() is not (BoundCall or BoundRuntimeCall or BoundInvokeDelegate or
                BoundNewObj or BoundNewDelegate or BoundNewException or BoundStoreIndirect or BoundCopy or BoundBinary or BoundConv)) continue;
            if (member != null && !MatchesMember(offset)) continue;
            if (found != null)
            {
                if (node is IL.LdLen && site is [BoundConv conversion]) return [.. found, conversion];
                throw new Rejected(node, "ambiguous instruction range");
            }
            found = site;
        }
        return found ?? [];

        bool MatchesMember(int end)
        {
            for (int i = start; i <= end; i++)
                if (source.OriginalMembers.TryGetValue(i, out var original) && original.Equals(member)) return true;
            return false;
        }
    }

    private static StackType Representation(IL.StackType type) => type switch
    {
        IL.StackType.I4 => StackType.Int32,
        IL.StackType.I8 => StackType.Int64,
        IL.StackType.I => StackType.NativeInt,
        IL.StackType.F4 or IL.StackType.F8 => StackType.Float64,
        IL.StackType.Ref => StackType.ManagedRef,
        _ => StackType.Object
    };

    private ILVariable Variable(IL.ILVariable original)
    {
        if (variables.TryGetValue(original, out var variable)) return variable;
        if (recoveredInput != null && (original.Kind != IL.VariableKind.Parameter ||
            original.Index is not int position || (uint)position >= target.Parameters.Length))
            throw new Rejected(source.Function!, "unverified recovered variable");
        if (original.Kind == IL.VariableKind.Parameter)
            variable = target.Parameters[original.Index!.Value + (Method.IsInstance ? 1 : 0)];
        else if (original.Kind == IL.VariableKind.InitializerTarget && original.AddressCount > 0 &&
            original.AddressInstructions.First() is IL.LdLoca firstAddress &&
            Site(firstAddress).LastOrDefault() is BoundMakeRef { Target: IrLocalReferenceTarget storage })
        {
            // ILSpy replaces the local in a struct initializer with a fresh
            // target. Its setters still consume references to the CIL local.
            foreach (var use in original.AddressInstructions)
                if (use is IL.LdLoca other && Site(other).LastOrDefault() is BoundMakeRef { Target: IrLocalReferenceTarget actual }
                    && actual.Index != storage.Index)
                    throw new Rejected(other, "initializer spans distinct storage locations");
            variable = target.Locals[storage.Index];
            locals.Add(storage.Index);
        }
        else if ((original.Kind is IL.VariableKind.Local or IL.VariableKind.PatternLocal ||
            original.Kind == IL.VariableKind.UsingLocal && original.AddressCount != 0) && original.Index is int index &&
            (uint)index < target.Locals.Count)
        {
            variable = target.Locals[index];
            // Reference cells close over the metadata storage, even when
            // ILSpy proves the reads belong to separate definition ranges.
            if (!locals.Add(index) && !Addressed.Contains(index) && original.AddressCount == 0 && variable.AddressCount == 0)
            {
                variable = new ILVariable(VariableKind.Local, variable.StackType, index);
                target.Locals.Add(variable);
            }
            if (Method.Symbols is { Locals.Count: > 0 })
            {
                int? first = null;
                void Observe(IL.ILInstruction use)
                {
                    if (use.ILRangeIsEmpty) return;
                    var offset = source.OriginalRanges.TryGetValue(use, out var range) ? range.Start : use.StartILOffset;
                    if (first == null || offset < first) first = offset;
                }
                foreach (var store in original.StoreInstructions)
                    if (store is IL.ILInstruction instruction) Observe(instruction);
                foreach (var read in original.LoadInstructions) Observe(read);
                foreach (var address in original.AddressInstructions) Observe(address);
                variable.SourceOffset = first;
            }
        }
        else
        {
            var type = Representation(original.StackType);
            if (original.StoreCount > 1)
            {
                variable = new ILVariable(VariableKind.Merge, type);
                target.Merges.Add(variable);
            }
            else
            {
                variable = new ILVariable(VariableKind.StackSlot, type) { SnapshotReason = "ILSpy evaluation order" };
                target.Temporaries.Add(variable);
            }
        }
        variable.AddressCount = original.AddressCount;
        variable.StoreCount = original.StoreCount;
        variables.Add(original, variable);
        return variable;
    }

    private LdLoc Snapshot(ILInstruction value, List<StLoc> prefix, string reason)
    {
        var temp = new ILVariable(VariableKind.StackSlot, value.ResultType!.Value) { SnapshotReason = reason };
        target.Temporaries.Add(temp);
        prefix.Add(new StLoc(temp, value, value.Origin));
        return new LdLoc(temp, value.Origin);
    }

    private static Instruction Operation(BoundOperation op, SourcePosition? origin, params ILInstruction[] arguments) =>
        new(op, op.Representation, arguments, origin);

    private static ILInstruction Constant(object? value, StackType type, SourcePosition? origin) =>
        Operation(new BoundLoadConst(type, value), origin);
}
