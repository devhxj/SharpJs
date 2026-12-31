using SharpJs.Compiler.Bindings;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>将局部数值 Span 的整个使用链映射到同一块 TypedArray 存储。</summary>
/// <remarks>先收集改写计划，核对每个视图和元素地址的全部读点后一起提交。部分改写会把
/// 原生视图传给期望 CLR 窗口的自举方法。别名、切片共享底层存储，ToArray 则必须独立复制。</remarks>
internal sealed partial class LocalSpanAccess(StructuredMethodIr function, LocalArrayAccess arrays) : LexicalFlowVisitor
{
    private readonly record struct Window(PrimitiveStorage Storage, int Length, int Start = 0,
        bool Partial = false, bool Snapshot = false, ILVariable? Offset = null)
    {
        public ILInstruction First(Instruction site) => Position(Start, site);
        public ILInstruction Limit(Instruction site) => Position(Start + Length, site);

        private ILInstruction Position(int relative, Instruction site) =>
            Offset == null ? Number(relative, site) :
            relative == 0 ? new LdLoc(Offset, site.Origin) :
            Add(new LdLoc(Offset, site.Origin), Number(relative, site), site);
    }
    private sealed record Address(ILInstruction Receiver, ILInstruction Index, bool InBounds);
    private sealed record Value(Window Window, Address? Element = null);

    private readonly Dictionary<ILVariable, Value> bindings = [];
    private readonly Dictionary<ILVariable, int> reads = [];
    private readonly HashSet<ILVariable> vectors = [];
    private readonly Dictionary<ILVariable, int> vectorReads = [];
    private readonly Dictionary<ILInstruction, Value> values = [];
    private readonly Dictionary<ILInstruction, ILInstruction> replacements = [];
    private readonly List<Action> edits = [];
    private readonly Dictionary<ILVariable, Int32Range> counters = [];
    private List<StLoc>? statements;
    private bool invalid;

    internal bool Run()
    {
        Visit(function.Body, Root);
        if (invalid || edits.Count == 0 || bindings.Keys.Any(v => reads.GetValueOrDefault(v) != v.LoadCount) ||
            vectors.Any(v => vectorReads.GetValueOrDefault(v) != v.LoadCount))
            return false;
        foreach (var edit in edits) edit();
        function.Rewrites += replacements.Count;
        return true;
    }

    // 只有当原始数组本身也不逃逸时，才能依赖原生方法和固定长度。传给宿主的底层缓冲区
    // 可能被转移，普通对象也可以遮蔽 fill、slice 等属性。
    private void ObserveVector(ILInstruction receiver)
    {
        if (receiver is LdLoc load) vectorReads[load.Variable] = vectorReads.GetValueOrDefault(load.Variable) + 1;
    }

    protected override void ReadIterationSource(ILInstruction array, Scope scope)
    {
        ObserveVector(array);
        Read(array, scope);
    }

    protected override void VisitStores(List<StLoc> stores, Scope scope)
    {
        var previous = statements;
        statements = stores;
        base.VisitStores(stores, scope);
        statements = previous;
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        Analyze(instruction, scope);
        // 独立表达式根没有可供原位替换的父指令，不能只改写其部分操作数。
        if (values.ContainsKey(instruction) || replacements.ContainsKey(instruction)) invalid = true;
    }

