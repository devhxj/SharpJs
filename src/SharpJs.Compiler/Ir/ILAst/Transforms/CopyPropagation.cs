// Copyright (c) 2011-2015 Daniel Grunwald
// Copyright (c) 2015 Siegfried Pammer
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

// Adapted from ILSpy CopyPropagation.CanPerformCopyPropagation and DoPropagate.
// SharpJs never duplicates a reference constructor or an explicit value copy.
namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在基本块内传播稳定的变量读取，并合并未逃逸对象的初始化写入。</summary>
/// <remarks>按原序保留构造和元素写入。异常处理器能观察到赋值时机时不能提前发布局部变量。</remarks>
internal static class CopyPropagation
{
    /// <summary>把 dup 后写回的标量直接存入目标。在下一次可能写入之前，读取目标即可得到原快照。</summary>
    /// <remarks>局限在同一基本块内，必须找全剩余读取。分支汇合、延迟执行、取址和跨块快照不适用。</remarks>
    internal static bool ReuseDestinations(StructuredMethodIr function)
    {
        bool changed = false;
        foreach (var block in function.Blocks)
        {
            var stores = block.Statements;
            for (int i = stores.Count - 2; i >= 0; i--)
            {
                if (stores[i] is not { Variable: { Kind: VariableKind.StackSlot, IsSingleDefinition: true,
                        LoadCount: > 1, StackType: StackType.Int32 } temporary } producer) continue;
                // 后缀更新先写回操作数，再把旧值存入结果。只允许越过不抛错、不读取结果的
                // 普通整数写入。checked 溢出时，catch 必须仍能看到原来的结果变量。
                int destination = i + 1;
                if (stores[destination].Value is not LdLoc { Variable: var next } || next != temporary)
                {
                    if (i + 2 >= stores.Count || stores[destination].Variable is not { } updated ||
                        !PlainInteger(updated) || !SemanticHelper.IsPure(stores[destination].Value.Flags))
                        continue;
                    destination++;
                }
                if (stores[destination] is not { Variable: { } target,
                        Value: LdLoc { IsAddress: false } copy } write || copy.Variable != temporary ||
                    !PlainInteger(target)) continue;

                List<LdLoc> uses = [];
                int beforeWrite = 0;
                if (destination != i + 1)
                {
                    var update = stores[i + 1];
                    if (update.Variable == target || update.Value.Reads(target)) continue;
                    Collect(update.Value);
                    // 更新的右值仍能直接读取原槽。后续表达式只能读取保存的旧值。
                    if (producer.Value is LdLoc { IsAddress: false } old && old.Variable == update.Variable)
                        beforeWrite = uses.Count;
                }
                int j = destination + 1;
                for (; j < stores.Count && uses.Count < temporary.LoadCount - 1; j++)
                {
                    if ((stores[j].Value.Flags & InstructionFlags.MayWriteLocals) != 0) break;
                    Collect(stores[j].Value);
                    if (stores[j].Variable == target) break;
                }
                if (j == stores.Count && (block.Exit.Flags & InstructionFlags.MayWriteLocals) == 0)
                    Collect(block.Exit);
                if (uses.Count != temporary.LoadCount - 1) continue;
                write.Children[0] = producer.Value;
                for (int use = 0; use < uses.Count; use++)
                    uses[use].Variable = use < beforeWrite ? stores[i + 1].Variable! : target;
                stores[i] = write;
                stores.RemoveAt(destination);
                changed = true;
                function.Rewrites++;

                void Collect(ILInstruction node)
                {
                    if (node is ExpressionFactoryValue or ContainerValue) return;
                    if (node is LdLoc load && load.Variable == temporary) uses.Add(load);
                    foreach (var child in node.Children) Collect(child);
                }
            }
        }
        return changed;

        bool PlainInteger(ILVariable variable) => variable is { AddressCount: 0, StackType: StackType.Int32 } &&
            variable.Kind switch
            {
                VariableKind.Local when variable.Index != function.CapturedLocal =>
                    function.Method.Locals[variable.Index] is { IsByRef: false, Marshal.Kind: Emit.ValueKind.Int32 or Emit.ValueKind.UInt32 },
                VariableKind.Parameter =>
                    function.Method.Parameters[variable.Index] is { IsByRef: false, Marshal.Kind: Emit.ValueKind.Int32 or Emit.ValueKind.UInt32 },
                _ => false
            };
    }

