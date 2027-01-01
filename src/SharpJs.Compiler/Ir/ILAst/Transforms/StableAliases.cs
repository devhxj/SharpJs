using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>消除跨基本块的只读别名。原始定义保留在原处，所有读取复用同一个值。</summary>
/// <remarks>声明放置已证明源和目标分别支配其所有读取。只有两端在使用期间均不会重新绑定时，
/// 才能把捕获的值换成源变量。修改对象内容不会改变引用，值类型复制和取址仍保留原存储。</remarks>
internal sealed class StableAliases(StructuredMethodIr function) : ReferenceFlowVisitor
{
    private readonly Dictionary<ILVariable, LdLoc> aliases = [];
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
        if (flow is ForEach { Bindings: [var item] } iteration)
            ForwardIterationItem(iteration.Body, item);
        // 先让声明分析在唯一的合流定义上证明后续判空和类型测试。此时只改变存储位置，
        // 每条到达后继的边都写入同一值，读取点的证明继续成立。
        if (flow is Sequence(var before, var after) && FlowSequence.Last(before) is Selection or Choice &&
            FlowSequence.First(after) is Operations successor && successor.Block.Statements is
                [{ Variable: { IsSingleDefinition: true, Kind: VariableKind.Local or VariableKind.StackSlot,
                    LambdaScoped: false, IsIterationVariable: false } target,
                   Value: var value }, ..] &&
            JoinSource(FlowSequence.Last(before), value) is (var source, var writes) &&
            target.StackType == source.StackType && target.StackType is not (StackType.ValueType or StackType.ManagedRef) &&
            (target.Kind != VariableKind.Local || target.Index != function.CapturedLocal && !function.Method.Locals[target.Index].IsByRef))
        {
            var stableReference = target is { DeclareAtStore: true, StackType: StackType.Object };
            foreach (var (_, write) in writes) write.Variable = target;
            successor.Block.Statements.RemoveAt(0);
            target.StoreCount = writes.Count;
            target.DeclareAtStore = target.InitializedBeforeUse = false;
            source.StoreCount = source.LoadCount = 0;
            function.Rewrites++;
            redirected = true;
            if (stableReference)
            {
                // 移动定义后，分支内只允许合并新对象的初始化。只有原声明支配的后继才可传播它的别名。
                VisitJoin(target, before, after, scope);
                return;
            }
        }
        if (flow is Sequence(var first, var tail) && FlowSequence.JoinedReference(first) is { } slot)
            VisitJoin(slot, first, tail, scope);
        else base.Visit(flow, scope);
    }

    // break 可把本轮的使用点分隔到两个词法块，使局部副本不能在赋值处声明。
    // 循环头自身覆盖两块。只有赋值必经，且退出循环后没有读者时才能复用这一轮的绑定。
    private void ForwardIterationItem(Flow body, ILVariable item)
    {
        if (item.StackType is StackType.ValueType or StackType.ManagedRef || !CanReuse(item) ||
            FlowSequence.Entry(body) is not Operations { Block.Statements: [
                { Variable: { IsSingleDefinition: true, DeclareAtStore: false, WrittenByCapture: false } slot,
                  Value: LdLoc { IsAddress: false } read }, ..] stores } ||
            read.Variable != item || slot.StackType != item.StackType ||
            slot.Kind is not (VariableKind.Local or VariableKind.StackSlot) ||
            slot.Kind == VariableKind.Local && (slot.Index == function.CapturedLocal || function.Method.Locals[slot.Index].IsByRef)) return;
        if (!SemanticHelper.ContainsAllReads(body, slot)) return;
        aliases.Add(slot, read);
        stores.RemoveAt(0);
    }

    /// <summary>分支内可能还有初始化写入。只有全部到达合流点的赋值都保留原值，才能一起消去类型检查。</summary>
    private (ILVariable, List<(int, StLoc)>)? JoinSource(Flow branch, ILInstruction value)
    {
        var key = TypeTestKey(value);
        var input = key == null ? value : value.Children[0];
        if (input is not LdLoc { IsAddress: false, Variable: var source } ||
            FlowSequence.ResultStores(branch, source) is not { } writes) return null;
        if (key != null && !writes.All(w => ReferenceFacts.PreservesTypeTest(w.Store.Value, key, function.Bindings)))
            return null;
        return (source, writes);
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
        if (stores is [.., { Variable: { } final }] && Initializing(final))
            redirected |= CopyPropagation.CoalesceInitializers(function, stores, final);
        int kept = 0;
        for (int i = 0; i < stores.Count; i++)
        {
            var store = stores[i];
            ReadChild(store, 0, scope);
            if (store is { Variable: { DeclareAtStore: true, IsSingleDefinition: true } target,
                    Value: LdLoc { IsAddress: false, Variable: var source } read } &&
                target.StackType is not (StackType.ValueType or StackType.ManagedRef) && target.StackType == source.StackType &&
                (read.AfterJoin || read.NonNull && Initializing(source) || CanReuse(source)))
            {
                aliases.Add(target, read);
                continue;
            }
            stores[kept++] = store;
        }
        stores.RemoveRange(kept, stores.Count - kept);
    }

    private bool CanReuse(ILVariable source) => source.Kind switch
    {
        VariableKind.Parameter => source is { StoreCount: 0, AddressCount: 0, WrittenByCapture: false } &&
            function.Method.Parameters[source.Index] is
                { IsByRef: false, IsValueType: false, Marshal.Kind: not Emit.ValueKind.Decimal },
        _ => source.DeclareAtStore && source.IsSingleDefinition || counters?.Contains(source) == true
    };

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is LdLoc load)
        {
            if (aliases.TryGetValue(load.Variable, out var source))
            {
                load.Variable = source.Variable;
                load.AfterJoin = source.AfterJoin;
                load.NonNull |= source.NonNull;
            }
            else if (AfterJoin(load.Variable)) load.AfterJoin = true;
        }
        if (instruction is ContainerValue region) Visit(region.Body, scope);
        for (int i = 0; i < instruction.Children.Length; i++) ReadChild(instruction, i, scope);
    }

    private void ReadChild(ILInstruction parent, int index, Scope scope)
    {
        var child = parent.Children[index];
        Read(child, scope);
        // 在接口或 object 局部中暂存后再转回原类，只去掉同一对象上的类型测试。
        // 保留原位置的求值。基类、兄弟类及可重绑定的槽不具备同一身份证明。
        if (TypeTestKey(child) is { } target &&
            ReferenceFacts.PreservesTypeTest(child.Children[0], target, function.Bindings))
        {
            parent.Children[index] = child.Children[0];
            function.Rewrites++;
        }
    }

    private static string? TypeTestKey(ILInstruction value) => value switch
    {
        Instruction { Operation: BoundCastClass cast } => cast.TargetTypeKey,
        Instruction { Operation: BoundIsInst check } => check.TargetTypeKey,
        _ => null
    };

    /// <summary>闭包帧消去后，重复读取同一只读词法绑定不再需要字段快照。</summary>
    /// <remarks>只有可替换的读点覆盖完整生存期时才移除定义。保留读点各自的非空事实，
    /// 不能把有值分支内的证明带回前面的 HasValue 测试。</remarks>
    internal sealed class Captures(StructuredMethodIr function) : LexicalFlowVisitor
    {
        private sealed record Alias(List<StLoc> Block, StLoc Store, BoundCapture Source)
        {
            internal List<(ILInstruction Parent, int Operand, LdLoc Load)> Reads { get; } = [];
        }

        private readonly Dictionary<ILVariable, Alias> bindings = [];

        internal bool Run()
        {
            Visit(function.Body, Root);
            bool changed = false;
            foreach (var (slot, alias) in bindings)
            {
                if (alias.Reads.Count != slot.LoadCount) continue;
                foreach (var (parent, index, load) in alias.Reads)
                    parent.Children[index] = new Instruction(alias.Source, slot.StackType, [], load.Origin)
                        { NonNullResult = load.NonNull };
                alias.Block.Remove(alias.Store);
                function.Rewrites++;
                changed = true;
            }
            return changed;
        }

        protected override void VisitStores(List<StLoc> stores, Scope scope)
        {
            foreach (var store in stores)
            {
                Read(store, scope);
                if (store is { Variable: { Kind: VariableKind.Local or VariableKind.StackSlot, IsSingleDefinition: true,
                    DeclareAtStore: true, IsIterationVariable: false, LambdaScoped: false, RepeatedFields: null,
                    StackType: not (StackType.ValueType or StackType.ManagedRef) } slot,
                    Value: Instruction { Operation: BoundCapture { Access: CaptureAccess.Load, ReadOnly: true } read } } &&
                    slot.StackType == read.StackType)
                    bindings.Add(slot, new(stores, store, read));
            }
        }

        protected override void Read(ILInstruction parent, Scope scope)
        {
            if (parent is ContainerValue or ExpressionFactoryValue) return;
            for (int i = 0; i < parent.Children.Length; i++)
            {
                var child = parent.Children[i];
                if (child is LdLoc { IsAddress: false, TestedType: null } load &&
                    bindings.TryGetValue(load.Variable, out var alias))
                    alias.Reads.Add((parent, i, load));
                else Read(child, scope);
            }
        }
    }
}