    private void Analyze(ILInstruction node, Scope scope)
    {
        if (invalid || node is ExpressionFactoryValue) return;
        if (LocalArrayAccess.ElementAccess(node)) ObserveVector(node.Children[0]);
        if (node is ContainerValue region) Visit(region.Body, scope);
        if (node is LdLoc load && bindings.TryGetValue(load.Variable, out var value))
        {
            values[load] = value;
            reads[load.Variable] = reads.GetValueOrDefault(load.Variable) + 1;
            return;
        }
        int count = 0;
        for (int index = 0; index < node.Children.Length; index++)
        {
            var child = node.Children[index];
            Analyze(child, scope);
            if (values.ContainsKey(child)) count++;
            if (replacements.TryGetValue(child, out var replacement))
            {
                int position = index;
                edits.Add(() => node.Children[position] = replacement);
            }
        }
        if (count == 0)
        {
            if (node is Instruction producer) TryCreate(producer);
            return;
        }
        if (node is StLoc { Variable: { IsSingleDefinition: true,
                Kind: VariableKind.Local or VariableKind.StackSlot } variable } store &&
            (variable.DeclareAtStore || variable.InitializedBeforeUse && values[store.Value].Element != null))
        {
            var source = values[store.Value];
            if (source.Element is { } element)
            {
                // ref 的判界必须发生在创建点。只有位置稳定且已知合法，才能将它展开到后续读写。
                if (statements is not { } block || !block.Contains(store) || !element.InBounds ||
                    element.Receiver is not LdLoc { Variable.IsSingleDefinition: true } ||
                    !StableIndex(element.Index)) { invalid = true; return; }
                edits.Add(() => block.Remove(store));
            }
            bindings.Add(variable, source);
            return;
        }
        if (node is not Instruction use || !Consume(use, count)) invalid = true;
    }

    // 只有纯整数运算可以延迟到解引用点。捕获、别名写入和带检查算术都可能改变可观察结果。
    private bool StableIndex(ILInstruction index, bool withinIteration = true) => index switch
    {
        Instruction { Operation: BoundLoadConst } => true,
        LdLoc { IsAddress: false } read => withinIteration && counters.ContainsKey(read.Variable) ||
            read.Variable is { IsSingleDefinition: true, DeclareAtStore: true } ||
            read.Variable is { Kind: VariableKind.Parameter, AddressCount: 0, StoreCount: 0 } &&
                !function.Method.Parameters[read.Variable.Index].IsByRef,
        Instruction { Operation: BoundBinary { Type: StackType.Int32 }, DirectFlags: InstructionFlags.None } =>
            index.Children.All(child => StableIndex(child, withinIteration)),
        _ => false
    };

    private ILInstruction Result(ILInstruction node) => replacements.GetValueOrDefault(node, node);

    private void TryCreate(Instruction producer)
    {
        // 集合表达式先用源数组长度计算目标容量，再通过 Span 复制。仅在底层向量
        // 所有用途均已验证时折叠长度，不能对可能被宿主分离的 ArrayBuffer 作此推断。
        if (producer is { Operation: BoundConv { Kind: IrConvKind.I4 or IrConvKind.U4, SourceType: StackType.NativeInt },
            Children: [Instruction { Operation: BoundArrayLength, Children: [LdLoc { IsAddress: false } source] }] }
            && Vector(source) is { } vector)
        {
            vectors.Add(source.Variable);
            replacements[producer] = Number(vector.Length, producer);
            return;
        }
        if (producer.Operation is BoundRuntimeCall { Operation: RuntimeOp.MemorySpanFromPointer or RuntimeOp.MemoryLocAllocSpan } memory)
        {
            TryStackWindow(producer, memory);
            return;
        }
        if (producer.Operation is not BoundCall { DispatchSlot: null, SpreadLast: false, CloneReturn: false }) return;
        var op = producer.Operation.RuntimeOperation;
        if (op == RuntimeOp.IndexOffset)
        {
            FoldOffset(producer);
            return;
        }
        if (op is not (RuntimeOp.SpanWritable or RuntimeOp.SpanWritableFrom or RuntimeOp.SpanWritableSlice or
            RuntimeOp.SpanFromArray or RuntimeOp.SpanFromSlice)) return;
        var args = producer.Children.AsSpan();
        // 写入许可的额外类型标签仅对可协变的引用元素有意义。不能丢弃真实标签或实参求值。
        if (op is RuntimeOp.SpanWritable or RuntimeOp.SpanWritableFrom or RuntimeOp.SpanWritableSlice)
        {
            if (args is not [.., Instruction { Operation: BoundLoadConst { Value: null } }]) return;
            args = args[..^1];
        }
        if (args is not [var input, ..] || Vector(input) is not { } window) return;
        if (Slice(producer, input, window, args[1..]) && input is LdLoc load)
        {
            vectors.Add(load.Variable);
            ObserveVector(input);
        }
    }