    /// <summary>消除同一基本块中只用于读取的临时地址，包括分支合流以及取长度后再切片的共享接收者。</summary>
    /// <remarks>在原解引用点读值。所有定义和读取必须在块内依次配对，真实 ref 传递或嵌套写入均保留原地址。</remarks>
    internal static bool CollapseLocalAddresses(StructuredMethodIr function)
    {
        var changed = false;
        LocalAddresses? active = null;
        foreach (var cell in function.Merges.Concat(function.Locals).Concat(function.Temporaries))
        {
            if (cell is not { StackType: StackType.ManagedRef, AddressCount: 0, Definitions: [var first, ..] definitions } ||
                first.Value is not Instruction { Operation: BoundMakeRef }) continue;
            active ??= new LocalAddresses(function);
            if (!active.Blocks.TryGetValue(first, out var block)) continue;
            ILVariable? location = null;
            bool canBorrow = false;
            bool stable = false;
            List<(ILInstruction Parent, int Index, LdLoc Read)> reads = [];
            var count = 0;
            foreach (var store in block.Statements)
            {
                if (store.Variable == cell)
                {
                    if (store.Value is not Instruction { Operation: BoundMakeRef
                        { Marshal.StoresBoundaryValue: false, NeedsClone: false } reference }) break;
                    location = function.LocalStorage(reference);
                    if (location == null) break;
                    canBorrow = reference.AddressedValue == location.StackType;
                    // 窗口的长度和下标可能共用同一个地址。这是唯一一次取址且唯一一次赋值已完成时，
                    // 其余参数怎样求值都不会替换此局部。其他来源仍须检查是否存在中间写入。
                    stable = location is { Kind: VariableKind.Local, AddressCount: 1, StoreCount: 1,
                        Definitions: [var definition] } && location.Index != function.CapturedLocal &&
                        block.Statements.IndexOf(definition) is >= 0 and var before && before < block.Statements.IndexOf(store);
                    count++;
                }
                else if (location != null) Observe(store);
            }
            if (count != definitions.Count) continue;
            if (location != null && block.Exit.End is MethodReturn) Observe(block.Exit);
            if (reads.Count != cell.LoadCount) continue;
            foreach (var (parent, index, read) in reads) parent.Children[index] = read;
            block.Statements.RemoveAll(s => s.Variable == cell);
            function.Rewrites += count;
            changed = true;

            void Observe(ILInstruction parent)
            {
                if (parent is ExpressionFactoryValue or ContainerValue) return;
                for (int i = 0; i < parent.Children.Length; i++)
                {
                    var child = parent.Children[i];
                    if (child is Instruction { Operation: BoundLoadIndirect { NeedsClone: false } load,
                        Children: [LdLoc { IsAddress: false } operand] } && operand.Variable == cell &&
                        location!.StackType == load.Type)
                        reads.Add((parent, i, new LdLoc(location, child.Origin)));
                    // 其余实参已在前缀求值时，局部读取可以直接替代自举入口的 Deref。
                    // 重算使用次数后，内联器会阻止经 ref 写入该局部的调用越过这次读取。
                    else if (i == 0 && canBorrow && child is LdLoc use && use.Variable == cell &&
                        parent is Instruction call && function.Bindings?.Runtime?.AcceptsValue(call.Operation) == true &&
                        (stable || call.Children.Skip(1).All(ILInlining.IsStableOperand)))
                        reads.Add((parent, i, new LdLoc(location!, child.Origin)));
                    else Observe(child);
                }
            }
        }
        return changed;
    }

    // 恢复循环与条件后，旧基本块和出口可能保留已移动的读点。只允许在仍然执行的
    // 同一语句序列中消除地址，避免把别处的读取错配给失效定义。
    private sealed class LocalAddresses : LexicalFlowVisitor
    {
        internal readonly Dictionary<StLoc, ILBlock> Blocks = [];

        internal LocalAddresses(StructuredMethodIr function) => Visit(function.Body, Root);

        protected override void Visit(MethodStructurer.Flow? flow, Scope scope)
        {
            if (flow is MethodStructurer.Operations(var block))
            {
                foreach (var store in block.Statements)
                    if (store.Value is Instruction { Operation: BoundMakeRef }) Blocks[store] = block;
                return;
            }
            base.Visit(flow, scope);
        }

        protected override void Read(ILInstruction instruction, Scope scope) { }
    }

