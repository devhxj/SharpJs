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
                // dup 的第二个目标丢弃结果时，只剩内层写入。显式还原为语句，
                // 才能由声明分析证明该局部的定义支配读取。
                if (store is { Value: AssignmentResult assignment, Variable: null or
                    { Kind: VariableKind.StackSlot, AddressCount: 0, LoadCount: 0 } })
                {
                    if (store.Variable != null) store.Variable.StoreCount--;
                    statements[i] = store = assignment.Store;
                    function.Rewrites++;
                }
                else if (store is { Variable: { Kind: VariableKind.StackSlot, IsSingleDefinition: true } target,
                    Value: AssignmentResult { Store: { Variable: { Kind: VariableKind.Local,
                        IsSingleDefinition: true } local, Value: LdLoc { IsAddress: false } source } inner } } &&
                    local.StackType is StackType.Object or StackType.Int32 && local.StackType == target.StackType &&
                    source.Variable is { IsSingleDefinition: true, Kind: VariableKind.StackSlot } original &&
                    original.StackType == local.StackType && local.Index != function.CapturedLocal)
                {
                    // 两次写入都取同一只读栈值。按原序拆出，后续让别名分析统一处理。
                    statements.Insert(i, inner);
                    store.Children[0] = new LdLoc(original, source.Origin);
                    original.LoadCount++;
                    i++;
                    function.Rewrites++;
                }
                if (store.Variable == null && SemanticHelper.IsPure(store.Value.Flags))
                {
                    RemoveReads(store.Value);
                    statements.RemoveAt(i);
                    function.Rewrites++;
                    continue;
                }
                if (store.Variable is { Kind: VariableKind.StackSlot or VariableKind.Local, AddressCount: 0 } v)
                {
                    if (store.Value is not AssignmentResult && v.IsSingleDefinition && v.LoadCount == 1 &&
                        InlineIntoFollowing(statements, block.Exit, i, v, store.Value))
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
                        // 仅生成零值的 initobj 不运行用户构造函数。无读取且无地址的独立存储
                        // 可以连同零值一起删除，不能把已有地址上的清零或实际构造调用一并省略。
                        if (SemanticHelper.IsPure(store.Value.Flags) || IsUnusedDefault(store.Value))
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

    private static bool IsUnusedDefault(ILInstruction value)
    {
        while (value is CopyValue copy) value = copy.Children[0];
        return value is Instruction { Operation: BoundInitObj { IsRefCell: false }, Children: [] };
    }

    private static bool InlineIntoFollowing(List<StLoc> stores, Transfer? exit, int index, ILVariable variable, ILInstruction value)
    {
        for (int i = index + 1; i < stores.Count; i++)
        {
            var next = stores[i];
            if (next.Reads(variable)) return TryInline(next, variable, value);
            // 纯标量运算和栈上副本可越过互不影响的语句。MayReorder 仍会逐条检查
            // 局部写入和可能通过引用改变读值的调用，检查算术也不能推迟到副作用之后。
            // A local cell only captures storage. If the sole consuming
            // operation writes that very local, a pure RHS snapshot can
            // precede construction of the unobservable cell.
            if (i - index < MaxLookahead && value is Instruction { Operation: BoundMakeRef
                { Target: IrLocalReferenceTarget, NeedsClone: false } } &&
                next.Variable?.Kind == VariableKind.StackSlot && SemanticHelper.IsPure(next.Value.Flags) &&
                i + 1 < stores.Count && stores[i + 1].Value is Instruction
                    { Operation: BoundStoreIndirect, Children: [LdLoc cell, _] } && cell.Variable == variable) continue;
            if (i - index >= MaxLookahead ||
                !(variable.Kind == VariableKind.StackSlot && IsStable(value) ||
                  value.ResultType is StackType.Int32 or StackType.Int64 or StackType.Float64 &&
                  SemanticHelper.IsPure(value.Flags)) ||
                !SemanticHelper.MayReorder(value, next)) return false;
        }
        return exit != null && TryInline(exit, variable, value);
    }

    private static void RemoveReads(ILInstruction value)
    {
        if (value is LdLoc load) load.Variable.LoadCount--;
        foreach (var child in value.Children) RemoveReads(child);
    }

    internal static bool TryInline(ILInstruction consumer, ILVariable variable, ILInstruction value) =>
        FindLoadInNext(consumer, variable, value, 0);

    /// <summary>声明位置和别名确定后，重新检查相邻的字段写入。此时才知道接收者的构造是否支配写入。</summary>
    internal static void InlineFieldStores(StructuredMethodIr function, List<StLoc> stores)
    {
        for (int i = stores.Count - 1; i > 0; i--)
        {
            if (stores[i].Value is not Instruction { Operation: BoundStoreField or
                    BoundCall { Target: IrHostCallTarget { Member.Operation: Metadata.HostOperation.Write } } } write ||
                stores[i - 1] is not { Variable: { Kind: VariableKind.StackSlot, DeclareAtStore: true,
                    IsSingleDefinition: true, LoadCount: 1, StackType: StackType.Int32 or StackType.Int64 or
                        StackType.Float64 or StackType.Object } slot, Value: not AssignmentResult } temp) continue;
            // 构造器里的 this 已分配。调用或 newarr 的异常顺序不会被左侧判空改变。
            // 其它接收者依旧由普通内联器核对，尤其不能把右值移到可能失败的解引用之后。
            if (function.Method is { IsInstance: true, IsConstructor: true } &&
                write.Operation is BoundStoreField { ReceiverIsByRef: false, NeedsClone: false } && write.Children is
                    [LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter, Index: 0, StableObject: true } },
                     LdLoc { IsAddress: false } input] && input.Variable == slot)
                write.Children[1] = temp.Value;
            else if (!TryInline(write, slot, temp.Value)) continue;
            stores.RemoveAt(i - 1);
            slot.LoadCount = slot.StoreCount = 0;
            slot.Definitions?.Clear();
            function.Rewrites++;
        }
    }

    /// <summary>将字段或捕获槽写入和紧接着的同值返回恢复为赋值表达式。右值仍留在原位，交给内联器核对顺序。</summary>
    /// <remarks>跨模块的 setter 未承诺返回写入值。布尔、浮点收窄、结构体复制和边界投影也可能改变该值。
    /// 不从写入位置重读，即使写入的是同名字段，读取也可能触发额外的类型初始化或宿主访问。</remarks>
    internal static bool FoldReturnedStore(StructuredMethodIr function, ILBlock block)
    {
        if (block.Exit is not { End: MethodReturn, Children: [LdLoc { IsAddress: false } result] } ||
            block.Statements is not [.., { Variable: null, Value: Instruction
                { Children: [.., LdLoc { IsAddress: false } input] } write }] ||
            input.Variable != result.Variable || result.Variable is not
                ({ Kind: VariableKind.StackSlot, IsSingleDefinition: true } or
                 { Kind: VariableKind.Parameter, AddressCount: 0, StoreCount: 0 })) return false;

        var type = result.Variable.StackType;
        BoundOperation? assignment = write.Operation switch
        {
            BoundCapture { Access: CaptureAccess.Store } capture
                when capture.StackType == type && capture.Marshal.Kind != Emit.ValueKind.Boolean =>
                capture with { Access = CaptureAccess.Assign },
            BoundStoreField { ReceiverIsByRef: false, ReceiverIsValueType: false, NeedsClone: false } field
                when PreservesValue(field.FieldMarshal, type) => field with { AssignedType = type },
            BoundStoreStaticField { IsCrossModule: false, NeedsClone: false } field
                when field.Type == type && PreservesValue(field.FieldMarshal, type) => field with { AssignedType = type },
            _ => null
        };
        if (assignment == null) return false;
        block.Exit.Children[0] = new Instruction(assignment, type, write.Children, write.Origin);
        result.Variable.LoadCount--;
        block.Statements.RemoveAt(block.Statements.Count - 1);
        function.Rewrites++;
        return true;

        static bool PreservesValue(Emit.MarshalSpec spec, StackType type) =>
            !spec.StoresBoundaryValue && spec.TextEnum == null && (type, spec.Kind) is
                (StackType.Int32, Emit.ValueKind.Int32 or Emit.ValueKind.UInt32 or Emit.ValueKind.Char) or
                (StackType.Int64, Emit.ValueKind.Int64) or (StackType.Float64, Emit.ValueKind.Float64) or
                (StackType.Object, Emit.ValueKind.Object or Emit.ValueKind.String);
    }

    /// <summary>在结构恢复之后只合并仍会执行的相邻语句。失效的原基本块可能仍引用相同的变量，
    /// 不能据此扣减活动读点，或向已被分支和循环接管的出口移动求值。</summary>
    internal sealed class Neighbors(StructuredMethodIr function, Func<ILInstruction, bool> canDiscard) : LexicalFlowVisitor
    {
        internal void Run() => Visit(function.Body, Root);

        protected override void Read(ILInstruction instruction, Scope scope)
        {
            if (instruction is ContainerValue region) Visit(region.Body, scope);
            foreach (var child in instruction.Children) Read(child, scope);
        }

        protected override void Visit(MethodStructurer.Flow? flow, Scope scope)
        {
            base.Visit(flow, scope);
            if (flow is not MethodStructurer.Operations(var block)) return;
            // 只有原地的 ret 仍由此块拥有。被结构化节点接管的出口可能只在部分路径上执行。
            var exit = block.Exit.End is MethodReturn ? block.Exit : null;
            var stores = block.Statements;
            // 消去闭包帧后，捕获的局部也能交付同一个赋值结果。
            FoldReturnedStore(function, block);
            for (int i = stores.Count - 1; i >= 0; i--)
            {
                if (stores[i] is { Variable: null } discarded && SemanticHelper.IsPure(discarded.Value.Flags))
                {
                    RemoveReads(discarded.Value);
                    stores.RemoveAt(i);
                    function.Rewrites++;
                    continue;
                }
                if (stores[i] is not { Variable: { Kind: VariableKind.StackSlot or VariableKind.Local, IsSingleDefinition: true,
                        DeclareAtStore: true } slot } store || store.Value is AssignmentResult) continue;
                if (slot.LoadCount == 0)
                {
                    if (!SemanticHelper.IsPure(store.Value.Flags) && !canDiscard(store.Value))
                    {
                        store.Variable = null;
                        function.Rewrites++;
                        continue;
                    }
                    RemoveReads(store.Value);
                }
                // 取址消除或重复等待合并后，标量和调用结果可能只剩一次普通读取。复用与首次内联
                // 相同的求值顺序检查，保留捕获、地址以及依赖声明位置的循环变量。
                else if (slot.LoadCount != 1 || slot.Kind != VariableKind.StackSlot &&
                    (slot.StackType is not (StackType.Int32 or StackType.Int64 or StackType.Float64) &&
                        !(slot.StackType == StackType.Object && store.Value is Instruction { Operation: BoundCall { CloneReturn: false } }) ||
                     slot.Index == function.CapturedLocal || slot.IsIterationVariable || slot.LoopScoped || slot.LambdaScoped ||
                     function.Method.Locals[slot.Index].IsByRef) ||
                    !InlineIntoFollowing(stores, exit, i, slot, store.Value)) continue;
                stores.RemoveAt(i);
                function.Rewrites++;
            }
        }
    }

    private static bool FindLoadInNext(ILInstruction next, ILVariable variable, ILInstruction value, int depth)
    {
        if (depth >= MaxDepth)
        {
            variable.SnapshotReason = "depth limit";
            return false;
        }
        // 委托正文可能被多次调用，也可能根本不执行。不能把树构造时的取值移到正文中。
        if (next is ExpressionFactoryValue or AssignmentResult or NullCoalescingStore or NullableRegion) return false;
        // 短路表达式只有测试或首操作数必然执行。允许在原点内联它，不能把求值推迟到可跳过的分支。
        int count = next is LogicalTest or ConditionalValue or ShortCircuitValue or NullCoalescingValue ? 1 : next.Children.Length;
        if (next is OptionalAccess optional)
        {
            // 可选访问必定读取接收者一次，但不会在空路径计算实参。委托目标还必须避免隐式绑定 this。
            if (optional.Access.Operation is BoundInvokeDelegate) return false;
            next = optional.Access;
            count = 1;
        }
        for (int i = 0; i < count; i++)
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
            if (next is Instruction op && NeedsSnapshot(op.Operation, i, op.Children[0], value))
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

    /// <summary>this 的地址和已证明只读的捕获绑定可以重复读取。对象内容仍可能被调用改变。</summary>
    internal static bool IsStableOperand(ILInstruction value) =>
        value is Instruction { Operation: BoundLoadConst or BoundMakeRef { Target: IrThisReferenceTarget } or
                BoundCapture { Access: CaptureAccess.Load, ReadOnly: true } } or
            LdLoc { Variable.AddressCount: 0 };

    internal static bool IsStable(ILInstruction value) => IsStableOperand(value) ||
        value is InterpolatedStringValue text && text.Children.All(IsStable);

    /// <summary>托管实例的字段写入和槽调用只读一次右值。纯运算可以晚于判空，
    /// 会抛异常或产生副作用的实参仍须先于判空求值。模板可能重复使用实参，不能套用此规则。</summary>
    internal static bool NeedsSnapshot(BoundOperation operation, int index, ILInstruction? receiver, ILInstruction value)
    {
        if (!RequiresSnapshot(operation, index, receiver) || IsStable(value)) return false;
        // 对同一不可重绑定的引用做复合赋值。原右值第一步就是解引用，左值的判空不会超过任何其它操作。
        if (operation is BoundStoreField { ReceiverIsByRef: false, NeedsClone: false } &&
            receiver is LdLoc { IsAddress: false, Variable.StableObject: true } target &&
            value is Instruction { Operation: BoundBinary or BoundUnary, Children:
                [Instruction { Operation: BoundLoadField { ReceiverIsByRef: false },
                    Children: [LdLoc { IsAddress: false } source] }, ..] } &&
            source.Variable == target.Variable) return false;
        return operation is not (BoundStoreField { ReceiverIsByRef: false } or
            BoundCall { DispatchSlot: null, Target: IrInstanceCallTarget { HasManagedOwner: true, NativeReceiver: false,
                ReceiverIsByRef: false, ConstrainedNeedsBox: false } }) || !SemanticHelper.IsPure(value.Flags);
    }

    /// <summary>判定目标操作是否可能延迟、重排或重复读取指定操作数。</summary>
    /// <remarks>翻译器创建快照和内联器移除快照必须遵循相同的接收者及模板求值规则。</remarks>
    internal static bool RequiresSnapshot(BoundOperation operation, int index, ILInstruction? receiver = null) => operation switch
    {
        // 两个分支重复读取同一个接收者和原始实参，它们必须可以先于分支求值一次。
        BoundDispatchCall { DispatchSlot: not null } => true,
        // Templates can reorder, repeat, short-circuit or drop any operand.
        BoundCall { Target: IrInlineCallTarget target } call => target.Template.NeedsSnapshot(call.Arity, index),
        BoundNewException => true,
        // ref 形参已经是稳定的引用单元。读取它的 setter 不会解引用目标，写入时才复制右值。
        BoundStoreIndirect when receiver is LdLoc
            { Variable: { Kind: VariableKind.Parameter, StackType: StackType.ManagedRef, AddressCount: 0 } } => false,
        // 已构造的同一对象不会在赋值左侧判空失败。不能使用前一条语句解引用成功才获得的
        // 非空事实，因为被内联的恰好可能就是那条语句，右值的副作用必须先于可能失败的判空。
        BoundStoreField { ReceiverIsByRef: false, NeedsClone: false } when receiver is
            LdLoc { IsAddress: false, Variable.StableObject: true } && ReferenceFacts.ConstructedType(receiver) != null => false,
        // 新建 Shape 的属性写入只读取右值一次。不能仅凭某个读点非空就移动宿主调用的实参。
        BoundCall { Target: IrHostCallTarget { Member: { Operation: Metadata.HostOperation.Write, Property: not null } } }
            when index == 1 && receiver is LdLoc &&
            ReferenceFacts.Source(receiver) is Instruction { Operation: BoundCall
                { Target: IrHostCallTarget { Member.Operation: Metadata.HostOperation.Literal } } } => false,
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
        // 已恢复的回调直接接收每个实参一次，没有先于实参求值的判空或委托适配。
        BoundInvokeDelegate { Boundary: null } when receiver is ExpressionFactoryValue { Kind: LambdaKind.Callback }
            or LdLoc { IsAddress: false, Variable: { DeclareAtStore: true, IsSingleDefinition: true,
                Definitions: [{ Value: ExpressionFactoryValue { Kind: LambdaKind.Callback } }] } } => false,
        // Receiver lookup must follow argument evaluation, even on null receivers.
        BoundCall { Target: IrInstanceCallTarget or IrHostCallTarget } or
            BoundInvokeDelegate or BoundStoreIndirect or BoundNewDelegate => index > 0,
        BoundStoreField f => index > 0 && (f.ReceiverIsByRef || !f.ReceiverIsValueType),
        _ => false
    };
}
