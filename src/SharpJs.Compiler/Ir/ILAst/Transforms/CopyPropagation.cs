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

    public static void Run(StructuredMethodIr function)
    {
        foreach (var block in function.Blocks)
        {
            // Stack definitions are block-local. A real local may be replaced
            // only when every load follows this store in the same block.
            var copies = new Dictionary<ILVariable, ILVariable>();
            Dictionary<ILVariable, BoundLoadConst>? literals = null;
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
                if (store.Variable is { Kind: VariableKind.StackSlot or VariableKind.Local, AddressCount: 0 } slot)
                {
                    if (store.Value is Instruction { Operation: BoundLoadConst literal } &&
                        (literal.Value == null || slot.Kind == VariableKind.StackSlot && literal.Value is int))
                        (literals ??= [])[slot] = literal;
                    else literals?.Remove(slot);
                }
                if (store is { Variable: { IsSingleDefinition: true } target, Value: LdLoc { Variable: var source } } &&
                    source.StackType == target.StackType && target.StackType is not (StackType.ValueType or StackType.ManagedRef) &&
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
            }

            bool CanCopy(ILVariable target, ILVariable source)
            {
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
                    function.Method.Parameters[source.Index].Type.Display != function.Method.Locals[target.Index].Type.Display)
                    return false;
                var remaining = target.LoadCount - Count(block.Exit);
                for (var i = index + 1; remaining > 0 && i < stores.Count; i++) remaining -= Count(stores[i]);
                return remaining == 0;

                int Count(ILInstruction node) => node is LdLoc load ? (load.Variable == target ? 1 : 0)
                    : node.Children.Sum(Count);
            }
        }
    }
}
