namespace SharpJs.Compiler.Ir;

/// <summary>
/// Slot-free binding-shape facts proved at the verification boundary. Exact
/// block, branch, operand-slot and parsed-template matching stays here.
/// </summary>
internal readonly record struct VerifiedBindingFacts(
    bool OrdinalEquality,
    bool Concatenation,
    bool StringLength,
    bool StringCharacter)
{
    internal static VerifiedBindingFacts Read(IrMethod implementation)
    {
        if (!implementation.ExceptionRegions.IsEmpty) return default;
        bool ordinalEquality = false;
        bool concatenation = false;
        bool stringLength = false;
        bool stringCharacter = false;
        // Only the non-null, in-bounds paths can be elided. Check the actual
        // branches, operand slots and parsed templates on those paths.
        if (implementation.Blocks is [{ Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false }],
            Terminator: IrBranchIf { ConditionSlot: 0, BranchWhenTrue: true, TrueBlockId: 2 } }, _, var valid, ..])
        {
            if (valid is { Id: 2, Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                    IrCall { ResultSlot: 0, ArgSlots: [0], CloneReturn: false, Target: IrInlineCallTarget length }],
                    Terminator: IrReturn { ValueSlot: 0 } } && length.Template.IsStringLength)
                stringLength = true;
            if (valid is { Id: 2, Ops: [IrLoadArg { Index: 1, Slot: 0, NeedsClone: false }, IrLoadConst { Value: 0, Slot: 1 }],
                    Terminator: IrBranchCmp { Kind: IrCmpKind.Lt, LeftSlot: 0, RightSlot: 1, FalseBlockId: 3 } } &&
                implementation.Blocks is [_, _, _, { Id: 3, Ops: [
                    IrLoadArg { Index: 1, Slot: 0, NeedsClone: false }, IrLoadArg { Index: 0, Slot: 1, NeedsClone: false },
                    IrCall { ResultSlot: 1, ArgSlots: [1], CloneReturn: false, Target: IrInlineCallTarget size }],
                    Terminator: IrBranchCmp { Kind: IrCmpKind.Lt, LeftSlot: 0, RightSlot: 1, TrueBlockId: 5 } }, _,
                    { Id: 5, Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false }, IrLoadArg { Index: 1, Slot: 1, NeedsClone: false },
                        IrCall { ResultSlot: 0, ArgSlots: [0, 1], CloneReturn: false, Target: IrInlineCallTarget character },
                        IrConv { Kind: IrConvKind.U2, Slot: 0, SourceSlot: 0 }], Terminator: IrReturn { ValueSlot: 0 } }] &&
                size.Template.IsStringLength && character.Template.IsCharCodeAt)
                stringCharacter = true;
        }
        if (implementation.IsSingleBlock &&
            implementation.Blocks[0] is { Terminator: IrReturn { ValueSlot: 0 }, Ops: [
                IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                IrLoadArg { Index: 1, Slot: 1, NeedsClone: false },
                IrCall { ResultSlot: 0, ArgSlots: [0, 1], CloneReturn: false, Target: IrInlineCallTarget target }] })
        {
            if (target.Template.IsOrdinalStringEquality) ordinalEquality = true;
            if (target.Template.IsStringConcat) concatenation = true;
        }
        return new(ordinalEquality, concatenation, stringLength, stringCharacter);
    }
}
