namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>将只供本方法直接 Invoke 的委托还原为绑定阶段已经解析的调用。</summary>
/// <remarks>读取次数还包括比较、多播、传参和捕获。只要有一次读取无法证明是直接调用，
/// 就保留整个委托及其身份。实例目标在创建点求值，不能挪到实参之后或在每次调用时重新读取。</remarks>
internal sealed class LocalDelegateCalls(StructuredMethodIr function) : LexicalFlowVisitor
{
    private sealed record Binding(List<StLoc> Block, StLoc Store, BoundCall Call)
    {
        internal List<Instruction> Uses { get; } = [];
    }

    private readonly Dictionary<ILVariable, Binding> bindings = [];
    private readonly LambdaFrame? frame = LambdaFrame.Open(function);
    private bool changed;
    internal bool ProjectedFrame { get; private set; }

    internal bool Run()
    {
        Visit(function.Body, Root);
        if (frame?.Commit() == true)
        {
            ProjectedFrame = changed = true;
            function.Rewrites++;
        }
        foreach (var (variable, binding) in bindings)
        {
            if (binding.Uses.Count == 0 || binding.Uses.Count != variable.LoadCount) continue;
            // 实例捕获仍占用原来的引用槽。后续别名分析只在目标本身稳定时才会消掉该槽。
            if (binding.Call.Target is IrInstanceCallTarget)
                binding.Store.Children[0] = binding.Store.Value.Children[0];
            else binding.Block.Remove(binding.Store);
            foreach (var use in binding.Uses) Replace(use, binding.Call, use.Children[0]);
        }
        return changed;
    }

    protected override void VisitStores(List<StLoc> stores, Scope scope)
    {
        foreach (var store in stores)
        {
            Read(store.Value, scope);
            if (store is { Variable: { StackType: StackType.Object, DeclareAtStore: true, IsSingleDefinition: true } slot,
                    Value: DelegateValue value } && Target(value) is { } call)
                bindings.Add(slot, new(stores, store, call));
        }
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is ExpressionFactoryValue or ContainerValue or OptionalAccess) return;
        foreach (var child in instruction.Children) Read(child, scope);
        if (instruction is Instruction operation) frame?.Observe(operation);
        if (instruction is Instruction { Operation: BoundCall { DispatchSlot: null, SpreadLast: false,
            Target: IrBoundCallTarget { Callbacks: { Length: > 0 } callbacks } } } consumer && function.Bindings is { } facts)
        {
            foreach (var (index, signature, invocationOnly) in callbacks)
            {
                if (!invocationOnly || signature != null) continue;
                var argument = consumer.Children[index];
                if (frame != null && facts.Lambdas.Callback(argument, frame) is { } captured)
                {
                    frame.Replace(consumer, index, captured);
                    continue;
                }
                if (facts.Lambdas.Callback(argument) is not { } body) continue;
                instruction.Children[index] = body;
                function.Rewrites++;
                changed = true;
            }
            return;
        }
        if (instruction is not Instruction { Operation: BoundInvokeDelegate { Boundary: null, CloneReturn: false } invoke,
            Children: [var receiver, ..] } use) return;
        if (receiver is LdLoc { IsAddress: false } load && bindings.TryGetValue(load.Variable, out var binding) &&
            Matches(invoke, binding.Call))
            binding.Uses.Add(use);
        else if (receiver is DelegateValue value && Target(value) is { } call && Matches(invoke, call))
            Replace(use, call, value.Children[0]);
    }

    private static bool Matches(BoundInvokeDelegate invoke, BoundCall call) =>
        invoke.ResultType == call.ResultType && invoke.Arity + (call.Target is IrInstanceCallTarget ? 1 : 0) == call.Arity;

    private static BoundCall? Target(DelegateValue value)
    {
        if (value is not { Creation.Boundary: null, Method: { IsVirtual: false, Invocation: { ForwardsInputs: true,
            Result: Instruction { Operation: BoundCall { CloneReturn: false, DispatchSlot: null, Target.Web: null } call } } } })
            return null;
        // 不合并绑定静态首参、开放实例、需装箱或需要边界转换的委托。
        var receiver = value.Children[0];
        int arity = value.Creation.InvokeArity;
        switch (call.Target)
        {
            case IrInstanceCallTarget { ReceiverIsValueType: false, ReceiverIsByRef: false, IsConstructorCall: false,
                ConstrainedNeedsBox: false, NativeReceiver: false } when ReferenceFacts.NonNull(receiver):
                arity++;
                break;
            case IrModuleCallTarget or IrInternalStaticCallTarget
                when receiver is Instruction { Operation: BoundLoadConst { Value: null } }:
                break;
            default: return null;
        }
        return value.Method.Arity == arity ? call with { Arity = arity, SpreadLast = false } : null;
    }

    private void Replace(Instruction use, BoundCall call, ILInstruction receiver)
    {
        if (call.Target is IrInstanceCallTarget)
        {
            use.Children[0] = receiver;
            use.Rewrite(call);
        }
        else use.Rewrite(call, use.Children[1..]);
        function.Rewrites++;
        changed = true;
    }
}
