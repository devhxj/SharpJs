namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>统一判定条件表达式能否恢复为短路运算，以及数值消费者能否假设结果已经规范为 0 或 1。</summary>
/// <remarks>布尔签名的局部变量仍可能存有非规范 i4。可以在分支中测试真假，
/// 但按整数比较和运算时必须保留实际值。两个判断不能互相替代。</remarks>
internal static class BooleanFacts
{
    /// <summary>ILSpy 值表达式与结构恢复产生的菱形分支使用同一判定。右侧仍只在选中时求值。</summary>
    internal static ILInstruction Conditional(StructuredMethodIr function, Transfer test, ILInstruction yes, ILInstruction no)
    {
        if (NullableFacts.Coalesce(test, yes, no) is { } coalesced) return coalesced;
        if (no is Instruction { Operation: BoundLoadConst { Value: 0 } } && CanTestDirectly(function, yes))
            return new ShortCircuitValue(test, true, true, yes);
        if (yes is Instruction { Operation: BoundLoadConst { Value: 0 } } && CanTestDirectly(function, no))
            return new ShortCircuitValue(test, false, true, no);
        if (yes is Instruction { Operation: BoundLoadConst { Value: 1 } } && CanTestDirectly(function, no))
            return new ShortCircuitValue(test, true, false, no);
        if (no is Instruction { Operation: BoundLoadConst { Value: 1 } } && CanTestDirectly(function, yes))
            return new ShortCircuitValue(test, false, false, yes);
        return new ConditionalValue(test, yes, no);
    }

    /// <summary>只测试是否为零时，JS boolean 与对应的 i4 真值相同。与 1 比较时仍须检查规范性。</summary>
    internal static bool CanTestDirectly(StructuredMethodIr function, ILInstruction value) => value switch
    {
        ShortCircuitValue or ComparisonValue => true,
        Instruction { Operation: BoundCall { Target: IrModuleCallTarget { ReturnMarshal.Kind: Emit.ValueKind.Boolean } } } => true,
        Instruction { Operation: BoundBinary { ComparisonKind: not null } } => true,
        LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter } v } =>
            function.Method.Parameters[v.Index].Marshal.Kind == Emit.ValueKind.Boolean,
        LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Local } v } =>
            function.Method.Locals[v.Index].Marshal.Kind == Emit.ValueKind.Boolean,
        _ => false
    };

    internal static bool IsNormalized(ILInstruction instruction) => instruction switch
    {
        ComparisonValue => true,
        ShortCircuitValue logical => IsNormalized(logical.Right),
        Instruction { Operation: BoundBinary { ComparisonKind: not null } or BoundUnary { Op: IrUnaryOp.ToBoolean }
            or BoundLoadConst { Value: 0 or 1 } } => true,
        ConditionalValue conditional => IsNormalized(conditional.WhenTrue) && IsNormalized(conditional.WhenFalse),
        _ => false
    };

    /// <summary>已分配的引用无需再次判空。向量还须证明未逃逸，才能按分配时的长度化简短路检查。</summary>
    /// <remarks>只跳过读取局部的测试，保留实际分配、元素求值及后续条件。即便长度已知，直接的 newarr 也不能丢弃。</remarks>
    internal static bool AlwaysEvaluatesRight(LogicalTest logical)
    {
        var (left, required) = logical.Left.UnderlyingCondition(logical.And);
        if (left is { End: Predicate { ConditionType: StackType.Object } predicate,
            Children: [LdLoc { IsAddress: false, Variable.AddressCount: 0 } value] })
            return predicate.BranchWhenTrue == required && ReferenceFacts.NonNull(value);
        if (left is not { End: Comparison { OperandType: StackType.Int32, Kind: IrCmpKind.Eq or IrCmpKind.NeUn } cmp,
                Children: [var length, Instruction { Operation: BoundLoadConst { Value: int expected } }] } ||
            LengthFacts.VectorReceiver(length) is not { } receiver ||
            ReferenceFacts.Source(receiver) is not Instruction
                { Operation: BoundNewArray { Access: ArrayAccess.Direct } } array ||
            LengthFacts.AllocatedSize(array) is not { } size) return false;
        var needsEqualLength = (cmp.Kind == IrCmpKind.Eq) == required;
        return (size == expected) == needsEqualLength;
    }
}