    private Window? Vector(ILInstruction value)
    {
        if (value is LdLoc { Variable: { IsSingleDefinition: true, DeclareAtStore: true, Definitions: [var store] } })
            value = store.Value;
        if (LocalArrayAccess.EmptyLayout(value) is { TypedArrayCtor: not null } empty)
            return new(empty.Storage, 0);
        if (value is not Instruction { Operation: BoundNewArray { Rank: 1, Layout.TypedArrayCtor: not null } allocation })
            return null;
        int length = allocation.InitializerCount;
        if (length == 0 && (value.Children is not [var size] || Constant(size) is not { } n ||
            (length = n) < 0)) return null;
        return new(allocation.Layout.Storage, length);
    }

    private static readonly InlineTemplate Subarray = InlineTemplate.NativeMethod("subarray", 3);
    private static readonly InlineTemplate Copy = InlineTemplate.NativeMethod("slice", 1);
    private static readonly InlineTemplate CopyRange = InlineTemplate.NativeMethod("slice", 3);
    private static readonly InlineTemplate Fill = InlineTemplate.NativeMethod("fill", 2);
    private static readonly InlineTemplate FillRange = InlineTemplate.NativeMethod("fill", 4);
    private static readonly InlineTemplate Set = InlineTemplate.NativeMethod("set", 2);
    private static readonly InlineTemplate SetAt = InlineTemplate.NativeMethod("set", 3);
    private static readonly InlineTemplate CopyWithin = InlineTemplate.NativeMethod("copyWithin", 4);
    private static readonly InlineTemplate Length = InlineTemplate.Required("__arg1.length", 1);

    // subarray 会截断越界的端点，CLR 则抛异常。只接受能静态证明有效的窗口。
    private bool Slice(Instruction output, ILInstruction input, Window source, ReadOnlySpan<ILInstruction> bounds)
    {
        int start = 0, count = source.Length;
        if (!bounds.IsEmpty)
        {
            if (Constant(bounds[0]) is not { } offset) return DynamicSlice(output, input, source, bounds);
            if ((uint)offset > source.Length) return false;
            start = offset;
            count -= start;
            if (bounds.Length == 2 && Constant(bounds[1]) is { } size &&
                (uint)size <= count) count = size;
            else if (bounds.Length != 1) return false;
        }
        // 局部窗口用底层引用和常量端点表示，避免给嵌套切片逐层创建 subarray。
        // 只有需要独立视图的操作才物化子区间，动态越界检查仍以该区间的长度为准。
        replacements[output] = Result(input);
        values[output] = new(source with { Length = count, Start = source.Start + start, Partial = source.Partial || count != source.Length });
        return true;
    }

    private ILInstruction View(Instruction use, ILInstruction receiver, Window window) => !window.Partial ? receiver :
        Inline(use, Subarray, 1, receiver, window.First(use), window.Limit(use));

