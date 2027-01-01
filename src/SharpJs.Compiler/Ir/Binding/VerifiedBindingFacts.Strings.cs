using System.Reflection.Metadata;

namespace SharpJs.Compiler.Ir;

internal readonly partial record struct VerifiedBindingFacts
{
    /// <summary>从闭合签名、实参来源和控制流共同识别字符串原语。只有已确认的空值异常边才提供非空证明。</summary>
    private static ScalarRewrite ReadStringOperation(IrMethod method, IrBlock entry)
    {
        if (method.IsSingleBlock && method.HasPrimitiveSignature(PrimitiveTypeCode.Boolean,
                PrimitiveTypeCode.String, PrimitiveTypeCode.String) &&
            entry is { Terminator: IrReturn { ValueSlot: 0 }, Ops: [
                IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
                IrLoadArg { Index: 1, Slot: 1, NeedsClone: false },
                IrCall { ResultSlot: 0, ArgSlots: [0, 1], CloneReturn: false, Target: IrInlineCallTarget compare }, ..] } &&
            compare.Template.SameOperation(StringOperations.Equal))
        {
            if (entry.Ops.Length == 3) return ScalarRewrite.StringEquality;
            if (EndsWithZeroTest(entry, 3)) return ScalarRewrite.StringInequality;
        }

        if (entry is not { Ops: [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false }],
                Terminator: IrBranchIf(0, true, var present, var missing, StackType.Object) } ||
            method.FindBlock(present) is not { } valid || method.FindBlock(missing) is not { } absent)
            return ScalarRewrite.None;

        bool readsLength = valid.Ops is [IrLoadArg { Index: 0, Slot: 0, NeedsClone: false },
            IrCall { ResultSlot: 0, ArgSlots: [0], CloneReturn: false, Target: IrInlineCallTarget length }, ..] &&
            length.Template.SameOperation(StringOperations.Length);
        if (readsLength && valid.Terminator is IrReturn { ValueSlot: 0 } && EndsWithZeroTest(valid, 2) &&
            method.HasPrimitiveSignature(PrimitiveTypeCode.Boolean, PrimitiveTypeCode.String) &&
            absent is { Ops: [IrLoadConst { Slot: 0, Value: 1 }], Terminator: IrReturn { ValueSlot: 0 } })
            return ScalarRewrite.StringNullOrEmpty;

        if (absent.Ops is not [IrNewException { Slot: 0, Types: [var exception, ..] }, IrThrow(0)] ||
            exception != typeof(NullReferenceException).FullName) return ScalarRewrite.None;
        if (readsLength && valid is { Ops.Length: 2, Terminator: IrReturn { ValueSlot: 0 } } &&
            method.HasPrimitiveSignature(PrimitiveTypeCode.Int32, PrimitiveTypeCode.String))
            return ScalarRewrite.StringLength;
        if (method.HasPrimitiveSignature(PrimitiveTypeCode.Char, PrimitiveTypeCode.String, PrimitiveTypeCode.Int32) &&
            IsCheckedCharacterRead(method, valid)) return ScalarRewrite.StringCharacter;
        if (readsLength && IsCheckedSlice(method, valid)) return ScalarRewrite.StringSlice;
        return ScalarRewrite.None;

        static bool EndsWithZeroTest(IrBlock block, int start) => block.Ops.AsSpan()[start..] is
            [IrLoadConst { Slot: 1, Value: 0 }, IrBinary { Slot: 0, Op: IrBinaryOp.Ceq, LeftSlot: 0, RightSlot: 1 }];
    }

    /// <summary>验证两种切片的成功路径。起点可等于长度，显式计数的上界按 length - count 检查，避免加法溢出。</summary>
    /// <remarks>改写前还需在使用点证明所有检查必定通过。取不到证明时继续调用原实现，保留各异常的参数名。</remarks>
    private static bool IsCheckedSlice(IrMethod method, IrBlock first)
    {
        if (first is not { Ops: [_, _, IrStoreLocal { SourceSlot: 0, Index: var size, NeedsClone: false },
                IrLoadArg { Slot: 0, Index: 1, NeedsClone: false }, IrLoadConst { Slot: 1, Value: 0 }],
                Terminator: IrBranchCmp(0, 1, StackType.Int32, IrCmpKind.Lt, _, var upper) } ||
            method.FindBlock(upper) is not
                { Ops: [IrLoadArg { Slot: 0, Index: 1, NeedsClone: false },
                    IrLoadLocal { Slot: 1, Index: var bound, NeedsClone: false }],
                  Terminator: IrBranchCmp(0, 1, StackType.Int32, IrCmpKind.Le, var startValid, _) } ||
            size != bound || method.FindBlock(startValid) is not { } next) return false;

        if (method.HasPrimitiveSignature(PrimitiveTypeCode.String, PrimitiveTypeCode.String, PrimitiveTypeCode.Int32))
            return next.Ops is [_, _, IrLoadLocal { Slot: 2, Index: var length, NeedsClone: false },
                IrLoadArg { Slot: 3, Index: 1, NeedsClone: false },
                IrBinary { Op: IrBinaryOp.Sub, Type: StackType.Int32, Slot: 2, LeftSlot: 2, RightSlot: 3 }, _] &&
                length == size && SlicesInput(next);

        return method.HasPrimitiveSignature(PrimitiveTypeCode.String, PrimitiveTypeCode.String,
                PrimitiveTypeCode.Int32, PrimitiveTypeCode.Int32) &&
            next is { Ops: [IrLoadArg { Slot: 0, Index: 2, NeedsClone: false }, IrLoadConst { Slot: 1, Value: 0 }],
                Terminator: IrBranchCmp(0, 1, StackType.Int32, IrCmpKind.Lt, _, var countUpper) } &&
            method.FindBlock(countUpper) is
                { Ops: [IrLoadArg { Slot: 0, Index: 1, NeedsClone: false },
                        IrLoadLocal { Slot: 1, Index: var limit, NeedsClone: false },
                        IrLoadArg { Slot: 2, Index: 2, NeedsClone: false },
                        IrBinary { Op: IrBinaryOp.Sub, Type: StackType.Int32, Slot: 1, LeftSlot: 1, RightSlot: 2 }],
                  Terminator: IrBranchCmp(0, 1, StackType.Int32, IrCmpKind.Le, var valid, _) } &&
            limit == size && method.FindBlock(valid) is
                { Ops: [_, _, IrLoadArg { Slot: 2, Index: 2, NeedsClone: false }, _] } result && SlicesInput(result);

        static bool SlicesInput(IrBlock block) => block is { Terminator: IrReturn { ValueSlot: 0 }, Ops:
            [IrLoadArg { Slot: 0, Index: 0, NeedsClone: false }, IrLoadArg { Slot: 1, Index: 1, NeedsClone: false }, ..,
             IrCall { ResultSlot: 0, ArgSlots: [0, 1, 2], CloneReturn: false, Target: IrInlineCallTarget slice }] } &&
            slice.Template.SameOperation(StringOperations.Slice);
    }
}
