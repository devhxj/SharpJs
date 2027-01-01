using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalArrayAccess
{
    /// <summary>已经通过下标检查的外部数值向量。只在整个受保护区域都不会使缓冲区失效时消费证明。</summary>
    private sealed class InputGuard(ILVariable? index, int minimum, ILVariable array, PrimitiveStorage storage, InputGuard? parent)
    {
        internal readonly ILVariable? Index = index;
        internal readonly int Minimum = minimum;
        internal readonly ILVariable Array = array;
        internal readonly PrimitiveStorage Storage = storage;
        internal readonly InputGuard? Parent = parent;
        internal readonly List<Instruction> Uses = [];
        internal bool Valid = true;
    }

    private InputGuard? _guard;
    private Dictionary<Instruction, int>? _minimums;
    private LoopEntryChecks? _entryChecks;

    private bool InGuardedRange(Instruction array, ILInstruction index, out bool fromEnd)
    {
        fromEnd = false;
        if (_minimums == null || !_minimums.TryGetValue(array, out int minimum)) return false;
        fromEnd = LengthFacts.FromEnd(index, minimum) is { } end && LengthFacts.VectorReceiver(end.Length) is { } load &&
            Origin(load) == array;
        return fromEnd || WithinMinimum(index, minimum);
    }

    private void MarkDistance(ILInstruction index)
    {
        if (index is Instruction { Operation: BoundBinary subtraction } offset)
            Rewrite(offset, subtraction with { FitsInt32 = true });
    }

    // 回调可在右侧转移缓冲区，先前读到的长度随之失效。CheckedIndex 单独证明的
    // 组合条件只有一次稳定的长度读取，另一侧只比较不可变下标与零，不会转移缓冲区。
    protected override bool PreservesLeft(Transfer right) => PreservesBuffer(right);

    private bool PreservesBuffer(ILInstruction value)
    {
        if (value is ExpressionFactoryValue or ContainerValue) return false;
        if ((value.DirectFlags & InstructionFlags.SideEffect) != 0 && NumericAccess(value) == null) return false;
        foreach (var child in value.Children)
            if (!PreservesBuffer(child)) return false;
        return true;
    }

    private void WithLimit(ILVariable? index, LdLoc receiver, Action visit, int minimum = 0)
    {
        if (Origin(receiver) is { } array)
        {
            if (index == null)
            {
                int previous = (_minimums ??= []).GetValueOrDefault(array);
                _minimums[array] = Math.Max(previous, minimum);
                visit();
                if (previous > 0) _minimums[array] = previous;
                else _minimums.Remove(array);
                return;
            }
            bool added = _limits.Add((index, array));
            visit();
            if (added) _limits.Remove((index, array));
            return;
        }
        if (VectorStorage(receiver) is not { } storage)
        {
            visit();
            return;
        }
        var guard = _guard = new InputGuard(index, minimum, receiver.Variable, storage, _guard);
        visit();
        _guard = guard.Parent;
        if (!guard.Valid) return;
        foreach (var access in guard.Uses)
        {
            if (LengthFacts.FromEnd(access.Children[1], minimum) is { } end &&
                LengthFacts.VectorReceiver(end.Length)?.Variable == guard.Array)
                MarkDistance(access.Children[1]);
            DirectAccess(access, guard.Storage);
        }
    }

    /// <summary>只有入站协议验证过且从未改写的参数才能提供确切的 TypedArray 布局。
    /// 类型签名本身不能排除同宽整数重解释，位置有效也不能免去无符号读回的规范化。</summary>
    private IrArrayLayout? InboundView(ILInstruction receiver) =>
        receiver is LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter, StableObject: true } input } &&
        function.Method.Parameters[input.Index].Marshal.InboundArray is { Storage.ViewElement: not null } layout
            ? layout : null;

    private void DirectAccess(Instruction access, PrimitiveStorage storage)
    {
        if (InboundView(access.Children[0]) is { } layout)
        {
            RewriteElement(access, layout, inRange: true);
            return;
        }
        if (access.Operation is BoundLoadElem read) Rewrite(access, read with { Access = ArrayAccess.Direct });
        if (access.Operation is BoundStoreElem write) Rewrite(access, write with { DirectStorage = storage });
    }

    private PrimitiveStorage? VectorStorage(ILInstruction value)
    {
        if (value is not LdLoc { IsAddress: false, Variable: { StableObject: true } array }) return null;
        var type = array.Kind switch
        {
            VariableKind.Parameter => function.Method.Parameters[array.Index].Type,
            VariableKind.Local when array.DeclareAtStore => function.Method.Locals[array.Index].Type,
            _ => null
        };
        return type != null && TypeShapeInfo.IsSZArray(type, out var element) &&
            PrimitiveStorage.FromType(element) is { ViewElement: not null } storage ? storage : null;
    }

    private InputGuard? GuardFor(ILInstruction receiver, ILInstruction index)
    {
        if (receiver is not LdLoc { IsAddress: false } array) return null;
        for (var guard = _guard; guard != null; guard = guard.Parent)
        {
            if (guard.Array != array.Variable) continue;
            if (index is LdLoc { IsAddress: false } offset && guard.Index == offset.Variable) return guard;
            if (guard.Minimum > 0 && (WithinMinimum(index, guard.Minimum) ||
                LengthFacts.FromEnd(index, guard.Minimum) is { } end && LengthFacts.VectorReceiver(end.Length)?.Variable == array.Variable))
                return guard;
        }
        return null;
    }

    private PrimitiveStorage? NumericAccess(ILInstruction instruction) =>
        instruction is Instruction { Operation: BoundLoadElem { CloneStruct: false } or
            BoundStoreElem { CloneStruct: false } or BoundArrayElemRef { CloneStruct: false } or BoundArrayLength or
            BoundRuntimeCall { Operation: RuntimeOp.CheckArrayIndex }, Children: [var receiver, ..] }
            ? VectorStorage(receiver) : null;

    private void ObserveGuardedAccess(ILInstruction instruction)
    {
        if (instruction is Instruction access && NumericAccess(instruction) != null)
        {
            if (access.Operation is BoundLoadElem or BoundStoreElem)
                GuardFor(access.Children[0], access.Children[1])?.Uses.Add(access);
            return;
        }
        // 通过当前块建立的数值元素引用只会访问底层视图。任意其它 ref 的 getter/setter
        // 都可能调用宿主。循环回边可能再次访问相同位置，不能只检查读点前面的语句。
        if (instruction is Instruction { Operation: BoundLoadIndirect or BoundStoreIndirect,
                Children: [LdLoc { Variable: { IsSingleDefinition: true, InitializedBeforeUse: true,
                    Definitions: [{ Value: Instruction { Operation: BoundArrayElemRef { Storage.ViewElement: not null } } }] } }, ..] })
            return;
        if ((instruction.DirectFlags & InstructionFlags.SideEffect) == 0 &&
            instruction is not (ExpressionFactoryValue or ContainerValue)) return;
        InvalidateGuards();
    }

    private void InvalidateGuards()
    {
        for (var guard = _guard; guard != null; guard = guard.Parent) guard.Valid = false;
    }
}
