namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>将只供本方法直接 Invoke 或 calli 的委托和静态函数指针还原为已绑定的调用。</summary>
/// <remarks>读取次数还包括比较、多播、传参和捕获。只要有一次读取无法证明是直接调用，
/// 就保留整个委托及其身份。实例目标在创建点求值，不能挪到实参之后或在每次调用时重新读取。</remarks>
internal sealed class LocalDelegateCalls(StructuredMethodIr function) : LexicalFlowVisitor
{
    private readonly record struct Target(BoundCall Call, bool CapturesFirst, StaticPointerSignature? Pointer = null)
    {
        internal bool Matches(BoundOperation operation) => operation switch
        {
            BoundInvokeDelegate { Boundary: null, CloneReturn: false } invoke when Pointer == null =>
                invoke.ResultType == Call.ResultType &&
                invoke.Arity + (CapturesFirst ? 1 : 0) == Call.Arity,
            BoundRuntimeCall { Operation: RuntimeOp.MemoryCallIndirect, PointerSignature: { } signature,
                CloneReturn: false, DispatchSlot: null } invoke =>
                signature == Pointer && invoke.ResultType == Call.ResultType && invoke.Arity == Call.Arity + 1,
            _ => false
        };
    }

    private sealed record Binding(List<StLoc> Block, StLoc Store, Target Target)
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
            // 闭合委托在创建点保存首参。后续别名分析只在目标本身稳定时才会消掉该槽。
            if (binding.Target.CapturesFirst)
                binding.Store.Children[0] = binding.Store.Value.Children[0];
            else binding.Block.Remove(binding.Store);
            foreach (var use in binding.Uses) Replace(use, binding.Target);
        }
        return changed;
    }

    protected override void VisitStores(List<StLoc> stores, Scope scope)
    {
        foreach (var store in stores)
        {
            Read(store.Value, scope);
            if (store.Variable is { DeclareAtStore: true, IsSingleDefinition: true } slot &&
                slot.StackType == store.Value.ResultType && DirectTarget(store.Value) is { } target)
                bindings.Add(slot, new(stores, store, target));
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
        if (instruction is not Instruction { Operation: BoundInvokeDelegate or BoundRuntimeCall { Operation: RuntimeOp.MemoryCallIndirect },
            Children: [var receiver, ..] } use) return;
        if (receiver is LdLoc { IsAddress: false } load && bindings.TryGetValue(load.Variable, out var binding) &&
            binding.Target.Matches(use.Operation))
            binding.Uses.Add(use);
        else if (DirectTarget(receiver) is { } target && target.Matches(use.Operation))
            Replace(use, target);
        else if (receiver is ConditionalValue && use.Operation is BoundRuntimeCall invoke &&
            SelectCallback(receiver, invoke) is { } callback)
        {
            // 只替换选择表达式的叶子，不能把选择条件移到实参之后或向两臂复制实参。
            use.Children[0] = callback;
            use.Rewrite(new BoundInvokeDelegate(invoke.ResultType, invoke.Arity - 1, false));
            function.Rewrites++;
            changed = true;
        }
    }

    /// <summary>仅供当前调用消费的非空指针选择可以直接选择函数。任一分支未知时保留整个指针协议。</summary>
    private static ILInstruction? SelectCallback(ILInstruction value, BoundRuntimeCall invoke)
    {
        if (value is ConditionalValue choice)
            return SelectCallback(choice.WhenTrue, invoke) is { } yes && SelectCallback(choice.WhenFalse, invoke) is { } no
                ? new ConditionalValue(choice.Test, yes, no) : null;
        if (value is not Instruction { Operation: BoundLoadFunction method } ||
            DirectTarget(value) is not { } target || !target.Matches(invoke)) return null;
        return new Instruction(new BoundLoadCallback(method.Invocation), StackType.Object, [], value.Origin);
    }

    private static Target? DirectTarget(ILInstruction value)
    {
        var method = value switch
        {
            DelegateValue { Creation.Boundary: null } del => del.Method,
            Instruction { Operation: BoundLoadFunction { PointerSignature: not null, Invocation.Receiver: null } pointer,
                Children: [] } => pointer,
            _ => null
        };
        if (method?.ForwardedCall is not { } call) return null;
        // 绑定的适配器可能用 ...args 透传。恢复 CIL 形参个数，实参仍在 calli 的原位置、按原顺序求值。
        call = call with { Arity = method.Arity, SpreadLast = false };
        if (value is not DelegateValue capture)
            return call.Target is IrModuleCallTarget or IrInternalStaticCallTarget ? new(call, false, method.PointerSignature) : null;
        var receiver = capture.Children[0];
        // 绑定的静态首参（例如扩展方法的 this）可以为 null。实例方法还要保证构造时的判空不可观察。
        int captured = method.Arity - capture.Creation.InvokeArity;
        return call.Target switch
        {
            IrInstanceCallTarget when capture.InstanceMethod != null && ReferenceFacts.NonNull(receiver) => new(call, true),
            IrModuleCallTarget or IrInternalStaticCallTarget when method.Invocation.Receiver == null && captured == 1 &&
                receiver.ResultType == StackType.Object => new(call, true),
            IrModuleCallTarget or IrInternalStaticCallTarget when method.Invocation.Receiver == null && captured == 0 &&
                receiver is Instruction { Operation: BoundLoadConst { Value: null } } => new(call, false),
            _ => null
        };
    }

    private void Replace(Instruction use, Target target)
    {
        if (target.CapturesFirst)
        {
            // 非空证明属于原委托。首参可能是 null，不能沿用原读点的类型或判空事实。
            use.Children[0] = use.Children[0] is LdLoc load ? new LdLoc(load.Variable, load.Origin) : use.Children[0].Children[0];
            use.Rewrite(target.Call);
        }
        else use.Rewrite(target.Call, use.Children[1..]);
        function.Rewrites++;
        changed = true;
    }
}
