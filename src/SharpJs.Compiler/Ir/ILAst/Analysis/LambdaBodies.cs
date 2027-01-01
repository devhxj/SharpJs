using System.Reflection.Metadata;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Ir.ILAst;

/// <summary>在同一编译会话内记录已验证的简单回调。只有消费者保证只调用委托时才能代换。</summary>
/// <remarks>编译器生成名只用于配对。还要证明缓存类型的初始化没有外部效果，
/// 回调只读取实参和已经核对的词法捕获。每个使用点都获得独立的参数作用域和表达式树，
/// 对象构造及成员调用仍携带原绑定，由最终使用点登记依赖。</remarks>
internal sealed class LambdaBodies
{
    private sealed record Cache(string Key, string? Singleton, Dictionary<string, string> Slots);
    private sealed record Body(Cache Owner, string? Slot, (string Key, string Name)[] Parameters,
        IReadOnlyList<StLoc> Prefix, ILInstruction Value, string? AwaitedName, Instruction? InitialYield);
    private readonly Dictionary<(LoadedAssembly, TypeDefinitionHandle), Cache> caches = [];
    private readonly Dictionary<(LoadedAssembly, MethodDefinitionHandle), Body> bodies = [];
    private readonly Dictionary<string, HashSet<string>> frames = new(StringComparer.Ordinal);
    private readonly HashSet<string> singletons = new(StringComparer.Ordinal);
    private readonly HashSet<(string Owner, string Member)> projected = [];
    private readonly HashSet<(string Owner, string Member)> referenced = [];
    internal IEnumerable<string> InlinedOwners => projected.Select(entry => entry.Owner).Distinct(StringComparer.Ordinal);
    internal IEnumerable<(string Owner, string Member)> ReplacedMembers => projected.Where(entry => !referenced.Contains(entry));

    /// <summary>实例调用和取址可能经由任意接收者引用原方法，不能只在 ESTree 中查找类名。
    /// 从最终绑定记录这些引用，覆盖先发射保留调用、后代入同一方法的顺序。</summary>
    internal void ObserveUse(IrInstanceCallTarget target)
    {
        if (singletons.Contains(target.DeclaringTypeKey))
            referenced.Add((target.DeclaringTypeKey, target.MethodJsName));
    }

    /// <summary>调用方已排除非空构造器、静态存储及动态成员。使用点仍需验证字段来源和所有帧读取。</summary>
    internal void RegisterFrame(LoadedAssembly image, TypeDefinitionHandle type, string key,
        IEnumerable<(FieldDefinitionHandle Handle, string JsName)> fields)
    {
        if (!CompilerGeneratedName.IsGenerated(image, type, CompilerGeneratedTypeKind.ClosureFrame)) return;
        var slots = new Dictionary<string, string>(StringComparer.Ordinal);
        var captured = new HashSet<string>(StringComparer.Ordinal);
        var reader = image.Metadata;
        foreach (var (handle, name) in fields)
        {
            if (CompilerGeneratedName.TryDecodeField(reader.GetString(reader.GetFieldDefinition(handle).Name), out var field)
                && field.Kind == CompilerGeneratedFieldKind.Callback)
            {
                if (!slots.TryAdd(field.Name, name)) return;
            }
            else captured.Add(name);
        }
        frames[key] = captured;
        caches[(image, type)] = new(key, null, slots);
    }

    internal IReadOnlySet<string>? Fields(string key) => frames.GetValueOrDefault(key);

