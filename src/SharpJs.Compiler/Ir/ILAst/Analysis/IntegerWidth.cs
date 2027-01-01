namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>证明 i8 和 64 位原生整数的高位何时不会被消费。只投影无检查运算，保留所有操作数的顺序和求值次数。</summary>
/// <remarks>在 ILAst 上恢复 i4 后继续使用普通的截断和乘法精度规则。真实的 i8 读取、
/// 受检转换、动态移位及无法证明安全的除余都必须保留完整宽度，不能先将 bigint 转为浮点数。</remarks>
internal static class IntegerWidth
{
    /// <summary>读点对应的低字。只有原定义本身是扩展时，才能还原右移所需的高位。</summary>
    internal readonly record struct Word(ILInstruction Value, IrConvKind? Extension);

    internal static ILInstruction? Narrow(BoundConv conversion, ILInstruction value, ILInstruction source,
        Func<LdLoc, Word?>? local = null)
    {
        if (conversion.Kind is IrConvKind.R4 or IrConvKind.R8 && value is Instruction
            { Operation: BoundConv { SourceType: StackType.Int32, Kind: IrConvKind.I8 or IrConvKind.U8 } widen,
                Children: [var input] })
        {
            // 零扩展仍需把 i4 解释成无符号数。保留目标对单精度舍入的要求。
            var kind = widen.Kind == IrConvKind.U8 ? IrConvKind.RUn : conversion.Kind;
            return new Instruction(conversion with { SourceType = StackType.Int32, Kind = kind },
                StackType.Float64, [input], source.Origin);
        }
        if (conversion.Kind is not (IrConvKind.I4 or IrConvKind.U4 or IrConvKind.I1 or IrConvKind.U1
            or IrConvKind.I2 or IrConvKind.U2)) return null;
        if (value is Instruction { Operation: BoundConv { SourceType: StackType.NativeInt,
            Kind: IrConvKind.I8 or IrConvKind.U8 }, Children: [var native] })
            return new Instruction(conversion with { SourceType = StackType.NativeInt }, StackType.Int32, [native], source.Origin);
        if (LowWord(value, local) is not { } low) return null;
        return conversion.Kind is IrConvKind.I4 or IrConvKind.U4 && low is Instruction
            { Operation: BoundBinary { Type: StackType.Int32, ComparisonKind: null } or
                BoundUnary { Type: StackType.Int32, Op: IrUnaryOp.Neg or IrUnaryOp.Not } or BoundLoadConst { Value: int } } ? low :
            new Instruction(conversion with { SourceType = StackType.Int32 }, StackType.Int32, [low], source.Origin);
    }

    /// <summary>只识别编译时整数和 CIL 规定的无检查扩展，不穿过任何可观察的读取。</summary>
    internal static long? Constant(ILInstruction value) => value switch
    {
        Instruction { Operation: BoundLoadConst { Value: long n } } => n,
        Instruction { Operation: BoundLoadConst { Value: int n } } => n,
        Instruction { Operation: BoundConv { Kind: IrConvKind.I8 or IrConvKind.I or IrConvKind.U8 or IrConvKind.U } c,
            Children: [Instruction { Operation: BoundLoadConst { Value: int n } }] } =>
            c.Kind is IrConvKind.U8 or IrConvKind.U ? (uint)n : n,
        _ => null
    };

    /// <summary>只有采用相同扩展方式时，两个低字才能代表原比较。-1 和 4294967295 的低字相等，
    /// 但一个是符号扩展，一个是零扩展，比较时必须保留区别。非负 i4 可以采用任一扩展方式。</summary>
    internal static (ILInstruction Left, ILInstruction Right, bool ZeroExtended)? CommonWords(
        ILInstruction left, ILInstruction right)
    {
        if (Operand(left) is not { } a || Operand(right) is not { } b ||
            a.ZeroExtended != null && b.ZeroExtended != null && a.ZeroExtended != b.ZeroExtended)
            return null;
        return (a.Value, b.Value, a.ZeroExtended ?? b.ZeroExtended ?? false);

        static (ILInstruction Value, bool? ZeroExtended)? Operand(ILInstruction value)
        {
            if (Constant(value) is { } n and >= int.MinValue and <= uint.MaxValue)
                return (Literal(unchecked((int)n), value), n is >= 0 and <= int.MaxValue ? null : n > int.MaxValue);
            if (value is Instruction { Operation: BoundConv { SourceType: StackType.Int32,
                Kind: IrConvKind.I8 or IrConvKind.U8 } extension, Children: [var input] })
                return (input, Int32Range.Of(input) is { Min: >= 0 } ? null : extension.Kind == IrConvKind.U8);
            if (value is Instruction { Operation: BoundBinary { Type: StackType.Int64, Op: IrBinaryOp.And },
                Children: [_, var mask] } && Constant(mask) is >= 0 and <= int.MaxValue && LowWord(value) is { } bits)
                return (bits, null);
            return null;
        }
    }