    private bool Consume(Instruction use, int count)
    {
        var args = use.Children;
        if (!values.TryGetValue(args[0], out var first)) return false;
        var window = first.Window;
        if (first.Element is { } item)
            return count == 1 && Dereference(use, window, item);
        if (window.Snapshot)
            return count == 1 && AccessArray(use, window);
        if (use.Operation is not BoundCall { DispatchSlot: null, SpreadLast: false, CloneReturn: false } call) return false;
        var receiver = Result(args[0]);
        switch (call.RuntimeOperation)
        {
            case RuntimeOp.SpanSlice or RuntimeOp.SpanSliceFrom when count == 1:
                return Slice(use, args[0], window, args.AsSpan(1));
            case RuntimeOp.SpanLength when args.Length == 1:
                replacements[use] = receiver is LdLoc ? Number(window.Length, use) : Inline(use, Length, 1, View(use, receiver, window));
                return true;
            case RuntimeOp.SpanItemRef when count == 1 && args.Length == 2:
                var index = Result(args[1]);
                bool valid = Within(index, window.Length);
                if (valid)
                {
                    index = window.Offset == null ? Shift(index, window.Start, use) : Add(window.First(use), index, use);
                    if (index is Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Add or IrBinaryOp.Sub } sum } &&
                        Range(index) != null)
                        index = new Instruction(sum with { FitsInt32 = true }, StackType.Int32, index.Children, index.Origin);
                }
                else receiver = View(use, receiver, window);
                values[use] = new(window, new(receiver, index, valid));
                return true;
            case RuntimeOp.SpanToArray when args.Length == 1 && window.Length > 0:
                // 空数组的共享身份以及传给未知方法时所需的类型标签都要留给原工厂。
                replacements[use] = window.Partial
                    ? Inline(use, CopyRange, 1, receiver, window.First(use), window.Limit(use))
                    : Inline(use, Copy, 1, receiver);
                values[use] = new(new(window.Storage, window.Length, Snapshot: true));
                return true;
            case RuntimeOp.SpanFill when count == 1 && args.Length == 2:
                // 空窗口不写元素。求值仍可能调用用户代码，只有稳定接收者和纯右值才可省去整条语句。
                if (window.Length == 0 && receiver is LdLoc && SemanticHelper.IsPure(args[1].Flags) &&
                    statements is { } block && block.Find(s => s.Variable == null && s.Value == use) is { } clear)
                {
                    edits.Add(() => block.Remove(clear));
                    return true;
                }
                replacements[use] = window.Partial
                    ? Inline(use, FillRange, 1, receiver, Result(args[1]), window.First(use), window.Limit(use))
                    : Inline(use, Fill, 1, receiver, Result(args[1]));
                return true;
            case RuntimeOp.SpanCopyTo when count == 2 && args.Length == 2 &&
                    values[args[1]] is { Element: null, Window: { Snapshot: false } target } &&
                    target.Storage == window.Storage && target.Length >= window.Length:
                // set 先取目标再取源。只允许将稳定读提前。同一底层数组的重叠复制由 copyWithin 保证。
                var destination = Result(args[1]);
                if (Backing(receiver) is not { } source || Backing(destination) is not { } dest) return false;
                // 两端已证明是有效窗口且只读取局部引用。复制零个元素不会触碰底层存储。
                if (window.Length == 0 && statements is { } body &&
                    body.Find(s => s.Variable == null && s.Value == use) is { } copy)
                {
                    edits.Add(() => body.Remove(copy));
                    return true;
                }
                replacements[use] = source == dest
                    ? Inline(use, CopyWithin, 1, receiver, target.First(use), window.First(use), window.Limit(use))
                    : target.Start == 0 && target.Offset == null ? Inline(use, Set, 2, destination, View(use, receiver, window))
                    : Inline(use, SetAt, 2, destination, View(use, receiver, window), target.First(use));
                return true;
            default:
                if (args.Length != 1 || call.Target is not IrInlineCallTarget { Template.IsIdentity: true }) return false;
                replacements[use] = receiver;
                values[use] = first;
                return true;
        }
    }

    private ILVariable? Backing(ILInstruction value, int depth = 0)
    {
        if (depth >= 16 || value is not LdLoc { IsAddress: false,
            Variable: { IsSingleDefinition: true, DeclareAtStore: true, Definitions: [var store] } slot }) return null;
        return Result(store.Value) is LdLoc load ? Backing(load, depth + 1) : slot;
    }

    private static Instruction Number(int number, ILInstruction site) =>
        new(new BoundLoadConst(StackType.Int32, number), StackType.Int32, [], site.Origin);

    private Instruction Inline(Instruction site, InlineTemplate template, int borrowed, params ILInstruction[] operands)
    {
        var type = template == Subarray ? StackType.Object : site.ResultType;
        var call = new Instruction(new BoundCall(type, new IrInlineCallTarget(template), operands.Length, false),
            type, operands, site.Origin) { NonNullResult = type == StackType.Object };
        arrays.Borrow(call, borrowed);
        return call;
    }

    // 循环变量只在通过测试后的循环体内满足区间。步进位于循环体之外，且不能另有写入或取址。
    protected override void VisitForBody(For loop, Scope scope)
    {
        if (loop.Start.Variable is { StoreCount: 2, AddressCount: 0, StackType: StackType.Int32 } counter &&
            loop.Step.Variable == counter && loop.Step.Value is Instruction
                { Operation: BoundBinary { Type: StackType.Int32 } step,
                  Children: [LdLoc current, Instruction { Operation: BoundLoadConst { Value: 1 } }] } &&
            current.Variable == counter && loop.Condition.Test is
                { End: Comparison { OperandType: StackType.Int32 } test, Children: [LdLoc index, var limit] } &&
            index.Variable == counter && Range(loop.Start.Value) is { } start && Range(limit) is { } bound)
        {
            if (step.Op == IrBinaryOp.Add && test.Kind == (loop.Condition.Positive ? IrCmpKind.Lt : IrCmpKind.Ge) &&
                start.Min < bound.Max) counters[counter] = new(start.Min, bound.Max - 1);
            if (step.Op == IrBinaryOp.Sub && test.Kind == (loop.Condition.Positive ? IrCmpKind.Gt : IrCmpKind.Le) &&
                start.Max > bound.Min) counters[counter] = new(bound.Min + 1, start.Max);
        }
        base.VisitForBody(loop, scope);
        counters.Remove(loop.Start.Variable!);
    }

    private Int32Range? Range(ILInstruction value) => Int32Range.Of(value, counters: counters, rewrite: Result);

    private bool Within(ILInstruction index, int size) =>
        Range(index) is { Min: >= 0 } offset && offset.Max < size;

    private bool Dereference(Instruction use, Window window, Address item)
    {
        var layout = window.Storage;
        if (use.Operation is BoundLoadIndirect { NeedsClone: false } read)
        {
            var load = new BoundLoadElem(read.Type, false, layout.ReadCoercion(layout.LoadCoercion),
                item.InBounds ? ArrayAccess.Direct : ArrayAccess.Checked, layout);
            replacements[use] = new Instruction(load, use.ResultType, [item.Receiver, item.Index], use.Origin);
            return true;
        }
        if (use.Operation is not BoundStoreIndirect { NeedsClone: false } write || !item.InBounds) return false;
        replacements[use] = new Instruction(new BoundStoreElem(false, write.Marshal, layout), null,
            [item.Receiver, item.Index, Result(use.Children[1])], use.Origin);
        return true;
    }

    // ToArray 的结果仍可能逃逸。只在每次访问都不观察 CLR 数组身份时使用原生副本。
    private bool AccessArray(Instruction use, Window window)
    {
        if (use.Operation is BoundArrayLength) return true;
        if (use.Operation is not (BoundLoadElem or BoundStoreElem)) return false;
        bool safe = Within(use.Children[1], window.Length);
        var storage = window.Storage;
        BoundOperation? operation = use.Operation switch
        {
            BoundLoadElem { CloneStruct: false } read => read with
            {
                Access = safe ? ArrayAccess.Direct : ArrayAccess.Checked,
                Storage = storage,
                CoerceKind = storage.ReadCoercion(read.CoerceKind)
            },
            BoundStoreElem { CloneStruct: false } write when safe => write with { DirectStorage = storage },
            _ => null
        };
        if (operation == null) return false;
        edits.Add(() => use.Rewrite(operation));
        return true;
    }
}