    // Like TransformArrayInitializers.HandleSimpleArrayInitializer, match the
    // contiguous writes to a fresh array. Keep each checked store in place.
    // No handler or escaping address may observe the earlier local assignment.
    public static void CoalesceInitializers(StructuredMethodIr function)
    {
        if (!function.Method.ExceptionRegions.IsEmpty) return;
        foreach (var block in function.Blocks)
        {
            var stores = block.Statements;
            for (int i = 0; i + 2 < stores.Count; i++)
            {
                if (stores[i] is not { Variable: { Kind: VariableKind.StackSlot } temporary,
                    Value: Instruction { Operation: BoundNewArray or BoundNewObj { IsValueType: false } } allocation }) continue;
                var end = i + 1;
                while (end < stores.Count && stores[end] is { Variable: null, Value: Instruction
                    { Children: [LdLoc receiver, ..] } write } && receiver.Variable == temporary &&
                    (allocation.Operation is BoundNewArray ? write.Operation is BoundStoreElem :
                        write.Operation is BoundStoreField { ReceiverIsByRef: false, ReceiverIsValueType: false } or
                        BoundCall { ResultType: null, Target: IrInstanceCallTarget { IsConstructorCall: false,
                            ReceiverIsByRef: false, ReceiverIsValueType: false } })) end++;
                if (end == i + 1 || end == stores.Count || temporary.LoadCount != end - i ||
                    stores[end] is not { Variable: { Kind: VariableKind.Local, IsSingleDefinition: true,
                        StackType: StackType.Object } local, Value: LdLoc copy } || copy.Variable != temporary ||
                    ReadsDuringInitialization(stores, i + 1, end, local)) continue;

                stores[i].Variable = local;
                for (int j = i + 1; j < end; j++)
                    ((LdLoc)stores[j].Value.Children[0]).Variable = local;
                local.LoadCount += end - i - 1;
                temporary.LoadCount = temporary.StoreCount = 0;
                function.Temporaries.Remove(temporary);
                stores.RemoveAt(end);
                i = end - 1;
            }
        }

        static bool ReadsDuringInitialization(List<StLoc> stores, int start, int end, ILVariable local)
        {
            for (int i = start; i < end; i++)
                if (stores[i].Reads(local)) return true;
            return false;
        }
    }

