using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>内联暴露常量后，按 CIL 的 i4 位模式折叠无溢出检查的整数运算。</summary>
/// <remarks>只合并同一条加减链末尾的常量。动态操作数仍在原处求值一次，
/// 不越过受检运算、除余或浮点运算，也不把未规范化的布尔槽直接当成数值返回。</remarks>
internal sealed class Int32Folding(StructuredMethodIr function) : LexicalFlowVisitor
{
    private Dictionary<ILVariable, BoundLoadConst>? known;
    private bool replacedReads;

    internal bool Run()
    {
        Visit(function.Body, Root);
        return replacedReads;
    }

    internal static bool CanPropagate(StructuredMethodIr function, ILVariable slot, BoundLoadConst literal) =>
        literal is { Type: StackType.Int32, Value: int } && slot is { StackType: StackType.Int32, AddressCount: 0 } &&
        (slot.Kind == VariableKind.StackSlot || slot.Kind == VariableKind.Local && function.CapturedLocal != slot.Index &&
            function.Method.Locals[slot.Index] is { IsByRef: false, Marshal.Kind: Emit.ValueKind.Int32 or Emit.ValueKind.UInt32 });

    // 顺序语句和条件分支只有一个入口。循环回边、跳转和异常处理都可能绕过写入，
    // 不跨这些边界传播。分支只继承入口事实，各自的赋值不能影响兄弟分支。
    protected override void Visit(Flow? flow, Scope scope)
    {
        bool boundary = flow is not (null or Sequence or Operations or Choice or AssignValue or ReturnValue);
        if (boundary) known?.Clear();
        base.Visit(flow, scope);
        // 返回分支写入的局部已经由 VisitBranch 隔离，另一臂为空时测试后的常量仍支配后继。
        if (boundary || flow is Choice choice && FlowSequence.ContinuingBranch(choice) == null) known?.Clear();
    }

    protected override void LoopJoin() => known?.Clear();

    protected override Scope Child(Scope parent)
    {
        known?.Clear();
        return parent;
    }

