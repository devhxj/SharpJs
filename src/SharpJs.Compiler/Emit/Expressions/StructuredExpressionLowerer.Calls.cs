using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class StructuredExpressionLowerer
    {
        private Expression TranslateDelegate(DelegateValue binding)
        {
            var target = Lower(binding.Children[0]);
            var method = binding.Method;
            // 稳定的局部读取可以在此处取方法。复杂接收者必须只求值一次，改从声明原型取同一固定槽。
            if (!imports.UsesWorkers && binding.FixedMethod is { } direct && KnownNonNull(binding.Children[0]))
            {
                var owner = target is Identifier or ThisExpression ? target :
                    Member(new Identifier(imports.TypeName(direct.DeclaringTypeKey)), "prototype");
                Expression[] args = [target, Member(owner, direct.MethodJsName), Literal(method.MethodKey), Literal(binding.Creation.TypeTag)];
                if (DelegateConversions(binding.Creation) is { } conversions) args = [.. args, conversions];
                return imports.RuntimeCall(RuntimeOp.DelegateBindInstance, args);
            }
            var closedReceiver = method.Arity == binding.Creation.InvokeArity + 1 ? method.Invocation.Receiver : null;
            Expression? checkTarget = null;
            if ((method.IsVirtual || closedReceiver != null) && !KnownNonNull(binding.Children[0]))
            {
                // ldvirtftn 在取址时解引用。ldftn 在构造封闭委托时才拒绝 null，两者异常类型不同。
                if (method.IsVirtual) target = imports.RuntimeCall(RuntimeOp.NullCheck, target);
                else checkTarget = ExprBoolean(true);
            }
            // 构造成功后封闭实例的接收者必定非空。开放实例和绑定静态首参的委托没有这一保证。
            var callback = InvocationAdapter(method.Invocation, method.Arity, binding.Creation.Boundary, closedReceiver);
            if (imports.WorkerModule is { } workers)
                callback = workers.RegisterEntry(imports, method.MethodKey, binding.Creation.TypeTag, callback);
            return CreateDelegate(binding.Creation, target, callback,
                Literal(method.MethodKey), Integer(method.Arity), checkTarget);
        }

        private Expression? DelegateConversions(BoundNewDelegate creation) =>
            imports.Frontend.DelegateConversions?.TryGetValue(creation.TypeTag, out var conversions) == true
                ? new ArrayExpression(NodeList.From<Expression?>(conversions.Select(tag => (Expression?)Literal(tag)).ToArray()))
                : null;

        private Expression CreateDelegate(BoundNewDelegate creation, Expression target, Expression callback, Expression key,
            Expression arity, Expression? checkTarget = null)
        {
            Expression[] args = [target, callback, key, Literal(creation.TypeTag), arity, Integer(creation.InvokeArity)];
            var types = DelegateConversions(creation);
            if (checkTarget != null) args = [.. args, types ?? Null(), checkTarget];
            else if (types != null) args = [.. args, types];
            return imports.RuntimeCall(RuntimeOp.DelegateCreate, args);
        }

        // ILSpy's NullableUnwrap marks the guarded receiver. NullableRewrap
        // bounds the access. ESTree represents both with an optional element
        // inside a ChainExpression. The member's invocation remains required.
        private ChainExpression TranslateOptionalAccess(Instruction instruction)
        {
            var receiver = Lower(instruction.Children[0]);
            MemberExpression GuardedMember(string name) =>
                new(receiver, new Identifier(name), computed: false, optional: true);

            switch (instruction.Operation)
            {
                case BoundLoadField field:
                    return new ChainExpression(GuardedMember(field.FieldJsName));
                case BoundCall { Target: IrInstanceCallTarget target }:
                    return new ChainExpression(Invoke(GuardedMember(target.MethodJsName), Arguments(instruction, 1)));
                case BoundInvokeDelegate:
                    // A delegate loaded from a field is a value. A bare
                    // obj.callback?.() would introduce an implicit JS this.
                    if (receiver is MemberExpression)
                        receiver = new SequenceExpression(NodeList.From<Expression>(Integer(0), receiver));
                    return new ChainExpression(new CallExpression(receiver, NodeList.From(Arguments(instruction, 1)), optional: true));
                default:
                    throw new InvalidOperationException($"Unexpected guarded access {instruction.Operation.GetType().Name}.");
            }
        }

        // 指针访问需要 DataView 的方法后缀，窗口分配需要真实的 TypedArray 构造器。
        // 两者都来自已验证的原语布局，运行时无需再按类型名反查。
        private Expression MemoryAccess(Instruction instruction, RuntimeOp operation, PrimitiveStorage storage)
        {
            var operands = Arguments(instruction, 0);
            if (operation is RuntimeOp.MemoryLocAllocSpan or RuntimeOp.MemorySpanFromPointer)
            {
                var view = Global(storage.TypedArray ?? storage.MemoryFormat + "Array");
                if (operation == RuntimeOp.MemoryLocAllocSpan)
                    return imports.RuntimeCall(operation, storage.RequiresByteConversion
                        ? [.. operands, view, Literal(storage.MemoryFormat)] : [.. operands, view]);
                return imports.RuntimeCall(operation,
                    [.. operands, Integer(storage.Width), Literal(storage.MemoryFormat), view]);
            }
            return imports.RuntimeCall(operation, [.. operands, Integer(storage.Width), Literal(storage.MemoryFormat)]);
        }

        // Like ILSpy CallBuilder, separate the target from the parameter list
        // before translating operands. Metadata has already resolved overloads.
        private Expression TranslateCall(Instruction instruction)
        {
            var children = instruction.Children;
            switch (instruction.Operation)
            {
                case BoundCall { DispatchSlot: { } slot } dispatch:
                    return DispatchWithFallback(dispatch, slot, instruction,
                        carrier => RenderCall(dispatch.Target, imports, carrier));
                case BoundRuntimeCall runtime:
                    return TranslateRuntimeCall(instruction, runtime);
                case BoundNewObj ctor:
                    var type = new Identifier(imports.TypeName(ctor.TypeKey));
                    var inputs = Arguments(instruction, 0);
                    return imports.UsesNativeConstructor(ctor.TypeKey, ctor.FactoryName)
                        ? new NewExpression(type, NodeList.From(inputs))
                        : Invoke(Member(type, ctor.FactoryName), inputs);
                case BoundInvokeDelegate invoke:
                    var callback = Lower(children[0]);
                    if (!KnownNonNull(children[0])) callback = imports.RuntimeCall(RuntimeOp.NullCheck, callback);
                    else if (callback is MemberExpression)
                        callback = new SequenceExpression(NodeList.From<Expression>(Integer(0), callback));
                    var delegateArguments = Arguments(instruction, 1);
                    WrapCallArguments(imports, delegateArguments, invoke.Boundary);
                    return Clone(UnwrapCallResult(imports, Invoke(callback, delegateArguments), invoke.Boundary), invoke.CloneReturn);
                case BoundCall { Target: IrInstanceCallTarget target } instance:
                    var receiver = TranslateTarget(target, children[0]);
                    var arguments = Arguments(instruction, 1);
                    // call 允许 null 进入方法体。只有非空且槽不可被重写，或实际构造类型恰为声明类时，
                    // 才能提前做 JS 成员查找。base 对虚方法的直接调用仍须指定声明原型。
                    bool direct = !target.IsConstructorCall && !target.ReceiverIsByRef && !target.NativeReceiver &&
                        (target.FixedImplementation && target.HasManagedOwner && KnownNonNull(children[0]) ||
                         ReferenceFacts.ConstructedType(children[0]) == target.DeclaringTypeKey);
                    var call = direct || target.UseMemberAccess || target.ConstrainedNeedsBox
                        ? Invoke(Member(receiver, target.MethodJsName), arguments)
                        : Invoke(PrototypeCall(imports.TypeName(target.DeclaringTypeKey), target.MethodJsName), [receiver, .. arguments]);
                    return Clone(call, instance.CloneReturn);
                case BoundCall { Target: IntegerTextTarget integer }:
                    return FormatHole(children[0], integer.Format, single: true);
                case BoundCall other:
                    var operands = Arguments(instruction, 0);
                    if (other.Target is IrHostCallTarget { RequiresNullCheck: true } && !KnownNonNull(children[0]))
                        operands[0] = imports.RuntimeCall(RuntimeOp.NullCheck, operands[0]);
                    return Clone(RenderCall(other.Target, imports, operands), other.CloneReturn);
                default:
                    throw new InvalidOperationException($"Unexpected call instruction {instruction.Operation.GetType().Name}.");
            }
        }

        /// <summary>原语载体按闭合返回类型补齐任务身份，用户虚槽保持自己的返回值。</summary>
        private Expression TranslateRuntimeCall(Instruction instruction, BoundRuntimeCall call)
        {
            var operation = call.Operation;
            if (RegistersMemory(operation)) writer.NeedsMemoryScope = true;
            Expression InvokeCarrier(Expression[] args)
            {
                var value = imports.RuntimeCall(operation, args);
                return call.TaskType is { } task ? imports.RuntimeCall(RuntimeOp.TagTask, value, Literal(task)) : value;
            }
            if (call.DispatchSlot is { } slot)
                return DispatchWithFallback(call, slot, instruction, InvokeCarrier);

            var children = instruction.Children;
            // 原语数组和字符串的元素引用自带步长。单值引用即使同样是 i4，也需要描述符
            // 才能把原位置映射到可按字节寻址的区域。两种 fixed 入口共用这项判断。
            if (operation == RuntimeOp.MemoryPinnedReference && call.Storage?.Format != null &&
                children is [Instruction { Operation: BoundArrayElemRef } or
                    Instruction { Operation: BoundRuntimeCall { Operation: RuntimeOp.MemoryGetPinnableReference },
                        Children: [{ ResultType: StackType.Object }] }])
                return imports.RuntimeCall(operation, Arguments(instruction, 0));
            if (call.Storage is { } layout)
                return imports.RuntimeCall(operation, [.. Arguments(instruction, 0), imports.StorageDescriptor(layout)]);
            if (call.ElementTag is { } tag)
            {
                if (operation == RuntimeOp.MemoryRvaPointer)
                    return imports.RuntimeCall(operation, Literal(tag), Integer(tag.Length));
                if (operation is RuntimeOp.MemoryLoad or RuntimeOp.MemoryStore or RuntimeOp.MemoryReference
                    or RuntimeOp.MemorySpanFromPointer or RuntimeOp.MemoryLocAllocSpan)
                    return MemoryAccess(instruction, operation, PrimitiveStorage.FromTag(tag));
            }
            switch (operation)
            {
                case RuntimeOp.MemoryCallIndirect:
                    // calli 的显式参数已包含可能为空的实例接收者，不能 bind 到条件接收者。
                    return Invoke(imports.RuntimeCall(operation, Lower(children[0])), Arguments(instruction, 1));
                case RuntimeOp.MemoryArglist:
                    return imports.RuntimeCall(operation, new Identifier("arguments"), Lower(children[0]));
                case RuntimeOp.NullableHasValue when children is [{ ResultType: not StackType.ManagedRef } value]:
                    return ReferenceTest(value, true);
                case RuntimeOp.NullableValue when children is [LdLoc { NonNull: true, Variable.StackType: StackType.Object } present]:
                    return Clone(Lower(present), call.CloneReturn);
                case RuntimeOp.NullableDefault when children is [{ ResultType: not StackType.ManagedRef } receiver, var fallback]
                    && NullableFacts.CanDefer(fallback):
                    // GetValueOrDefault 的实参总在调用前求值。只有不可观察的读取才可移入 ?? 的右侧。
                    return Clone(Coalesce(receiver, fallback), call.CloneReturn);
            }
            if (call.CallbackSlot is { } callbackSlot)
            {
                // Start/Await 注册时读取末尾的 ref TStateMachine。闭包只接收运行时解引用后的实例，
                // 避免恢复时再次求值原始 ref 表达式。
                var machine = new Identifier("$sm");
                var resume = new ArrowFunctionExpression(NodeList.From<Node>(machine),
                    Invoke(Member(machine, callbackSlot)), expression: true, async: false);
                var builderArgs = Arguments(instruction, 0, DirectStorage(children[^1]));
                return call.NotificationSlot is { } slotName
                    ? imports.RuntimeCall(operation, [.. builderArgs, resume, Literal(slotName)])
                    : imports.RuntimeCall(operation, [.. builderArgs, resume]);
            }
            return Clone(InvokeCarrier(Arguments(instruction, 0)), call.CloneReturn);
        }

        /// <summary>
        /// 接口或框架虚调用优先使用用户类型实现的桥，缺少桥时执行载体实现。
        /// 操作数在两个分支间重复出现，ILAst 翻译已将有副作用的表达式保存到局部变量。
        /// </summary>
        /// <remarks>
        /// 子项前 <see cref="BoundDispatchCall.SlotArity"/> 个（为 0 时是全部子项）是槽调用的原始操作数，
        /// 其余是经过载体边界编整的操作数。接收者在两处是同一个值，共用一次判空。
        /// </remarks>
        private Expression DispatchWithFallback(BoundDispatchCall call, string slot, ILInstruction instruction,
            Func<Expression[], Expression> carrier)
        {
            var children = instruction.Children;
            var split = call.SlotArity > 0 ? call.SlotArity : children.Length;
            var operands = new Expression[children.Length];
            for (var i = 0; i < children.Length; i++) operands[i] = Lower(children[i]);
            // 两个分支都在探测成功求值以后执行，复用已冻结的接收者即可。
            var receiver = KnownNonNull(children[0]) ? operands[0] : imports.RuntimeCall(RuntimeOp.NullCheck, operands[0]);
            var method = Member(operands[0], slot);
            var test = Binary(Operator.StrictEquality, Unary(Operator.TypeOf, Member(receiver, slot)), Literal("function"));
            var user = Invoke(method, operands[1..split]);
            var native = carrier(split < children.Length ? operands[split..] : operands);
            return Clone(Conditional(test, user, native), call.CloneReturn);
        }

        private Expression[] Arguments(Instruction instruction, int first, Expression? last = null)
        {
            var children = instruction.Children;
            var args = new Expression[children.Length - first];
            for (int i = first; i < children.Length; i++)
                args[i - first] = i == children.Length - 1 && last != null ? last : Lower(children[i]);
            if (instruction.Operation is BoundCall { SpreadLast: true })
                args[^1] = new SpreadElement(args[^1]);
            return args;
        }

        private Expression TranslateTarget(IrInstanceCallTarget target, ILInstruction operand)
        {
            // An immediate local address consumed as a struct receiver can
            // refer to storage directly. Escaping cells and other addresses
            // keep their get() operation at the call site.
            Expression receiver;
            if (target is { ReceiverIsByRef: true, ReceiverIsValueType: true } &&
                DirectStorage(operand) is { } storage)
                receiver = storage;
            else
            {
                receiver = Lower(operand);
                if (target.ReceiverIsByRef) receiver = Invoke(Member(receiver, "get"));
            }
            if (target.ConstrainedNeedsBox)
                return imports.RuntimeCall(RuntimeOp.Box, Literal(target.ConstrainedTypeTag!), receiver, ExprBoolean(true));
            if (target.RequiresNullCheck && !target.ReceiverIsValueType && !KnownNonNull(operand))
                return imports.RuntimeCall(RuntimeOp.NullCheck, receiver);
            return receiver;
        }
    }
}
