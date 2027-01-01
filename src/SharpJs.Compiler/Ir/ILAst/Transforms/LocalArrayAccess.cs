using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在局部声明支配所有读取时直接访问固定长度向量。只有所有引用都留在数组指令中才省略布局登记。</summary>
/// <remarks>作为参数传递、装箱或返回都可能观察到元素身份或协变规则。数值视图中没有
/// undefined，动态下标只读取一次即可判断越界。写入则必须在右值求值后检查，未证明时保留原操作。</remarks>
internal sealed partial class LocalArrayAccess(StructuredMethodIr function) : LexicalFlowVisitor
{
    private readonly Dictionary<ILVariable, Instruction> _origins = [];
    private readonly Dictionary<ILVariable, int> _localUses = [];
    private readonly HashSet<(ILVariable Index, Instruction Array)> _limits = [];
    private Dictionary<ILVariable, Int32Range>? _counters;
    private HashSet<(Instruction Call, int Index)>? _borrowed;
    private Dictionary<ILInstruction, (IrArrayLayout Layout, int Minimum)>? _inputs;
    private List<(ILInstruction Parent, int Position)>? _literalReads;

    /// <summary>注册已验证只借用向量存储的内联操作。其余调用仍按可能观察 CLR 数组身份处理。</summary>
    internal void Borrow(Instruction call, int inputCount, int first = 0)
    {
        for (int i = 0; i < inputCount; i++) (_borrowed ??= []).Add((call, first + i));
    }

    internal void Inputs(List<ILInstruction> receivers, IrArrayLayout layout, int minimum)
    {
        foreach (var receiver in receivers)
            (_inputs ??= new(ReferenceEqualityComparer.Instance))[receiver] = (layout, minimum);
    }

    internal static bool ElementAccess(ILInstruction use) => use is Instruction
        { Operation: BoundLoadElem or BoundPostfixElement or BoundStoreElem or BoundArrayLength or
            BoundRuntimeCall { Operation: RuntimeOp.CheckArrayIndex } };

    /// <summary>共享空向量的元素布局可由已绑定的闭合工厂确定。身份是否可消去仍由所有读点决定。</summary>
    internal static IrArrayLayout? EmptyLayout(ILInstruction value) => value is Instruction
    {
        Operation: BoundCall { RuntimeOperation: RuntimeOp.EmptyArray, DispatchSlot: null,
            Target: IrBoundCallTarget { ArrayFactory: { HasScalarElements: true } layout } },
        Children: []
    } ? layout : null;

    internal void Run()
    {
        Visit(function.Body, Root);
        // 同一分配点可以经多个临时变量传递。任何一个别名逃逸，后续调用都可能需要数组身份。
        var candidates = _origins.Values.ToHashSet();
        foreach (var (variable, allocation) in _origins)
            if (variable.LoadCount != _localUses.GetValueOrDefault(variable)) candidates.Remove(allocation);
        RequireLocalSlices(candidates);
        foreach (var array in candidates) OptimizeAllocation(array);
        CompleteMaterializations(candidates);
        if (_origins.Count > 0 && VectorInitializer.Complete(function))
        {
            var variables = new VariableAnalysis(function);
            variables.Recount();
            // 连续写完的局部向量可能只剩下一次读取。仍由内联器保证该读点必经且求值次序不变。
            if (_literalReads != null)
            {
                new ILInlining.Neighbors(function, _ => false).Run();
                variables.Recount();
            }
        }
        if (_literalReads != null)
        {
            bool selected = false;
            foreach (var (parent, position) in _literalReads)
                if (position < parent.Children.Length && VectorInitializer.Select(parent.Children[position]) is { } value)
                {
                    parent.Children[position] = value;
                    function.Rewrites++;
                    selected = true;
                }
            if (selected) new VariableAnalysis(function).Recount();
        }
        _entryChecks?.Apply(function);
    }

    private Instruction? Origin(ILInstruction value) => value switch
    {
        Instruction { Operation: BoundNewArray { Rank: 1, Layout: { HasScalarElements: true } or
            { HasReferenceElements: true } } } array => array,
        Instruction { Operation: BoundCall { RuntimeOperation: RuntimeOp.SequenceToArray, DispatchSlot: null,
            Target: IrBoundCallTarget { ArrayFactory.HasScalarElements: true } } } result => result,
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
        if (Origin(array) is not { } allocation) return;
        if (array is LdLoc) CountUse(array);
        else OptimizeAllocation(allocation);
    }

    protected override void VisitForBody(For loop, Scope scope)
    {
        if (Int32Range.Iterations(loop, _counters) is { } range) (_counters ??= [])[loop.Start.Variable!] = range;
        if (LoopRecovery.ArrayLimit(loop) is { } limit)
        {
            if (loop.Start.Variable!.LoopScoped && !ReferenceFacts.NonNull(limit) && VectorStorage(limit) != null)
                (_entryChecks ??= new()).Add(loop, limit);
            WithLimit(loop.Start.Variable!, limit, () => Visit(loop.Body, scope));
        }
        else Visit(loop.Body, scope);
        _counters?.Remove(loop.Start.Variable!);
    }

