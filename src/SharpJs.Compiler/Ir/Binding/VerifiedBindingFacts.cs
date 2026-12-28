namespace SharpJs.Compiler.Ir;

/// <summary>由实际 CIL 操作与常量证明的 IEEE 754 谓词，不依赖成员名。</summary>
internal enum FloatingPredicate { IsNaN, PositiveInfinity, NegativeInfinity }

/// <summary>从自举实现的验证图证明可复用的字符串操作与有符号整数选择。</summary>
/// <remarks>
/// 只沿接收者非空、索引有效的成功路径取证。每一步都必须使用上一步验证过的值，
/// 否则优化可能省掉转换、复制或用户代码。块编号随 IL 布局变化，应沿实际分支查找后继。
/// </remarks>
internal readonly record struct VerifiedBindingFacts(
    bool OrdinalEquality,
    bool Concatenation,
    bool StringLength,
    bool StringCharacter,
    Comparison? IntegerSelection = null,
    FloatingPredicate? Predicate = null)
{
    internal static VerifiedBindingFacts Read(IrMethod implementation)
    {
        if (!implementation.ExceptionRegions.IsEmpty || implementation.Blocks.IsDefaultOrEmpty) return default;
        var entry = implementation.Blocks[0];
        if (implementation is { IsInstance: false, IsSingleBlock: true, Parameters: [{ Type.Display: "float32" or "float64" }],
            ReturnType.Display: "bool" } && entry.Terminator is IrReturn { ValueSlot: 0 })
        {
            // 比较无穷大必须区分符号。x != x 的两次读取必须是同一份已求值的形参。
            FloatingPredicate? predicate = entry.Ops switch
            {
                [IrLoadArg { Index: 0, Slot: 0 }, IrLoadArg { Index: 0, Slot: 1 },
                 IrBinary { Op: IrBinaryOp.Ceq, LeftSlot: 0, RightSlot: 1, Slot: 0 },
                 IrLoadConst { Value: 0, Slot: 1 }, IrBinary { Op: IrBinaryOp.Ceq, LeftSlot: 0, RightSlot: 1, Slot: 0 }]
                    => FloatingPredicate.IsNaN,
                [IrLoadArg { Index: 0, Slot: 0 }, IrLoadConst { Slot: 1, Value: var number },
                 IrBinary { Op: IrBinaryOp.Ceq, LeftSlot: 0, RightSlot: 1, Slot: 0 }] => number switch
                {
                    float.PositiveInfinity or double.PositiveInfinity => FloatingPredicate.PositiveInfinity,
                    float.NegativeInfinity or double.NegativeInfinity => FloatingPredicate.NegativeInfinity,
                    _ => null
                },
                _ => null
            };
            if (predicate != null) return new(false, false, false, false, Predicate: predicate);
        }
        // 只承认比较两个有符号形参并直接返回其中一个的叶函数。检查两条边，
        // 防止省掉边界检查、附加调用或大小相反的实现。浮点比较另有 NaN 和负零语义。
        if (implementation is { IsInstance: false, Parameters: [var first, var second], ReturnType.Display: "int32" or "int64" } &&
            first.Type.Display == implementation.ReturnType.Display && second.Type.Display == first.Type.Display &&
            entry is { Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                             IrLoadArg { Index: 1, Slot: 1, NeedsClone: false }],
                Terminator: IrBranchCmp { Kind: IrCmpKind.Ge or IrCmpKind.Le, LeftSlot: 0, RightSlot: 1 } branch } &&
            ReturnsArgument(implementation.FindBlock(branch.TrueBlockId), 0) &&
            ReturnsArgument(implementation.FindBlock(branch.FalseBlockId), 1))
            return new(false, false, false, false, new Comparison(branch.OperandType, branch.Kind));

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

    private static bool ReturnsArgument(IrBlock? block, int index) => block is
    {
        Ops: [IrLoadArg { Index: var argument, Slot: 0, NeedsClone: false }],
        Terminator: IrReturn { ValueSlot: 0 }
    } && argument == index;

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
