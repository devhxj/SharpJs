namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>恢复数值向量写入产生的表达式值。只合并相邻的临时定义和写入，不复用其它元素读取。</summary>
internal static class VectorUpdates
{
    internal static bool Fold(StructuredMethodIr function, List<StLoc> stores)
    {
        bool changed = false;
        for (int i = stores.Count - 1; i > 0; i--)
        {
            if (stores[i] is not { Variable: null, Value: Instruction
                    { Operation: BoundStoreElem { CloneStruct: false, DirectStorage: { ViewElement: not null } storage } write,
                      Children: [LdLoc { IsAddress: false, Variable.AddressCount: 0 } array, var index, var value] } target } ||
                stores[i - 1] is not { Variable: { IsSingleDefinition: true, DeclareAtStore: true, LoadCount: > 1,
                    StackType: StackType.Int32 or StackType.Int64 or StackType.Float64 } slot } previous ||
                array.Variable == slot || index.Reads(slot)) continue;

            if (value is LdLoc { IsAddress: false } input && input.Variable == slot &&
                SemanticHelper.MayReorder(previous.Value, array) && SemanticHelper.MayReorder(previous.Value, index))
            {
                // ++a[i] 在 i4 最大值处交付已回绕的负值。JS 前缀更新交付未截断的 number，
                // 必须让赋值表达式直接交付 CIL 已计算好的值，不能再读一次可能共享的数组。
                previous.Children[0] = new Instruction(write with { AssignedType = slot.StackType }, slot.StackType,
                    [array, index, previous.Value], target.Origin);
            }
            else if (previous.Value is Instruction { Operation: BoundLoadElem { Access: ArrayAccess.Direct,
                    CloneStruct: false } read, Children: [LdLoc { IsAddress: false } source, var offset] } load &&
                source.Variable == array.Variable && Int32Range.SameIndex(index, offset) &&
                StoredOperand(storage, value) is Instruction { Operation: BoundBinary { Op: IrBinaryOp.Add or IrBinaryOp.Sub } op,
                    Children: [LdLoc { IsAddress: false } old, var unit] } && old.Variable == slot &&
                (IntegerWidth.Constant(unit) == 1 || unit is Instruction { Operation: BoundLoadConst { Value: 1d or 1f } }))
            {
                // 受检加减和受检收窄都可能在写入前抛出，不能改成无条件更新。
                load.Rewrite(new BoundPostfixElement(read, op.Op == IrBinaryOp.Add));
            }
            else continue;
            stores.RemoveAt(i);
            function.Rewrites++;
            changed = true;
        }
        return changed;
    }

    /// <summary>目标视图丢弃的高位不影响写入。更窄的中间转换和受检操作必须保留。</summary>
    internal static ILInstruction StoredOperand(PrimitiveStorage layout, ILInstruction value)
    {
        if (!layout.TruncatesInt32) return value;
        while (value is Instruction { Operation: BoundConv { SourceType: StackType.Int32 } conversion }
            && layout.Width <= (conversion.Kind switch
            {
                IrConvKind.I1 or IrConvKind.U1 => 1,
                IrConvKind.I2 or IrConvKind.U2 => 2,
                IrConvKind.I4 or IrConvKind.U4 => 4,
                _ => 0
            }))
            value = value.Children[0];
        return value;
    }
}
