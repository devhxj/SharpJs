using SharpJs.Compiler.Metadata;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>将只供本方法直接 Invoke 或 calli 的委托和静态函数指针还原为已绑定的调用。</summary>
/// <remarks>读取次数还包括比较、多播、传参和捕获。只要有一次读取无法证明是直接调用，
/// 就保留整个委托及其身份。实例目标在创建点求值，不能挪到实参之后或在每次调用时重新读取。</remarks>
internal sealed class LocalDelegateCalls(StructuredMethodIr function) : LexicalFlowVisitor
{
    /// <summary>仅直接属于当前语句或 ret 的调用能在原位置展开含局部变量的正文。</summary>
    private readonly record struct Site(Instruction Call, Flow? Region);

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

    private sealed record Binding(Flow Region, StLoc Store, Target Target)
    {
        internal List<Site> Uses { get; } = [];
        internal bool InvocationOnly => Uses.Count > 0 && Uses.Count == Store.Variable!.LoadCount;
    }

    private readonly Dictionary<ILVariable, Binding> bindings = [];
    private readonly LambdaFrame? frame = LambdaFrame.Open(function);
    private List<(Site Use, Target? Direct)>? immediate;
    private Flow? current;
    private Dictionary<Flow, Operations>? expanded;
    private bool changed;
    internal bool NeedsInlining { get; private set; }

    internal bool Run()
    {
        Visit(function.Body, Root);
        // 所有使用点都直接调用的局部可以保留一个箭头函数。直到核实整个帧的读写前，
        // 不要改写委托构造，否则另一个逃逸委托和这个回调会读到不同的捕获值。
        foreach (var binding in bindings.Values)
            if (binding.InvocationOnly && binding.Target.CapturesFirst) Project(binding.Store, 0);
        if (frame?.Commit(function) == true)
        {
            NeedsInlining = changed = true;
            function.Rewrites++;
        }
        if (immediate != null)
            foreach (var (use, direct) in immediate)
            {
                if (use.Call.Children[0] is ExpressionFactoryValue callback) Inline(use, callback);
                else if (direct != null) Replace(use.Call, direct.Value);
            }
        foreach (var binding in bindings.Values)
            if (binding.InvocationOnly) Apply(binding);
        if (expanded != null) function.Body = Expand(function.Body!);
        return changed;

        Flow Expand(Flow flow) => expanded!.TryGetValue(flow, out var block) ? block : RewriteChildren(flow, Expand);
    }

    private void Apply(Binding binding)
    {
        if (binding.Store.Value is ExpressionFactoryValue callback)
        {
            // 纯读取的无参回调在每次调用处重新读同一个绑定，不把第一次的值冻结为快照。
            if (callback is { Parameters.Length: 0, Creation.Boundary: null,
                Body: Instruction { Operation: BoundCapture { Access: CaptureAccess.Load } read } })
            {
                foreach (var site in binding.Uses) site.Call.Rewrite(read, []);
                Remove(binding);
                function.Rewrites += binding.Uses.Count;
            }
            else if (binding.Uses is [var use] && Inline(use, callback)) Remove(binding);
            return;
        }
        // 未完成投影的实例缓存仍须在原位置创建委托。已验证的静态方法组没有接收者。
        if (binding.Target.CapturesFirst && binding.Store.Value is NullCoalescingStore) return;
        // 闭合委托在创建点保存首参。后续别名分析只在目标本身稳定时才会消掉该槽。
        if (binding.Target.CapturesFirst)
            binding.Store.Children[0] = binding.Store.Value.Children[0];
        else Remove(binding);
        foreach (var use in binding.Uses) Replace(use.Call, binding.Target);
    }

    private void Remove(Binding binding)
    {
        if (binding.Region is Operations operations) operations.Block.Statements.Remove(binding.Store);
        else
        {
            // ??= 的合流结果可能独占一个赋值区域。替换为空的自然后继，不能修改相邻分支。
            (expanded ??= new(ReferenceEqualityComparer.Instance)).Add(binding.Region,
                new(new([], new(new FallThrough(), [], binding.Store.Origin))));
        }
    }

    protected override void Visit(Flow? flow, Scope scope)
    {
        var previous = current;
        current = flow;
        base.Visit(flow, scope);
        current = previous;
    }

    protected override void Store(StLoc store, Scope scope)
    {
        Read(store.Value, scope);
        if (current is Operations or AssignValue && store.Variable is { DeclareAtStore: true, IsSingleDefinition: true } slot &&
            slot.StackType == store.Value.ResultType && ResolveTarget(store.Value) is { } target)
            bindings.Add(slot, new(current, store, target));
    }