    public static bool Run(StructuredMethodIr function)
    {
        var changedAddresses = false;
        foreach (var block in function.Blocks)
        {
            // Stack definitions are block-local. A real local may be replaced
            // only when every load follows this store in the same block.
            var copies = new Dictionary<ILVariable, ILVariable>();
            Dictionary<ILVariable, BoundLoadConst>? literals = null;
            Dictionary<ILVariable, StoredAddress>? addresses = null;
            var stores = block.Statements;
            var retained = 0;
            for (var index = 0; index < stores.Count; index++)
            {
                var store = stores[index];
                // 多个 default(Nullable<T>) 可以共用同一局部，各次实参读取分别保存到栈槽。
                // 只在同一基本块的无别名存储上追踪当前常量。嵌套控制流可能改写任意局部。
                if (literals is { Count: > 0 } && (store.Value.Flags & InstructionFlags.MayWriteLocals) != 0)
                    literals.Clear();
                Rewrite(store);
                if (store is { Variable: { Kind: VariableKind.Local or VariableKind.StackSlot,
                        IsSingleDefinition: true, StackType: StackType.ManagedRef, LoadCount: > 0 } cell,
                        Value: Instruction address } && StoredAddress.TryCreate(store, address) is { } candidate)
                    (addresses ??= [])[cell] = candidate;
                if (store.Variable is { Kind: VariableKind.StackSlot or VariableKind.Local, AddressCount: 0 } slot)
                {
                    // 普通 i4 局部与求值栈保留同一位模式。窄整数、布尔和可见别名仍需经过存储边界。
                    if (store.Value is Instruction { Operation: BoundLoadConst literal } &&
                        (literal.Value == null || Int32Folding.CanPropagate(function, slot, literal)))
                        (literals ??= [])[slot] = literal;
                    else literals?.Remove(slot);
                }
                if (store is { Variable: { IsSingleDefinition: true } target, Value: LdLoc { Variable: var source } } &&
                    source.StackType == target.StackType && target.StackType != StackType.ValueType &&
                    CanCopy(target, source) &&
                    CanPropagateLocal(target, source, index))
                {
                    copies.Add(target, source);
                    source.LoadCount--;
                    target.StoreCount--;
                    continue;
                }
                stores[retained++] = store;
            }
            stores.RemoveRange(retained, stores.Count - retained);
            if (literals is { Count: > 0 } && (block.Exit.Flags & InstructionFlags.MayWriteLocals) != 0)
                literals.Clear();
            Rewrite(block.Exit);
            if (addresses != null)
                foreach (var (cell, address) in addresses)
                    if (address.Promote(function, cell, stores))
                    {
                        changedAddresses = true;
                        function.Rewrites++;
                    }

            void Rewrite(ILInstruction node)
            {
                for (var i = 0; i < node.Children.Length; i++)
                {
                    var child = node.Children[i];
                    if (child is LdLoc { IsAddress: false } read &&
                        literals != null && literals.TryGetValue(read.Variable, out var literal) &&
                        (literal.Value is int ||
                            node is StLoc { Variable.Kind: VariableKind.StackSlot or VariableKind.Merge } or
                                Instruction { Operation: BoundCall { Target.Web: not null } }))
                    {
                        read.Variable.LoadCount--;
                        node.Children[i] = new Instruction(literal, literal.Type, [], read.Origin);
                        function.Rewrites++;
                    }
                    else if (child is LdLoc load && copies.TryGetValue(load.Variable, out var replacement))
                    {
                        load.Variable.LoadCount--;
                        load.Variable = replacement;
                        replacement.LoadCount++;
                    }
                    else Rewrite(child);
                }
                if (addresses != null && node is Instruction { Children: [LdLoc operand, ..] } access &&
                    addresses.TryGetValue(operand.Variable, out var saved))
                    saved.Observe(access, function.Bindings?.Runtime);
            }

            bool CanCopy(ILVariable target, ILVariable source)
            {
                // dup 可以给同一地址再起一个栈名。只合并同块已定义、不会重定向的地址，
                // 不重复构造引用，也不把一次间接读取误当作不可变的值。
                if (source.StackType == StackType.ManagedRef)
                    return target.Kind == VariableKind.StackSlot && source is { IsSingleDefinition: true,
                        Definitions: [var address] } && stores.IndexOf(address, 0, retained) >= 0;
                if (source is { Kind: VariableKind.Parameter, AddressCount: 0 })
                    return function.Method.Parameters[source.Index] is { IsByRef: false, IsValueType: false,
                        Marshal.Kind: not Emit.ValueKind.Decimal };
                // Reusing the reference to a freshly allocated object does
                // not repeat its constructor. Restrict this to synthetic
                // copies made after that allocation in the same block.
                return target.Kind == VariableKind.StackSlot && source is { Kind: VariableKind.Local,
                    IsSingleDefinition: true, StackType: StackType.Object,
                    Definitions: [{ Value: Instruction { Operation: BoundNewObj { IsValueType: false } } } definition] }
                    && stores.IndexOf(definition, 0, retained) >= 0;
            }

            bool CanPropagateLocal(ILVariable target, ILVariable source, int index)
            {
                if (target.Kind is not (VariableKind.Local or VariableKind.StackSlot) ||
                    target.Kind == VariableKind.Local &&
                    function.Method.Parameters[source.Index].Type != function.Method.Locals[target.Index].Type)
                    return false;
                // 形参可在另一条分支中写入。只要本块内全部读取都先于第一次写入，就无需快照。
                // 写回先求右值，嵌套赋值和延迟执行的函数体则不能用外层语句的顺序证明。
                var mutable = source.Kind == VariableKind.Parameter && source.StoreCount != 0;
                var remaining = target.LoadCount;
                for (var i = index + 1; remaining > 0 && i < stores.Count; i++)
                {
                    var next = stores[i];
                    if (mutable && (next.Value.Flags & InstructionFlags.MayWriteLocals) != 0) return false;
                    remaining -= Count(next.Value);
                    if (next.Variable == source) return remaining == 0;
                }
                return remaining == 0 || (!mutable || (block.Exit.Flags & InstructionFlags.MayWriteLocals) == 0) &&
                    remaining == Count(block.Exit);

                int Count(ILInstruction node) => node switch
                {
                    LdLoc load => load.Variable == target ? 1 : 0,
                    ExpressionFactoryValue when mutable => 0,
                    _ => node.Children.Sum(Count)
                };
            }
        }
        return changedAddresses;
    }

