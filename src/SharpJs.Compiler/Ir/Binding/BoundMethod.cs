using System.Collections.Immutable;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

// Only the verification boundary can see CFG edges and slot numbers. The
// translator gets a method signature, source positions and bindings by IL site.
internal sealed record MethodSignature(string DisplayName, bool IsInstance, TypeInfo ReturnType,
    MarshalSpec ReturnMarshal, ImmutableArray<IrParameter> Parameters, ImmutableArray<IrLocal> Locals,
    ImmutableArray<IrExceptionRegion> ExceptionRegions, SourceSymbols.MethodPoints? Symbols,
    Modules.ModuleRecord? OwnerModule = null)
{
    internal bool IsConstructor { get; init; }
}

/// <summary>把验证后的操作投影为按 CIL 偏移索引的、无栈槽的方法语义。</summary>
/// <remarks>
/// 同一条指令可扩展为多个操作，按原求值顺序保留。局部函数捕获和调用替换以操作实例为键，
/// 避免值相等的两次求值相互覆盖。ILSpy 访问器只能消费这些投影。
/// </remarks>
internal sealed class BoundMethod
{
    // Shared empty projections are read-only after construction; every
    // populated projection is allocated on first use and owned by this method.
    private static readonly Dictionary<int, BoundMakeRef> EmptyAddressed = [];
    private static readonly HashSet<BoundOperation> EmptyOmitted = new(ReferenceEqualityComparer.Instance);
    private static readonly Dictionary<BoundOperation, string> EmptyCaptures = new(ReferenceEqualityComparer.Instance);
    private static readonly Dictionary<BoundOperation, BoundCall> EmptyCalls = new(ReferenceEqualityComparer.Instance);
    private static readonly Dictionary<BoundOperation, int[]> EmptyArguments = new(ReferenceEqualityComparer.Instance);

    private Dictionary<int, BoundMakeRef>? _addressed;
    private HashSet<BoundOperation>? _omitted;
    private Dictionary<BoundOperation, string>? _captures;
    private Dictionary<BoundOperation, BoundCall>? _calls;
    private Dictionary<BoundOperation, int[]>? _arguments;

    internal MethodSignature Signature { get; }
    internal ILSpySignature? Types { get; init; }
    internal int? RemovedLocal { get; }
    internal Dictionary<int, BoundOperation[]> Sites { get; } = [];
    internal BoundOperation[][] TreeOperations { get; } = [];
    internal IEnumerable<BoundOperation[]> AllSites =>
        TreeOperations.Length == 0 ? Sites.Values : Sites.Values.Concat(TreeOperations);
    /// <summary>按元数据局部索引保留取址契约。ILSpy 复制地址节点时可能不保留原 CIL 区间。</summary>
    internal IReadOnlyDictionary<int, BoundMakeRef> Addressed => _addressed ?? EmptyAddressed;
    internal IReadOnlySet<BoundOperation> Omitted => _omitted ?? EmptyOmitted;
    internal IReadOnlyDictionary<BoundOperation, string> Captures => _captures ?? EmptyCaptures;
    internal IReadOnlyDictionary<BoundOperation, BoundCall> Calls => _calls ?? EmptyCalls;
    internal IReadOnlyDictionary<BoundOperation, int[]> Arguments => _arguments ?? EmptyArguments;

    internal BoundMethod(MethodSignature signature, ImmutableArray<IrOp>[]? tree = null)
    {
        Signature = signature;
        TreeOperations = BindTree(tree, null);
    }

    internal BoundMethod(IrMethod input, LocalFunctions.Projection? projection, IReadOnlySet<int>? includedSites = null)
    {
        if (input.Context is { } set) Types = new(set, input.Instantiation);
        var result = input.AsyncResult ?? input.ReturnType;
        var marshal = input.AsyncResult == null ? input.ReturnMarshal :
            input.ReturnMarshal.PromiseResult ?? MarshallingTable.For(result);
        Signature = new(input.DisplayName, input.IsInstance, result, marshal,
            input.Parameters, input.Locals, input.ExceptionRegions, input.Symbols, input.OwnerModule)
            { IsConstructor = input.IsConstructor };
        RemovedLocal = projection?.RemovedLocal;
        Sites.EnsureCapacity(includedSites?.Count ?? input.Blocks.Sum(block => block.Ops.Length));
        foreach (var block in input.Blocks)
        {
            var offsets = block.InstructionOffsets!;
            for (int start = 0, end; start < block.Ops.Length; start = end)
            {
                end = start + 1;
                while (end < block.Ops.Length && offsets[end] == offsets[start]) end++;
                // A synthetic handler input has no CIL site. The handler's
                // ILVariable is bound by VisitTryCatch, including nested filters.
                if (offsets[start] < 0 || includedSites != null && !includedSites.Contains(offsets[start])) continue;
                Sites.Add(offsets[start], BindSite(block.Ops.AsSpan(start, end - start), projection));
            }
        }
        if (includedSites == null) TreeOperations = BindTree(input.TreeOperations, projection);
    }

    private BoundOperation[][] BindTree(ImmutableArray<IrOp>[]? tree, LocalFunctions.Projection? projection)
    {
        if (tree is not { Length: > 0 }) return [];
        var sites = new BoundOperation[tree.Length][];
        for (int i = 0; i < tree.Length; i++) sites[i] = BindSite(tree[i].AsSpan(), projection);
        return sites;
    }