    internal static ILInstruction? LowWord(ILInstruction value, Func<LdLoc, Word?>? local = null)
    {
        switch (value)
        {
            case LdLoc { IsAddress: false } read:
                return local?.Invoke(read)?.Value;
            case Instruction { Operation: BoundLoadConst { Value: long bits } }:
                return Literal(unchecked((int)bits), value);
            case Instruction { Operation: BoundConv { Kind: IrConvKind.I8 or IrConvKind.U8 or IrConvKind.I or IrConvKind.U,
                SourceType: StackType.Int32 }, Children: [var input] }:
                return input;
            case Instruction { Operation: BoundUnary { Type: StackType.Int64 or StackType.NativeInt, Op: IrUnaryOp.Not or IrUnaryOp.Neg } unary,
                Children: [var operand] } when LowWord(operand, local) is { } word:
                return new Instruction(unary with { Type = StackType.Int32 }, StackType.Int32, [word], value.Origin);
            case Instruction { Operation: BoundBinary { Type: StackType.Int64 or StackType.NativeInt, Op: IrBinaryOp.Add or IrBinaryOp.Sub
                or IrBinaryOp.Mul or IrBinaryOp.And or IrBinaryOp.Or or IrBinaryOp.Xor } binary, Children: [var l, var r] }
                when LowWord(l, local) is { } left && LowWord(r, local) is { } right:
                return new Instruction(binary with { Type = StackType.Int32 }, StackType.Int32, [left, right], value.Origin);
            case Instruction { Operation: BoundBinary { Type: StackType.Int64,
                Op: IrBinaryOp.Div or IrBinaryOp.Rem } division, Children: [var numerator, var denominator] }
                when CommonWords(numerator, denominator) is { ZeroExtended: false } pair &&
                    Int32Range.CanDivide(division.Op, pair.Left, pair.Right):
                // i4 的 MinValue / -1 会溢出，i8 不会。仅复用已经排除这条异常边的 i4 除法。
                return new Instruction(division with { Type = StackType.Int32 }, StackType.Int32,
                    [pair.Left, pair.Right], value.Origin);
            case Instruction { Operation: BoundBinary { Type: StackType.Int64 or StackType.NativeInt, Op: IrBinaryOp.Shl or IrBinaryOp.Shr
                or IrBinaryOp.ShrUn } shift, Children: [var arg, Instruction { Operation: BoundLoadConst { Value: int count } } amount] }:
                count &= 63;
                if (shift.Op == IrBinaryOp.Shl && LowWord(arg, local) is { } low)
                    return count < 32 ? Binary(shift.Op, low, count) : Binary(IrBinaryOp.And, low, 0);
                // 等量先左移再右移至多 32 位时，原始低字逐位不变。
                if (shift.Op != IrBinaryOp.Shl && count <= 32 && arg is Instruction
                    { Operation: BoundBinary { Type: StackType.Int64 or StackType.NativeInt, Op: IrBinaryOp.Shl },
                        Children: [var source, Instruction { Operation: BoundLoadConst { Value: int distance } }] } &&
                    (distance & 63) == count)
                    return LowWord(source, local);
                if (shift.Op != IrBinaryOp.Shl && Extended(arg, local) is { Value: var number, Extension: { } extension })
                {
                    if (extension is IrConvKind.U8 or IrConvKind.U)
                        return count < 32 ? Binary(IrBinaryOp.ShrUn, number, count) : Binary(IrBinaryOp.And, number, 0);
                    // 逻辑右移超过 32 位时只剩符号扩展的位，继续对该符号字做逻辑右移。
                    if (shift.Op == IrBinaryOp.Shr || count <= 32)
                        return Binary(IrBinaryOp.Shr, number, Math.Min(31, count));
                    return Binary(IrBinaryOp.ShrUn, Binary(IrBinaryOp.Shr, number, 31), count - 32);
                }
                return null;

                Instruction Binary(IrBinaryOp op, ILInstruction left, int right) =>
                    new(shift with { Type = StackType.Int32, Op = op }, StackType.Int32, [left, Literal(right, amount)], value.Origin);
            default: return null;
        }
    }

    private static Word? Extended(ILInstruction input, Func<LdLoc, Word?>? local) => input switch
    {
        Instruction { Operation: BoundConv { SourceType: StackType.Int32,
            Kind: IrConvKind.I8 or IrConvKind.U8 or IrConvKind.I or IrConvKind.U } conversion,
            Children: [var value] } => new(value, conversion.Kind),
        LdLoc { IsAddress: false } read => local?.Invoke(read),
        _ => null
    };

    private static Instruction Literal(int n, ILInstruction value) =>
        new(new BoundLoadConst(StackType.Int32, n), StackType.Int32, [], value.Origin);
}