    /// <summary>调用方已证明静态块只写本类初值，构造器为空且无实例字段、基类或动态注册。</summary>
    internal void RegisterCache(LoadedAssembly image, TypeDefinitionHandle type, string key, IrMethod initializer,
        IEnumerable<(FieldDefinitionHandle Handle, string JsName)> fields)
    {
        var reader = image.Metadata;
        if (!CompilerGeneratedName.IsGenerated(image, type, CompilerGeneratedTypeKind.LambdaCache) ||
            VerifiedMethodSemantics.Read(initializer).Blocks is not [{ Operations: [BoundNewObj, BoundStoreStaticField store] }])
            return;

        string? singleton = null;
        var slots = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (handle, name) in fields)
        {
            var field = reader.GetFieldDefinition(handle);
            if (!CompilerGeneratedName.TryDecodeField(reader.GetString(field.Name), out var source)) return;
            if (source.Kind == CompilerGeneratedFieldKind.Callback && slots.TryAdd(source.Name, name)) continue;
            if (source.Kind != CompilerGeneratedFieldKind.Singleton || singleton != null ||
                (field.Attributes & System.Reflection.FieldAttributes.InitOnly) == 0) return;
            singleton = name;
        }
        if (singleton != store.JsName || slots.Count == 0) return;
        singletons.Add(key);
        caches[(image, type)] = new(key, singleton, slots);
    }

    internal void Observe(IrMethod method, StructuredMethodIr tree)
    {
        if (caches.Count == 0 || method.Assembly is not { } image || !method.IsInstance ||
            !method.Instantiation.IsEmpty || method.IsConstructor || method.GenericParameterCount != 0) return;
        var definition = image.Metadata.GetMethodDefinition(method.MethodHandle);
        if (!caches.TryGetValue((image, definition.GetDeclaringType()), out var owner) ||
            !CompilerGeneratedName.TryDecodeMethod(image.Metadata.GetString(definition.Name), out var generated) ||
            tree.Body == null || tree.Suspension != null && !tree.ManagedAsync || method.Parameters.Any(p => p.IsByRef)) return;
        // 实例局部函数可作为闭合方法组，与 lambda 一样通过帧取得捕获值。
        // 静态单例上的缓存槽仍须按生成的 lambda 身份匹配。
        if (generated.Kind != CompilerGeneratedMethodKind.Lambda &&
            (generated.Kind != CompilerGeneratedMethodKind.LocalFunction || owner.Singleton != null)) return;
        var slot = owner.Slots.GetValueOrDefault(generated.Name);
        if (slot == null && owner.Singleton != null) return;
        IReadOnlyList<StLoc> prefix = [];
        var expression = FlowSequence.Returned(tree.Body);
        // 条件或合流已还原成单个返回表达式时，原测试块仍可保留求值前缀。
        // 分支条件本身已移入该表达式，不能再执行块的原始出口。
        if (expression == null && tree.Body is MethodStructurer.Sequence(
            MethodStructurer.Operations { Block: { Statements: var before, Exit.End: not MethodReturn } }, var tail)
            && FlowSequence.Returned(tail) is { } returned)
            (prefix, expression) = (before, returned);
        if (expression == null && tree.Body is MethodStructurer.Operations
            { Block: { Statements: var stores, Exit: { End: MethodReturn } exit } })
        {
            if (exit.Children is [var result]) (prefix, expression) = (stores, result);
            // Action 的最后一次写入就是调用效果。不能把写入的值作为回调的返回值暴露出去。
            else if (method.ReturnMarshal.Kind == ValueKind.Void &&
                stores is [.., { Variable: null, Value: Instruction { Operation: BoundStoreField } write }])
                (prefix, expression) = (stores.GetRange(0, stores.Count - 1), write);
        }
        if (expression == null) return;
        var parameters = method.Parameters.Skip(1).Select(p => (Key: p.Name, Name: p.Name)).ToArray();
        // 异步方法只有在等待器的三个读点也被证明后才能拿走。普通回调可能保存 Task，
        // 即使它只调用一次，也不能据此省掉完成状态、异常和任务身份。
        string? awaitedName = tree.ManagedAsync
            ? generated.Kind == CompilerGeneratedMethodKind.LocalFunction ? JsIdentifier.Escape(generated.Name) : "callback"
            : null;
        bodies[(image, method.MethodHandle)] = new(owner, slot, parameters, prefix, expression, awaitedName, tree.InitialYield);
    }

    internal ExpressionFactoryValue? Callback(ILInstruction value, LambdaFrame? frame = null)
    {
        var candidate = value is NullCoalescingStore ? value.Children[1] : value;
        if (candidate is not DelegateValue { Creation: var creation, Method: { ForwardedCall.Target:
                IrInstanceCallTarget { IsVirtual: false, IsConstructorCall: false } target } method,
                Children: [var instance] } ||
            !bodies.TryGetValue((target.Assembly, target.Handle), out var body) || body.AwaitedName != null ||
            target.DeclaringTypeKey != body.Owner.Key || method.Arity != creation.InvokeArity + 1 ||
            body.Parameters.Length != creation.InvokeArity ||
            creation.Boundary is { } boundary && (boundary.Result.Kind != ValueKind.Boolean ||
                boundary.Parameters.Any(p => p.NeedsInbound))) return null;

        if (frame == null)
        {
            if (value is not NullCoalescingStore { Children: [Instruction { Operation: BoundLoadStaticField slot }, _] } ||
                instance is not Instruction { Operation: BoundLoadStaticField receiver } ||
                receiver.InternalTypeKey != body.Owner.Key || slot.InternalTypeKey != body.Owner.Key ||
                receiver.JsName != body.Owner.Singleton || slot.JsName != body.Slot) return null;
        }
        else
        {
            if (frame.Key != body.Owner.Key || !frame.IsReceiver(instance)) return null;
            if (value != candidate && (value.Children[0] is not Instruction { Operation: BoundLoadField field,
                    Children: [var owner] } || !frame.IsReceiver(owner) || field.FieldJsName != body.Slot)) return null;
        }

        var callback = Project(body, frame, creation, value.Origin);
        if (callback != null && frame == null)
        {
            projected.Add((body.Owner.Key, body.Slot!));
            projected.Add((body.Owner.Key, target.MethodJsName));
        }
        return callback;
    }

    /// <summary>只传递数字结果，排除 Promise 对 thenable 的自动采纳、值复制和边界编组。
    /// 调用方还要证明闭包没有逃逸，且每个调用都在原位等待。</summary>
    internal ExpressionFactoryValue? Awaited(IrInstanceCallTarget target, LambdaFrame frame, SourcePosition? origin)
    {
        if (!bodies.TryGetValue((target.Assembly, target.Handle), out var body) || body.AwaitedName == null ||
            target.DeclaringTypeKey != frame.Key || body.Owner.Key != frame.Key ||
            body.Value.ResultType is not (StackType.Int32 or StackType.Int64 or StackType.Float64)) return null;
        return Project(body, frame, null, origin);
    }

    private static ExpressionFactoryValue? Project(Body body, LambdaFrame? frame, BoundNewDelegate? creation, SourcePosition? origin)
    {
        // x++ 的旧值必须在写回之前保存。快照仅在本次回调调用期间有效，按原定义次序
        // 建立新槽，不把内部局部索引带到外层，也不在创建委托时求值。
        var locals = body.Prefix.Count == 0 ? null : new Dictionary<ILVariable, ILVariable>();
        // 承接入口已证明的挂起。外层 await 仍要独立恢复一次，不能直接计算最终结果。
        List<StLoc>? prefix = body.InitialYield is { } pause
            ? [new(null, new NativeAwait(Instruction.Int32(0, pause), null, pause.Origin), pause.Origin)] : null;
        foreach (var store in body.Prefix)
        {
            if (Copy(store.Value, body.Parameters, frame, locals) is not { } initial) return null;
            ILVariable? local = null;
            if (store.Variable is { } slot)
            {
                if (!slot.IsSingleDefinition || !slot.DeclareAtStore || slot.Kind == VariableKind.Parameter ||
                    slot.StackType is not (StackType.Int32 or StackType.Int64 or StackType.Float64) ||
                    slot.StackType != initial.ResultType) return null;
                local = new(VariableKind.StackSlot, slot.StackType)
                {
                    LambdaScoped = true, DeclareAtStore = true, LoadCount = slot.LoadCount,
                    // 回调原有的局部不能借用调用方的局部索引。提升为临时槽后仍须在每次调用
                    // 内按序求值。原本就是栈槽的值只继承已有依据，不能掩盖未消解的槽。
                    SnapshotReason = slot.SnapshotReason ?? (slot.Kind == VariableKind.Local ? "callback evaluation order" : null)
                };
                locals!.Add(slot, local);
            }
            else if (initial is not Instruction { Operation: BoundCapture { Access: CaptureAccess.Store } }) return null;
            (prefix ??= []).Add(new(local, initial, store.Origin));
        }
        var copy = Copy(body.Value, body.Parameters, frame, locals);
        if (copy == null) return null;
        // 还原帧后，写入不再需要先固定字段接收者。只在下一条指令内交付唯一读点，
        // 多次读取的旧值和穿过捕获写入的快照都要继续独占局部变量。
        if (prefix != null)
        {
            for (int i = prefix.Count - 1; i >= 0; i--)
                if (prefix[i] is { Variable: { LoadCount: 1 } local, Value: var initial } &&
                    ILInlining.TryInline(i + 1 < prefix.Count ? prefix[i + 1] : copy, local, initial))
                    prefix.RemoveAt(i);
            if (prefix.Count != 0) copy = new OrderedValue(prefix, copy);
        }
        var callback = new ExpressionFactoryValue(creation, body.Parameters, copy, origin)
            { Kind = LambdaKind.Callback, LocalName = body.AwaitedName, IsAsync = body.InitialYield != null };
        if (prefix != null)
            foreach (var store in prefix)
                if (store.Variable != null) callback.Locals.Add(store.Variable);
        return callback;
    }

    // 形参位置仅属于当前回调。构造器由类型键和工厂共同定位，实例调用的接收者必须是
    // 可独立代入的引用。保留判空、虚调用和实参求值顺序，不能把隐式 this 或地址移到外层。
    private static ILInstruction? Copy(ILInstruction node, (string Key, string Name)[] parameters,
        LambdaFrame? frame, Dictionary<ILVariable, ILVariable>? locals)
    {
        if (node is LdLoc { IsAddress: false } read && locals?.TryGetValue(read.Variable, out var local) == true)
            return new LdLoc(local, node.Origin);
        if (frame != null && node is Instruction { Children: [LdLoc { IsAddress: false,
                Variable: { Kind: VariableKind.Parameter, Index: 0, StoreCount: 0, AddressCount: 0 } }, ..] } member)
        {
            if (member.Operation is BoundLoadField { ReceiverIsByRef: false, NeedsClone: false } field)
                return frame.Capture(field, node.Origin);
            if (member.Operation is BoundStoreField write && Copy(node.Children[1], parameters, frame, locals) is { } value &&
                frame.Write(write) is { } capture)
                return new Instruction(capture, node.ResultType, [value], node.Origin);
        }
        if (node is LdLoc { IsAddress: false, Variable: { Kind: VariableKind.Parameter, StoreCount: 0,
                AddressCount: 0, Index: > 0 } parameter })
            return new CapturedValue(parameters[parameter.Index - 1].Key, node.Origin, parameter.StackType)
                { CallbackIndex = parameter.Index - 1 };

        var children = new ILInstruction[node.Children.Length];
        for (int i = 0; i < children.Length; i++)
        {
            if (Copy(node.Children[i], parameters, frame, locals) is not { } child) return null;
            children[i] = child;
        }
        return node switch
        {
            Instruction { Operation: BoundLoadConst { Value: not IrBuilder.EnumDescriptor } or BoundUnary or BoundBinary or
                BoundConv or BoundNewObj { IsValueType: false } or
                BoundLoadField { ReceiverIsByRef: false, ReceiverIsValueType: false, NeedsClone: false } or
                BoundCall { DispatchSlot: null, SpreadLast: false, CloneReturn: false, Target:
                    IrBoundCallTarget { Binding.SelfHosted.IsBuiltIn: true, Web: null, Callbacks.Length: 0 } or
                    IrInstanceCallTarget { HasManagedOwner: true, UseMemberAccess: true, ReceiverIsByRef: false,
                        ReceiverIsValueType: false, ConstrainedNeedsBox: false, IsConstructorCall: false } } } op =>
                new Instruction(op.Operation, op.ResultType, children, op.Origin),
            Transfer { End: Comparison or Predicate } test => new Transfer(test.End, children, test.Origin),
            ComparisonValue => new ComparisonValue((Transfer)children[0]),
            LogicalTest logic => new LogicalTest((Transfer)children[0], (Transfer)children[1], logic.And, logic.RightPositive),
            ShortCircuitValue logical => new ShortCircuitValue((Transfer)children[0], logical.Positive, logical.And, children[1]),
            NullCoalescingValue => new NullCoalescingValue(children[0], children[1], node.Origin),
            ConditionalValue => new ConditionalValue((Transfer)children[0], children[1], children[2]),
            _ => null
        };
    }
}