    /// <summary>调用方已经证明下标有效。仍须证明同一词法块中的解引用覆盖了全部读取。</summary>
    internal static Action? BorrowElement(List<StLoc> stores, StLoc definition, Action<Instruction>? onAccess = null,
        bool exactReference = false)
    {
        if (definition is not { Variable: { StackType: StackType.ManagedRef, IsSingleDefinition: true } cell,
            Value: Instruction { Operation: BoundArrayElemRef } address } ||
            StoredAddress.TryCreate(definition, address, exactReference) is not { } candidate) return null;
        for (int i = stores.IndexOf(definition) + 1; i < stores.Count; i++) Observe(stores[i].Value);
        return candidate.BorrowElement(stores, cell, onAccess);

        void Observe(ILInstruction node)
        {
            if (node is ExpressionFactoryValue or ContainerValue) return;
            if (node is Instruction { Children: [LdLoc load, ..] } access && load.Variable == cell)
                candidate.Observe(access, null);
            foreach (var child in node.Children) Observe(child);
        }
    }

    /// <summary>按全部使用点决定能否以原存储替代引用单元。标量字段保留外层位置和成员名。</summary>
    /// <remarks>ldflda 后的 dup 经常形成多次使用。任何一次逃逸、跨块读取或类型转换不一致都保留原引用。</remarks>
    private sealed class StoredAddress(StLoc definition, BoundMakeFieldRef? field, BoundArrayElemRef? element = null)
    {
        private readonly List<(Instruction Access, BoundOperation Direct)> uses = [];

        internal static StoredAddress? TryCreate(StLoc store, Instruction address, bool exactReference = false) => address switch
        {
            { Operation: BoundMakeFieldRef { ReceiverIsByRef: true, FieldIsStruct: false } member,
                Children: [{ ResultType: StackType.ManagedRef }] } => new(store, member),
            { Operation: BoundMakeFieldRef { ReceiverIsByRef: false, ReceiverIsValueType: false,
                  FieldIsStruct: false, Marshal.StoresBoundaryValue: false } member,
                Children: [LdLoc { IsAddress: false, Variable: { StableObject: true } }] } => new(store, member),
            { Operation: BoundArrayElemRef { CloneStruct: false } item,
                Children: [LdLoc { IsAddress: false }, Instruction { Operation: BoundLoadConst { Value: int } }] }
                when item.ExpectedElementType == null || exactReference =>
                new(store, null, item with { ExpectedElementType = null }),
            { Operation.AddressedValue: StackType.ValueType } => new(store, null),
            _ => null
        };

        internal void Observe(Instruction access, RuntimeCallFacts? reads)
        {
            if (element != null)
            {
                if (access.Operation is BoundLoadIndirect { NeedsClone: false } read &&
                    element.ImmediateRead(read.Type) is { } load)
                    uses.Add((access, load));
                else if (access.Operation is BoundStoreIndirect { NeedsClone: false } write)
                    uses.Add((access, new BoundStoreElem(false, write.Marshal)));
            }
            else if (field != null)
            {
                if (access.Operation is BoundLoadIndirect { NeedsClone: false } load)
                    uses.Add((access, new BoundLoadField(load.Type, field.FieldJsName, field.ReceiverIsByRef, field.ReceiverIsValueType, false)));
                else if (access.Operation is BoundStoreIndirect { NeedsClone: false } store && store.Marshal == field.Marshal)
                    uses.Add((access, new BoundStoreField(field.FieldJsName, field.ReceiverIsByRef, field.ReceiverIsValueType, false, field.Marshal)));
            }
            else if (access.Operation is BoundStoreIndirect { NeedsClone: true })
                uses.Add((access, new BoundRuntimeCall(null, RuntimeOp.CopyValue, 2, false)));
            else if (access.Operation.WithValueReceiver() is { } direct)
                uses.Add((access, direct));
            else if (reads?.AcceptsValue(access.Operation) == true)
                uses.Add((access, access.Operation));
        }

