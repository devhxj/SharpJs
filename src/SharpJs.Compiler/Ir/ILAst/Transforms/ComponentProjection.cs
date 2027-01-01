namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>把只按固定位置读取的局部元组、只读对象和引用数组拆为按构造顺序求值的独立分量。</summary>
/// <remarks>每次读取仍返回同一分量，允许修改引用指向的对象。容器本身一旦逃逸、
/// 有动态下标、元素被替换或需要隔离结构体副本，就必须保留原始存储。</remarks>
internal sealed partial class ComponentProjection(StructuredMethodIr function) : LexicalFlowVisitor
{
    private readonly record struct Use(ILInstruction Parent, int Operand, int Field);
    private sealed record Candidate(List<StLoc> Block, StLoc Store, int Count, IrArrayLayout? Array = null,
        ObjectComponents.Layout? Object = null)
    {
        internal List<StLoc> Writes { get; } = [];
        internal bool Complete => Array == null || Writes.Count == Count;
        internal List<Use> Reads { get; } = [];
    }

    private readonly Dictionary<ILVariable, Candidate> candidates = [];
    private readonly List<Candidate> definitions = [];
    private readonly Dictionary<ILVariable, List<Use>> projections = [];
    private readonly Dictionary<ILInstruction, Use> receivers = [];
    private readonly Dictionary<ILInstruction, (StLoc Store, List<StLoc> Block)> aliases = [];
    private bool changed;
    private bool exposedObject;

    /// <summary>外层容器拆分后，内层对象才能证明所有读取都只取分量。每次重试至少移除了一次构造。</summary>
    internal static bool Run(StructuredMethodIr tree)
    {
        var pass = new ComponentProjection(tree);
        pass.ProjectComponents();
        if (!pass.changed) return false;
        while (pass.exposedObject)
        {
            var variables = new VariableAnalysis(tree);
            variables.Recount();
            if (new StableAliases(tree).Run()) variables.Recount();
            pass = new(tree);
            pass.ProjectComponents();
        }
        return true;
    }

    private void ProjectComponents()
    {
        function.Body = RecoverIterations(function.Body!);
        Visit(function.Body, Root);
        // 后一个容器可以直接用前一个容器的分量初始化。先改写前者的读点，
        // 再从后者摘下构造实参，避免改写已脱离树的父节点。
        foreach (var candidate in definitions)
            if (candidate.Complete && candidate.Reads.Count + candidate.Writes.Count == candidate.Store.Variable!.LoadCount)
                Split(candidate);
    }

    protected override void VisitStores(List<StLoc> stores, Scope scope)
    {
        foreach (var store in stores)
        {
            Read(store, scope);
            // 直到最后一次初始化写入才允许替换读取。任何提前读、重复写或其他块中的写入
            // 都会使引用计数不匹配。子数组可在这些写入之间独立初始化，不能移动它的副作用。
            if (store is { Variable: null, Value: Instruction { Operation: BoundStoreElem write,
                    Children: [LdLoc receiver, Instruction { Operation: BoundLoadConst { Value: int offset } },
                        var value] } } &&
                candidates.TryGetValue(receiver.Variable, out var array) && array.Block == stores &&
                !array.Complete && offset == array.Writes.Count &&
                ReferenceFacts.AcceptsElement(function, array.Array!, write, value))
                array.Writes.Add(store);
            if (store.Variable is not { IsSingleDefinition: true, DeclareAtStore: true, LoadCount: > 0 } slot) continue;
            var input = store.Value is CopyValue { Children: [var source] } ? source : store.Value;
            if (TupleIndex(input) != null) aliases.Add(input == store.Value ? store : store.Value, (store, stores));
            Candidate? candidate = IsTuple(store.Value, out _) ? new(stores, store, store.Value.Children.Length - 2)
                : store.Value is Instruction { Operation: BoundNewObj create } &&
                    function.Bindings?.Components.Resolve(create) is { } fields &&
                    store.Value.Children.All(value => value.ResultType != null)
                    ? new(stores, store, store.Value.Children.Length, Object: fields)
                : store.Value is Instruction
                    { Operation: BoundNewArray { Rank: 1, InitializerCount: 0, Layout: { HasScalarElements: false,
                        ElementDefault: null, NativeElement: null } layout },
                      Children: [Instruction { Operation: BoundLoadConst { Value: int count } }] }
                    && count is > 0 and <= VectorInitializer.MaxElements && count < slot.LoadCount
                    ? new(stores, store, count, layout) : null;
            if (candidate == null) continue;
            candidates.Add(slot, candidate);
            definitions.Add(candidate);
        }
    }

