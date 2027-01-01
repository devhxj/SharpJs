namespace SharpJs.Compiler.Ir.ILAst;

internal sealed partial class LocalArrayAccess
{
    private int _positionsSeen;
    private List<ILBlock>? _repeatedAccesses;

    /// <summary>位置由接收者和下标身份共同确定。循环计数器仅在同一基本块内稳定，不能带过回边。</summary>
    private readonly record struct IndexKey(ILVariable? Slot, int Constant);

    private static IndexKey? StableIndex(ILInstruction index) => index switch
    {
        Instruction { Operation: BoundLoadConst { Value: int value } } => new(null, value),
        LdLoc { IsAddress: false, Variable: { AddressCount: 0, StackType: StackType.Int32, WrittenByCapture: false } slot }
            when (slot.Kind == VariableKind.Parameter ? slot.StoreCount == 0 :
                slot.IsSingleDefinition && slot.DeclareAtStore || slot is { LoopScoped: true, StoreCount: 2 }) => new(slot, 0),
        _ => null
    };

    /// <summary>同一直线区间内，成功完成一次数值元素检查后只复用位置有效性。每次读取仍访问当前元素。</summary>
    /// <remarks>普通赋值在右侧求值后检查，取址则在求右侧前检查。严格按实际指令顺序登记，
    /// 调用、短路及挂起都会结束区间，避免把被跳过的访问或已转移的缓冲区当作证明。</remarks>
    private bool ReuseChecks(ILBlock block)
    {
        HashSet<(ILVariable, IndexKey)>? checkedPositions = null;
        int before = function.Rewrites;
        for (int i = 0; i < block.Statements.Count; i++)
        {
            var store = block.Statements[i];
            if (!Observe(store.Value) || store.Variable != null) continue;
            block.Statements.RemoveAt(i--);
            function.Rewrites++;
        }
        if (block.Exit.End is MethodReturn) Observe(block.Exit);
        return before != function.Rewrites;

        // 只有整个语句是无使用者的检查时才能删除它。嵌套检查还承担下标规范化。
        bool Observe(ILInstruction value)
        {
            if (value is LdLoc) return false;
            var storage = NumericAccess(value);
            if (value is not (Instruction or Transfer or ComparisonValue) ||
                storage == null && (value.DirectFlags & (InstructionFlags.ControlFlow | InstructionFlags.SideEffect)) != 0)
            {
                checkedPositions?.Clear();
                return false;
            }
            foreach (var child in value.Children) Observe(child);
            if (storage is not { } layout || value is not Instruction
                { Operation: BoundLoadElem { Access: not ArrayAccess.Direct } or BoundStoreElem { DirectStorage: null }
                    or BoundRuntimeCall { Operation: RuntimeOp.CheckArrayIndex },
                    Children: [LdLoc array, var offset, ..] } access || StableIndex(offset) is not { } key ||
                (checkedPositions ??= []).Add((array.Variable, key))) return false;

            if (access.Operation is BoundRuntimeCall) return true;
            DirectAccess(access, layout);
            return false;
        }
    }
}
