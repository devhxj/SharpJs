using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>消除跨基本块的只读别名。原始定义保留在原处，所有读取复用同一个值。</summary>
/// <remarks>声明放置已证明源和目标分别支配其所有读取。只有两端在使用期间均不会重新绑定时，
/// 才能把捕获的值换成源变量。修改对象内容不会改变引用，值类型复制和取址仍保留原存储。</remarks>
internal sealed class StableAliases(StructuredMethodIr function) : LexicalFlowVisitor
{
    private readonly Dictionary<ILVariable, ILVariable> aliases = [];
    private HashSet<ILVariable>? counters;
    private bool redirected;

    internal bool Run()
    {
        Visit(function.Body, Root);
        function.Rewrites += aliases.Count;
        return redirected || aliases.Count != 0;
    }

    protected override void Visit(Flow? flow, Scope scope)
    {
        // 先让声明分析在唯一的合流定义上证明后续判空和类型测试。此时只改变存储位置，
        // 每条到达后继的边都写入同一值，读取点的证明继续成立。
        if (flow is Sequence(var before, var after) && FlowSequence.Last(before) is Selection or Choice &&
            FlowSequence.First(after) is Operations successor && successor.Block.Statements is
                [{ Variable: { IsSingleDefinition: true, Kind: VariableKind.Local or VariableKind.StackSlot,
                    LambdaScoped: false, IsIterationVariable: false } target,
                   Value: LdLoc { IsAddress: false, Variable: var source } }, ..] &&
            target.StackType == source.StackType && target.StackType is not (StackType.ValueType or StackType.ManagedRef) &&
            (target.Kind != VariableKind.Local || target.Index != function.CapturedLocal && !function.Method.Locals[target.Index].IsByRef) &&
            FlowSequence.ResultStores(FlowSequence.Last(before), source) is { } writes)
        {
            foreach (var (_, write) in writes) write.Variable = target;
            successor.Block.Statements.RemoveAt(0);
            target.StoreCount = writes.Count;
            target.DeclareAtStore = target.InitializedBeforeUse = false;
            source.StoreCount = source.LoadCount = 0;
            function.Rewrites++;
            redirected = true;
        }
        base.Visit(flow, scope);
    }

    // for 头的 let 为每轮创建词法绑定。计数器只在初始化和步进处写入时，循环体中
    // 就地声明的只读副本与该轮计数器等价。不能把这个证明延伸到循环外或步进语句。
    protected override void VisitForBody(MethodStructurer.For loop, Scope scope)
    {
        if (loop.Start.Variable is not { LoopScoped: true, StoreCount: 2, AddressCount: 0 } counter ||
            loop.Step.Variable != counter)
        {
            base.VisitForBody(loop, scope);
            return;
        }
        (counters ??= []).Add(counter);
        base.VisitForBody(loop, scope);
        counters.Remove(counter);
    }

    protected override void VisitStores(List<StLoc> stores, Scope scope)
    {
        int kept = 0;
        for (int i = 0; i < stores.Count; i++)
        {
            var store = stores[i];
            ReadChild(store, 0, scope);
            if (store is { Variable: { DeclareAtStore: true, IsSingleDefinition: true } target,
                    Value: LdLoc { IsAddress: false, Variable: var source } } &&
                target.StackType is not (StackType.ValueType or StackType.ManagedRef) && target.StackType == source.StackType &&
                CanReuse(source))
            {
                aliases.Add(target, source);
                continue;
            }
            stores[kept++] = store;
        }
        stores.RemoveRange(kept, stores.Count - kept);
    }

    private bool CanReuse(ILVariable source) => source.Kind switch
    {
        VariableKind.Parameter => source is { StoreCount: 0, AddressCount: 0 } &&
            function.Method.Parameters[source.Index] is
                { IsByRef: false, IsValueType: false, Marshal.Kind: not Emit.ValueKind.Decimal },
        _ => source.DeclareAtStore && source.IsSingleDefinition || counters?.Contains(source) == true
    };

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is LdLoc load && aliases.TryGetValue(load.Variable, out var source))
            load.Variable = source;
        if (instruction is ContainerValue region) Visit(region.Body, scope);
        for (int i = 0; i < instruction.Children.Length; i++) ReadChild(instruction, i, scope);
    }

    private void ReadChild(ILInstruction parent, int index, Scope scope)
    {
        var child = parent.Children[index];
        Read(child, scope);
        // 在接口或 object 局部中暂存后再转回原类，只去掉同一对象上的类型测试。
        // 保留原位置的求值。基类、兄弟类及可重绑定的槽不具备同一身份证明。
        if (child is not Instruction { Children: [var value] } test) return;
        var target = test.Operation switch
        {
            BoundCastClass cast => cast.TargetTypeKey,
            BoundIsInst check => check.TargetTypeKey,
            _ => null
        };
        if (target != null && ReferenceFacts.ConstructedType(value) == target)
        {
            parent.Children[index] = value;
            function.Rewrites++;
        }
    }
}