    protected override void VisitBranch(Transfer test, bool positive, Flow? arm, Scope scope)
    {
        if (arm == null) return;
        var incoming = known;
        known = incoming is { Count: > 0 } ? new(incoming) : null;
        Visit(arm, scope);
        known = incoming;
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        var value = instruction is StLoc store ? store.Value : instruction;
        if ((value.Flags & InstructionFlags.MayWriteLocals) != 0) known?.Clear();
        Fold(instruction);
        if (instruction is StLoc { Variable: { } slot } write)
        {
            if (write.Value is Instruction { Operation: BoundLoadConst literal } && CanPropagate(function, slot, literal))
                (known ??= [])[slot] = literal;
            else known?.Remove(slot);
        }

        void Fold(ILInstruction parent)
        {
            // lambda 和嵌套区域独立执行，不能用构造时的值替代稍后发生的读取。
            if (parent is ExpressionFactoryValue or ContainerValue) return;
            for (int i = 0; i < parent.Children.Length; i++)
            {
                var child = parent.Children[i];
                if (child is LdLoc { IsAddress: false } read && known != null && known.TryGetValue(read.Variable, out var constant))
                {
                    parent.Children[i] = new Instruction(constant, StackType.Int32, [], child.Origin);
                    function.Rewrites++;
                    replacedReads = true;
                    continue;
                }
                Fold(child);
                if (child is Instruction { Operation: BoundConv cast, Children: [var inputValue] } &&
                    IntegerWidth.ReduceConversion(cast, inputValue, child) is { } simplified)
                {
                    child = parent.Children[i] = simplified;
                    function.Rewrites++;
                }
                if (child is Instruction { Operation: BoundConv { SourceType: StackType.Int32,
                        Kind: IrConvKind.I8 or IrConvKind.U8 } } && IntegerWidth.Constant(child) is { } bits)
                {
                    // CIL 常用 ldc.i4.m1 + conv.u8 表示 4294967295L，先按扩展方式解释再构造 i8 常量。
                    parent.Children[i] = new Instruction(new BoundLoadConst(StackType.Int64, bits),
                        StackType.Int64, [], child.Origin);
                    function.Rewrites++;
                    continue;
                }
                if (child is Instruction { Operation: BoundConv { SourceType: StackType.Int64 or StackType.NativeInt } conversion,
                    Children: [var wide] } && IntegerWidth.Narrow(conversion, wide, child) is { } projected)
                {
                    child = parent.Children[i] = projected;
                    function.Rewrites++;
                    // 截去高位后，子表达式可能出现新的 0、1 或相邻常量。
                    Fold(child);
                }
                if (child is Instruction { Operation: BoundUnary { Type: StackType.Int32,
                    Op: IrUnaryOp.Neg or IrUnaryOp.Not } unary, Children: [Instruction { Operation:
                        BoundLoadConst { Value: int operand } }] })
                {
                    parent.Children[i] = Instruction.Int32(unary.Op == IrUnaryOp.Neg ? unchecked(-operand) : ~operand, child);
                    function.Rewrites++;
                    continue;
                }
                if (child is not Instruction { Operation: BoundBinary { Type: StackType.Int32 } operation,
                    Children: [var left, Instruction { Operation: BoundLoadConst { Value: int right } }] }) continue;
                if (left is Instruction { Operation: BoundLoadConst { Value: int first } } &&
                    Evaluate(operation.Op, first, right) is { } result)
                    parent.Children[i] = Instruction.Int32(result, child);
                else if (right == 0 && operation.Op is IrBinaryOp.Add or IrBinaryOp.Sub or IrBinaryOp.Or or IrBinaryOp.Xor)
                    parent.Children[i] = Signed(left, child);
                else if (operation.Op == IrBinaryOp.Mul && right == 1)
                    parent.Children[i] = Signed(left, child);
                else if (operation.Op is IrBinaryOp.Mul or IrBinaryOp.And && right == 0 && SemanticHelper.IsPure(left.Flags))
                    parent.Children[i] = Instruction.Int32(0, child);
                else if (operation.Op is IrBinaryOp.Add or IrBinaryOp.Sub &&
                    left is Instruction { Operation: BoundBinary { Type: StackType.Int32, Op: IrBinaryOp.Add or IrBinaryOp.Sub } inner,
                        Children: [var input, Instruction { Operation: BoundLoadConst { Value: int offset } }] })
                {
                    var sum = unchecked((inner.Op == IrBinaryOp.Add ? offset : -offset) +
                        (operation.Op == IrBinaryOp.Add ? right : -right));
                    var subtract = sum < 0 && sum != int.MinValue;
                    parent.Children[i] = sum == 0
                        ? Signed(input, child)
                        : new Instruction(operation with { Op = subtract ? IrBinaryOp.Sub : IrBinaryOp.Add },
                            StackType.Int32, [input, Instruction.Int32(subtract ? -sum : sum, child)], child.Origin);
                }
                else continue;
                function.Rewrites++;
            }
        }
    }

    private static Instruction Signed(ILInstruction value, ILInstruction source) =>
        new(new BoundConv(StackType.Int32, IrConvKind.I4, StackType.Int32), StackType.Int32, [value], source.Origin);

    private static int? Evaluate(IrBinaryOp op, int left, int right) => op switch
    {
        IrBinaryOp.Add => unchecked(left + right),
        IrBinaryOp.Sub => unchecked(left - right),
        IrBinaryOp.Mul => unchecked(left * right),
        IrBinaryOp.And => left & right,
        IrBinaryOp.Or => left | right,
        IrBinaryOp.Xor => left ^ right,
        IrBinaryOp.Shl => left << right,
        IrBinaryOp.Shr => left >> right,
        IrBinaryOp.ShrUn => left >>> right,
        _ => null
    };
}
