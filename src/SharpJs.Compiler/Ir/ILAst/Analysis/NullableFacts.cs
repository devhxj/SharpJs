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
    } && PureTest(left) && PureTest(right);

    private static bool PureTest(ILInstruction test) => Tested(test) is { Variable.AddressCount: 0 } ||
        test is Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.NullableHasValue, DispatchSlot: null },
            Children: [Instruction { Operation: BoundCapture { Access: CaptureAccess.Load, ReadOnly: true, StackType: StackType.Object } }] };

    internal static bool CanDefer(ILInstruction fallback) =>
        fallback.ResultType != StackType.ManagedRef && SemanticHelper.IsPure(fallback.Flags);

    /// <summary>可空载体用 null 表示缺值，有值一臂可以直接交付基元。
    /// 引用成员本身也可能为 null，此时不能让 ?? 触发只属于空接收者的另一条路径。</summary>
    internal static bool CanGuardResult(Instruction access, ILInstruction fallback)
    {
        var missing = fallback is Instruction { Operation: BoundLoadConst { Value: null } };
        return access.ResultType switch
        {
            StackType.Object => missing,
            StackType.Int32 or StackType.Int64 or StackType.Float64 or StackType.NativeInt =>
                missing || access.ResultType == fallback.ResultType,
            _ => false
        };
    }

    /// <summary>从内向外恢复同一接收者的连续判空。每层只能消费紧邻的一次解引用。</summary>
    internal static NullCoalescingValue? GuardedAccess(Transfer test, ILInstruction yes, ILInstruction no)
    {
        if (test is not { End: Predicate { ConditionType: StackType.Object } branch,
            Children: [LdLoc { IsAddress: false, Variable.AddressCount: 0 } input] }) return null;
        var present = branch.BranchWhenTrue ? yes : no;
        var fallback = branch.BranchWhenTrue ? no : yes;
        if (LengthFacts.Receiver(present)?.Variable == input.Variable)
            return new(LengthFacts.OptionalRead(input, present), fallback, test.Origin);

        // a?.Child?.N 的两次缺值都交付 null。a?.Child.N 仍须在 Child 为空时抛出，
        // a == null ? 1 : a.Child?.N ?? 2 也不能把两个不同的回退合并。
        if (fallback is not Instruction { Operation: BoundLoadConst { Value: null } } ||
            present is not NullCoalescingValue { Children: [var guarded,
                Instruction { Operation: BoundLoadConst { Value: null } }] } chain) return null;
        var first = guarded switch
        {
            Instruction length when LengthFacts.IsOptional(length) => length,
            OptionalAccess access => access.Access,
            _ => null
        };
        if (first == null) return null;
        while (first.Children[0] is OptionalAccess part) first = part.Access;
        // 委托从字段取出后调用，不能让可选链给它绑定一个隐式的 JS this。
        if (first.Operation is BoundInvokeDelegate ||
            first.Children[0] is not Instruction { Children: [LdLoc { IsAddress: false } receiver, ..] } member ||
            receiver.Variable != input.Variable || !CallTargetFacts.CanUseOptionalAccess(member.Operation)) return null;
        first.Children[0] = new OptionalAccess(member, test.Origin);
        return chain;
    }

    /// <summary>只有一臂必空、另一臂必有值时，才允许把回退或出站转换放入对应的分支。</summary>
    internal static ILInstruction? PresentArm(ConditionalValue conditional)
    {
        if (conditional.WhenTrue is Instruction { Operation: BoundLoadConst { Value: null } } &&
            ReferenceFacts.NonNull(conditional.WhenFalse))
            return conditional.WhenFalse;
        if (conditional.WhenFalse is Instruction { Operation: BoundLoadConst { Value: null } } &&
            ReferenceFacts.NonNull(conditional.WhenTrue))
            return conditional.WhenTrue;
        return null;
    }

    internal static ConditionalValue? SubstituteMissing(ILInstruction value, ILInstruction fallback) =>
        value is ConditionalValue choice && PresentArm(choice) is { } arm
            ? arm == choice.WhenTrue ? new(choice.Test, arm, fallback) : new(choice.Test, fallback, arm)
            : null;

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
