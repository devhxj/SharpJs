using System.Reflection.Metadata;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir;

/// <summary>从验证图证明可复用的字符串操作、浮点谓词与整数选择。</summary>
/// <remarks>
/// 只沿接收者非空、索引有效的成功路径取证。每一步都必须使用上一步验证过的值，
/// 否则优化可能省掉转换、复制或用户代码。块编号随 IL 布局变化，应沿实际分支查找后继。
/// </remarks>
internal readonly record struct VerifiedBindingFacts(
    bool OrdinalEquality,
    bool Concatenation,
    bool StringLength,
    bool StringCharacter,
    ScalarRewrite Rewrite = ScalarRewrite.None,
    StackType OperandType = default)
{
    internal static VerifiedBindingFacts Read(IrMethod implementation)
    {
        if (!implementation.ExceptionRegions.IsEmpty || implementation.Blocks.IsDefaultOrEmpty) return default;
        var entry = implementation.Blocks[0];
        if (implementation is { IsInstance: false, IsSingleBlock: true } &&
            (implementation.HasPrimitiveSignature(PrimitiveTypeCode.Boolean, PrimitiveTypeCode.Single) ||
             implementation.HasPrimitiveSignature(PrimitiveTypeCode.Boolean, PrimitiveTypeCode.Double)) &&
            entry.Terminator is IrReturn { ValueSlot: 0 })
        {
            // 比较无穷大必须区分符号。x != x 的两次读取必须是同一份已求值的形参。
            ScalarRewrite? predicate = entry.Ops switch
            {
                [IrLoadArg { Index: 0, Slot: 0 }, IrLoadArg { Index: 0, Slot: 1 },
                 IrBinary { Op: IrBinaryOp.Ceq, LeftSlot: 0, RightSlot: 1, Slot: 0 },
                 IrLoadConst { Value: 0, Slot: 1 }, IrBinary { Op: IrBinaryOp.Ceq, LeftSlot: 0, RightSlot: 1, Slot: 0 }]
                    => ScalarRewrite.IsNaN,
                [IrLoadArg { Index: 0, Slot: 0 }, IrLoadConst { Slot: 1, Value: var number },
                 IrBinary { Op: IrBinaryOp.Ceq, LeftSlot: 0, RightSlot: 1, Slot: 0 }] => number switch
                {
                    float.PositiveInfinity or double.PositiveInfinity => ScalarRewrite.IsPositiveInfinity,
                    float.NegativeInfinity or double.NegativeInfinity => ScalarRewrite.IsNegativeInfinity,
                    _ => null
                },
                _ => null
            };
            if (predicate is { } operation) return new(false, false, false, false, operation, StackType.Float64);
        }
        // 由 CIL 比较指令确定有符号顺序。byte 和 ushort 已零扩展到 i4，可以使用同一证明。
        // uint 和 ulong 的高位在栈上可能是负数，不能把 bge.un/ble.un 当作普通比较。
        // 两条边必须直接返回相应形参，排除副作用、窄化和浮点的 NaN 与负零语义。
        var result = TypeShapeInfo.PrimitiveCode(implementation.ReturnType);
        if (!implementation.IsInstance && PrimitiveStorage.FromCode(result).IsPrimitive &&
            result is not (PrimitiveTypeCode.Boolean or PrimitiveTypeCode.Single or PrimitiveTypeCode.Double) &&
            implementation.HasPrimitiveSignature(result, result, result) &&
            entry is { Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                             IrLoadArg { Index: 1, Slot: 1, NeedsClone: false }],
                Terminator: IrBranchCmp { Kind: IrCmpKind.Ge or IrCmpKind.Le, LeftSlot: 0, RightSlot: 1,
                    OperandType: StackType.Int32 or StackType.Int64 or StackType.NativeInt } branch } &&
            ReturnsArgument(implementation.FindBlock(branch.TrueBlockId), 0) &&
            ReturnsArgument(implementation.FindBlock(branch.FalseBlockId), 1))
            return new(false, false, false, false, branch.Kind == IrCmpKind.Ge ?
                ScalarRewrite.SelectGreater : ScalarRewrite.SelectLesser, branch.OperandType);

        if (implementation.IsSingleBlock && entry.Terminator is IrReturn { ValueSlot: 0 } &&
            IsOrderedConcatenation(implementation, entry)) return new(false, true, false, false);
        if (implementation.IsSingleBlock &&
            entry is { Terminator: IrReturn { ValueSlot: 0 }, Ops: [
                IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                IrLoadArg { Index: 1, Slot: 1, NeedsClone: false },
                IrCall { ResultSlot: 0, ArgSlots: [0, 1], CloneReturn: false, Target: IrInlineCallTarget target }] })
            return new(target.Template.SameOperation(StringOperations.Equal), false, false, false);

        if (entry is not { Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false }],
                Terminator: IrBranchIf { ConditionSlot: 0, BranchWhenTrue: true, TrueBlockId: var nonNull } } ||
            implementation.FindBlock(nonNull) is not { } valid) return default;

        bool length = valid is
        {
            Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                  IrCall { ResultSlot: 0, ArgSlots: [0], CloneReturn: false, Target: IrInlineCallTarget call }],
            Terminator: IrReturn { ValueSlot: 0 }
        } && call.Template.SameOperation(StringOperations.Length);
        return new(false, false, length, IsCheckedCharacterRead(implementation, valid));
    }

    // 对拼接树的结合顺序没有要求。每个原始参数都必须恰好按序压栈一次，
    // 中间操作只能把栈顶相邻的两个字符串（null 视为空串）合并成一个结果。
    private static bool IsOrderedConcatenation(IrMethod method, IrBlock entry)
    {
        if (method.Parameters.Length < 2 || method.IsInstance ||
            !TypeShapeInfo.IsPrimitive(method.ReturnType, PrimitiveTypeCode.String)) return false;
        int next = 0, depth = 0;
        foreach (var op in entry.Ops)
        {
            if (op is IrLoadArg { NeedsClone: false } input && input.Index == next && input.Slot == depth &&
                next < method.Parameters.Length && TypeShapeInfo.IsPrimitive(method.Parameters[next].Type, PrimitiveTypeCode.String))
            {
                next++;
                depth++;
            }
            else if (depth >= 2 && op is IrCall { ArgSlots: [var left, var right], CloneReturn: false,
                Target: IrInlineCallTarget target } call && left == depth - 2 && right == depth - 1 &&
                call.ResultSlot == left && target.Template.SameOperation(StringOperations.Concat))
                depth--;
            else return false;
        }
        return depth == 1 && next == method.Parameters.Length;
    }

    // 复用自举声明中的完整表达式。验证器只证明写入的运算与所声明的运算相同，不推测宿主方法名的含义。
    private static class StringOperations
    {
        internal static readonly InlineTemplate Length = InlineTemplate.Required(StringExpressions.Length, 1);
        internal static readonly InlineTemplate Character = InlineTemplate.Required(StringExpressions.Character, 2);
        internal static readonly InlineTemplate Equal = InlineTemplate.Required(StringExpressions.Equal, 2);
        internal static readonly InlineTemplate Concat = InlineTemplate.Required(StringExpressions.Concat, 2);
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
        } && size.Template.SameOperation(StringOperations.Length) &&
        method.FindBlock(inRange) is
        {
            Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false }, IrLoadArg { Index: 1, Slot: 1, NeedsClone: false },
                  IrCall { ResultSlot: 0, ArgSlots: [0, 1], CloneReturn: false, Target: IrInlineCallTarget character },
                  IrConv { Kind: IrConvKind.U2, Slot: 0, SourceSlot: 0 }],
            Terminator: IrReturn { ValueSlot: 0 }
        } && character.Template.SameOperation(StringOperations.Character);
}