    private BoundOperation[] BindSite(ReadOnlySpan<IrOp> ops, LocalFunctions.Projection? projection)
    {
        var site = new BoundOperation[ops.Length];
        int index = 0;
        foreach (var op in ops)
        {
            var bound = BoundOperation.Bind(op);
            site[index++] = bound;
            if (bound is BoundMakeRef { Target: IrLocalReferenceTarget cell } address)
                (_addressed ??= []).TryAdd(cell.Index, address);
            if (op is IrNewException exception)
                (_arguments ??= new(ReferenceEqualityComparer.Instance)).Add(bound, ExceptionArguments(exception));
            if (projection == null) continue;
            if (projection.Omitted.Contains(op)) (_omitted ??= new(ReferenceEqualityComparer.Instance)).Add(bound);
            if (projection.Captures.TryGetValue(op, out var name)) (_captures ??= new(ReferenceEqualityComparer.Instance)).Add(bound, name);
            if (projection.Calls.TryGetValue(op, out var call))
                (_calls ??= new(ReferenceEqualityComparer.Instance)).Add(bound, (BoundCall)BoundOperation.Bind(call));
        }
        if (ops.Length > 1) BindExpansion(ops, site);
        return site;
    }

    private static int[] ExceptionArguments(IrNewException exception)
    {
        var args = IrOperationInfo.Inputs(exception);
        for (var i = 0; i < args.Length; i++) args[i] -= exception.Slot;
        return args;
    }

    /// <summary>核实目标地址仅在工厂返回后用于写回。内联 default 时才能省略这次写入。</summary>
    internal bool StoresFactoryResult(BoundOperation[] site)
    {
        if (site is not [.., BoundRuntimeCall or BoundCall or BoundCopy, BoundStoreIndirect store] ||
            !Arguments.TryGetValue(store, out var operands) || operands is not [0, var value] ||
            value != ~(site.Length - 2)) return false;
        for (int i = 0; i < site.Length - 1; i++)
            if (!Arguments.TryGetValue(site[i], out var inputs) || inputs.Contains(0)) return false;
        return true;
    }

    /// <summary>确认展开只给直接调用穿插常量。每个原始操作数必须按求值顺序使用一次。</summary>
    internal bool PassesInputsOnce(BoundOperation[] site, int first, int count)
    {
        if (site[^1] is not (BoundRuntimeCall { DispatchSlot: null, CallbackSlot: null } or
                BoundCall { DispatchSlot: null, Target: IrBoundCallTarget }) ||
            !Arguments.TryGetValue(site[^1], out var inputs)) return false;
        for (int i = 0; i < site.Length - 1; i++)
            if (site[i] is not BoundLoadConst) return false;
        foreach (int input in inputs)
            if (input >= 0 && input != first++) return false;
        return first == count;
    }

    /// <summary>只有展开的首次解引用使用输入零，其余步骤只使用该次读取的结果或其他输入。</summary>
    internal bool ReadsAddressOnce(BoundOperation[] site)
    {
        if (Arguments[site[0]] is not [0]) return false;
        for (int i = 1; i < site.Length; i++)
            if (Arguments[site[i]].Contains(0)) return false;
        return true;
    }

    /// <summary>只读接收者按原序使用一次，后续附加项都必须是编译器提供的常量。</summary>
    internal bool ReadsReceiverWithConstants(BoundOperation[] site)
    {
        if (site.Length < 2 || Arguments[site[0]] is not [0] ||
            !Arguments.TryGetValue(site[^1], out var inputs) || inputs.Length != site.Length - 1) return false;
        for (int i = 0; i < inputs.Length; i++)
            if (inputs[i] != ~i || i > 0 && site[i] is not BoundLoadConst) return false;
        return true;
    }

    // An intrinsic may lower to several primitive operations. Non-negative
    // references index source arguments, negative ones identify earlier steps.
    private void BindExpansion(ReadOnlySpan<IrOp> operations, BoundOperation[] site)
    {
        var operands = ExpansionOperands(operations);
        for (int i = 0; i < operations.Length; i++)
            if (operations[i] is not IrNewException)
                (_arguments ??= new(ReferenceEqualityComparer.Instance)).Add(site[i], operands[i]);
    }

    /// <summary>直接调用与委托体共用操作数投影。非负数表示输入参数，负数取反后是前序操作索引。</summary>
    /// <remarks>外层 IL 站点只知道消费的栈区间。独立调用体已知全部形参，即使某项未被读取，后续参数也不能前移。</remarks>
    internal static int[][] ExpansionOperands(ReadOnlySpan<IrOp> operations, int parameterCount = 0)
    {
        // Preserve the original sorted, unique source-slot order: the numeric
        // argument indices are part of the verified expansion contract.
        var results = new HashSet<int>();
        var inputs = new SortedSet<int>();
        for (int i = 0; i < parameterCount; i++) inputs.Add(i);
        var operands = new int[operations.Length][];
        for (var i = 0; i < operations.Length; i++)
        {
            var op = operations[i];
            operands[i] = IrOperationInfo.Inputs(op);
            foreach (var input in operands[i])
                if (!results.Contains(input)) inputs.Add(input);
            if (IrOperationInfo.ResultSlot(op) is int result) results.Add(result);
        }
        var positions = new Dictionary<int, int>(inputs.Count);
        foreach (var input in inputs) positions[input] = positions.Count;
        for (var i = 0; i < operations.Length; i++)
        {
            var op = operations[i];
            if (op is not IrNewException)
            {
                var args = operands[i];
                for (var j = 0; j < args.Length; j++) args[j] = positions[args[j]];
            }
            if (IrOperationInfo.ResultSlot(op) is int result) positions[result] = ~i;
        }
        return operands;
    }
}
