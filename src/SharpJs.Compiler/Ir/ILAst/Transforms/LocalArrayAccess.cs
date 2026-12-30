using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在局部声明支配所有读取时直接访问固定长度向量。只有所有引用都留在数组指令中才省略布局登记。</summary>
/// <remarks>取址、作为参数传递、装箱或返回都可能观察到元素身份或协变规则。数值视图中没有
/// undefined，动态下标只读取一次即可判断越界。写入则必须在右值求值后检查，未证明时保留原操作。</remarks>
internal sealed class LocalArrayAccess(StructuredMethodIr function) : LexicalFlowVisitor
{
    private readonly Dictionary<ILVariable, Instruction> _origins = [];
    private readonly Dictionary<ILVariable, int> _localUses = [];
    private readonly HashSet<(ILVariable Index, Instruction Array)> _limits = [];

    internal void Run()
    {
        Visit(function.Body, Root);
        // 同一分配点可以经多个临时变量传递。任何一个别名逃逸，后续调用都可能需要数组身份。
        var candidates = _origins.Values.ToHashSet();
        foreach (var (variable, allocation) in _origins)
            if (variable.LoadCount != _localUses.GetValueOrDefault(variable)) candidates.Remove(allocation);
        foreach (var array in candidates) OptimizeAllocation(array);
    }

    private Instruction? Origin(ILInstruction value) => value switch
    {
        Instruction { Operation: BoundNewArray { Rank: 1, Layout.TypedArrayCtor: not null } } array => array,
        LdLoc { IsAddress: false } load => _origins.GetValueOrDefault(load.Variable),
        _ => null
    };

    private void CountUse(ILInstruction value)
    {
        if (value is LdLoc load) _localUses[load.Variable] = _localUses.GetValueOrDefault(load.Variable) + 1;
    }

    protected override void ReadIterationSource(ILInstruction array, Scope scope)
    {
        Read(array, scope);
        if (Origin(array) != null) CountUse(array);
    }

    protected override void VisitForBody(For loop, Scope scope)
    {
        if (LoopRecovery.ArrayLimit(loop) is { } limit && Origin(limit) is { } array)
            WithLimit(loop.Start.Variable!, array, () => Visit(loop.Body, scope));
        else Visit(loop.Body, scope);
    }

    protected override void WithFact(Transfer test, bool positive, Action visit)
    {
        // (uint)i < (uint)array.Length 同时排除了负数。普通有符号比较不能单独证明下界。
        if (test is { End: Comparison { OperandType: StackType.Int32 } cmp, Children: [var left, var right] })
        {
            if (cmp.Kind == (positive ? IrCmpKind.GtUn : IrCmpKind.LeUn))
                (left, right) = (right, left);
            else if (cmp.Kind != (positive ? IrCmpKind.LtUn : IrCmpKind.GeUn))
            {
                visit();
                return;
            }
            if (left is LdLoc { IsAddress: false, Variable: { AddressCount: 0 } index } &&
                (index.Kind == VariableKind.Parameter ? index.StoreCount == 0 : index.IsSingleDefinition && index.DeclareAtStore) &&
                right is Instruction { Operation: BoundConv { Kind: IrConvKind.I4 or IrConvKind.U4 },
                    Children: [Instruction { Operation: BoundArrayLength, Children: [LdLoc receiver] }] } &&
                Origin(receiver) is { } array)
            {
                WithLimit(index, array, visit);
                return;
            }
        }
        visit();
    }

    private void WithLimit(ILVariable index, Instruction array, Action visit)
    {
        bool added = _limits.Add((index, array));
        visit();
        if (added) _limits.Remove((index, array));
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (ReadConditional(instruction, scope)) return;
        if (instruction is ContainerValue region) Visit(region.Body, scope);
        foreach (var child in instruction.Children) Read(child, scope);
        if (instruction is StLoc { Variable: { IsSingleDefinition: true, DeclareAtStore: true } variable } store &&
            Origin(store.Value) is { } source)
        {
            _origins[variable] = source;
            CountUse(store.Value);
            return;
        }
        if (instruction is not Instruction
            { Operation: BoundLoadElem or BoundStoreElem or BoundArrayLength, Children: [var receiver, ..] } use ||
            Origin(receiver) is not { } array) return;
        if (receiver is LdLoc) CountUse(receiver);
        else OptimizeAllocation(array);

        if (use.Operation is BoundArrayLength) return;
        var allocation = (BoundNewArray)array.Operation;
        var subscript = use.Children[1];
        bool inRange = Constant(array.Children[0]) is int length &&
            Constant(subscript) is int index && index >= 0 && index < length ||
            subscript is LdLoc counter && _limits.Contains((counter.Variable, array));
        if (use.Operation is BoundStoreElem { CloneStruct: false } write && inRange)
            Rewrite(use, write with { Direct = true });
        if (use.Operation is BoundLoadElem { CloneStruct: false } read)
            Rewrite(use, read with
            {
                Access = inRange ? ArrayAccess.Direct : ArrayAccess.Checked,
                CoerceKind = allocation.Layout.Storage.ReadCoercion(read.CoerceKind)
            });
    }

    private static int? Constant(ILInstruction value) =>
        value is Instruction { Operation: BoundLoadConst { Value: int number } } ? number : null;

    private void OptimizeAllocation(Instruction array)
    {
        var allocation = (BoundNewArray)array.Operation;
        Rewrite(array, allocation with { Access = Constant(array.Children[0]) >= 0 ? ArrayAccess.Direct : ArrayAccess.Checked });
    }

    private void Rewrite(Instruction instruction, BoundOperation operation)
    {
        instruction.RewriteStorage(operation);
        function.Rewrites++;
    }
}
