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
    /// <summary>分支折叠后，原本需要合流的地址可能只在同一基本块内依次指向局部或参数。</summary>
    /// <remarks>在原解引用点读值。所有定义和读取必须在块内依次配对，真实 ref 传递或嵌套写入均保留原地址。</remarks>
    internal static bool CollapseLocalAddresses(StructuredMethodIr function)
    {
        var changed = false;
        foreach (var cell in function.Merges)
        {
            if (cell is not { StackType: StackType.ManagedRef, AddressCount: 0, Definitions: [var first, ..] definitions } ||
                first.Value is not Instruction { Operation: BoundMakeRef }) continue;
            var block = function.Blocks.FirstOrDefault(b => b.Statements.Contains(first));
            if (block == null) continue;
            ILVariable? location = null;
            bool canBorrow = false;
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
                    count++;
                }
                else if (location != null) Observe(store);
            }
            if (count != definitions.Count) continue;
            if (location != null) Observe(block.Exit);
            if (reads.Count != cell.LoadCount) continue;
            foreach (var (parent, index, read) in reads) parent.Children[index] = read;
            block.Statements.RemoveAll(s => s.Variable == cell);
            function.Rewrites += count;
            changed = true;

            void Observe(ILInstruction parent)
            {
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
                        parent is Instruction call && function.Bindings?.ReferenceReads?.AcceptsValue(call.Operation) == true &&
                        call.Children.Skip(1).All(ILInlining.IsStableOperand))
                        reads.Add((parent, i, new LdLoc(location!, child.Origin)));
                    else Observe(child);
                }
            }
        }
        return changed;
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
                    if (store.Value is Instruction { Operation: BoundLoadConst literal } &&
                        (literal.Value == null || slot.Kind == VariableKind.StackSlot && literal.Value is int))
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
                        node is StLoc { Variable.Kind: VariableKind.StackSlot } or Instruction { Operation: BoundCall { Target.Web: not null } } &&
                        literals != null && literals.TryGetValue(read.Variable, out var literal))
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
                    saved.Observe(access, function.Bindings?.ReferenceReads);
            }

            bool CanCopy(ILVariable target, ILVariable source)
            {
                // dup 可以给同一地址再起一个栈名。只合并同块已定义、不会重定向的地址，
                // 不重复构造引用，也不把一次间接读取误当作不可变的值。
                if (source.StackType == StackType.ManagedRef)
                    return target.Kind == VariableKind.StackSlot && source is { IsSingleDefinition: true,
                        Definitions: [var address] } && stores.IndexOf(address, 0, retained) >= 0;
                if (source is { Kind: VariableKind.Parameter, StoreCount: 0, AddressCount: 0 })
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
                var remaining = target.LoadCount - Count(block.Exit);
                for (var i = index + 1; remaining > 0 && i < stores.Count; i++) remaining -= Count(stores[i]);
                return remaining == 0;

                int Count(ILInstruction node) => node is LdLoc load ? (load.Variable == target ? 1 : 0)
                    : node.Children.Sum(Count);
            }
        }
        return changedAddresses;
    }

    /// <summary>按全部使用点决定能否以结构体位置替代引用单元。标量字段保留外层位置和成员名。</summary>
    /// <remarks>ldflda 后的 dup 经常形成多次使用。任何一次逃逸、跨块读取或类型转换不一致都保留原引用。</remarks>
    private sealed class StoredAddress(StLoc definition, BoundMakeFieldRef? field)
    {
        private readonly List<(Instruction Access, BoundOperation Direct)> uses = [];

        internal static StoredAddress? TryCreate(StLoc store, Instruction address) => address switch
        {
            { Operation: BoundMakeFieldRef { ReceiverIsByRef: true, FieldIsStruct: false } member,
                Children: [{ ResultType: StackType.ManagedRef }] } => new(store, member),
            { Operation.AddressedValue: StackType.ValueType } => new(store, null),
            _ => null
        };

        internal void Observe(Instruction access, RuntimeReferenceReads? reads)
        {
            if (field != null)
            {
                if (access.Operation is BoundLoadIndirect { NeedsClone: false } load)
                    uses.Add((access, new BoundLoadField(load.Type, field.FieldJsName, true, field.ReceiverIsValueType, false)));
                else if (access.Operation is BoundStoreIndirect { NeedsClone: false } store && store.Marshal == field.Marshal)
                    uses.Add((access, new BoundStoreField(field.FieldJsName, true, field.ReceiverIsValueType, false, field.Marshal)));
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
            var receiver = field == null ? definition.Value : definition.Value.Children[0];
            var repeat = CanRepeat(receiver);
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
                    if (field != null) access.RewriteStorage(direct);
                    access.Children[0] = CopyAddress(receiver);
                    continue;
                }
                var write = access.Operation is BoundStoreIndirect { NeedsClone: true };
                access.RewriteStorage(field != null && borrowed != null ? direct.WithValueReceiver()! : direct);
                if (borrowed != null) access.Children[0] = new LdLoc(borrowed, access.Children[0].Origin);
                // Clone 先接收源值，目标是上面在原取址点保存的稳定位置。不能推迟原地址上的异常。
                if (write) (access.Children[0], access.Children[1]) = (access.Children[1], access.Children[0]);
            }
            return true;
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
