namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalSpanAccess
{
    // 只消除确实用来计算偏移、且已证明不抛出的构造和读取。返回或装箱仍使用原表示。
    private readonly HashSet<ILInstruction> pureEndpoints = [];

    // 只有最后一个读点也已消失时才允许内联器删除空数组工厂，保留共享引用的身份。
    internal bool CanDiscard(ILInstruction value) => pureEndpoints.Contains(value) ||
        LocalArrayAccess.EmptyLayout(value) != null;

    // 动态起点必须整体落在有效区间。以原构造语句为界保存一次起点，避免 fill、copyWithin
    // 的两个端点重复执行下标表达式。只在同一词法块内插入，绝不把短路右值移动到条件之外。
    private bool DynamicSlice(Instruction output, ILInstruction input, Window source, ReadOnlySpan<ILInstruction> bounds)
    {
        if (bounds is not [var start, var size] || source.Offset != null || input is not LdLoc ||
            Range(start) is not { Min: >= 0 } range || range.Max > source.Length || !StableIndex(start)) return false;
        ILVariable? offset = null;
        int length;
        if (size is Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Sub },
                Children: [var last, var first] } && Int32Range.SameIndex(start, first) &&
            StableIndex(last) && StableIndex(Definition(start), false) && Int32Range.SameIndex(Definition(start), last))
            length = 0;
        else
        {
            // 切片可以直接作为语句中第一次求值的接收者。只跨过已证明稳定的底层引用，
            // 不能越过其他实参、条件或短路运算来提前计算起点。
            if (Constant(size) is not { } count || (uint)count > source.Length - range.Max ||
                statements is not { } block || block.Find(s => s.Value == output ||
                    s.Value is Instruction { Operation: BoundCall, Children: [var receiver, ..] } &&
                    receiver == output) is not { } store) return false;
            length = count;
            if (length > 0)
            {
                offset = new ILVariable(VariableKind.StackSlot, StackType.Int32)
                    { DeclareAtStore = true, SnapshotReason = "shared slice offset" };
                edits.Add(() =>
                {
                    function.Temporaries.Add(offset);
                    block.Insert(block.IndexOf(store), new StLoc(offset, Result(start), output.Origin));
                });
            }
        }
        replacements[output] = Result(input);
        values[output] = new(source with { Length = length, Partial = true, Offset = offset });
        return true;
    }

    private static Instruction Add(ILInstruction left, ILInstruction right, Instruction site) =>
        new(new BoundBinary(StackType.Int32, IrBinaryOp.Add, false), StackType.Int32, [left, right], site.Origin);

    /// <summary>把已知长度下的 Index.GetOffset 还原为起点下标或从末尾计数的差。</summary>
    /// <remarks>Index 构造在取长度前检查负值。只有非负区间、稳定操作数和无副作用的长度表达式
    /// 同时成立才可消去构造。Range 需要两端都通过检查，避免隐藏未被选中一端的异常。</remarks>
    private void FoldOffset(Instruction call)
    {
        if (call.Children is not [var index, var size] || Constant(size) is not { } length ||
            Endpoint(index) is not { } endpoint) return;
        replacements[call] = endpoint.FromEnd ? Difference(length, endpoint.Amount, call) : endpoint.Amount;
    }

    private (ILInstruction Amount, bool FromEnd)? Endpoint(ILInstruction node)
    {
        var source = Definition(node);
        if (source is Instruction { Operation.RuntimeOperation: RuntimeOp.RangeStart or RuntimeOp.RangeEnd,
                Children: [var range] } read &&
            Definition(range) is Instruction { Operation.RuntimeOperation: RuntimeOp.RangeCreate,
                Children: [var first, var last] } pair &&
            Index(first) is { } start && Index(last) is { } end)
        {
            pureEndpoints.Add(read);
            pureEndpoints.Add(pair);
            return read.Operation.RuntimeOperation == RuntimeOp.RangeStart ? start : end;
        }
        return Index(source);
    }

    private (ILInstruction Amount, bool FromEnd)? Index(ILInstruction node)
    {
        if (Definition(node) is not Instruction { Operation.RuntimeOperation: RuntimeOp.IndexCreate or RuntimeOp.IndexFromStart,
                Children: [var amount, ..] } create) return null;
        int? direction = create.Operation.RuntimeOperation == RuntimeOp.IndexFromStart ? 0 : Constant(create.Children[1]);
        // Index 可能在进入循环前构造，不能把当时的计数器读数替换为当前迭代的值。
        if (direction is not (0 or 1) || !StableIndex(amount, false) || Int32Range.Of(amount) is not { Min: >= 0 }) return null;
        pureEndpoints.Add(create);
        return (amount, direction == 1);
    }

    private ILInstruction Definition(ILInstruction node) =>
        node is LdLoc { IsAddress: false, Variable: { DeclareAtStore: true, IsSingleDefinition: true, WrittenByCapture: false,
            Definitions: [var store] } } ? Result(store.Value) : Result(node);

    // 仅沿纯加减和单次定义取值。区间恰好为单点仍可能来自有副作用的表达式，例如 Call() & 0。
    private int? Constant(ILInstruction node, int depth = 0)
    {
        if (depth >= 16) return null;
        return Definition(node) switch
        {
            Instruction { Operation: BoundLoadConst { Value: int value } } => value,
            Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Add or IrBinaryOp.Sub } binary,
                Children: [var left, var right] } when Constant(left, depth + 1) is { } a &&
                    Constant(right, depth + 1) is { } b => binary.Op == IrBinaryOp.Add ? unchecked(a + b) : unchecked(a - b),
            _ => null
        };
    }

    private ILInstruction Shift(ILInstruction index, int start, Instruction site)
    {
        // 窗口长度可能刚刚被替换为常量。即使窗口从零开始，也要先消去这次读取，
        // 才能把已验证的下标安全地带过右值的副作用。
        if (Constant(index) is { } offset) return Instruction.Int32(start + offset, site);
        if (start == 0) return index;
        if (index is Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Sub },
            Children: [Instruction { Operation: BoundLoadConst { Value: int length } }, var amount] })
            return Difference(unchecked(start + length), amount, site);
        return Add(index, Instruction.Int32(start, site), site);
    }

    private ILInstruction Difference(int length, ILInstruction amount, Instruction site)
    {
        if (Constant(amount) is { } count) return Instruction.Int32(unchecked(length - count), site);
        if (amount is Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Add },
                Children: [Instruction { Operation: BoundLoadConst { Value: int prefix } }, var tail] })
            return Difference(unchecked(length - prefix), tail, site);
        return new Instruction(new BoundBinary(StackType.Int32, IrBinaryOp.Sub, false), StackType.Int32,
            [Instruction.Int32(length, site), amount], site.Origin);
    }
}
