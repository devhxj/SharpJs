namespace SharpJs.Compiler.Ir;

/// <summary>从自举实现的验证图证明可以直接使用的字符串操作。</summary>
/// <remarks>
/// 只沿接收者非空、索引有效的成功路径取证。每一步都必须使用上一步验证过的值，
/// 否则优化可能省掉转换、复制或用户代码。块编号随 IL 布局变化，应沿实际分支查找后继。
/// </remarks>
internal readonly record struct VerifiedBindingFacts(
    bool OrdinalEquality,
    bool Concatenation,
    bool StringLength,
    bool StringCharacter)
{
    internal static VerifiedBindingFacts Read(IrMethod implementation)
    {
        if (!implementation.ExceptionRegions.IsEmpty || implementation.Blocks.IsDefaultOrEmpty) return default;
        var entry = implementation.Blocks[0];
        if (implementation.IsSingleBlock &&
            entry is { Terminator: IrReturn { ValueSlot: 0 }, Ops: [
                IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                IrLoadArg { Index: 1, Slot: 1, NeedsClone: false },
                IrCall { ResultSlot: 0, ArgSlots: [0, 1], CloneReturn: false, Target: IrInlineCallTarget target }] })
            return new(target.Template.IsOrdinalStringEquality, target.Template.IsStringConcat, false, false);

        if (entry is not { Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false }],
                Terminator: IrBranchIf { ConditionSlot: 0, BranchWhenTrue: true, TrueBlockId: var nonNull } } ||
            implementation.FindBlock(nonNull) is not { } valid) return default;

        bool length = valid is
        {
            Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                  IrCall { ResultSlot: 0, ArgSlots: [0], CloneReturn: false, Target: IrInlineCallTarget call }],
            Terminator: IrReturn { ValueSlot: 0 }
        } && call.Template.IsStringLength;
        return new(false, false, length, IsCheckedCharacterRead(implementation, valid));
    }

    private static bool IsCheckedCharacterRead(IrMethod method, IrBlock lowerBound) =>
        lowerBound is
        {
            Ops: [IrLoadArg { Index: 1, Slot: 0, NeedsClone: false }, IrLoadConst { Value: 0, Slot: 1 }],
            Terminator: IrBranchCmp { Kind: IrCmpKind.Lt, LeftSlot: 0, RightSlot: 1, FalseBlockId: var upperBound }
        } &&
        method.FindBlock(upperBound) is
        {
            Ops: [IrLoadArg { Index: 1, Slot: 0, NeedsClone: false }, IrLoadArg { Index: 0, Slot: 1, NeedsClone: false },
                  IrCall { ResultSlot: 1, ArgSlots: [1], CloneReturn: false, Target: IrInlineCallTarget size }],
            Terminator: IrBranchCmp { Kind: IrCmpKind.Lt, LeftSlot: 0, RightSlot: 1, TrueBlockId: var inRange }
        } && size.Template.IsStringLength &&
        method.FindBlock(inRange) is
        {
            Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false }, IrLoadArg { Index: 1, Slot: 1, NeedsClone: false },
                  IrCall { ResultSlot: 0, ArgSlots: [0, 1], CloneReturn: false, Target: IrInlineCallTarget character },
                  IrConv { Kind: IrConvKind.U2, Slot: 0, SourceSlot: 0 }],
            Terminator: IrReturn { ValueSlot: 0 }
        } && character.Template.IsCharCodeAt;
}
