namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>跨控制流边传播由声明支配的 i4 常量。i8 局部的每个读点都只观察低位时，在定义处保存 i4 快照。</summary>
/// <remarks>先记录计划，再按变量分析的实际读点数整体提交。即使一个读点需要高位、取址或
/// 被延迟执行，也必须保留原定义。右值始终在原处求值一次，不能把有副作用的表达式复制进读点。</remarks>
internal sealed class IntegerLocals(StructuredMethodIr function) : LexicalFlowVisitor
{
    private sealed class Projection(StLoc definition)
    {
        internal readonly StLoc Definition = definition;
        internal readonly ILVariable Slot = new(VariableKind.StackSlot, StackType.Int32)
            { DeclareAtStore = true, InitializedBeforeUse = true, SnapshotReason = "integer projection" };
        internal int Reads;
        internal bool Complete => Reads == Definition.Variable!.LoadCount;

        internal IntegerWidth.Word? Resolve(LdLoc read)
        {
            if (read.Variable != Definition.Variable) return null;
            var extension = Definition.Value is Instruction { Operation: BoundConv
                { SourceType: StackType.Int32, Kind: IrConvKind.I8 or IrConvKind.U8 } widened } ? widened : null;
            return new(new LdLoc(Slot, read.Origin), extension?.Kind);
        }
    }

    private readonly Dictionary<ILVariable, Projection> candidates = [];
    private readonly List<(ILInstruction Parent, int Index, Projection Plan)> uses = [];
    private bool replacedLiteral;

    internal bool Run()
    {
        if (!function.Locals.Any(Candidate) && !function.Temporaries.Any(Candidate)) return false;
        Visit(function.Body, Root);
        bool changed = replacedLiteral;
        // (int)(a + (long)(int)b) 先替换内层 b，再从当前子树重建外层 a 的低字。
        // 缓存分析时的结果或按变量分别提交都会把已消除的 b 重新带回表达式。
        foreach (var (parent, index, plan) in uses)
        {
            if (!plan.Complete) continue;
            var child = (Instruction)parent.Children[index];
            parent.Children[index] = IntegerWidth.Narrow((BoundConv)child.Operation, child.Children[0], child, plan.Resolve)
                ?? throw new InvalidOperationException("A verified integer projection lost its operand.");
            function.Rewrites++;
            changed = true;
        }
        // 前一个局部的读点可能就是下一个局部的初始值。所有读点改写后再从定义摘取低字。
        foreach (var plan in candidates.Values)
        {
            if (!plan.Complete) continue;
            plan.Definition.Variable = plan.Slot;
            plan.Definition.Children[0] = IntegerWidth.LowWord(plan.Definition.Value)!;
            function.Temporaries.Add(plan.Slot);
            function.Rewrites++;
        }
        return changed;
    }

    private bool Candidate(ILVariable variable) => Eligible(variable) &&
        (variable.StackType == StackType.Int64 || Literal(variable) != null);

    private bool Eligible(ILVariable variable) => variable is {
        IsSingleDefinition: true, DeclareAtStore: true, LoadCount: > 0, IsIterationVariable: false,
        LambdaScoped: false, LoopScoped: false } && (variable.Kind == VariableKind.StackSlot ||
            variable.Kind == VariableKind.Local && variable.Index != function.CapturedLocal);

    private BoundLoadConst? Literal(ILVariable variable) =>
        variable.Definitions is [{ Value: Instruction { Operation: BoundLoadConst constant } }] &&
        Int32Folding.CanPropagate(function, variable, constant) ? constant : null;

    protected override void VisitStores(List<StLoc> stores, Scope scope)
    {
        foreach (var store in stores)
        {
            Read(store, scope);
            if (store.Variable is { StackType: StackType.Int64 } slot && Eligible(slot) && IntegerWidth.LowWord(store.Value) != null)
                candidates.Add(slot, new(store));
        }
    }

    protected override void Read(ILInstruction parent, Scope scope)
    {
        if (parent is ContainerValue or ExpressionFactoryValue) return;
        for (int i = 0; i < parent.Children.Length; i++)
        {
            var child = parent.Children[i];
            // 直线传播遇到 try、循环和跳转会失效。在声明放置之后，唯一且支配读取的字面量
            // 不再受这些边界影响。别名、取址和窄化存储仍由同一份 CanPropagate 规则排除。
            if (child is LdLoc { IsAddress: false, Variable: { StackType: StackType.Int32 } local } &&
                Eligible(local) && Literal(local) is { } literal)
            {
                parent.Children[i] = new Instruction(literal, literal.Type, [], child.Origin);
                function.Rewrites++;
                replacedLiteral = true;
                continue;
            }
            Read(child, scope);
            if (child is not Instruction { Operation: BoundConv { SourceType: StackType.Int64,
                TargetType: StackType.Int32 } conversion, Children: [var value] }) continue;
            Projection? projection = null;
            int reads = 0;
            if (IntegerWidth.Narrow(conversion, value, child, Resolve) != null && projection != null)
            {
                uses.Add((parent, i, projection));
                projection.Reads += reads;
            }

            IntegerWidth.Word? Resolve(LdLoc read)
            {
                // 一个转换只依赖一个待替换的槽，避免另一个槽因高位逃逸而使计划部分生效。
                if (!candidates.TryGetValue(read.Variable, out var plan) || projection != null && projection != plan)
                    return null;
                projection = plan;
                reads++;
                return plan.Resolve(read);
            }
        }
    }
}
