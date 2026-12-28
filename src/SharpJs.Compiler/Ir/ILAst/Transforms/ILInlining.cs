#nullable enable
// Copyright (c) 2011-2017 Daniel Grunwald
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this
// software and associated documentation files (the "Software"), to deal in the Software
// without restriction, including without limitation the rights to use, copy, modify, merge,
// publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons
// to whom the Software is furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or
// substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED,
// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR
// PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE
// FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR
// OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER
// DEALINGS IN THE SOFTWARE.

// Adapted from ILSpy's ILInlining. Operand restrictions model evaluation contracts.
namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>把单次定义移到唯一读点，并保留 CIL 的操作数求值和异常顺序。</summary>
/// <remarks>消费失败时保留临时变量。SnapshotReason 会进入翻译报告，必须对应首次阻止内联的约束。</remarks>
internal static class ILInlining
{
    private const int MaxDepth = 32;
    private const int MaxLookahead = 16;

    public static void Run(StructuredMethodIr function)
    {
        foreach (var block in function.Blocks)
        {
            function.Cancellation.ThrowIfCancellationRequested();
            // A reverse sweep lets later operands disappear before earlier ones.
            var statements = block.Statements;
            for (int i = statements.Count - 1; i >= 0; i--)
            {
                var store = statements[i];
                if (store.Variable is { Kind: VariableKind.StackSlot or VariableKind.Local, AddressCount: 0 } v)
                {
                    if (store.Value is not AssignmentResult && v.IsSingleDefinition && v.LoadCount == 1 && InlineIntoFollowing(block, i, v, store.Value))
                    {
                        function.Rewrites++;
                        store.Value.Origin ??= store.Origin;
                        v.StoreCount--;
                        v.LoadCount--;
                        statements.RemoveAt(i);
                        continue;
                    }
                    if (v.LoadCount == 0)
                    {
                        function.Rewrites++;
                        v.StoreCount--;
                        store.Variable = null;
                        if (SemanticHelper.IsPure(store.Value.Flags))
                        {
                            RemoveReads(store.Value);
                            statements.RemoveAt(i);
                            continue;
                        }
                    }
                }
            }
        }
    }

    private static bool InlineIntoFollowing(ILBlock block, int index, ILVariable variable, ILInstruction value)
    {
        var stores = block.Statements;
        for (int i = index + 1; i < stores.Count; i++)
        {
            var next = stores[i];
            if (next.Reads(variable)) return TryInline(next, variable, value);
            // Only extend the search for cheap stack copies. In particular a
            // read through an address cannot pass a call which may write it.
            // A local cell only captures storage. If the sole consuming
            // operation writes that very local, a pure RHS snapshot can
            // precede construction of the unobservable cell.
            if (i - index < MaxLookahead && value is Instruction { Operation: BoundMakeRef
                { Target: IrLocalReferenceTarget, NeedsClone: false } } &&
                next.Variable?.Kind == VariableKind.StackSlot && SemanticHelper.IsPure(next.Value.Flags) &&
                i + 1 < stores.Count && stores[i + 1].Value is Instruction
                    { Operation: BoundStoreIndirect, Children: [LdLoc cell, _] } && cell.Variable == variable) continue;
            if (i - index >= MaxLookahead || variable.Kind != VariableKind.StackSlot ||
                !IsStable(value) || !SemanticHelper.MayReorder(value, next)) return false;
        }
        return TryInline(block.Exit, variable, value);
    }

    private static void RemoveReads(ILInstruction value)
    {
        if (value is LdLoc load) load.Variable.LoadCount--;
        foreach (var child in value.Children) RemoveReads(child);
    }

    internal static bool TryInline(ILInstruction consumer, ILVariable variable, ILInstruction value) =>
        FindLoadInNext(consumer, variable, value, 0);

    private static bool FindLoadInNext(ILInstruction next, ILVariable variable, ILInstruction value, int depth)
    {
        if (depth >= MaxDepth)
        {
            variable.SnapshotReason = "depth limit";
            return false;
        }
        if (next is AssignmentResult or LogicalTest or ConditionalValue or ShortCircuitValue or NullCoalescingValue or
            OptionalAccess or NullCoalescingStore or NullableRegion) return false;
        for (int i = 0; i < next.Children.Length; i++)
        {
            var child = next.Children[i];
            if (!child.Reads(variable))
            {
                if (!SemanticHelper.MayReorder(value, child))
                {
                    variable.SnapshotReason = "operand order";
                    return false;
                }
                continue;
            }
            // IsInst produces exactly null or the tested value. LowerCondition
            // needs only a single null comparison for this immediate operand.
            if (RequiresSnapshot(next, i) && !IsStable(value) &&
                !(next is Transfer { End: Predicate { ConditionType: StackType.Object } } &&
                    child is LdLoc && value is Instruction { Operation: BoundIsInst }))
            {
                variable.SnapshotReason = next is Instruction { Operation: BoundCall { Target: IrInlineCallTarget } }
                    ? "template use" : "receiver or repeated operand";
                return false;
            }
            if (child is LdLoc load && load.Variable == variable)
            {
                next.Children[i] = value;
                return true;
            }
            return FindLoadInNext(child, variable, value, depth + 1);
        }
        return false;
    }

