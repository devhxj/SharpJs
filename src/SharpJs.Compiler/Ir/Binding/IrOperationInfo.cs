namespace SharpJs.Compiler.Ir;

/// <summary>Stack operands consumed only at the verification boundary.</summary>
internal static class IrOperationInfo
{
    /// <summary>按 CIL 消费顺序返回独立的操作数数组，绑定阶段可以就地改写为参数索引。</summary>
    internal static int[] Inputs(IrOp op) => op switch
    {
        IrLoadArg or IrLoadLocal or IrLoadConst or IrLoadException or IrLoadStaticField or IrMakeRef or
            IrMakeModuleFieldRef or IrRethrow or IrEndFinally or IrInitObj { IsRefCell: false } or
            IrLoadCallback or IrLoadFunction { VirtualReceiverSlot: null } => [],
        IrCopy c => [c.SourceSlot],
        IrStoreLocal l => [l.SourceSlot],
        IrStoreArg a => [a.SourceSlot],
        IrStoreStaticField f => [f.SourceSlot],
        IrLoadField f => [f.ObjectSlot],
        IrStoreField f => [f.ObjectSlot, f.ValueSlot],
        IrMakeFieldRef f => [f.ObjectSlot],
        IrLoadIndirect l => [l.RefSlot],
        IrStoreIndirect s => [s.RefSlot, s.ValueSlot],
        IrInitObj i => [i.TargetSlot],
        IrBinary b => [b.LeftSlot, b.RightSlot],
        IrUnary u => [u.SourceSlot],
        IrConv c => [c.SourceSlot],
        IrBox b => [b.SourceSlot],
        IrUnboxAny u => [u.SourceSlot],
        IrIsInst i => [i.SourceSlot],
        IrCastClass c => [c.SourceSlot],
        IrThrow t => [t.ExceptionSlot],
        IrEndFilter f => [f.ValueSlot],
        // 接口分派先读原始操作数，再读边界编整后的操作数。
        IrCall c => c.SlotArgSlots.IsDefaultOrEmpty ? [.. c.ArgSlots] : [.. c.SlotArgSlots, .. c.ArgSlots],
        IrRuntimeCall c => c.SlotArgSlots.IsDefaultOrEmpty ? [.. c.ArgSlots] : [.. c.SlotArgSlots, .. c.ArgSlots],
        IrNewObj c => [.. c.ArgSlots],
        IrInvokeDelegate d => [d.DelegateSlot, .. d.ArgSlots],
        IrLoadFunction { VirtualReceiverSlot: int slot } => [slot],
        IrNewDelegate d => [d.TargetSlot, d.FnSlot],
        IrNewException e => ExceptionInputs(e),
        IrNewArray a => [.. a.Dimensions],
        IrArrayLength a => [a.ArraySlot],
        IrLoadElem a => [a.ArraySlot, a.IndexSlot],
        IrStoreElem a => [a.ArraySlot, a.IndexSlot, a.ValueSlot],
        IrArrayElemRef a => [a.ArraySlot, a.IndexSlot],
        _ => throw new InvalidOperationException($"Missing ILAst operands for {op.GetType().Name}.")
    };

    private static int[] ExceptionInputs(IrNewException exception)
    {
        // The runtime constructor consumes message, inner and parameter in
        // this order even when the managed overload places the parameter first.
        Span<int> slots = stackalloc int[3];
        int count = 0;
        if (exception.MessageSlot is int message) slots[count++] = message;
        if (exception.InnerSlot is int inner) slots[count++] = inner;
        if (exception.ParameterSlot is int parameter) slots[count++] = parameter;
        return slots[..count].ToArray();
    }

    internal static int? ResultSlot(IrOp op) => op switch
    {
        IrCopy i => i.Slot,
        IrLoadConst i => i.Slot,
        IrLoadArg i => i.Slot,
        IrLoadLocal i => i.Slot,
        IrLoadField i => i.Slot,
        IrLoadStaticField i => i.Slot,
        IrLoadIndirect i => i.Slot,
        IrLoadElem i => i.Slot,
        IrUnboxAny i => i.Slot,
        IrLoadCallback i => i.Slot,
        IrLoadFunction i => i.Slot,
        IrLoadException i => i.Slot,
        IrUnary i => i.Slot,
        IrBinary i => i.Slot,
        IrConv i => i.Slot,
        IrCall i => i.ResultSlot,
        IrRuntimeCall i => i.ResultSlot,
        IrInvokeDelegate i => i.ResultSlot,
        IrNewObj i => i.Slot,
        IrInitObj { IsRefCell: false } i => i.TargetSlot,
        IrArrayLength i => i.Slot,
        IrNewArray i => i.Slot,
        IrNewDelegate i => i.Slot,
        IrNewException i => i.Slot,
        IrBox i => i.Slot,
        IrIsInst i => i.Slot,
        IrCastClass i => i.Slot,
        IrMakeRef i => i.Slot,
        IrMakeModuleFieldRef i => i.Slot,
        IrMakeFieldRef i => i.Slot,
        IrArrayElemRef i => i.Slot,
        IrStoreLocal l => null,
        IrStoreArg a => null,
        IrThrow or IrRethrow or IrEndFilter or IrEndFinally or IrStoreField or IrStoreStaticField or
        IrStoreElem or IrStoreIndirect or IrInitObj { IsRefCell: true } => null,
        _ => throw new InvalidOperationException($"Unknown ILAst operation {op.GetType().Name}.")
    };
}
