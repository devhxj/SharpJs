namespace SharpJs.Compiler.Ir;

/// <summary>Stack operands consumed only at the verification boundary.</summary>
internal static class IrOperationInfo
{
    internal static int[] Inputs(IrOp op)
    {
        var count = InputCount(op);
        if (count == 0) return [];
        var collector = new InputCollector(new int[count]);
        ForEachInput(op, ref collector);
        return collector.ToArray();
    }

    internal static int InputCount(IrOp op) => op switch
    {
        IrLoadArg or IrLoadLocal or IrLoadConst or IrLoadException or IrLoadStaticField or IrMakeRef or
            IrMakeModuleFieldRef or IrRethrow or IrEndFinally or IrInitObj { IsRefCell: false } or IrLoadFunction { VirtualReceiverSlot: null } => 0,
        IrCall c => c.ArgSlots.Length,
        IrRuntimeCall c => c.ArgSlots.Length,
        IrNewObj c => c.ArgSlots.Length,
        IrInvokeDelegate d => 1 + d.ArgSlots.Length,
        IrStoreElem => 3,
        IrStoreField or IrStoreIndirect or IrBinary or IrNewDelegate or IrLoadElem or IrArrayElemRef => 2,
        IrNewException e => (e.MessageSlot.HasValue ? 1 : 0) + (e.InnerSlot.HasValue ? 1 : 0) + (e.ParameterSlot.HasValue ? 1 : 0),
        IrLoadFunction { VirtualReceiverSlot: not null } => 1,
        _ => 1
    };

    internal static void ForEachInput(IrOp op, ref InputCollector collector)
    {
        switch (op)
        {
            case IrLoadArg or IrLoadLocal or IrLoadConst or IrLoadException or IrLoadStaticField or IrMakeRef or
                IrMakeModuleFieldRef or IrRethrow or IrEndFinally or IrInitObj { IsRefCell: false } or IrLoadFunction { VirtualReceiverSlot: null }:
                return;
            case IrCopy c: collector.Add(c.SourceSlot); return;
            case IrStoreLocal l: collector.Add(l.SourceSlot); return;
            case IrStoreArg a: collector.Add(a.SourceSlot); return;
            case IrStoreStaticField f: collector.Add(f.SourceSlot); return;
            case IrLoadField f: collector.Add(f.ObjectSlot); return;
            case IrStoreField f: collector.Add(f.ObjectSlot); collector.Add(f.ValueSlot); return;
            case IrMakeFieldRef f: collector.Add(f.ObjectSlot); return;
            case IrLoadIndirect l: collector.Add(l.RefSlot); return;
            case IrStoreIndirect s: collector.Add(s.RefSlot); collector.Add(s.ValueSlot); return;
            case IrInitObj i: collector.Add(i.TargetSlot); return;
            case IrBinary b: collector.Add(b.LeftSlot); collector.Add(b.RightSlot); return;
            case IrUnary u: collector.Add(u.SourceSlot); return;
            case IrConv c: collector.Add(c.SourceSlot); return;
            case IrBox b: collector.Add(b.SourceSlot); return;
            case IrUnboxAny u: collector.Add(u.SourceSlot); return;
            case IrIsInst i: collector.Add(i.SourceSlot); return;
            case IrCastClass c: collector.Add(c.SourceSlot); return;
            case IrThrow t: collector.Add(t.ExceptionSlot); return;
            case IrEndFilter f: collector.Add(f.ValueSlot); return;
            case IrCall c:
                foreach (var slot in c.ArgSlots) collector.Add(slot);
                return;
            case IrRuntimeCall c:
                foreach (var slot in c.ArgSlots) collector.Add(slot);
                return;
            case IrNewObj c:
                foreach (var slot in c.ArgSlots) collector.Add(slot);
                return;
            case IrInvokeDelegate d:
                collector.Add(d.DelegateSlot);
                foreach (var slot in d.ArgSlots) collector.Add(slot);
                return;
            case IrLoadFunction { VirtualReceiverSlot: { } slot }: collector.Add(slot); return;
            case IrNewDelegate d: collector.Add(d.TargetSlot); collector.Add(d.FnSlot); return;
            case IrNewException e:
                if (e.MessageSlot is int message) collector.Add(message);
                if (e.InnerSlot is int inner) collector.Add(inner);
                if (e.ParameterSlot is int parameter) collector.Add(parameter);
                return;
            case IrNewArray a: collector.Add(a.LengthSlot); return;
            case IrArrayLength a: collector.Add(a.ArraySlot); return;
            case IrLoadElem a: collector.Add(a.ArraySlot); collector.Add(a.IndexSlot); return;
            case IrStoreElem a: collector.Add(a.ArraySlot); collector.Add(a.IndexSlot); collector.Add(a.ValueSlot); return;
            case IrArrayElemRef a: collector.Add(a.ArraySlot); collector.Add(a.IndexSlot); return;
            default:
                throw new InvalidOperationException($"Missing ILAst operands for {op.GetType().Name}.");
        }
    }

    internal struct InputCollector(int[] values)
    {
        private readonly int[] _values = values;
        private int _count;
        public void Add(int value) => _values[_count++] = value;
        public readonly int[] ToArray() => _count == _values.Length ? _values : _values[.._count];
    }

    internal static int[] MappedInputs(IrOp op, Dictionary<int, int> positions)
    {
        var count = InputCount(op);
        if (count == 0) return [];
        var values = new int[count];
        var collector = new InputCollector(values);
        ForEachInput(op, ref collector);
        for (var i = 0; i < values.Length; i++) values[i] = positions[values[i]];
        return values;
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
