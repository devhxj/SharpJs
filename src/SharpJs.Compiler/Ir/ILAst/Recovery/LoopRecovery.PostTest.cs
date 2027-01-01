using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

internal static partial class LoopRecovery
{
    /// <summary>还原 do 后置测试中的更新。ILSpy 可能把同一次写入拆成先存栈槽再复制给计数器。</summary>
    /// <remarks>测试位于循环体作用域外。只接受末尾的连续写入和测试的第一个操作数，
    /// 且所有到达测试的路径都经过写入。后置更新读取的是旧值，不能用计数器的新值代替。</remarks>
    private static bool RecoverPostTest(StructuredMethodIr function, ILBlock prefix, DoWhile loop)
    {
        if (loop.Test is not { End: Comparison { OperandType: StackType.Int32 },
                Children: [LdLoc { IsAddress: false, Variable: { Kind: VariableKind.StackSlot,
                    StackType: StackType.Int32, IsSingleDefinition: true } slot } read, _] } ||
            FlowSequence.Last(loop.Body) is not Operations { Block: { Exit.End: FallThrough } tail } ||
            ContainsTransfer(loop.Body, true)) return false;

        var stores = tail.Statements;
        // ILSpy 有时又为条件复制一次旧值。原栈槽在测试前只有一个写点，可以直接读它。
        if (slot.LoadCount == 1 && stores is [.., { Variable: var copyTarget, Value: LdLoc { IsAddress: false,
                Variable: { Kind: VariableKind.StackSlot, IsSingleDefinition: true, StackType: StackType.Int32 } saved } }] &&
            copyTarget == slot && saved != slot)
        {
            slot.LoadCount = slot.StoreCount = 0;
            slot = read.Variable = saved;
            stores.RemoveAt(stores.Count - 1);
            function.Rewrites++;
        }
        if (MatchStep(stores, slot) is not { } match) return false;
        var (step, count, postfix) = match;
        if (step.Variable is not { AddressCount: 0, StackType: StackType.Int32 } counter ||
            step.Value is not Instruction { Operation: BoundBinary { Type: StackType.Int32,
                Op: IrBinaryOp.Add or IrBinaryOp.Sub }, Children: [LdLoc { IsAddress: false } source,
                    Instruction { Operation: BoundLoadConst }] } || source.Variable != counter) return false;

        StLoc? init = null;
        if (counter is { Kind: VariableKind.Local, StoreCount: 2 } && counter.Index != function.CapturedLocal &&
            function.Method.Locals[counter.Index] is { IsByRef: false, Marshal.Kind: Emit.ValueKind.Int32 })
        {
            init = prefix.Statements.FindLast(store => store.Variable == counter);
            if (init == null) return false;
        }
        else if (counter is not { Kind: VariableKind.Parameter, StoreCount: 1 } ||
            function.Method.Parameters[counter.Index] is not { IsByRef: false, Marshal.Kind: Emit.ValueKind.Int32 })
            return false;

        var update = SafeUpdate(init, loop.Test, step, postfix);
        if (postfix && update == null) return false;

        stores.RemoveRange(stores.Count - count, count);
        counter.IsCounter = true;
        if (update != null)
            loop.Test.Children[0] = new AssignmentResult(step) { UnitStep = (update.Value, !postfix) };
        else
        {
            stores.Add(step);
            read.Variable = counter;
            counter.LoadCount++;
        }
        slot.StoreCount = slot.LoadCount = 0;
        function.Rewrites++;
        return true;
    }

    private static (StLoc Step, int Count, bool Postfix)? MatchStep(List<StLoc> stores, ILVariable slot)
    {
        if (slot.LoadCount == 1 && stores is [.., { Variable: var target, Value: AssignmentResult assigned }] &&
            target == slot) return (assigned.Store, 1, false);
        if (slot.LoadCount != 2 || stores is not [.., { Variable: var temp } producer,
                { Variable: { } destination } write] || temp != slot) return null;
        if (write.Value is LdLoc { IsAddress: false } copy && copy.Variable == slot)
            return (new StLoc(destination, producer.Value, write.Origin), 2, false);
        if (producer.Value is LdLoc { IsAddress: false } old && old.Variable == destination &&
            write.Value is Instruction { Operation: BoundBinary binary,
                Children: [LdLoc { IsAddress: false } input, var amount] } value && input.Variable == slot)
        {
            var advance = new Instruction(binary, value.ResultType, [old, amount], value.Origin);
            return (new StLoc(destination, advance, write.Origin), 2, true);
        }
        return null;
    }

    // 第一步尚未经过条件筛选。后置更新还会在比较失败时多写一步，
    // 因此 i++ < int.MaxValue 必须保留回绕，而 i++ < (x & 7) 可以直接使用 JS ++。
    private static IrBinaryOp? SafeUpdate(StLoc? init, Transfer test, StLoc step, bool postfix)
    {
        if (init == null || Int32Range.Of(init.Value) is not { } initial ||
            UnitStep(step.Variable!, new Guard(test, true), step) is not { } op) return null;
        bool Safe(Int32Range range) => op == IrBinaryOp.Add ? range.Max < int.MaxValue : range.Min > int.MinValue;
        return Safe(initial) && (!postfix || Int32Range.Of(test.Children[1]) is { } limit && Safe(limit)) ? op : null;
    }

    /// <summary>严格的有符号上界或下界保证成功测试后的下一步不会回绕。调用方证明测试值就是该计数器。</summary>
    internal static IrBinaryOp? UnitStep(ILVariable counter, Guard guard, StLoc step)
    {
        if (counter is not { StackType: StackType.Int32, AddressCount: 0, StoreCount: 2 } ||
            guard.Test.End is not Comparison { OperandType: StackType.Int32 } comparison ||
            step.Variable != counter || step.Value is not Instruction { Operation: BoundBinary { Type: StackType.Int32 } binary,
                Children: [LdLoc source, Instruction { Operation: BoundLoadConst { Value: 1 } }] } ||
            source.Variable != counter) return null;
        return binary.Op switch
        {
            IrBinaryOp.Add when comparison.Kind == (guard.Positive ? IrCmpKind.Lt : IrCmpKind.Ge) => binary.Op,
            IrBinaryOp.Sub when comparison.Kind == (guard.Positive ? IrCmpKind.Gt : IrCmpKind.Le) => binary.Op,
            _ => null
        };
    }
}