    protected override void Read(ILInstruction parent, Scope scope)
    {
        if (parent is ContainerValue or ExpressionFactoryValue or OptionalAccess) return;
        for (int i = 0; i < parent.Children.Length; i++)
        {
            // 先消去即时投影，再记录留在树中的读点。选中的分量本身也可能是另一个元组的字段。
            while (TupleIndex(parent.Children[i]) is { } index)
            {
                var receiver = parent.Children[i].Children[0];
                // CIL 字段从 1 开始编号，构造器在各分量前还有类型标记与布局两个常量。
                int field = index + 1;
                if (NeedsCopy(parent.Children[i]) || !ScalarTuple(receiver) || field >= receiver.Children.Length || !CanDropOthers(receiver, field))
                {
                    var read = new Use(parent, i, index - 1);
                    if (receiver is LdLoc { IsAddress: false } load)
                    {
                        if (candidates.TryGetValue(load.Variable, out var candidate) &&
                            candidate.Array == null && candidate.Object == null && index <= candidate.Count) candidate.Reads.Add(read);
                        else
                        {
                            if (!projections.TryGetValue(load.Variable, out var uses)) projections.Add(load.Variable, uses = []);
                            uses.Add(read);
                        }
                    }
                    else if (TupleIndex(receiver) != null) receivers[parent.Children[i]] = read;
                    break;
                }
                parent.Children[i] = receiver.Children[field];
                function.Rewrites++;
                changed = true;
            }
            var child = parent.Children[i];
            if (child is Instruction { Children: [LdLoc { IsAddress: false } reference] } accessMember &&
                candidates.TryGetValue(reference.Variable, out var instance) &&
                instance.Object?.TryRead(accessMember.Operation, out int component) == true)
                instance.Reads.Add(new(parent, i, component));
            // ldelema 的结果仅用于当前 ldind.ref 时也可借用引用，前提是取址的元素类型精确匹配。
            var access = child switch
            {
                Instruction { Operation: BoundLoadElem { Type: StackType.Object, CloneStruct: false } } => child,
                Instruction { Operation: BoundLoadIndirect { Type: StackType.Object, NeedsClone: false },
                    Children: [Instruction { Operation: BoundArrayElemRef { CloneStruct: false } } address] } => address,
                _ => null
            };
            if (access?.Children is [LdLoc { IsAddress: false } vector, Instruction { Operation: BoundLoadConst { Value: int offset } }]
                && candidates.TryGetValue(vector.Variable, out var array) && array.Complete && array.Array != null
                && (uint)offset < (uint)array.Count
                && (access == child || access is Instruction { Operation: BoundArrayElemRef addressOp } &&
                    ReferenceFacts.ExactAddress(function, array.Array, addressOp)))
                array.Reads.Add(new(parent, i, offset));
            Read(child, scope);
        }
    }

    private static int? TupleIndex(ILInstruction value) => value is Instruction
        { Operation: BoundRuntimeCall { Operation: RuntimeOp.TupleGet, DispatchSlot: null },
          Children: [_, Instruction { Operation: BoundLoadConst { Value: int index } }] }
        && index is >= 1 and <= TupleLayout.Width ? index : null;

    private static bool NeedsCopy(ILInstruction value) =>
        value is Instruction { Operation: BoundRuntimeCall { CloneReturn: true } };

    internal static int? TupleField(ILInstruction value) => NeedsCopy(value) ? null : TupleIndex(value);

    private static bool IsTuple(ILInstruction value, out int copies)
    {
        copies = 0;
        if (value is not Instruction
            { Operation: BoundRuntimeCall { Operation: RuntimeOp.TupleCreate, DispatchSlot: null },
              Children: [Instruction { Operation: BoundLoadConst }, Instruction { Operation: BoundLoadConst { Value: int layout } }, ..] }
            || value.Children.Any(c => c.ResultType == null)) return false;
        copies = layout & ((1 << TupleLayout.Width) - 1);
        return true;
    }

    internal static bool ScalarTuple(ILInstruction value) => IsTuple(value, out int copies) && copies == 0;

    private static bool CanDropOthers(ILInstruction tuple, int field)
    {
        for (int i = 2; i < tuple.Children.Length; i++)
            if (i != field && !SemanticHelper.IsPure(tuple.Children[i].Flags)) return false;
        return true;
    }