        internal bool Promote(StructuredMethodIr function, ILVariable cell, List<StLoc> stores)
        {
            if (uses.Count == 0 || uses.Count != cell.LoadCount) return false;
            if (element != null) return PromoteElement(stores);
            var receiver = field == null ? definition.Value : definition.Value.Children[0];
            var repeat = CanRepeat(receiver);
            if (field is { ReceiverIsByRef: false })
            {
                // ldflda 会在取址时判空。只有同块中已赋值的非空对象才可消除这个时点。
                // 重复使用的是对象绑定，每次 ldind 都必须重新读字段，以观察中间的写入。
                if (ReceiverSource(stores) is not { } source || !ReferenceFacts.NonNull(source)) return false;
                repeat = true;
            }
            var storage = receiver is Instruction { Operation.AddressedValue: StackType.ValueType } address && !repeat
                ? address.ImmediateRead(StackType.ValueType) : null;
            ILVariable? borrowed = null;
            // 数组下标、调用和可重新绑定的 ref 只求值一次，仍在原取址处抛出异常。
            if (repeat) stores.Remove(definition);
            else if (storage != null || receiver.ResultType == StackType.ValueType)
            {
                borrowed = new ILVariable(VariableKind.StackSlot, StackType.ValueType)
                    { SnapshotReason = cell.SnapshotReason ?? "borrowed receiver" };
                function.Temporaries.Add(borrowed);
                definition.Variable = borrowed;
                definition.Children[0] = storage ?? receiver;
            }
            else if (field == null) return false;
            else definition.Children[0] = receiver;
            foreach (var (access, direct) in uses)
            {
                if (repeat)
                {
                    // 直接位置本身仍是地址。保留原接收者契约，只有间接标量访问改成字段操作。
                    if (field != null) access.Rewrite(direct);
                    access.Children[0] = CopyAddress(receiver);
                    continue;
                }
                var write = access.Operation is BoundStoreIndirect { NeedsClone: true };
                access.Rewrite(field != null && borrowed != null ? direct.WithValueReceiver()! : direct);
                if (borrowed != null) access.Children[0] = new LdLoc(borrowed, access.Children[0].Origin);
                // Clone 先接收源值，目标是上面在原取址点保存的稳定位置。不能推迟原地址上的异常。
                if (write) (access.Children[0], access.Children[1]) = (access.Children[1], access.Children[0]);
            }
            return true;
        }

        /// <summary>将局部数值向量的固定位置还原成元素读写。所有解引用都在同一块，
        /// 下标已证明有效，去掉 ldelema 不会把异常推迟到右值求值之后。</summary>
        private bool PromoteElement(List<StLoc> stores)
        {
            var index = definition.Value.Children[1];
            if (ReceiverSource(stores) is not Instruction { Operation: BoundNewArray
                    { Rank: 1, Layout.TypedArrayCtor: not null } allocation } vector ||
                !LocalArrayAccess.InBounds(vector, allocation, index)) return false;
            ReplaceElement(stores);
            return true;
        }

        // 对象和数组初始化器的 dup 都可能先保存到栈槽，再赋给局部。这里只能沿同块内
        // 严格更早的单次定义回溯，不能把合流处或下一轮迭代的对象当成本次取址的接收者。
        private ILInstruction? ReceiverSource(List<StLoc> stores)
        {
            var before = stores.IndexOf(definition);
            var value = definition.Value.Children[0];
            while (value is LdLoc { IsAddress: false } alias)
            {
                if (alias.Variable is not { IsSingleDefinition: true, Definitions: [var source] } ||
                    before <= 0 || (before = stores.IndexOf(source, 0, before)) < 0) return null;
                value = source.Value;
            }
            return value;
        }

        internal Action? BorrowElement(List<StLoc> stores, ILVariable cell, Action<Instruction>? onAccess) =>
            element != null && uses.Count != 0 && uses.Count == cell.LoadCount ? () => ReplaceElement(stores, onAccess) : null;

        private void ReplaceElement(List<StLoc> stores, Action<Instruction>? onAccess = null)
        {
            var array = definition.Value.Children[0];
            var index = definition.Value.Children[1];
            foreach (var (access, direct) in uses)
            {
                var receiver = CopyAddress(array);
                var subscript = CopyAddress(index);
                access.Rewrite(direct, direct is BoundLoadElem ? [receiver, subscript]
                    : [receiver, subscript, access.Children[1]]);
                onAccess?.Invoke(access);
            }
            stores.Remove(definition);
        }

        private static bool CanRepeat(ILInstruction value) => value switch
        {
            Instruction { HasDirectStructStorage: true } => true,
            LdLoc { Variable: { StackType: StackType.ManagedRef, Kind: VariableKind.Parameter,
                StoreCount: 0, AddressCount: 0 } } => true,
            _ => false
        };

        // 两个使用点的可变子树不能共享，后续借用和声明分析会就地改写它们。
        private static ILInstruction CopyAddress(ILInstruction value) => value is LdLoc load
            ? new LdLoc(load.Variable, load.Origin)
            : new Instruction(((Instruction)value).Operation, value.ResultType,
                value.Children is [var parent] ? [CopyAddress(parent)] : [], value.Origin);
    }
}
