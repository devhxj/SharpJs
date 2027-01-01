using SharpJs.Compiler.Emit;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>同一帧的所有局部函数和回调共享绑定状态。任意写入都会使初值的类型证明失效。</summary>
internal sealed class CaptureBinding(BoundCapture initial, IrParameter? parameter = null)
{
    internal IrParameter? Parameter { get; } = parameter;
    internal BoundCapture Read { get; private set; } = initial with { ReadOnly = true };

    internal void MarkWritten() =>
        Read = Read with { ReadOnly = false, ConstructedType = null, Defined = false };

    internal static CaptureBinding Local(string name, StackType type, MarshalSpec storage, ILInstruction value,
        ILVariable? slot = null) => new(new(name, type, storage, CaptureAccess.Load)
        {
            Local = slot, ConstructedType = ReferenceFacts.ConstructedType(value), Defined = ReferenceFacts.Defined(value)
        });

    /// <summary>对象初始化器先保存临时引用、逐个写入属性，再存进帧。若所有临时读取都在直线
    /// 初始化区间内，可让绑定直接持有对象，保留构造和每次写入的顺序。</summary>
    internal bool AdoptInitializer(List<StLoc> stores, StLoc store, ILInstruction value, List<Action> edits)
    {
        if (value is not LdLoc { IsAddress: false, Variable: { IsSingleDefinition: true, DeclareAtStore: true,
                Definitions: [{ Value: Instruction { Operation: BoundNewObj { IsValueType: false } } } definition] } local } ||
            Read.ConstructedType == null) return false;
        int start = stores.IndexOf(definition), end = stores.IndexOf(store);
        if (start < 0 || start >= end) return false;
        List<(ILInstruction Parent, int Index)> reads = [];
        for (int i = start + 1; i < end; i++) Collect(stores[i]);
        if (reads.Count + 1 != local.LoadCount) return false;
        // 在其他字段写入改写成词法声明之前替换读点，否则原接收者消失后右值下标将改变。
        edits.Insert(0, () =>
        {
            // 后续回调即使会把绑定改为 null，初始化期间的读取仍来自原始构造。
            foreach (var (parent, index) in reads)
                parent.Children[index] = new Instruction(Read, StackType.Object, [], parent.Children[index].Origin)
                    { NonNullResult = true };
            definition.Variable = null;
            definition.Children[0] = new Instruction(Read with { Access = CaptureAccess.Declare },
                null, [definition.Value], definition.Origin);
            stores.Remove(store);
        });
        return true;

        void Collect(ILInstruction node)
        {
            if (node is ContainerValue or ExpressionFactoryValue) return;
            for (int i = 0; i < node.Children.Length; i++)
                if (node.Children[i] is LdLoc load && load.Variable == local) reads.Add((node, i));
                else Collect(node.Children[i]);
        }
    }

    /// <summary>只接受可由词法绑定独立保存的值。编组键、地址和需复制的载体保留实际字段。</summary>
    internal static bool CanDeclare(StackType type, MarshalSpec storage) =>
        !storage.StoresBoundaryValue && storage.TextEnum == null && (type, storage.Kind) is
            (StackType.Int32, ValueKind.Int32 or ValueKind.UInt32 or ValueKind.Char or ValueKind.Boolean) or
            (StackType.Int64, ValueKind.Int64 or ValueKind.UInt64) or
            (StackType.Float64, ValueKind.Float32 or ValueKind.Float64) or
            (StackType.Object, ValueKind.Object or ValueKind.String or ValueKind.Other);
}
