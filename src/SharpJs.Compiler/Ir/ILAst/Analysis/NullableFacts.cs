namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>识别可空载体的直接读取，供分支分析、合流与表达式发射共享。</summary>
/// <remarks>HasValue 测试的是空状态，不能把有效的 0 或 false 当作缺失。
/// 只在载体已脱离引用单元时读取，不跳过真实的解引用、结构体复制和默认实参求值。</remarks>
internal static class NullableFacts
{
    internal static LdLoc? Tested(ILInstruction test) => test is Instruction
    {
        Operation: BoundRuntimeCall { Operation: RuntimeOp.NullableHasValue, DispatchSlot: null },
        Children: [LdLoc { IsAddress: false, Variable.StackType: StackType.Object } local]
    } ? local : null;

    /// <summary>提升运算对两个临时量分别测试 HasValue 再按位与。两次纯读取可以短路。</summary>
    internal static bool Both(ILInstruction test) => test is Instruction
    {
        Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.And }, Children: [var left, var right]
    } && Tested(left) is { Variable.AddressCount: 0 } && Tested(right) is { Variable.AddressCount: 0 };

    internal static bool CanDefer(ILInstruction fallback) =>
        fallback.ResultType != StackType.ManagedRef && SemanticHelper.IsPure(fallback.Flags);

    /// <summary>只有一臂必空、另一臂必有值时，才能把 ?? 的右值直接放到空分支中。</summary>
    internal static ConditionalValue? SubstituteMissing(ILInstruction value, ILInstruction fallback)
    {
        if (value is not ConditionalValue conditional) return null;
        if (conditional.WhenTrue is Instruction { Operation: BoundLoadConst { Value: null } } &&
            ReferenceFacts.NonNull(conditional.WhenFalse))
            return new(conditional.Test, fallback, conditional.WhenFalse);
        if (conditional.WhenFalse is Instruction { Operation: BoundLoadConst { Value: null } } &&
            ReferenceFacts.NonNull(conditional.WhenTrue))
            return new(conditional.Test, conditional.WhenTrue, fallback);
        return null;
    }

    /// <summary>仅配对同一未取址局部的状态测试和取值。两个自定义默认值可能不同，不能视为空值相等。</summary>
    internal static LdLoc? GuardedInteger(ILInstruction test, ILInstruction value) =>
        Tested(test) is { Variable.AddressCount: 0 } present && value is Instruction
        {
            Operation: BoundRuntimeCall { Operation: RuntimeOp.NullableDefault, DispatchSlot: null, CloneReturn: false,
                ResultType: StackType.Int32 },
            Children: [LdLoc { IsAddress: false } read, Instruction { Operation: BoundLoadConst { Value: 0 } }]
        } && present.Variable == read.Variable ? present : null;

    /// <summary>直接装箱再按原类型拆箱不会暴露箱的身份。结构体有独立复制语义，不能走这条路径。</summary>
    internal static ILInstruction? Unboxed(Instruction instruction) => instruction is
    {
        Operation: BoundUnboxAny { Nullable: true } read,
        Children: [Instruction { Operation: BoundBox { Nullable: true } box, Children: [var value] }]
    } && read.TypeTag == box.TypeTag && PrimitiveStorage.FromTag(read.TypeTag).IsPrimitive && ReferenceFacts.Defined(value)
        ? value : null;

    internal static ILInstruction? Coalesce(Transfer test, ILInstruction yes, ILInstruction no)
    {
        if (test is not { End: Predicate { BranchWhenTrue: var positive }, Children: [var condition] } ||
            Tested(condition) is not { Variable.AddressCount: 0 } receiver) return null;
        var selected = positive ? yes : no;
        if (selected is LdLoc { IsAddress: false } kept && kept.Variable == receiver.Variable)
            return new NullCoalescingValue(receiver, positive ? no : yes, test.Origin);
        if (selected is not Instruction { Operation: BoundRuntimeCall { CloneReturn: false, DispatchSlot: null } call,
                Children: [LdLoc { IsAddress: false } read, ..] } present || read.Variable != receiver.Variable)
            return null;
        if (call.Operation == RuntimeOp.NullableValue ||
            call.Operation == RuntimeOp.NullableDefault && CanDefer(present.Children[1]))
            return new NullCoalescingValue(receiver, positive ? no : yes, test.Origin);
        return null;
    }
}
