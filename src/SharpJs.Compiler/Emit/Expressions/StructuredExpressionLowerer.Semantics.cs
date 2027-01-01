using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class StructuredExpressionLowerer
    {
        private Expression RenderSemantic(Instruction instruction, IReadOnlyList<Expression> arguments)
        {
            var operation = instruction.Operation;
            Expression Child(int index) => arguments[index];
            Expression Receiver(bool byRef, bool isStruct) => byRef ? Invoke(Member(Child(0), "get"))
                : isStruct ? Child(0) : imports.RuntimeCall(RuntimeOp.NullCheck, Child(0));
            switch (operation)
            {
                case BoundLoadConst { Value: IrBuilder.EnumDescriptor descriptor }: return imports.EnumTable(descriptor);
                case BoundLoadConst { Value: ReflectionInput data }: return new Identifier(imports.ReflectionMember(data));
                case BoundLoadConst c: return Constant(c.Value);
                case BoundCapture { Access: not CaptureAccess.Declare } c:
                    // 捕获来自父级词法作用域，不能被当前箭头函数的同名形参重新绑定。
                    var binding = new Identifier(c.Name);
                    return c.Access == CaptureAccess.Load ? binding :
                        WriteStorage(binding, Child(0), false, c.Marshal, instruction.Children[0]);
                case BoundLoadException: return writer.Temporary(CaughtException);
                case BoundLoadStaticField f:
                    var loaded = Clone(f.IsInternalTypeField ? Member(new Identifier(imports.TypeName(f.InternalTypeKey!)), f.JsName)
                        : imports.ModuleField(f.FromModulePath, f.JsName), f.NeedsClone);
                    if (f.Projection != null) loaded = imports.WrapInboundExpr(loaded, f.Projection) ?? loaded;
                    return !f.IsInternalTypeField && imports.FieldInitializer(f.FromModulePath, f.JsName, function.Method.OwnerModule) is { } read
                        ? new SequenceExpression(NodeList.From<Expression>(Invoke(read), loaded)) : loaded;
                case BoundStoreStaticField f:
                    if (f.FromModulePath is { } target && !imports.OwnsMember(target))
                        return Helper(imports.ModuleMember(target, f.SetterName!), Child(0));
                    if (!f.IsInternalTypeField && imports.FieldInitializer(null, f.JsName, function.Method.OwnerModule) is { } write)
                    {
                        // stsfld 消耗已经求值的实参。先保存它，再进入目标类型的构造器，不能交换两个副作用。
                        var input = writer.Temporary("$value");
                        var body = new SequenceExpression(NodeList.From<Expression>(Invoke(write),
                            WriteStorage(imports.ModuleField(null, f.JsName), input, f.NeedsClone, f.FieldMarshal, instruction.Children[0])));
                        return Invoke(new ArrowFunctionExpression(NodeList.From<Node>(input), body, true, false), Child(0));
                    }
                    return WriteStorage(f.IsInternalTypeField ? Member(new Identifier(imports.TypeName(f.InternalTypeKey!)), f.JsName)
                        : imports.ModuleField(null, f.JsName), Child(0), f.NeedsClone, f.FieldMarshal, instruction.Children[0]);
                case BoundLoadField f:
                    return Clone(Member(Receiver(f.ReceiverIsByRef, f.ReceiverIsValueType), f.FieldJsName), f.NeedsClone);
                case BoundStoreField f:
                    return WriteStorage(Member(Receiver(f.ReceiverIsByRef, f.ReceiverIsValueType), f.FieldJsName),
                        Child(1), f.NeedsClone, f.FieldMarshal, instruction.Children[1]);
                case BoundMakeRef { Target: IrMemberReferenceTarget { InitializeOnAddress: true } field } r:
                    // 即使接收方从不读引用，ldsflda 也要先触发初始化。常量初始化的类只有普通字段。
                    return new SequenceExpression(NodeList.From<Expression>(
                        ResolveReference(field),
                        MakeStaticReference(r)));
                case BoundMakeRef r:
                    var reference = MakeStaticReference(r);
                    if (function.LocalStorage(r) is { } slot) return writer.FrameReference(slot, reference);
                    return r.Target is IrNamedReferenceTarget named &&
                        imports.FieldInitializer(null, named.Name, function.Method.OwnerModule) is { } address
                        ? new SequenceExpression(NodeList.From<Expression>(Invoke(address), reference)) : reference;
                case BoundMakeModuleFieldRef r:
                    var storage = imports.ModuleField(r.FromModulePath, r.JsName);
                    Expression targetField = storage;
                    if (r.Projection != null) targetField = imports.WrapInboundExpr(targetField, r.Projection) ?? targetField;
                    var getter = new ArrowFunctionExpression(NodeList.Empty<Node>(), targetField, true, false);
                    var setter = r.SetterName is { } name ? new Identifier(imports.ModuleMember(r.FromModulePath, name)) : Global("undefined");
                    var cell = BindFieldAddress(ReferenceCell(storage, getter, setter, (r.FromModulePath, r.JsName)),
                        storage, r.SetterName);
                    return imports.FieldInitializer(r.FromModulePath, r.JsName, function.Method.OwnerModule) is { } ensure
                        ? new SequenceExpression(NodeList.From<Expression>(Invoke(ensure), cell)) : cell;
                case BoundMakeFieldRef f:
                    return MakeFieldReference(f, instruction, Child(0));
                case BoundLoadIndirect l: return Clone(Invoke(Member(Child(0), "get")), l.NeedsClone);
                // 引用的 setter 已知目标位置，统一由它负责复制和更新活动别名。
                case BoundStoreIndirect s: return Invoke(Member(Child(0), "set"),
                    s.NeedsClone ? Child(1) : StoredValue(Child(1), s.Marshal, instruction.Children[1]));
                case BoundInitObj i:
                    var initial = NewExpressionOf(imports.TypeName(i.TypeKey));
                    return i.IsRefCell ? Invoke(Member(Child(0), "set"), initial) : initial;
                case BoundBox { Nullable: true } b: return imports.RuntimeCall(RuntimeOp.NullableBox, Literal(b.TypeTag), Child(0));
                case BoundBox b: return imports.RuntimeCall(RuntimeOp.Box, Literal(b.TypeTag), Child(0), ExprBoolean(b.IsValueType));
                case BoundUnboxAny u:
                    return u.Helper == RuntimeOp.UnboxAny
                        ? imports.TestType(u.Helper, Child(0), u.TypeTag, u.IsValueType)
                        : imports.RuntimeCall(u.Helper, Child(0), Literal(u.TypeTag));
                case BoundIsInst i: return imports.TestType(RuntimeOp.IsInst, Child(0), i.TypeTag);
                case BoundCastClass c: return imports.TestType(RuntimeOp.CastClass, Child(0), c.TypeTag);
                case BoundUnary u: return RenderUnary(u, Child(0));
                case BoundConv c: return RenderConv(imports, c, Child(0));
                case BoundBinary b: return RenderBinary(imports, b, Child(0), Child(1));
                case BoundNewException e:
                    int index = 0;
                    var types = new ArrayExpression(NodeList.From<Expression?>(e.Types.Select(static t => (Expression?)Literal(t)).ToArray()));
                    var msg = e.HasMessage ? (Expression)Logical(Operator.NullishCoalescing, Child(index++), Constant(e.DefaultMessage)) : Constant(e.DefaultMessage);
                    return imports.RuntimeCall(RuntimeOp.NewException, types, msg, e.HasInner ? Child(index++) : Null(),
                        e.HasParameter ? Child(index) : Null());
                case BoundLoadCallback callbackBody:
                    return InvocationAdapter(callbackBody.Invocation, callbackBody.Invocation.Parameters.Length);
                case BoundLoadFunction f:
                    var pointer = FunctionPointer(f);
                    return f.IsVirtual ? new SequenceExpression(NodeList.From<Expression>(imports.RuntimeCall(RuntimeOp.NullCheck, Child(0)), pointer)) : pointer;
                case BoundNewDelegate d:
                    // RequiresSnapshot 保证指针读取稳定，即使来源是有副作用的表达式也只执行一次。
                    var saved = Child(1);
                    var arity = Member(saved, "arity");
                    Expression callback = Member(saved, "fn");
                    if (d.Boundary != null) callback = AdaptDelegate(imports, callback, arity, d.Boundary);
                    return CreateDelegate(d, Child(0), callback, Member(saved, "key"), arity);
                case BoundNewArray a:
                    if (a.Access == ArrayAccess.Managed) return RenderArray(imports, a.Layout, arguments);
                    var length = a.Access == ArrayAccess.Direct ? Child(0) : imports.RuntimeCall(RuntimeOp.CheckArrayLength, Child(0));
                    if (a.Layout.TypedArrayCtor is { } ctor)
                        return new NewExpression(Global(ctor), NodeList.From(length));
                    // 普通 Array(length) 留下空洞。基元 bool 与可空基元必须显式填入各自的零值。
                    if (length is NumericLiteral { Value: 0 }) return new ArrayExpression(NodeList.Empty<Expression?>());
                    return Invoke(Member(new NewExpression(Global("Array"), NodeList.From(length)), "fill"),
                        a.Layout.Storage.IsPrimitive ? ExprBoolean(false) : Null());
                case BoundArrayLength:
                    return Member(imports.RuntimeCall(RuntimeOp.NullCheck, Child(0)), "length");
                case BoundLoadElem e:
                    Expression raw = e.Access == ArrayAccess.Managed
                        ? imports.RuntimeCall(RuntimeOp.LdElem, Child(0), Child(1), ExprBoolean(e.CloneStruct))
                        : new MemberExpression(Child(0), Child(1), computed: true, optional: false);
                    if (e.Access == ArrayAccess.Checked)
                        raw = Logical(Operator.NullishCoalescing, raw, imports.RuntimeCall(RuntimeOp.ArrayBoundsFailure));
                    return ReadElement(raw, e.CoerceKind);
                case BoundStoreElem e:
                    return imports.RuntimeCall(RuntimeOp.StElem, Child(0), Child(1), e.CloneStruct ? Child(2) :
                        StoredValue(Child(2), e.Marshal, instruction.Children[2]), ExprBoolean(e.CloneStruct));
                case BoundArrayElemRef a:
                    return a.ExpectedElementType is { } expected
                        ? imports.RuntimeCall(RuntimeOp.LdElemA, Child(0), Child(1), ExprBoolean(a.CloneStruct),
                            Literal(Metadata.TypeFacts.RuntimeTypeTag(expected)))
                        : imports.RuntimeCall(RuntimeOp.LdElemA, Child(0), Child(1), ExprBoolean(a.CloneStruct));
                default: throw new InvalidOperationException($"Unknown instruction {operation.GetType().Name}");
            }
        }

        /// <summary>下标加载和原生迭代的元素均按同一条 ldelem 规则解释。</summary>
        private static Expression ReadElement(Expression raw, string? coercion) => coercion switch
        {
            "i1" => Binary(Operator.RightShift, Binary(Operator.LeftShift, raw, Integer(24)), Integer(24)),
            "u1" => Binary(Operator.BitwiseAnd, raw, Integer(255)),
            "i2" => Binary(Operator.RightShift, Binary(Operator.LeftShift, raw, Integer(16)), Integer(16)),
            "u2" => Binary(Operator.BitwiseAnd, raw, Integer(65535)),
            "i4" => Int32Value(raw),
            "i64" => SignedWide(raw),
            "f32" => MathMethod("fround", raw),
            _ => raw,
        };

        private Expression MakeStaticReference(BoundMakeRef operation)
        {
            var target = ResolveReference(operation.Target);
            if (operation.Target is IrNamedReferenceTarget or IrMemberReferenceTarget &&
                target is MemberExpression { Object: var owner, Property: Identifier name } &&
                FieldFactory(operation.NeedsClone, operation.Marshal) is { } create)
                return imports.RuntimeCall(RuntimeOp.WorkerFieldAddress, owner, Literal(name.Name), create);
            var cell = MakeReference(target, operation.NeedsClone, operation.Marshal,
                moduleField: operation.Target is IrNamedReferenceTarget named ? (imports.ModulePath, named.Name) : null);
            return operation.Target is IrNamedReferenceTarget or IrMemberReferenceTarget ? BindFieldAddress(cell, target) : cell;
        }

        private Identifier? FieldFactory(bool clone, MarshalSpec spec) =>
            !clone && !spec.StoresBoundaryValue && spec.TextEnum == null
                ? imports.WorkerModule?.FieldFactory(imports, FieldInput(spec.Kind),
                    (target, parameter) => MakeReference(target, false, spec, parameter))
                : null;

        private Expression BindFieldAddress(Expression cell, Expression target, string? setter = null)
        {
            if (!imports.UsesWorkers || target is not MemberExpression { Object: Identifier owner, Property: Identifier name })
                return cell;
            Expression create = imports.WorkerModule is { } worker
                ? worker.StaticFactory(imports, owner.Name, name.Name, setter, cell)
                : new ArrowFunctionExpression(NodeList.Empty<Node>(), cell, true, false);
            return imports.RuntimeCall(RuntimeOp.WorkerFieldAddress, owner, Literal(name.Name), create);
        }

        internal Expression DirectFieldReference(ILVariable receiver, BoundMakeFieldRef field) =>
            MakeReference(Member(Variable(receiver), field.FieldJsName), field.FieldIsStruct, field.Marshal);

        private Expression MakeFieldReference(BoundMakeFieldRef field, Instruction address, Expression value)
        {
            bool check = !field.ReceiverIsByRef && !field.ReceiverIsValueType && !KnownNonNull(address.Children[0]);
            if (check) value = imports.RuntimeCall(RuntimeOp.NullCheck, value);
            if (!field.ReceiverIsByRef && FieldFactory(field.FieldIsStruct, field.Marshal) is { } create)
                return imports.RuntimeCall(RuntimeOp.WorkerFieldAddress, value, Literal(field.FieldJsName), create);
            if (!imports.UsesWorkers && address.StableFieldReceiver is { } owner)
            {
                var cell = writer.FieldAddress(owner, field.FieldJsName) is { } name
                    ? new Identifier(name) : DirectFieldReference(owner, field);
                return check ? new SequenceExpression(NodeList.From(value, cell)) : cell;
            }
            // Capture a class object once. For an interior managed pointer, capture
            // the cell and follow it on each access, even after a whole-struct store.
            var receiver = new Identifier("$r");
            Expression target = field.ReceiverIsByRef ? Invoke(Member(receiver, "get")) : receiver;
            var reference = MakeReference(Member(target, field.FieldJsName), field.FieldIsStruct, field.Marshal,
                indirectOwner: field.ReceiverIsByRef ? receiver : null);
            var factory = new ArrowFunctionExpression(NodeList.From<Node>(receiver), reference, true, false);
            return imports.UsesWorkers
                ? imports.RuntimeCall(RuntimeOp.WorkerFieldAddress, value, Literal(field.FieldJsName), factory,
                    ExprBoolean(field.ReceiverIsByRef))
                : Invoke(factory, value);
        }

        private Expression Clone(Expression expression, bool clone) =>
            clone ? imports.RuntimeCall(RuntimeOp.CopyValue, expression) : expression;

        // 参数边界和算术已经产生 i4 时复用该值。外部字段、文本枚举和未知的 ref 写入仍须编组。
        private Expression StoredValue(Expression value, MarshalSpec spec, ILInstruction? source) =>
            spec is { Kind: ValueKind.Int32 or ValueKind.UInt32, StoresBoundaryValue: false, TextEnum: null } &&
            source != null && IsSignedValue(source) ? value : imports.CoerceForField(value, spec);

        // 通过 ref 改写同一存储时，正在执行的结构体方法仍持有原 this。复制到原存储才能
        // 让双方看到同一次更新。带副作用的字段接收者不能既作为左值又在复制参数中求值。
        private Expression WriteStorage(Expression target, Expression value, bool clone, MarshalSpec spec,
            ILInstruction? source = null)
        {
            if (target is ThisExpression) return imports.RuntimeCall(RuntimeOp.CopyValue, value, target);
            if (!clone) return Assign(target, StoredValue(value, spec, source));
            if (target is MemberExpression { Object: not (Identifier or ThisExpression), Property: Identifier field } member)
                return imports.RuntimeCall(RuntimeOp.StoreStructField, member.Object, Literal(field.Name), value);
            return Assign(target, imports.RuntimeCall(RuntimeOp.CopyValue, value, target));
        }

        private Expression MakeReference(Expression target, bool clone, MarshalSpec spec, Identifier? parameter = null,
            (string Module, string Name)? moduleField = null, Expression? indirectOwner = null)
        {
            var read = spec.StoresBoundaryValue ? imports.WrapInboundExpr(target, spec) ?? target : target;
            var getter = new ArrowFunctionExpression(NodeList.Empty<Node>(), read, true, false);
            parameter ??= writer.Temporary("$v");
            var body = BodyOf([new NonSpecialExpressionStatement(WriteStorage(target, parameter, clone, spec))]);
            var setter = new ArrowFunctionExpression(NodeList.From<Node>(parameter), body, false, false);
            return ReferenceCell(target, getter, setter, moduleField, indirectOwner);
        }

        // 普通引用只需要读写闭包。可观察地址时记录已经选定的对象或内部指针，不能为了比较
        // 再求值一次接收者。ESM 的独立绑定使用声明模块和导出名，导入别名不参与身份。
        private Expression ReferenceCell(Expression target, Expression getter, Expression setter,
            (string Module, string Name)? moduleField, Expression? indirectOwner = null)
        {
            if (imports.ComparesAddresses)
            {
                if (target is ThisExpression)
                    return imports.RuntimeCall(RuntimeOp.ManagedStorageReference, target, Null(), getter, setter);
                if (target is MemberExpression member)
                {
                    var key = member.Computed ? member.Property : Literal(((Identifier)member.Property).Name);
                    return imports.RuntimeCall(RuntimeOp.ManagedStorageReference, indirectOwner ?? member.Object, key, getter, setter);
                }
                if (moduleField is { } slot)
                    return imports.RuntimeCall(RuntimeOp.ManagedStorageReference, Literal(slot.Module), Literal(slot.Name), getter, setter);
            }
            return imports.RuntimeCall(RuntimeOp.ManagedReference, getter, setter);
        }
    }
}
