namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalArrayAccess
{
    /// <summary>只用于读写的元素地址。位置在 ldelema 处确定，元素值仍在各次 ldind 处读取。</summary>
    private sealed record ElementAddress(List<StLoc> Stores, StLoc Definition, List<Instruction> Uses,
        Instruction? Local, IrArrayLayout? Layout, bool Bounded, bool StableIndex, InputGuard? Guard,
        bool AcrossBlocks = false);

    private List<ElementAddress>? _addresses;
    private Dictionary<ILVariable, List<Instruction>>? _indirect;
    private List<(List<StLoc> Block, StLoc Check, Instruction? Local)>? _checks;
    private List<List<StLoc>>? _updates;

    private static ILVariable? IndirectTarget(ILInstruction node) => node is Instruction
        { Operation: BoundLoadIndirect { NeedsClone: false } or BoundStoreIndirect { NeedsClone: false },
          Children: [LdLoc { IsAddress: false } read, ..] } ? read.Variable : null;

    private List<Instruction> IndirectUses(ILVariable cell)
    {
        _indirect ??= [];
        if (!_indirect.TryGetValue(cell, out var uses)) _indirect.Add(cell, uses = []);
        return uses;
    }

    /// <summary>只接受所有使用点都在取址之后且没有逃逸的地址。传给其它方法的 ref 仍保留引用单元。</summary>
    private void ObserveAddresses(ILBlock block)
    {
        var stores = block.Statements;
        bool hasWrites = false;
        for (int i = 0; i < stores.Count; i++)
        {
            var store = stores[i];
            if (i > 0 && store is { Variable: null, Value: Instruction { Operation: BoundStoreElem or BoundStoreIndirect } })
                hasWrites = true;
            // 模块内的实参证明晚于第一次局部分析。独立检查的操作数已是稳定变量或常量，
            // 只有这时才可以用所有调用点共同的长度下界消除它。
            if (store is { Variable: null, Value: Instruction
                    { Operation: BoundRuntimeCall { Operation: RuntimeOp.CheckArrayIndex },
                      Children: [LdLoc { IsAddress: false } or Instruction { Operation: BoundCapture
                          { Access: CaptureAccess.Load, ReadOnly: true } }, var offset] } check } &&
                offset is LdLoc { IsAddress: false, Variable.AddressCount: 0 } or
                    Instruction { Operation: BoundLoadConst { Value: int } })
            {
                var input = check.Children[0];
                if (_inputs != null && _inputs.TryGetValue(input, out var argument) &&
                    WithinMinimum(offset, argument.Minimum))
                    (_checks ??= []).Add((stores, store, null));
                else if (Origin(input) is { } vector && ReferenceFacts.NonNull(input) && InBounds(vector, offset))
                    (_checks ??= []).Add((stores, store, vector));
                continue;
            }
            if (store is not { Variable: { StackType: StackType.ManagedRef, IsSingleDefinition: true, LoadCount: > 0 } cell,
                Value: Instruction { Operation: BoundArrayElemRef { CloneStruct: false } address,
                    Children: [var receiver, var index] } }) continue;

            var source = Origin(receiver);
            IrArrayLayout? layout = null;
            bool bounded = false;
            if (source != null)
            {
                layout = (source.Operation as BoundNewArray)?.Layout ?? ResultLayout(source);
                bounded = ReferenceFacts.NonNull(receiver) && (InBounds(source, index) || InGuardedRange(source, index, out _));
            }
            else if (_inputs != null && _inputs.TryGetValue(receiver, out var parameter))
            {
                layout = parameter.Layout;
                bounded = WithinMinimum(index, parameter.Minimum);
            }
            else layout = InboundView(receiver);
            // 普通对象数组的可写地址有精确元素类型检查。只有实际分配与取址类型相同才能跳过。
            bool exact = layout is { HasReferenceElements: true } && ReferenceFacts.ExactAddress(function, layout, address);
            if (address.ExpectedElementType != null && !exact ||
                address.Storage.ViewElement == null && !(bounded && (exact || layout!.HasScalarElements))) continue;

            // 可空复合赋值会把读写分隔在条件表达式两侧。只有唯一取址支配全部读取、数组不逃逸、
            // 下标固定时才跨块复用位置。待整棵树访问完再检查读写计数，不能把部分观察当成证明。
            if (bounded && cell.DeclareAtStore && layout is { HasScalarElements: true } &&
                index is Instruction { Operation: BoundLoadConst { Value: int } } &&
                receiver is Instruction { Operation: BoundCapture { Access: CaptureAccess.Load, ReadOnly: true } } or
                    LdLoc { IsAddress: false, Variable: { StableObject: true, WrittenByCapture: false } })
            {
                (_addresses ??= []).Add(new(stores, store, IndirectUses(cell), source, layout, true, true, null, true));
                continue;
            }

            List<Instruction> uses = [];
            for (int j = i + 1; j < stores.Count && uses.Count < cell.LoadCount; j++) Observe(stores[j].Value);
            if (block.Exit.End is MethodReturn) Observe(block.Exit);
            if (uses.Count != cell.LoadCount) continue;
            if (exact) CountUse(receiver);
            bool stable = StableIndex(index) != null;
            (_addresses ??= []).Add(new(stores, store, uses, receiver is LdLoc ? source : null, layout, bounded, stable,
                GuardFor(receiver, index)));

            void Observe(ILInstruction node)
            {
                if (node is ExpressionFactoryValue or ContainerValue) return;
                if (IndirectTarget(node) == cell) uses.Add((Instruction)node);
                foreach (var child in node.Children) Observe(child);
            }
        }
        if (hasWrites) (_updates ??= []).Add(stores);
    }

    private bool ReplaceAddresses(HashSet<Instruction> local)
    {
        bool changed = false;
        if (_checks != null)
            foreach (var (block, check, vector) in _checks)
                if (vector == null || local.Contains(vector))
                {
                    block.Remove(check);
                    function.Rewrites++;
                    changed = true;
                }
        if (_addresses == null) return changed;
        foreach (var plan in _addresses)
        {
            bool bounded = plan.Guard is { Valid: true } || plan.Bounded && (plan.Local == null || local.Contains(plan.Local));
            if (plan.AcrossBlocks && (!bounded || plan.Uses.Count != plan.Definition.Variable!.LoadCount)) continue;
            var address = (BoundArrayElemRef)((Instruction)plan.Definition.Value).Operation;
            if (!bounded && address.Storage.ViewElement == null) continue;
            ReplaceAddress(plan, address, bounded);
            changed = true;
        }
        return changed;
    }

    /// <summary>先求数组，再求下标，最后验证位置。即使只有一次写入，异常也必须先于右值的副作用。</summary>
    private void ReplaceAddress(ElementAddress plan, BoundArrayElemRef address, bool bounded)
    {
        var definition = plan.Definition;
        var position = plan.Stores.IndexOf(definition);
        var array = definition.Value.Children[0];
        var index = definition.Value.Children[1];
        if (array is not Instruction { Operation: BoundCapture { Access: CaptureAccess.Load, ReadOnly: true } } &&
            (array is not LdLoc { IsAddress: false, Variable: { StableObject: true } binding } ||
             binding.Kind != VariableKind.Parameter && !binding.DeclareAtStore))
            array = Save(array);
        if (!bounded)
        {
            var check = new Instruction(new BoundRuntimeCall(StackType.Int32, RuntimeOp.CheckArrayIndex, 2, false),
                StackType.Int32, [Copy(array), index], definition.Value.Origin);
            if (plan.StableIndex) plan.Stores.Insert(position++, new StLoc(null, check, definition.Origin));
            else index = Save(check);
        }
        else if (!plan.StableIndex) index = Save(index);
        plan.Stores.RemoveAt(position);

        // 取址类型只能证明元素宽度。经 object 转换的有符号和无符号视图可以共享存储，
        // 分配点或入站验证给出实际布局后，才可省略符号恢复或依赖无符号读取。
        var storage = plan.Layout?.Storage;
        foreach (var use in plan.Uses)
        {
            if (use.Operation is BoundLoadIndirect load)
            {
                var coercion = address.Storage.LoadCoercion;
                if (storage is { ViewElement: not null } view) coercion = view.ReadCoercion(coercion);
                use.Rewrite(new BoundLoadElem(load.Type, false, coercion, ArrayAccess.Direct, storage),
                    [Copy(array), Copy(index)]);
            }
            else
            {
                var store = (BoundStoreIndirect)use.Operation;
                use.Rewrite(new BoundStoreElem(false, store.Marshal, storage ?? address.Storage),
                    [Copy(array), Copy(index), use.Children[1]]);
            }
        }
        function.Rewrites++;

        LdLoc Save(ILInstruction value)
        {
            var temporary = new ILVariable(VariableKind.StackSlot, value.ResultType!.Value)
            {
                InitializedBeforeUse = true, DeclareAtStore = true, SnapshotReason = "array position"
            };
            function.Temporaries.Add(temporary);
            plan.Stores.Insert(position++, new StLoc(temporary, value, definition.Origin));
            return new LdLoc(temporary, value.Origin);
        }

        static ILInstruction Copy(ILInstruction value) => value is LdLoc load
            ? new LdLoc(load.Variable, load.Origin)
            : new Instruction(((Instruction)value).Operation, value.ResultType, [], value.Origin);
    }
}
