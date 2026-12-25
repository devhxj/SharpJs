namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>统一判定条件表达式能否恢复为短路运算，以及数值消费者能否假设结果已经规范为 0 或 1。</summary>
/// <remarks>布尔签名的局部变量仍可能存有非规范 i4。可以在分支中测试真假，
/// 但按整数比较和运算时必须保留实际值。两个判断不能互相替代。</remarks>
internal static class BooleanFacts
{
    /// <summary>ILSpy 值表达式与结构恢复产生的菱形分支使用同一判定。右侧仍只在选中时求值。</summary>
    internal static ILInstruction Conditional(StructuredMethodIr function, Transfer test, ILInstruction yes, ILInstruction no)
    {
        if (no is Instruction { Operation: BoundLoadConst { Value: 0 } } && IsBoolean(yes))
            return new ShortCircuitValue(test, true, true, yes);
        if (yes is Instruction { Operation: BoundLoadConst { Value: 0 } } && IsBoolean(no))
            return new ShortCircuitValue(test, false, true, no);
        if (yes is Instruction { Operation: BoundLoadConst { Value: 1 } } && IsBoolean(no))
            return new ShortCircuitValue(test, true, false, no);
        if (no is Instruction { Operation: BoundLoadConst { Value: 1 } } && IsBoolean(yes))
            return new ShortCircuitValue(test, false, false, yes);
        return new ConditionalValue(test, yes, no);

        bool IsBoolean(ILInstruction value) => value switch
        {
            ShortCircuitValue or ComparisonValue => true,
            Instruction { Operation: BoundCall { Target: IrModuleCallTarget { ReturnMarshal.Kind: Emit.ValueKind.Boolean } } } => true,
            Instruction { Operation: BoundBinary { Op: IrBinaryOp.Ceq or IrBinaryOp.Cgt or IrBinaryOp.CgtUn or IrBinaryOp.Clt or IrBinaryOp.CltUn } } => true,
            LdLoc { Variable: { Kind: VariableKind.Parameter } v } => function.Method.Parameters[v.Index].Marshal.Kind == Emit.ValueKind.Boolean,
            LdLoc { Variable: { Kind: VariableKind.Local } v } => function.Method.Locals[v.Index].Marshal.Kind == Emit.ValueKind.Boolean,
            _ => false
        };
    }

    internal static bool IsNormalized(ILInstruction instruction) => instruction switch
    {
        ComparisonValue => true,
        ShortCircuitValue logical => IsNormalized(logical.Right),
        Instruction { Operation: BoundBinary { Op: IrBinaryOp.Ceq or IrBinaryOp.Cgt or IrBinaryOp.CgtUn
            or IrBinaryOp.Clt or IrBinaryOp.CltUn } or BoundUnary { Op: IrUnaryOp.ToBoolean }
            or BoundLoadConst { Value: 0 or 1 } } => true,
        ConditionalValue conditional => IsNormalized(conditional.WhenTrue) && IsNormalized(conditional.WhenFalse),
        _ => false
    };
}