    protected override void WithFact(Transfer test, bool positive, Action visit)
    {
        if (LengthFacts.Minimum(test, positive) is { Minimum: > 0 } bound &&
            LengthFacts.VectorReceiver(bound.Value) is { } array)
        {
            WithLimit(null, array, visit, bound.Minimum);
            return;
        }
        if (Int32Range.CheckedIndex(test, positive) is (var index, var limit, true) &&
            LengthFacts.Vector(limit) is LdLoc { IsAddress: false } receiver)
        {
            WithLimit(index, receiver, visit);
            return;
        }
        visit();
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is Instruction { Operation: BoundLoadElem or BoundStoreElem or BoundArrayElemRef or
            BoundRuntimeCall { Operation: RuntimeOp.CheckArrayIndex } }) _positionsSeen++;
        if (_guard != null) ObserveGuardedAccess(instruction);
        if (ReadConditional(instruction, scope)) return;
        if (instruction is ContainerValue region) Visit(region.Body, scope);
        if (IndirectTarget(instruction) is { IsSingleDefinition: true, DeclareAtStore: true,
                Definitions: [{ Value: Instruction { Operation: BoundArrayElemRef } }] } cellRef)
            IndirectUses(cellRef).Add((Instruction)instruction);
        // 紧邻取址的 ldind.ref 在同一位置执行范围检查。只有实际元素和地址类型相同，
        // 才能消除可写地址的协变检查。保留下标表达式本身的求值。
        if (instruction is Instruction { Operation: BoundLoadIndirect { Type: StackType.Object, NeedsClone: false },
                Children: [Instruction { Operation: BoundArrayElemRef addressOp, Children: [var target, _] } cell] } read &&
            Origin(target) is { Operation: BoundNewArray { Layout.HasReferenceElements: true } reference } &&
            ReferenceFacts.ExactAddress(function, reference.Layout, addressOp))
        {
            read.Rewrite(new BoundLoadElem(StackType.Object, false, addressOp.Storage.LoadCoercion), cell.Children);
            function.Rewrites++;
        }
        for (int i = 0; i < instruction.Children.Length; i++)
        {
            var child = instruction.Children[i];
            Read(child, scope);
            if (child is Instruction { Operation: BoundLoadElem { CloneStruct: false }, Children:
                    [var inputArray, Instruction { Operation: BoundLoadConst { Value: int } }] } &&
                (inputArray is ArrayValues || Origin(inputArray) is { Operation: BoundNewArray }))
                (_literalReads ??= []).Add((instruction, i));
        }
        if (instruction is Instruction { Operation: BoundCall { RuntimeOperation: RuntimeOp.SequenceToArray,
                DispatchSlot: null } } sequence) sequence.NonNullResult = true;
        if (_borrowed != null && instruction is Instruction { Operation: BoundCall or
            BoundCapture { Access: CaptureAccess.Declare, ReadOnly: true } } call)
        {
            bool handled = false;
            for (int i = 0; i < call.Children.Length; i++)
                if (_borrowed.Contains((call, i)) && Origin(call.Children[i]) is { } vector)
                {
                    handled = true;
                    if (call.Children[i] is LdLoc) CountUse(call.Children[i]);
                    else OptimizeAllocation(vector);
                }
            if (handled) return;
        }
        if (instruction is StLoc { Variable: { IsSingleDefinition: true, DeclareAtStore: true } variable } store &&
            (Origin(AllocatedArm(store.Value)) ?? SliceOrigin(store.Value)) is { } source)
        {
            _origins[variable] = source;
            CountUse(AllocatedArm(store.Value));
            return;
        }
        if (instruction.Children is not [var receiver, ..]) return;
        if (_inputs != null && _inputs.TryGetValue(receiver, out var parameter) &&
            instruction is Instruction access && ElementAccess(access))
        {
            if (receiver is LdLoc input) input.NonNull = true;
            else if (receiver is Instruction capture) capture.NonNullResult = true;
            if (access.Operation is BoundLoadElem or BoundStoreElem)
                RewriteElement(access, parameter.Layout, WithinMinimum(access.Children[1], parameter.Minimum));
            return;
        }
        if (Origin(receiver) is not { } array) return;
        var allocation = array.Operation as BoundNewArray;
        var layout = allocation?.Layout ?? ResultLayout(array);
        // 未证明的写入必须同时保留原操作和分配时的 CLR 布局。因此在计入局部使用、
        // 传播端点事实或直接改写之前退出，让所有别名共同阻止消除布局。
        if (layout.HasReferenceElements && instruction is Instruction { Operation: BoundStoreElem write } &&
            !ReferenceFacts.AcceptsElement(function, layout, write, instruction.Children[2])) return;
        // 惰性投影只从 GetIterator 读取源。该协议按实际视图处理 uint 和 ulong，
        // 不观察向量的 CLR 身份，其他引用仍须通过统一的逃逸检查。
        if (instruction is Instruction { Operation: BoundCall query } && layout.TypedArrayCtor != null &&
            function.Bindings?.Runtime?.QueryProjection(query) != null)
        {
            if (receiver is LdLoc) CountUse(receiver);
            else OptimizeAllocation(array);
            return;
        }
        // 判空只观察引用。元素地址和固定指针能读写底层存储，但不能将数组本身交给调用方。
        // 原生整数仍须登记整数的字节格式，防止 fixed 将 Float64 的二进制表示当成整数。
        bool address = instruction is Instruction { Operation: BoundArrayElemRef { CloneStruct: false } }
            && layout.HasScalarElements || layout.TypedArrayCtor != null && instruction is Instruction
                { Operation: BoundRuntimeCall { Operation: RuntimeOp.MemoryGetPinnableReference or RuntimeOp.MemoryPinnedReference } };
        bool observation = instruction is Transfer { End: Predicate { ConditionType: StackType.Object } } ||
            address && !layout.Storage.RequiresByteConversion;
        if (!observation && !ElementAccess(instruction)) return;
        if (receiver is LdLoc) CountUse(receiver);
        else OptimizeAllocation(array);