    /// <summary>this 的地址在整个调用期间不变，赋值只能改变其内容。经由地址读取的值不享有此性质。</summary>
    internal static bool IsStableOperand(ILInstruction value) =>
        value is Instruction { Operation: BoundLoadConst or BoundMakeRef { Target: IrThisReferenceTarget } } or
            LdLoc { Variable.AddressCount: 0 };

    internal static bool IsStable(ILInstruction value) => IsStableOperand(value) ||
        value is InterpolatedStringValue text && text.Children.All(IsStable);

    private static bool RequiresSnapshot(ILInstruction parent, int index) => parent switch
    {
        Transfer { End: Predicate { ConditionType: StackType.Object } } => true,
        Transfer { End: Comparison { OperandType: StackType.Object, Kind: IrCmpKind.GtUn or IrCmpKind.LeUn } } => index > 0,
        Instruction operation => RequiresSnapshot(operation.Operation, index, operation.Children[0]),
        _ => false
    };

    /// <summary>判定目标操作是否可能延迟、重排或重复读取指定操作数。</summary>
    /// <remarks>翻译器创建快照和内联器移除快照必须遵循相同的接收者及模板求值规则。</remarks>
    internal static bool RequiresSnapshot(BoundOperation operation, int index, ILInstruction? receiver = null) => operation switch
    {
        // 两个分支重复读取同一个接收者和原始实参，它们必须可以先于分支求值一次。
        BoundCall { DispatchSlot: not null } or BoundRuntimeCall { DispatchSlot: not null } => true,
        // Templates can reorder, repeat, short-circuit or drop any operand.
        BoundCall { Target: IrInlineCallTarget target } call => target.Template.NeedsSnapshot(call.Arity, index),
        BoundNewException => true,
        BoundBinary { Type: StackType.Object, Op: IrBinaryOp.CgtUn } => index > 0,
        // ref 形参已经是稳定的引用单元。读取它的 setter 不会解引用目标，写入时才复制右值。
        BoundStoreIndirect { NeedsClone: true } when receiver is LdLoc
            { Variable: { Kind: VariableKind.Parameter, StackType: StackType.ManagedRef, AddressCount: 0 } } => false,
        // 结构体局部、this 及其字段链均直接访问原存储。后续实参的整值写回也会更新该位置。
        BoundStoreField or BoundStoreIndirect or BoundCall { Target: IrInstanceCallTarget
            { DeclaredOnStruct: true, NativeReceiver: false, HasManagedOwner: true, ConstrainedNeedsBox: false } }
            when receiver is Instruction { HasDirectStructStorage: true } => false,
        // A direct prototype call passes the receiver as its first argument.
        // No null check, boxing or dereference intervenes before the other args.
        BoundCall { Target: IrInstanceCallTarget
            { UseMemberAccess: false, RequiresNullCheck: false, ReceiverIsByRef: false, ConstrainedNeedsBox: false } } => false,
        BoundCall { Target: IrInstanceCallTarget { DeclaredOnStruct: true, ReceiverIsValueType: true,
            HasManagedOwner: true, NativeReceiver: false, ReceiverIsByRef: false, ConstrainedNeedsBox: false } } => false,
        // 新箱的托管方法查找不会触发判空、解引用或宿主访问。JS 可按原序先装箱再求值实参。
        BoundCall { Target: IrInstanceCallTarget { HasManagedOwner: true, NativeReceiver: false,
            ReceiverIsByRef: false, ConstrainedNeedsBox: false } }
            when receiver is Instruction { Operation: BoundBox { AlwaysAllocates: true } } => false,
        // Receiver lookup must follow argument evaluation, even on null receivers.
        BoundCall { Target: IrInstanceCallTarget or IrHostCallTarget } or
            BoundInvokeDelegate or BoundStoreIndirect or BoundNewDelegate => index > 0,
        BoundStoreField f => index > 0 && (f.ReceiverIsByRef || !f.ReceiverIsValueType),
        _ => false
    };
}
