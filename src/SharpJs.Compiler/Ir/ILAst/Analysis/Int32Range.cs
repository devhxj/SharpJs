namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>由已绑定的 i4 运算推导闭区间。用于判断截断、数组长度和下标检查是否必要。</summary>
/// <remarks>仅追踪支配当前读取的单次定义。区间越过有符号边界时不能推断回绕后的大小关系。
/// 未知范围与任意 JS 值不同，不能据此假定一个布尔槽已经是整数。</remarks>
internal readonly record struct Int32Range(int Min, int Max)
{
    /// <summary>i4 除余只有在排除零除和有符号最小值除以 -1 后才可用原生运算。</summary>
    internal static bool CanDivide(IrBinaryOp operation, ILInstruction left, ILInstruction right) =>
        Of(right) is { } divisor && (divisor.Min > 0 || divisor.Max < 0) &&
        (operation is IrBinaryOp.DivUn or IrBinaryOp.RemUn || divisor.Max != -1 || Of(left) is { Min: > int.MinValue });

    /// <summary>只比较无调用、无检查、无取址的整数下标。跨语句复用还须证明这些局部在区间内未被写入。</summary>
    internal static bool SameIndex(ILInstruction left, ILInstruction right) => (left, right) switch
    {
        (LdLoc { IsAddress: false, Variable.AddressCount: 0 } a, LdLoc { IsAddress: false } b) => a.Variable == b.Variable,
        (Instruction { Operation: BoundLoadConst { Value: int a } }, Instruction { Operation: BoundLoadConst { Value: int b } }) => a == b,
        (Instruction { DirectFlags: InstructionFlags.None, Operation: BoundBinary { Type: StackType.Int32 } a },
            Instruction { Operation: BoundBinary b }) when a.Op == b.Op && a.Type == b.Type =>
            SameIndex(left.Children[0], right.Children[0]) && SameIndex(left.Children[1], right.Children[1]),
        _ => false
    };

    internal static Int32Range? Of(ILInstruction value, int depth = 0,
        IReadOnlyDictionary<ILVariable, Int32Range>? counters = null, Func<ILInstruction, ILInstruction>? rewrite = null)
    {
        if (depth >= 12) return null;
        if (rewrite != null) value = rewrite(value);
        switch (value)
        {
            case Instruction { Operation: BoundLoadConst { Value: int literal } }:
                return new(literal, literal);
            case CapturedValue input:
                return input.InputRange;
            case LdLoc { IsAddress: false, Variable: { IterationRange: { } iteration, IsSingleDefinition: true } }:
                return iteration;
            case LdLoc { IsAddress: false } read when counters != null && counters.TryGetValue(read.Variable, out var range):
                return range;
            case LdLoc { IsAddress: false, Variable: { DeclareAtStore: true, IsSingleDefinition: true,
                Definitions: [var definition] } }:
                // 定义可能在循环外，不能把当前迭代的区间追溯到它的求值点。
                return Of(definition.Value, depth + 1, rewrite: rewrite);
            case Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.And },
                Children: [_, Instruction { Operation: BoundLoadConst { Value: int mask } }] } when mask >= 0:
                return new(0, mask);
            case Instruction { Operation: BoundConv { Kind: IrConvKind.I1 or IrConvKind.U1 or IrConvKind.I2 or IrConvKind.U2 } conversion }:
                var bounds = NumericConversion.For(conversion.Kind);
                return new((int)bounds.Minimum, (int)bounds.Maximum);
            case Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Add or IrBinaryOp.Sub } binary,
                Children: [var left, var right] }:
                if (Of(left, depth + 1, counters, rewrite) is not { } a ||
                    Of(right, depth + 1, counters, rewrite) is not { } b) return null;
                long min = binary.Op == IrBinaryOp.Add ? (long)a.Min + b.Min : (long)a.Min - b.Max;
                long max = binary.Op == IrBinaryOp.Add ? (long)a.Max + b.Max : (long)a.Max - b.Min;
                return min >= int.MinValue && max <= int.MaxValue ? new((int)min, (int)max) : null;
            default: return null;
        }
    }

    /// <summary>只有通过循环条件之后，单步计数器才位于这个区间。Span 与数组共用相同的证明。</summary>
    /// <remarks>只接受严格不等式。步进方向必须保证下一次比较前不会回绕，取址或额外写入都会使证明失效。</remarks>
    internal static Int32Range? Iterations(MethodStructurer.For loop, IReadOnlyDictionary<ILVariable, Int32Range>? counters,
        Func<ILInstruction, ILInstruction>? rewrite = null)
    {
        if (loop.Start.Variable is not { StoreCount: 2, AddressCount: 0, StackType: StackType.Int32 } counter ||
            loop.Step.Variable != counter || loop.Step.Value is not Instruction
                { Operation: BoundBinary { Type: StackType.Int32 } step,
                  Children: [LdLoc current, Instruction { Operation: BoundLoadConst { Value: 1 } }] } ||
            current.Variable != counter || loop.Condition.Test is not
                { End: Comparison { OperandType: StackType.Int32 } test, Children: [LdLoc index, var limit] } ||
            index.Variable != counter || Of(loop.Start.Value, counters: counters, rewrite: rewrite) is not { } start ||
            Of(limit, counters: counters, rewrite: rewrite) is not { } bound) return null;
        if (step.Op == IrBinaryOp.Add && test.Kind == (loop.Condition.Positive ? IrCmpKind.Lt : IrCmpKind.Ge) &&
            start.Min < bound.Max) return new(start.Min, bound.Max - 1);
        if (step.Op == IrBinaryOp.Sub && test.Kind == (loop.Condition.Positive ? IrCmpKind.Gt : IrCmpKind.Le) &&
            start.Max > bound.Min) return new(bound.Min + 1, start.Max);
        return null;
    }

    internal static bool InBounds(ILInstruction length, ILInstruction index,
        IReadOnlyDictionary<ILVariable, Int32Range>? counters = null)
    {
        if (Of(index, counters: counters) is not { Min: >= 0 } offset || Of(length) is not { } size) return false;
        if (offset.Max < size.Min) return true;
        // n + k 在整个区间内均未溢出，且两处 n 是同一个只读局部。x + 1 不能单凭加法证明。
        return length is Instruction { Operation: BoundBinary { Op: IrBinaryOp.Add },
                Children: [LdLoc count, Instruction { Operation: BoundLoadConst { Value: int increment } }] } &&
            increment > 0 && index is LdLoc read && count.Variable == read.Variable;
    }
}
