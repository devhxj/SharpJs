using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class StructuredExpressionLowerer
    {
        private Expression RenderSemantic(BoundOperation operation, IReadOnlyList<Expression> arguments)
        {
            Expression Child(int index) => arguments[index];
            Expression Receiver(bool byRef, bool isStruct) => byRef ? Invoke(Member(Child(0), "get"))
                : isStruct ? Child(0) : imports.RuntimeCall(RuntimeOp.NullCheck, Child(0));
            switch (operation)
            {
                case BoundLoadConst { Value: IrBuilder.EnumDescriptor descriptor }: return imports.EnumTable(descriptor);
                case BoundLoadConst c: return Constant(c.Value);
                case BoundLoadException: return new Identifier(CaughtException);
                case BoundLoadStaticField f:
                    var loaded = Clone(f.IsInternalTypeField ? Member(new Identifier(f.InternalTypeJsName!), f.JsName)
                        : new Identifier(imports.ModuleMember(f.FromModulePath, f.JsName)), f.NeedsClone);
                    return f.Projection == null ? loaded : ProjectEnum(loaded, f.Projection, inbound: true);
                case BoundStoreStaticField f:
                    if (f.FromModulePath is { } target)
                        return Helper(imports.ModuleMember(target, JsNaming.SetterName(f.FieldName)), Child(0));
                    return WriteStorage(f.IsInternalTypeField ? Member(new Identifier(f.InternalTypeJsName!), f.JsName)
                        : new Identifier(f.JsName), Child(0), f.NeedsClone, f.FieldMarshal);
                case BoundLoadField f:
                    return Clone(Member(Receiver(f.ReceiverIsByRef, f.ReceiverIsValueType), f.FieldJsName), f.NeedsClone);
                case BoundStoreField f:
                    return WriteStorage(Member(Receiver(f.ReceiverIsByRef, f.ReceiverIsValueType), f.FieldJsName),
                        Child(1), f.NeedsClone, f.FieldMarshal);
                case BoundMakeRef { Target: IrMemberReferenceTarget { InitializeOnAddress: true } field } r:
                    // 即使接收方从不读引用，ldsflda 也要先触发初始化。常量初始化的类只有普通字段。
                    return new SequenceExpression(NodeList.From<Expression>(
                        ResolveReference(field),
                        MakeReference(ResolveReference(field), r.NeedsClone, r.Marshal)));
                case BoundMakeRef r:
                    return MakeReference(ResolveReference(r.Target), r.NeedsClone, r.Marshal);
                case BoundMakeModuleFieldRef r:
                    Expression targetField = new Identifier(imports.ModuleMember(r.FromModulePath, r.JsName));
                    if (r.Projection != null) targetField = ProjectEnum(targetField, r.Projection, inbound: true);
                    var getter = new ArrowFunctionExpression(NodeList.Empty<Node>(), targetField, true, false);
                    var setter = new Identifier(r.SetterName is { } name ? imports.ModuleMember(r.FromModulePath, name) : "undefined");
                    return imports.RuntimeCall(RuntimeOp.ManagedReference, getter, setter);
                case BoundMakeFieldRef f:
                    return MakeFieldReference(f, f.ReceiverIsByRef ? Child(0) : Receiver(false, f.ReceiverIsValueType));
                case BoundLoadIndirect l: return Clone(Invoke(Member(Child(0), "get")), l.NeedsClone);
                // 引用的 setter 已知目标位置，统一由它负责复制和更新活动别名。
                case BoundStoreIndirect s: return Invoke(Member(Child(0), "set"),
                    s.NeedsClone ? Child(1) : CoerceForField(Child(1), s.Marshal));
                case BoundInitObj i: return i.IsRefCell ? Invoke(Member(Child(0), "set"), NewExpressionOf(i.TypeJsName)) : NewExpressionOf(i.TypeJsName);
                case BoundBox { Nullable: true } b: return imports.RuntimeCall(RuntimeOp.NullableBox, Literal(b.TypeTag), Child(0));
                case BoundBox b: return imports.RuntimeCall(RuntimeOp.Box, Literal(b.TypeTag), Child(0), ExprBoolean(b.IsValueType));
                case BoundUnboxAny u:
                    return u.Helper == RuntimeOp.UnboxAny
                        ? imports.RuntimeCall(u.Helper, Child(0), Literal(u.TypeTag), ExprBoolean(u.IsValueType))
                        : imports.RuntimeCall(u.Helper, Child(0), Literal(u.TypeTag));
                case BoundIsInst i: return imports.RuntimeCall(RuntimeOp.IsInst, Child(0), Literal(i.TypeTag));
                case BoundCastClass c: return imports.RuntimeCall(RuntimeOp.CastClass, Child(0), Literal(c.TypeTag));
                case BoundUnary u: return RenderUnary(u, Child(0));
                case BoundConv c: return RenderConv(imports, c, Child(0));
                case BoundBinary b: return RenderBinary(imports, b, Child(0), Child(1));
                case BoundNewException e:
                    int index = 0;
                    var types = new ArrayExpression(NodeList.From<Expression?>(e.Types.Select(static t => (Expression?)Literal(t)).ToArray()));
                    var msg = e.HasMessage ? (Expression)Logical(Operator.NullishCoalescing, Child(index++), Literal(e.DefaultMessage)) : Literal(e.DefaultMessage);
                    return imports.RuntimeCall(RuntimeOp.NewException, types, msg, e.HasInner ? Child(index++) : Null(),
                        e.HasParameter ? Child(index) : Null());
                case BoundLoadFunction f:
                    var pointer = FunctionPointer(f);
                    return f.IsVirtual ? new SequenceExpression(NodeList.From<Expression>(imports.RuntimeCall(RuntimeOp.NullCheck, Child(0)), pointer)) : pointer;
                case BoundNewDelegate d:
                    // RequiresSnapshot 保证指针读取稳定，即使来源是有副作用的表达式也只执行一次。
                    var saved = Child(1);
                    return CreateDelegate(d, Child(0), Member(saved, "fn"), Member(saved, "key"), Member(saved, "arity"));
                case BoundNewArray a:
                    Expression ctor = a.TypedArrayCtor is { } ctorName ? new Identifier(ctorName) : Null();
                    // 每个元素按声明独立构造。没有 JS 类的值也复用隐式字段和局部的默认值工厂。
                    Expression factory = a.ElementDefault is { } element
                        ? new ArrowFunctionExpression(NodeList.Empty<Node>(), imports.Initializer(element), true, false) : Null();
                    Expression[] allocation = a.Rank == 1 ? [ctor, Child(0), Literal(a.ElemTypeTag), factory]
                        : [Literal(a.ElemTypeTag), new ArrayExpression(NodeList.From<Expression?>(arguments)), ctor, factory];
                    if (a.NativeElement is { } native)
                        allocation = native.IsValueType
                            ? [.. allocation, Null(), ExprBoolean(true)]
                            : [.. allocation, HostElementConstructor(native.Constructor)];
                    var array = imports.RuntimeCall(a.Allocation, allocation);
                    return a.CovariantTags.IsDefaultOrEmpty ? array : imports.RuntimeCall(RuntimeOp.TagArray, array,
                        new ArrayExpression(NodeList.From<Expression?>(a.CovariantTags.Select(t => (Expression?)Literal(t)).ToArray())));
                case BoundArrayLength: return imports.RuntimeCall(RuntimeOp.LdLen, Child(0));
                case BoundLoadElem e:
                    var raw = imports.RuntimeCall(RuntimeOp.LdElem, Child(0), Child(1), ExprBoolean(e.CloneStruct));
                    return e.CoerceKind switch
                    {
                        "i1" => Binary(Operator.RightShift, Binary(Operator.LeftShift, raw, Integer(24)), Integer(24)),
                        "u1" => Binary(Operator.BitwiseAnd, raw, Integer(255)),
                        "i2" => Binary(Operator.RightShift, Binary(Operator.LeftShift, raw, Integer(16)), Integer(16)),
                        "u2" => Binary(Operator.BitwiseAnd, raw, Integer(65535)),
                        "i4" => Int32Value(raw),
                        "i64" => BigIntMethod("asIntN", Integer(64), raw),
                        "f32" => MathMethod("fround", raw),
                        _ => raw,
                    };
                case BoundStoreElem e:
                    return imports.RuntimeCall(RuntimeOp.StElem, Child(0), Child(1), e.CloneStruct ? Child(2) : CoerceForField(Child(2), e.Marshal), ExprBoolean(e.CloneStruct));
                case BoundArrayElemRef a:
                    return a.ExpectedElementType is { } expected
                        ? imports.RuntimeCall(RuntimeOp.LdElemA, Child(0), Child(1), ExprBoolean(a.CloneStruct), Literal(expected))
                        : imports.RuntimeCall(RuntimeOp.LdElemA, Child(0), Child(1), ExprBoolean(a.CloneStruct));
                default: throw new InvalidOperationException($"Unknown instruction {operation.GetType().Name}");
            }
        }

        private Expression MakeFieldReference(BoundMakeFieldRef field, Expression value)
        {
            // Capture a class object once. For an interior managed pointer, capture
            // the cell and follow it on each access, even after a whole-struct store.
            var receiver = new Identifier("$r");
            Expression target = field.ReceiverIsByRef ? Invoke(Member(receiver, "get")) : receiver;
            var reference = MakeReference(Member(target, field.FieldJsName), field.FieldIsStruct, field.Marshal);
            return Invoke(new ArrowFunctionExpression(NodeList.From<Node>(receiver), reference, true, false), value);
        }

        private Expression Clone(Expression expression, bool clone) =>
            clone ? imports.RuntimeCall(RuntimeOp.CopyValue, expression) : expression;

        // 通过 ref 改写同一存储时，正在执行的结构体方法仍持有原 this。复制到原存储才能
        // 让双方看到同一次更新。带副作用的字段接收者不能既作为左值又在复制参数中求值。
        private Expression WriteStorage(Expression target, Expression value, bool clone, MarshalSpec spec)
        {
            if (target is ThisExpression) return imports.RuntimeCall(RuntimeOp.CopyValue, value, target);
            if (!clone) return Assign(target, CoerceForField(value, spec));
            if (target is MemberExpression { Object: not (Identifier or ThisExpression), Property: Identifier field } member)
                return imports.RuntimeCall(RuntimeOp.StoreStructField, member.Object, Literal(field.Name), value);
            return Assign(target, imports.RuntimeCall(RuntimeOp.CopyValue, value, target));
        }

        private Expression MakeReference(Expression target, bool clone, MarshalSpec spec)
        {
            var read = spec.TextEnum == null ? target : ProjectEnum(target, spec, inbound: true);
            var getter = new ArrowFunctionExpression(NodeList.Empty<Node>(), read, true, false);
            var parameter = new Identifier("$v");
            var body = BodyOf([new NonSpecialExpressionStatement(WriteStorage(target, parameter, clone, spec))]);
            var setter = new ArrowFunctionExpression(NodeList.From<Node>(parameter), body, false, false);
            return imports.RuntimeCall(RuntimeOp.ManagedReference, getter, setter);
        }
    }
}