    protected override void Read(ILInstruction instruction, Scope scope)
    {
        if (instruction is ExpressionFactoryValue or ContainerValue or OptionalAccess) return;
        foreach (var child in instruction.Children) Read(child, scope);
        if (instruction is Instruction operation) frame?.Observe(operation);
        if (instruction is Instruction { Operation: BoundCall { DispatchSlot: null, SpreadLast: false,
            Target: IrBoundCallTarget { Callbacks: { Length: > 0 } callbacks } } } consumer)
        {
            foreach (var (index, signature, invocationOnly) in callbacks)
                if (invocationOnly && signature == null) Project(consumer, index);
            return;
        }
        if (instruction is not Instruction { Operation: BoundInvokeDelegate or BoundRuntimeCall { Operation: RuntimeOp.MemoryCallIndirect },
            Children: [var receiver, ..] } use) return;
        if (receiver is LdLoc { IsAddress: false } load && bindings.TryGetValue(load.Variable, out var binding) &&
            binding.Target.Matches(use.Operation))
            binding.Uses.Add(new(use, current));
        else if (ResolveTarget(receiver) is { } target && target.Matches(use.Operation))
        {
            // 外层实参中的帧写入也必须先完成投影，之后才能决定是否可将实参代入正文。
            if (target.CapturesFirst && Project(use, 0)) (immediate ??= []).Add((new(use, current), receiver is NullCoalescingStore ? null : target));
            else if (!target.CapturesFirst || receiver is not NullCoalescingStore) Replace(use, target);
        }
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

    private bool Project(ILInstruction parent, int index)
    {
        if (function.Bindings == null) return false;
        var bodies = function.Bindings.Lambdas;
        var argument = parent.Children[index];
        if (frame != null && bodies.Callback(argument, frame) is { } captured)
        {
            frame.Replace(parent, index, captured);
            return true;
        }
        if (bodies.Callback(argument) is not { } body) return false;
        parent.Children[index] = body;
        if (body.Locals.Count != 0) function.Temporaries.AddRange(body.Locals);
        function.Rewrites++;
        NeedsInlining = changed = true;
        return true;
    }

    // 单例和帧缓存的接收者来自字段。此处只核对调用约定，投影前仍要证明整个缓存的身份。
    private Target? ResolveTarget(ILInstruction value)
    {
        if (value is not NullCoalescingStore { Children: [var cell, DelegateValue callback] }) return DirectTarget(value);
        if (callback.InstanceMethod != null)
            return new(callback.Method.ForwardedCall! with { Arity = callback.Method.Arity }, true);
        return cell is Instruction { Operation: BoundLoadStaticField field } &&
            function.Bindings?.MethodGroups.IsPrivateToSite(field) == true &&
            DirectTarget(callback) is { CapturesFirst: false } target ? target : null;
    }

    /// <summary>一次调用的表达式可以直接使用稳定的实参。其他实参仍由 JS 调用保存求值次序和次数。</summary>
    private bool Inline(Site site, ExpressionFactoryValue callback)
    {
        var use = site.Call;
        if (callback.Creation is not { Boundary: null } || callback.Body.ResultType != use.Operation.Representation) return false;
        foreach (var argument in use.Children.AsSpan(1))
            if (argument is not (Instruction { Operation: BoundLoadConst { Value: int or long or double } } or
                LdLoc { IsAddress: false, Variable: { AddressCount: 0, WrittenByCapture: false,
                    StackType: StackType.Int32 or StackType.Int64 or StackType.Float64 or StackType.Object } and
                    ({ Kind: VariableKind.Parameter, StoreCount: 0 } or { IsIterationVariable: true, StoreCount: 1 }) }))
                return false;
        if (callback.Body is Instruction expression)
        {
            callback.SubstituteInputs(Argument);
            use.Rewrite(expression.Operation, expression.Children);
        }
        else
        {
            // 不能把前缀移出短路右侧或越过同一表达式中的其他实参。嵌套调用保留箭头作用域。
            if (InvocationBlock(site) is not { } block) return false;
            var stores = block.Statements;
            int index = stores.FindIndex(s => s.Value == use);
            ILInstruction parent;
            if (index >= 0) parent = stores[index];
            else if (block.Exit is { End: MethodReturn, Children: [var value] } && value == use)
                (parent, index) = (block.Exit, stores.Count);
            else return false;

            parent.Children[0] = callback.SubstituteInputs(Argument, stores, index);
        }
        function.Rewrites++;
        return true;

        ILInstruction Argument(int index, SourcePosition? origin)
        {
            var argument = use.Children[index + 1];
            return argument is LdLoc read ? new LdLoc(read.Variable, read.Origin ?? origin) :
                new Instruction(((Instruction)argument).Operation, argument.ResultType, [], argument.Origin ?? origin);
        }
    }

    /// <summary>合流恢复可以让赋值或返回独占一个区域。仅当调用是整个右值时，
    /// 才把该区域换成带前缀的语句块。区域仍由原分支、循环或异常处理器持有。</summary>
    private ILBlock? InvocationBlock(Site site)
    {
        if (site.Region is Operations operations) return operations.Block;
        var call = site.Call;
        ILBlock? block = site.Region switch
        {
            ReturnValue result when result.Value == call =>
                new([], new(new MethodReturn(true), [call], call.Origin)),
            AssignValue assignment when assignment.Store.Value == call =>
                new([assignment.Store], new(new FallThrough(), [], call.Origin)),
            _ => null
        };
        if (block != null) (expanded ??= new(ReferenceEqualityComparer.Instance)).Add(site.Region!, new(block));
        return block;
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
        // 原委托调用为了先求值实参再判空而保存的快照，直接调用后可以重新核对。
        NeedsInlining = changed = true;
    }
}
