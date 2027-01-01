using SharpJs.Compiler.Bindings;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class WhitelistOptimization
{
    private sealed partial class Visitor
    {
        private Dictionary<Instruction, ILInstruction>? sliceCounts;

        /// <summary>仅在 CLR 两项边界检查必定成功时将区间改写为 JS 的半开区间。两端均按 UTF-16 索引。</summary>
        private bool InlineSlice(Instruction node, BoundCall call)
        {
            if (node.ResultType != StackType.Object || node.Children is not [var text, var start, ..]) return false;
            bool zero = start is Instruction { Operation: BoundLoadConst { Value: 0 } };
            if (zero && node.Children.Length == 2)
            {
                // 从零到末尾保留原引用。起点是无副作用的字面量，判空不会越过其它实参。
                var receiver = ReferenceFacts.NonNull(text) || StableText(text) is { } input && HasBound(input.Variable)
                    ? text : LoopEntryChecks.Check(text);
                node.Rewrite(call with { Arity = 1, Target = new IrInlineCallTarget(Expressions.Identity) }, [receiver]);
                node.NonNullResult = true;
                return true;
            }
            int minimum = MinimumLength(text);
            if (node.Children.Length == 2)
            {
                if (StableText(text) is { } local && LengthReceiver(start)?.Variable == local.Variable)
                {
                    // s[s.Length..] 总是空串。保留原长度读取的判空，避免把 ^0 写成 slice(-0)。
                    var empty = new Instruction(new BoundLoadConst(StackType.Object, ""), StackType.Object, [], node.Origin);
                    if (InputOf(start, LengthFacts.Text) is Instruction check)
                        node.Rewrite(call with { Arity = 1, Target = new IrInlineCallTarget(Expressions.Identity) },
                            [new OrderedValue([new StLoc(null, check, check.Origin)], empty)]);
                    else node.Rewrite(empty.Operation, []);
                }
                else if (text is LdLoc input && DistanceFromEnd(input.Variable, start, minimum) is { } distance)
                {
                    // 仅正距离能用负下标。已证明范围，JS 无需再次读长度，也不会把越界下标钳到 0。
                    node.Children[1] = distance is Instruction { Operation: BoundLoadConst { Value: int n } }
                        ? Instruction.Int32(-n, distance)
                        : new Instruction(new BoundUnary(StackType.Int32, IrUnaryOp.Neg, false), StackType.Int32,
                            [distance], distance.Origin);
                    (sliceCounts ??= [])[node] = distance;
                    node.InlineCall(Expressions.SliceFrom);
                }
                else if (InRange(text, start, allowEnd: true)) node.InlineCall(Expressions.SliceFrom);
                else return false;
            }
            else
            {
                if (node.Children is not [_, _, var count]) return false;
                if (zero && StableText(text) is { } local && LengthReceiver(count)?.Variable == local.Variable)
                {
                    // s[..s.Length] 原来的长度读取可能携带判空，只消除读取本身。
                    node.Rewrite(call with { Arity = 1, Target = new IrInlineCallTarget(Expressions.Identity) },
                        [InputOf(count, LengthFacts.Text)!]);
                }
                else
                {
                    // slice 接受结束位置。限定常量起点，避免把带副作用的起点读两次。
                    if (start is not Instruction { Operation: BoundLoadConst { Value: int i and >= 0 } } ||
                        Int32Range.Of(count) is not { Min: >= 0 } size || size.Max > minimum - i ||
                        minimum == 0 && !ReferenceFacts.NonNull(text)) return false;
                    var end = zero ? count : count is Instruction { Operation: BoundLoadConst { Value: int n } }
                        ? Instruction.Int32(i + n, count)
                        : new Instruction(new BoundBinary(StackType.Int32, IrBinaryOp.Add, false) { FitsInt32 = true },
                            StackType.Int32, [start, count], count.Origin);
                    (sliceCounts ??= [])[node] = count;
                    node.Rewrite(call with { Target = new IrInlineCallTarget(Expressions.SliceRange) }, [text, start, end]);
                }
            }
            node.NonNullResult = true;
            return true;
        }

        /// <summary>只取长度时消除中间字符串。单参数切片保留原接收者和起点的各一次求值。</summary>
        private bool ReadSliceLength(Instruction node, BoundCall call, ILInstruction receiver)
        {
            if (receiver is not Instruction { Operation: BoundCall { Target: IrInlineCallTarget target },
                Children: [var text, var start, ..] } slice) return false;
            // 显式长度或反向切片的距离只在接收者可丢弃时直接返回。含调用或插值的接收者仍须执行。
            if (sliceCounts != null && sliceCounts.TryGetValue(slice, out var count))
            {
                if (StableText(text) == null && text is not Instruction { Operation: BoundLoadConst }) return false;
                node.Rewrite(call with { Target = new IrInlineCallTarget(Expressions.Identity),
                    IntegerRange = Int32Range.Of(count) }, [count]);
                return true;
            }
            if (target.Template == Expressions.SliceFrom)
            {
                var length = text is Instruction { Operation: BoundLoadConst { Value: string literal } }
                    ? Instruction.Int32(literal.Length, text)
                    : new Instruction(NativeLength(call), StackType.Int32, [text], text.Origin);
                node.Rewrite(new BoundBinary(StackType.Int32, IrBinaryOp.Sub, false) { FitsInt32 = true }, [length, start]);
                return true;
            }
            return false;
        }
    }
}
