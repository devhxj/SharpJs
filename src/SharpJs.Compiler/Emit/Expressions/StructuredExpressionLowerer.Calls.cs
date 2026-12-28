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
            if (method.IsVirtual && !KnownNonNull(binding.Children[0])) target = imports.RuntimeCall(RuntimeOp.NullCheck, target);
            return CreateDelegate(binding.Creation, target, InvocationAdapter(method), Literal(method.MethodKey), Integer(method.Arity));
        }

        private Expression CreateDelegate(BoundNewDelegate creation, Expression target, Expression callback, Expression key, Expression arity)
        {
            Expression[] args = [target, callback, key, Literal(creation.TypeTag), arity, Integer(creation.InvokeArity)];
            if (imports.Frontend.DelegateConversions?.TryGetValue(creation.TypeTag, out var conversions) == true)
                args = [.. args, new ArrayExpression(NodeList.From<Expression?>(conversions.Select(tag => (Expression?)Literal(tag)).ToArray()))];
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

        // Like ILSpy CallBuilder, separate the target from the parameter list
        // before translating operands. Metadata has already resolved overloads.
        private Expression TranslateCall(Instruction instruction)
        {
            if (instruction.Operation is BoundRuntimeCall memory && RegistersMemory(memory.Operation))
                writer.NeedsMemoryScope = true;
            var children = instruction.Children;
            switch (instruction.Operation)
            {
                case BoundCall { DispatchSlot: { } slot } dispatch:
                    return DispatchWithFallback(dispatch, slot, instruction,
                        carrier => RenderCall(dispatch with { DispatchSlot = null, SlotArity = 0 }, imports, carrier));
                case BoundRuntimeCall { DispatchSlot: { } slot, TaskType: null } dispatch:
                    return DispatchWithFallback(dispatch, slot, instruction, carrier => imports.RuntimeCall(dispatch.Operation, carrier));
                case BoundNewObj ctor:
                    return Invoke(Member(new Identifier(ctor.TypeJsName), ctor.FactoryName), Arguments(instruction, 0));
                case BoundInvokeDelegate invoke:
                    var callback = Lower(children[0]);
                    if (!KnownNonNull(children[0])) callback = imports.RuntimeCall(RuntimeOp.NullCheck, callback);
                    else if (callback is MemberExpression)
                        callback = new SequenceExpression(NodeList.From<Expression>(Integer(0), callback));
                    return Clone(Invoke(callback, Arguments(instruction, 1)), invoke.CloneReturn);
                case BoundRuntimeCall { Operation: RuntimeOp.MemoryRvaPointer, ElementTag: { } bytes }:
                    return imports.RuntimeCall(RuntimeOp.MemoryRvaPointer, Literal(bytes), Integer(bytes.Length));
                case BoundRuntimeCall { Operation: RuntimeOp.MemoryLoad or RuntimeOp.MemoryStore, ElementTag: { } tag } access:
                    var size = MemoryLayout.ElementSize(tag);
                    return imports.RuntimeCall(access.Operation, [.. Arguments(instruction, 0), Integer(size), Literal(tag)]);
                case BoundRuntimeCall { Operation: RuntimeOp.MemoryCallIndirect }:
                    // calli 的显式参数已包含可能为空的实例接收者。按 CIL 原序列传递，
                    // 避免 bind 根据接收者是否为 null 决定是否吞掉第一个参数。
                    return Invoke(imports.RuntimeCall(RuntimeOp.MemoryCallIndirect, Lower(children[0])), Arguments(instruction, 1));
                case BoundRuntimeCall { Operation: RuntimeOp.MemoryArglist }:
                    return imports.RuntimeCall(RuntimeOp.MemoryArglist, new Identifier("arguments"), Lower(children[0]));
                case BoundRuntimeCall { Operation: RuntimeOp.NullableHasValue } when
                    children is [Instruction { Operation: BoundMakeRef reference }]:
                    return Binary(Operator.Inequality, ResolveReference(reference.Target), Null());
                case BoundRuntimeCall { Operation: RuntimeOp.NullableValue } required when
                    children is [Instruction { Operation: BoundMakeRef { Marshal.TextEnum: null } address }]:
                    return Clone(imports.RuntimeCall(required.Operation, ResolveReference(address.Target)), required.CloneReturn);
                case BoundRuntimeCall { Operation: RuntimeOp.NullableDefault, CloneReturn: false } when
                    children is [Instruction { Operation: BoundMakeRef { Marshal.TextEnum: null } cell }, Instruction { Operation: BoundLoadConst }]:
                    // Only compiler-created primitive defaults may become lazy.
                    return Logical(Operator.NullishCoalescing, ResolveReference(cell.Target), Lower(children[1]));
                case BoundRuntimeCall { Operation: RuntimeOp.RectangularArray } shape:
                    return imports.RuntimeCall(shape.Operation, Literal(shape.ElementTag!),
                        new ArrayExpression(NodeList.From<Expression?>(Arguments(instruction, 0))),
                        PrimitiveStorage.FromTag(shape.ElementTag!).TypedArray is { } arrayCtor ? new Identifier(arrayCtor) : Null(),
                        shape.StructFactory is { } factory
                            ? new ArrowFunctionExpression(NodeList.Empty<Node>(), NewExpressionOf(factory), true, false) : Null());
                case BoundRuntimeCall { Operation: RuntimeOp.RectangularSet or RuntimeOp.RectangularAddress or RuntimeOp.RectangularGet } rect:
                    var indices = Arguments(instruction, 1);
                    return rect.Operation == RuntimeOp.RectangularSet
                        ? imports.RuntimeCall(rect.Operation, Lower(children[0]), new ArrayExpression(NodeList.From<Expression?>(indices[..^1])), indices[^1])
                        : imports.RuntimeCall(rect.Operation, Lower(children[0]), new ArrayExpression(NodeList.From<Expression?>(indices)));
                case BoundRuntimeCall { CallbackSlot: { } callbackSlot } builder:
                    // 回调只接收 Runtime 解引用后的实例。闭包若捕获原始 ref 表达式，会在恢复时重复求值。
                    var machine = new Identifier("$sm");
                    var resume = new ArrowFunctionExpression(NodeList.From<Node>(machine),
                        Invoke(Member(machine, callbackSlot)), expression: true, async: false);
                    return imports.RuntimeCall(builder.Operation, [.. Arguments(instruction, 0), resume]);
                case BoundRuntimeCall { TaskType: { } taskType } task:
                    return imports.RuntimeCall(RuntimeOp.TagTask,
                        imports.RuntimeCall(task.Operation, Arguments(instruction, 0)), Literal(taskType));
                case BoundRuntimeCall runtime:
                    return Clone(imports.RuntimeCall(runtime.Operation, Arguments(instruction, 0)), runtime.CloneReturn);
                case BoundCall { Target: IrInstanceCallTarget target } instance:
                    var receiver = TranslateTarget(target, children[0]);
                    var arguments = Arguments(instruction, 1);
                    // An exact, fresh reference cannot be a subclass or
                    // null. Base calls and non-virtual dispatch on a widened
                    // receiver still require the declaring prototype.
                    bool exact = !target.IsConstructorCall && !target.ReceiverIsByRef &&
                        children[0] is Instruction { Operation: BoundNewObj { IsValueType: false } fresh } &&
                        fresh.TypeJsName == target.DeclaringTypeJsName;
                    var call = exact || target.UseMemberAccess || target.ConstrainedNeedsBox
                        ? Invoke(Member(receiver, target.MethodJsName), arguments)
                        : Invoke(PrototypeCall(target.DeclaringTypeJsName, target.MethodJsName), [receiver, .. arguments]);
                    return Clone(call, instance.CloneReturn);
                case BoundCall other:
                    var operands = Arguments(instruction, 0);
                    if (other.Target is IrHostCallTarget { RequiresNullCheck: true } && !KnownNonNull(children[0]))
                        operands[0] = imports.RuntimeCall(RuntimeOp.NullCheck, operands[0]);
                    return Clone(RenderCall(other, imports, operands), other.CloneReturn);
                default:
                    throw new InvalidOperationException($"Unexpected call instruction {instruction.Operation.GetType().Name}.");
            }
        }

        /// <summary>
        /// 接口或框架虚调用优先使用 用户类型实现的桥，缺少桥时执行载体实现。
        /// 操作数在两个分支间重复出现，ILAst 翻译已将有副作用的表达式保存到局部变量。
        /// </summary>
        /// <remarks>
        /// 子项前 <see cref="BoundCall.SlotArity"/> 个（为 0 时是全部子项）是槽调用的原始操作数，
        /// 其余是经过载体边界编整的操作数。接收者在两处是同一个值，共用一次判空。
        /// </remarks>
        private Expression DispatchWithFallback(BoundOperation call, string slot, ILInstruction instruction,
            Func<Expression[], Expression> carrier)
        {
            var children = instruction.Children;
            var slotArity = call switch
            {
                BoundCall bound => bound.SlotArity,
                BoundRuntimeCall runtime => runtime.SlotArity,
                _ => throw new InvalidOperationException($"Unexpected dispatch {call.GetType().Name}.")
            };
            var split = slotArity > 0 ? slotArity : children.Length;
            var operands = new Expression[children.Length];
            for (var i = 0; i < children.Length; i++) operands[i] = Lower(children[i]);
            if (!KnownNonNull(children[0]))
            {
                operands[0] = imports.RuntimeCall(RuntimeOp.NullCheck, operands[0]);
                if (split < children.Length) operands[split] = operands[0];
            }
            var method = Member(operands[0], slot);
            var test = Binary(Operator.StrictEquality, Unary(Operator.TypeOf, method), Literal("function"));
            var user = Invoke(method, operands[1..split]);
            var native = carrier(split < children.Length ? operands[split..] : operands);
            return Clone(Conditional(test, user, native), call is BoundCall { CloneReturn: true } or
                BoundRuntimeCall { CloneReturn: true });
        }

        private Expression[] Arguments(Instruction instruction, int first)
        {
            var children = instruction.Children;
            var args = new Expression[children.Length - first];
            for (int i = first; i < children.Length; i++)
                args[i - first] = Lower(children[i]);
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
                DirectStructStorage(operand) is { } storage)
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