        if (observation || instruction is not Instruction use || use.Operation is BoundArrayLength ||
            !ReferenceFacts.NonNull(receiver)) return;
        var subscript = use.Children[1];
        bool inRange = InBounds(array, subscript);
        // 分配点的长度只对未传出的引用保持有效。宿主可能对普通数组执行 pop，
        // 也可能转移 TypedArray 的缓冲区。等所有别名检查完毕再省掉边界检查。
        bool fromEnd = false;
        if (!inRange) inRange = InGuardedRange(array, subscript, out fromEnd);
        if (inRange && receiver is LdLoc)
            (_bounded ??= []).Add((array, use, layout, fromEnd));
        else RewriteElement(use, layout, inRange);
    }

    /// <summary>合并初始化后第一个子节点是元素值，单元素向量也不能将它误作长度。</summary>
    internal static bool InBounds(Instruction array, BoundNewArray allocation, ILInstruction subscript,
        IReadOnlyDictionary<ILVariable, Int32Range>? counters = null) =>
        allocation.InitializerCount > 0
            ? Int32Range.Of(subscript, counters: counters) is { Min: >= 0 } offset && offset.Max < allocation.InitializerCount
            : Int32Range.InBounds(array.Children[0], subscript, counters);

    private bool InBounds(Instruction array, ILInstruction subscript) =>
        subscript is LdLoc counter && _limits.Contains((counter.Variable, array)) ||
        (array.Operation is BoundNewArray allocation
            ? InBounds(array, allocation, subscript, _counters)
            : _slices != null && _slices.TryGetValue(array, out var slice) && WithinMinimum(subscript, slice.End - slice.Start));

    private bool WithinMinimum(ILInstruction index, int minimum) =>
        Int32Range.Of(index, counters: _counters) is { Min: >= 0 } range && range.Max < minimum;

    private void RewriteElement(Instruction use, IrArrayLayout layout, bool inRange)
    {
        if (use.Operation is BoundStoreElem { CloneStruct: false } write && inRange)
            Rewrite(use, write with { DirectStorage = layout.Storage });
        // 普通数组中的 null 是有效元素。越界不能用 ?? 与该值合并，仍由原操作检查。
        if (use.Operation is BoundLoadElem { CloneStruct: false } read && (inRange || layout.TypedArrayCtor != null))
            Rewrite(use, read with
            {
                Access = inRange || read.Access == ArrayAccess.Direct ? ArrayAccess.Direct : ArrayAccess.Checked,
                Storage = layout.Storage,
                CoerceKind = layout.TypedArrayCtor == null ? read.CoerceKind : layout.Storage.ReadCoercion(read.CoerceKind)
            });
    }

    // 条件初始化只在一臂分配时，另一路的 null 不改变元素布局。
    // 这项事实不能同时证明非空，仍须由使用点所在的分支证明可直接访问。
    private static ILInstruction AllocatedArm(ILInstruction value) => value switch
    {
        ConditionalValue { WhenTrue: Instruction { Operation: BoundLoadConst { Value: null } } } c => c.WhenFalse,
        ConditionalValue { WhenFalse: Instruction { Operation: BoundLoadConst { Value: null } } } c => c.WhenTrue,
        _ => value
    };

    private void OptimizeAllocation(Instruction array)
    {
        if (_slices != null && _slices.TryGetValue(array, out var slice))
        {
            MaterializeSlice(array, slice);
            return;
        }
        if (array.Operation is not BoundNewArray allocation)
        {
            (_materializations ??= []).Add(array);
            return;
        }
        Rewrite(array, allocation with { Access = allocation.InitializerCount > 0 || Int32Range.Of(array.Children[0]) is { Min: >= 0 }
            ? ArrayAccess.Direct : ArrayAccess.Checked });
    }

    private void Rewrite(Instruction instruction, BoundOperation operation)
    {
        if (instruction.Operation == operation) return;
        instruction.Rewrite(operation);
        function.Rewrites++;
    }
}
