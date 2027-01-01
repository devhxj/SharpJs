using SharpJs.Compiler.Emit;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>证明整数的哪些位会被消费。只投影无检查运算，保留所有操作数的顺序和求值次数。</summary>
/// <remarks>在 ILAst 上恢复 i4 后继续使用普通的截断和乘法精度规则。真实的 i8 读取、
/// 受检转换、动态移位及无法证明安全的除余都必须保留完整宽度，不能先将 bigint 转为浮点数。</remarks>
internal static class IntegerWidth
{
    /// <summary>读点对应的低字。只有原定义本身是扩展时，才能还原右移所需的高位。</summary>
    internal readonly record struct Word(ILInstruction Value, IrConvKind? Extension);

    internal enum InputUse { Entry, Operation, Return }

    /// <summary>入口只读取一次的数值可以由直接返回式或第一个实际使用它的位运算完成转换。</summary>
    /// <remarks>仅检查最后一个形参和无前置语句的返回式。转换不能跨过另一个参数的解包、
    /// 可观察的求值或挂起点。短路和条件表达式中只有测试部分保证执行。</remarks>
    internal static InputUse InputSite(StructuredMethodIr function, IrParameter parameter)
    {
        if (function.Suspension != null || parameter.IsByRef || parameter.Index != function.Parameters.Length - 1 ||
            parameter.Marshal.Kind is not (ValueKind.Int32 or ValueKind.UInt32 or ValueKind.UInt64 or ValueKind.Float32) ||
            function.Parameters[parameter.Index] is not { LoadCount: 1, AddressCount: 0, StoreCount: 0, WrittenByCapture: false } input ||
            function.Body == null || FlowSequence.Returned(function.Body) is not { } result) return InputUse.Entry;

        // 无符号导出与单精度导出会在出口转换。直接返回同宽的有符号槽则保留一次入口转换，
        // 但不必先把结果写回即将退出作用域的形参。
        if (IsInput(result))
            return (input.StackType, function.Method.ReturnMarshal.Kind) switch
            {
                (StackType.Int32, ValueKind.UInt32) or (StackType.Int64, ValueKind.UInt64) or
                (StackType.Float64, ValueKind.Float32) => InputUse.Operation,
                (StackType.Int32, ValueKind.Int32) or (StackType.Int64, ValueKind.Int64) or
                (StackType.Float64, ValueKind.Float64) => InputUse.Return,
                _ => InputUse.Entry
            };
        return input.StackType != StackType.Float64 && Consumes(result) ? InputUse.Operation : InputUse.Entry;

        bool IsInput(ILInstruction value) => value is LdLoc { IsAddress: false } load && load.Variable == input;

        // 另一侧必须已经是数值，JS 才不会把两个未经转换的 bigint 当作合法的按位运算。
        // char 等入口也能向 i4 供值，但不能从栈类型断言它们已做过数值转换。
        bool NumericOperand(ILInstruction value) => value switch
        {
            Instruction { Operation: BoundLoadConst { Value: int or long } } => true,
            LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter, Index: var index } }
                when index < parameter.Index => function.Method.Parameters[index] is
                    { IsByRef: false, Marshal.Kind: ValueKind.Int32 or ValueKind.UInt32 or ValueKind.UInt64 },
            _ => false
        };

        bool Consumes(ILInstruction node)
        {
            if (node is ComparisonValue or ConditionalValue or ShortCircuitValue or LogicalTest)
                return Consumes(node.Children[0]);
            if (node is Instruction { Operation: BoundConv conversion, Children: [var value] })
            {
                if (!IsInput(value)) return Consumes(value);
                return conversion.SourceType == input.StackType &&
                    (conversion.Kind is IrConvKind.I1 or IrConvKind.U1 or IrConvKind.I2 or IrConvKind.U2 ||
                     input.StackType == StackType.Int64 && conversion.Kind is IrConvKind.I4 or IrConvKind.U4);
            }
            if (node is Instruction { Operation: BoundBinary binary, Children: [var left, var right] })
            {
                // 使用发射器实际消费的移位量。被去掉的 CIL 掩码不能作为入口已转换的证明。
                right = ShiftCount(binary, right);
                bool shift = binary.Op is IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn;
                if (input.StackType == StackType.Int32)
                {
                    if (binary.Type == StackType.Int32 && (shift || binary.Op is IrBinaryOp.And or IrBinaryOp.Or or IrBinaryOp.Xor) &&
                        (IsInput(left) && NumericOperand(right) || NumericOperand(left) && IsInput(right))) return true;
                    // 宽移位始终在转成 bigint 前对 i4 计数取低六位。
                    if (shift && binary.Type == StackType.Int64 && NumericOperand(left) && IsInput(right)) return true;
                }
                return Consumes(left) || NumericOperand(left) && Consumes(right);
            }
            return node is Transfer { Children.Length: > 0 } && (Consumes(node.Children[0]) ||
                node.Children.Length == 2 && NumericOperand(node.Children[0]) && Consumes(node.Children[1]));
        }
    }

    /// <summary>C# 生成的掩码可叠在显式掩码上。只消去不会改变实际移位量的掩码。</summary>
    internal static ILInstruction ShiftCount(BoundBinary binary, ILInstruction operand)
    {
        if (binary.Op is not (IrBinaryOp.Shl or IrBinaryOp.Shr or IrBinaryOp.ShrUn)) return operand;
        var required = binary.Type == StackType.Int32 ? 31 : 63;
        while (operand is Instruction { Operation: BoundBinary { Op: IrBinaryOp.And, Type: StackType.Int32 },
            Children: [{ ResultType: StackType.Int32 } count, Instruction { Operation: BoundLoadConst { Value: int mask } }] } &&
            (mask & required) == required)
            operand = count;
        return operand;
    }

    /// <summary>合并相邻的整数截断，或还原经过浮点载体但没有舍入的 i4。</summary>
    /// <remarks>只折叠低位完整的无检查截断。浮点转整数还可能饱和或抛出异常，
    /// 必须先核实中间精度、零扩展及目标范围。保留原表达式的唯一求值点。</remarks>
    internal static ILInstruction? ReduceConversion(BoundConv conversion, ILInstruction value, ILInstruction source)
    {
        // 单精度值在产生或进入方法时已舍入，JS number 本身就是双精度载体。
        // 仅去掉同载体的 conv.r8，不能把内层的 conv.r4 连同外层一起消去。
        if (conversion is { SourceType: StackType.Float64, TargetType: StackType.Float64,
                Kind: IrConvKind.R8, RoundToSingle: false }) return value;
        if (conversion.TargetType != StackType.Int32 || value is not Instruction { Operation: BoundConv inner }) return null;
        var target = NumericConversion.For(conversion.Kind);
        if (conversion.SourceType == StackType.Int32 && !target.Overflow && inner.TargetType == StackType.Int32 &&
            inner.SourceType is StackType.Int32 or StackType.Int64 or StackType.NativeInt &&
            NumericConversion.For(inner.Kind) is { Overflow: false } first && target.BitWidth <= first.BitWidth)
        {
            // 例如 (byte)(short)x 只看低八位，(ushort)(sbyte)x 却需要符号扩展。
            return new Instruction(conversion with { SourceType = inner.SourceType }, StackType.Int32,
                [value.Children[0]], source.Origin);
        }
        if (conversion.SourceType != StackType.Float64 || target.UnsignedSource) return null;
        bool single = false;
        while (value is Instruction { Operation: BoundConv { TargetType: StackType.Float64, SourceType: StackType.Float64,
            Kind: IrConvKind.R4 or IrConvKind.R8 } rounding })
        {
            single |= rounding.RoundToSingle;
            value = value.Children[0];
        }
        if (value is not Instruction { Operation: BoundConv { TargetType: StackType.Float64, SourceType: StackType.Int32 } real,
                Children: [var number] }) return null;
        var range = Int32Range.Of(number) ?? new Int32Range(int.MinValue, int.MaxValue);
        if ((single || real.RoundToSingle) && !range.FitsSingle ||
            NumericConversion.For(real.Kind).UnsignedSource && range.Min < 0 || !range.Fits(target)) return null;
        // i4 也可来自比较或布尔存储。只有在后续能证明已经是 number 时才连同这次转换一起省去。
        return Int32Representation.StoreValue(number);
    }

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
                return (Instruction.Int32(unchecked((int)n), value), n is >= 0 and <= int.MaxValue ? null : n > int.MaxValue);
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
                return Instruction.Int32(unchecked((int)bits), value);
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
                    new(shift with { Type = StackType.Int32, Op = op }, StackType.Int32, [left, Instruction.Int32(right, amount)], value.Origin);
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
}
