using System.Collections.Immutable;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

// Only the verification boundary can see CFG edges and slot numbers. The
// translator gets a method signature, source positions and bindings by IL site.
internal sealed record MethodSignature(string DisplayName, bool IsInstance, TypeInfo ReturnType,
    MarshalSpec ReturnMarshal, ImmutableArray<IrParameter> Parameters, ImmutableArray<IrLocal> Locals,
    ImmutableArray<IrExceptionRegion> ExceptionRegions, SourceSymbols.MethodPoints? Symbols);

internal sealed class BoundMethod
{
    // Shared empty projections are read-only after construction; every
    // populated projection is allocated on first use and owned by this method.
    private static readonly HashSet<int> EmptyAddressed = [];
    private static readonly HashSet<BoundOperation> EmptyOmitted = new(ReferenceEqualityComparer.Instance);
    private static readonly Dictionary<BoundOperation, string> EmptyCaptures = new(ReferenceEqualityComparer.Instance);
    private static readonly Dictionary<BoundOperation, BoundCall> EmptyCalls = new(ReferenceEqualityComparer.Instance);
    private static readonly Dictionary<BoundOperation, int[]> EmptyArguments = new(ReferenceEqualityComparer.Instance);

    private HashSet<int>? _addressed;
    private HashSet<BoundOperation>? _omitted;
    private Dictionary<BoundOperation, string>? _captures;
    private Dictionary<BoundOperation, BoundCall>? _calls;
    private Dictionary<BoundOperation, int[]>? _arguments;

    internal MethodSignature Signature { get; }
    internal int? RemovedLocal { get; }
    internal Dictionary<int, BoundOperation[]> Sites { get; } = [];
    internal IReadOnlySet<int> Addressed => _addressed ?? EmptyAddressed;
    internal IReadOnlySet<BoundOperation> Omitted => _omitted ?? EmptyOmitted;
    internal IReadOnlyDictionary<BoundOperation, string> Captures => _captures ?? EmptyCaptures;
    internal IReadOnlyDictionary<BoundOperation, BoundCall> Calls => _calls ?? EmptyCalls;
    internal IReadOnlyDictionary<BoundOperation, int[]> Arguments => _arguments ?? EmptyArguments;

    internal BoundMethod(MethodSignature signature) => Signature = signature;

    internal BoundMethod(IrMethod input, LocalFunctions.Projection? projection)
    {
        Signature = new(input.DisplayName, input.IsInstance, input.ReturnType, input.ReturnMarshal,
            input.Parameters, input.Locals, input.ExceptionRegions, input.Symbols);
        RemovedLocal = projection?.RemovedLocal;
        Sites.EnsureCapacity(input.Blocks.Sum(block => block.Ops.Length));
        foreach (var block in input.Blocks)
        {
            var offsets = block.InstructionOffsets!;
            for (int start = 0, end; start < block.Ops.Length; start = end)
            {
                end = start + 1;
                while (end < block.Ops.Length && offsets[end] == offsets[start]) end++;
                // A synthetic handler input has no CIL site. The handler's
                // ILVariable is bound by VisitTryCatch, including nested filters.
                if (offsets[start] < 0) continue;
                var ops = block.Ops.AsSpan(start, end - start);
                var site = new BoundOperation[ops.Length];
                int index = 0;
                foreach (var op in ops)
                {
                    var bound = BoundOperation.Bind(op);
                    site[index++] = bound;
                    if (op is IrMakeRef { Target: IrLocalReferenceTarget cell })
                        (_addressed ??= []).Add(cell.Index);
                    if (op is IrNewException exception)
                        (_arguments ??= new(ReferenceEqualityComparer.Instance)).Add(bound, ExceptionArguments(exception));
                    if (projection == null) continue;
                    if (projection.Omitted.Contains(op)) (_omitted ??= new(ReferenceEqualityComparer.Instance)).Add(bound);
                    if (projection.Captures.TryGetValue(op, out var name)) (_captures ??= new(ReferenceEqualityComparer.Instance)).Add(bound, name);
                    if (projection.Calls.TryGetValue(op, out var call))
                        (_calls ??= new(ReferenceEqualityComparer.Instance)).Add(bound, (BoundCall)BoundOperation.Bind(call));
                }
                if (ops.Length > 1) BindExpansion(ops, site);
                Sites.Add(offsets[start], site);
            }
        }
    }

    private static int[] ExceptionArguments(IrNewException exception)
    {
        var count = (exception.MessageSlot.HasValue ? 1 : 0) +
            (exception.InnerSlot.HasValue ? 1 : 0) +
            (exception.ParameterSlot.HasValue ? 1 : 0);
        var args = new int[count];
        var index = 0;
        if (exception.MessageSlot is int message) args[index++] = message - exception.Slot;
        if (exception.InnerSlot is int inner) args[index++] = inner - exception.Slot;
        if (exception.ParameterSlot is int parameter) args[index++] = parameter - exception.Slot;
        return args;
    }

    // An intrinsic may lower to several primitive operations. Positive
    // references index source arguments, negative ones identify earlier steps.
    private void BindExpansion(ReadOnlySpan<IrOp> operations, BoundOperation[] site)
    {
        // Preserve the original sorted, unique source-slot order: the numeric
        // argument indices are part of the verified expansion contract.
        var results = new HashSet<int>();
        var inputs = new List<int>();
        foreach (var op in operations)
        {
            foreach (var input in IrOperationInfo.Inputs(op))
                if (!results.Contains(input) && !inputs.Contains(input)) inputs.Add(input);
            if (IrOperationInfo.ResultSlot(op) is int result) results.Add(result);
        }
        inputs.Sort();
        var positions = new Dictionary<int, int>(inputs.Count);
        foreach (var input in inputs) positions[input] = positions.Count;
        for (var i = 0; i < operations.Length; i++)
        {
            var op = operations[i];
            if (op is not IrNewException)
            {
                var args = IrOperationInfo.MappedInputs(op, positions);
                (_arguments ??= new(ReferenceEqualityComparer.Instance)).Add(site[i], args);
            }
            if (IrOperationInfo.ResultSlot(op) is int result) positions[result] = ~i;
        }
    }
}