    /// <summary>只展开直接构造的内层元组。副本必须全部用于只读投影，不能作为可变结构体逃逸。</summary>
    private bool Flatten(ILInstruction tuple, List<Use> reads, List<(ILInstruction Value, List<Use> Reads)> parts,
        List<(StLoc Store, List<StLoc> Block)> copies)
    {
        if (!IsTuple(tuple, out int mask) || reads.Any(read => read.Field >= tuple.Children.Length - 2)) return false;
        for (int field = 0; field < tuple.Children.Length - 2; field++)
        {
            var item = tuple.Children[field + 2];
            var uses = reads.FindAll(read => read.Field == field);
            if ((mask & (1 << field)) == 0)
            {
                if (uses.Any(read => NeedsCopy(read.Parent.Children[read.Operand]))) return false;
                parts.Add((item, uses));
                continue;
            }

            List<Use> nested = [];
            foreach (var read in uses)
            {
                // 链式取字段和模式匹配使用的中间副本，最终都必须能逐项追到标量读取。
                if (read.Operand == 0 && receivers.TryGetValue(read.Parent, out var next))
                    nested.Add(next);
                else if (aliases.TryGetValue(read.Parent, out var copy) && copy.Store.Variable is { } slot &&
                    projections.TryGetValue(slot, out var projected) && projected.Count == slot.LoadCount)
                {
                    copies.Add(copy);
                    nested.AddRange(projected);
                }
                else return false;
            }
            if (!Flatten(item, nested, parts, copies)) return false;
        }
        return true;
    }

    private void Split(Candidate candidate)
    {
        // 未读取的实参仍可能写入其他局部或抛出异常。只由已有内联器根据副作用判断是否省略。
        var block = candidate.Block;
        int position = block.IndexOf(candidate.Store);
        if (candidate.Object is { } fields)
        {
            // 保留全部实参的求值次序，不能把第一个实参推迟到读取字段时再求值。
            // 构造器原本在写入字段时规范化 i4。只有已知表示的输入才可省去这一步。
            var integers = new Int32Representation(function, false);
            for (int i = 0; i < candidate.Count; i++)
            {
                var item = candidate.Store.Value.Children[i];
                if (item is LdLoc { IsAddress: false } load && candidates.GetValueOrDefault(load.Variable)?.Object != null ||
                    item is Instruction { Operation: BoundNewObj create } && function.Bindings?.Components.Resolve(create) != null)
                    exposedObject = true;
                if (fields.Input(i).StackType == StackType.Int32 && !integers.IsSignedValue(item))
                    item = Int32Representation.StoreValue(item);
                var slot = Project(item, candidate.Reads.Where(read => read.Field == i));
                slot.Name = fields.Input(i).Name;
                block.Insert(position++, new StLoc(slot, item, item.Origin ?? candidate.Store.Origin));
            }
        }
        else if (candidate.Array == null)
        {
            List<(ILInstruction Value, List<Use> Reads)> parts = [];
            List<(StLoc Store, List<StLoc> Block)> copies = [];
            if (!Flatten(candidate.Store.Value, candidate.Reads, parts, copies)) return;
            foreach (var (item, reads) in parts)
            {
                // i4 字面量没有求值时机或存储身份。跨 await 和异常边界也无需构造快照。
                if (item is Instruction { Operation: BoundLoadConst { Type: StackType.Int32, Value: int } literal })
                {
                    foreach (var (parent, operand, _) in reads)
                        parent.Children[operand] = new Instruction(literal, StackType.Int32, [], item.Origin);
                    continue;
                }
                var slot = Project(item, reads);
                block.Insert(position++, new StLoc(slot, item, item.Origin ?? candidate.Store.Origin));
            }
            foreach (var (copy, stores) in copies) stores.Remove(copy);
        }
        else for (int field = 0; field < candidate.Count; field++)
        {
            var write = candidate.Writes[field];
            var item = write.Value.Children[2];
            write.Variable = Project(item, candidate.Reads.Where(read => read.Field == field));
            write.Children[0] = item;
        }
        block.Remove(candidate.Store);
        function.Rewrites++;
        changed = true;

        ILVariable Project(ILInstruction item, IEnumerable<Use> reads)
        {
            var slot = new ILVariable(VariableKind.StackSlot, item.ResultType!.Value)
                { DeclareAtStore = true, SnapshotReason = "component" };
            function.Temporaries.Add(slot);
            foreach (var (parent, operand, _) in reads)
                parent.Children[operand] = new LdLoc(slot, parent.Children[operand].Origin);
            return slot;
        }
    }
}
