using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private static Expression RenderCall(IrCallTarget target, ModuleScope imports, Expression[] args)
    {
        var web = target.Web;
        WrapCallArguments(imports, args, web, target is IrModuleCallTarget { IsBoundary: true });
        if (target is IrBoundCallTarget { Callbacks: { Length: > 0 } callbacks })
            foreach (var (index, signature, _) in callbacks)
                if (signature != null) args[index] = ImportedCallback(imports, args[index], signature);
        if (target is IrBoundCallTarget { ArrayFactory: { } layout })
            args = [.. args, Literal(layout.ElemTypeTag + "[]"), imports.ArrayFactory(layout)];
        if (target is IrBoundCallTarget { Storage.Length: > 0 } binary)
            args = [.. args, .. binary.Storage.Select(imports.StorageDescriptor)];
        if (target is IrBoundCallTarget { ValueProjection: { } projection })
            args = [.. args, imports.ProjectionCallback(projection, inbound: false)];
        Expression value = target switch
        {
            IrBoundCallTarget b => Helper(imports.BindingMember(b.Binding), args),
            IrInlineCallTarget i => i.Template.Expand(args),
            IrHostCallTarget host => HostCall(host.Member, args, imports),
            IrModuleCallTarget m => Invoke(ModuleFunction(m, imports), args),
            IrInternalStaticCallTarget s => Invoke(Member(new Identifier(imports.TypeName(s.TypeKey)), s.MethodJsName), args),
            _ => throw new InvalidOperationException($"Unknown call target {target.GetType().Name}"),
        };
        if (target is IrModuleCallTarget { IsBoundary: true, ReturnMarshal.ArrayElement: not null })
            return imports.RuntimeCall(RuntimeOp.ArraySource, value);
        if (web?.Result.NeedsInbound == true) return UnwrapCallResult(imports, value, web);
        return target is IrBoundCallTarget { TaskType: { } task } ?
            imports.RuntimeCall(RuntimeOp.TagTask, value, Literal(task)) : value;
    }

    /// <summary>模块、宿主与委托调用共用签名中的边界事实。这里只转换表示发生变化的值。</summary>
    private static void WrapCallArguments(ModuleScope imports, Expression[] args, WebSignature? web, bool managedEntry = false)
    {
        if (web != null)
        {
            for (int i = 0; i < web.Parameters.Length && i + web.Offset < args.Length; i++)
            {
                var spec = web.Parameters[i];
                // 已登记数组在接收方按原引用通过。与结构体混合传参时也不能先复制为 JS 快照。
                if (managedEntry && spec.ArrayElement != null) continue;
                if (spec.NeedsBoundaryWrapper || spec.Kind == ValueKind.Boolean)
                    args[i + web.Offset] = imports.WrapOutbound(args[i + web.Offset], spec);
            }
        }
    }

    private static Expression UnwrapCallResult(ModuleScope imports, Expression value, WebSignature? web)
    {
        if (web?.Result is not { NeedsInbound: true } result) return value;
        // WebIDL sequence 的宿主实现可以返回普通数组。只在消费宿主结果时按闭合签名建立数值存储，
        // 已有视图仍交给 AdoptArray 校验类型并共享引用。导出参数继续要求声明中的 TypedArray。
        if (result is { InboundArray.TypedArrayCtor: { } ctor, ArrayElement: null })
            value = ConvertOnce(value, input => Conditional(
                Invoke(Member(Global("Array"), "isArray"), input),
                Invoke(Member(Global(ctor), "from"), input), input));
        return imports.WrapInboundExpr(value, result) ?? value;
    }

    private static Identifier ModuleFunction(IrModuleCallTarget method, ModuleScope imports)
    {
        var reference = new Identifier(imports.OwnsMember(method.FromModulePath) && imports.NestedFunctions is { } nested &&
            nested.Names.TryGetValue(method.JsName, out var local)
                ? local : imports.ModuleMember(method.FromModulePath, method.JsName));
        if (method.NativeIteration) reference.UserData = method;
        return reference;
    }

    private static Expression HostCall(HostMember target, Expression[] args, ModuleScope imports)
    {
        if (target.Entries is { } entries)
        {
            var members = new List<Node>();
            int argument = 0;
            foreach (var entry in entries)
            {
                var (key, spread, optional, initial) = entry;
                var value = initial == null ? args[argument++] : DefaultValue(initial);
                if (spread) members.Add(new SpreadElement(value));
                else
                {
                    if (optional && value is NullLiteral) continue;
                    Expression nameNode = !entry.RequiresComputedKey && JsIdentifier.Escape(key) == key ? new Identifier(key) : Literal(key);
                    ObjectProperty Property(Expression item) => new(PropertyKind.Init, nameNode, item,
                        computed: entry.RequiresComputedKey, shorthand: false, method: false);
                    if (!optional || value is StringLiteral or BooleanLiteral or NumericLiteral)
                        members.Add(Property(value));
                    else
                    {
                        // { key: undefined } 在展开时仍会覆盖已有的 key。动态实参只求值一次，
                        // 为 null 时展开空值，保留 false、0 和空字符串。
                        var single = entries.Count == 1;
                        var property = ConvertOnce(value, input => Conditional(NullishTest(input),
                            single ? new ObjectExpression(NodeList.Empty<Node>()) : Null(),
                            new ObjectExpression(NodeList.From<Node>(Property(input)))));
                        if (single) return property;
                        members.Add(new SpreadElement(property));
                    }
                }
            }
            return new ObjectExpression(NodeList.From(members));
        }
        if (target.Operation == HostOperation.Spread)
        {
            // 与字面量展开一样，只复制可枚举自有键并创建数据属性。Object.assign 会触发
            // 目标上的继承 setter。先展开一次也保证 getter 只求值一次且不会被带到目标上。
            var copy = new ObjectExpression(NodeList.From<Node>(new SpreadElement(args[1])));
            var descriptors = Invoke(Member(Global("Object"), "getOwnPropertyDescriptors"), copy);
            return Invoke(Member(Global("Object"), "defineProperties"), args[0], descriptors);
        }
        var firstOptional = args.Length - target.OptionalCount;
        var count = args.Length;
        while (count > firstOptional && args[count - 1] is NullLiteral) count--;
        if (count < args.Length) args = args[..count];
        for (var i = firstOptional; i < args.Length; i++)
            if (args[i] is not (StringLiteral or BooleanLiteral or NumericLiteral or TemplateLiteral))
                args[i] = Logical(Operator.NullishCoalescing, args[i], Unary(Operator.Void, Integer(0)));
        if (target.SpreadLast) args[^1] = new SpreadElement(args[^1]);
        if (target.Import is { } source)
        {
            var binding = new Identifier(imports.ImportedName(source, target.Name));
            return target.Operation == HostOperation.Read ? binding : Invoke(binding, args);
        }
        var owner = target.Global is { } name ? HostPath(name) : args[0];
        if (target.Operation == HostOperation.Construct)
            return new NewExpression(owner, NodeList.From(args));
        if (target is { Operation: HostOperation.Write, Property.Optional: true })
        {
            // 重置可选属性应删除它的键。动态的接收者和值各求值一次。
            MemberExpression Slot(Expression receiver) => new(receiver, Literal(target.Name), computed: true, optional: false);
            if (args[^1] is NullLiteral) return Unary(Operator.Delete, Slot(owner));
            if (args[^1] is StringLiteral or NumericLiteral or BooleanLiteral) return Assign(Slot(owner), args[^1]);
            var obj = new Identifier("$o");
            var item = new Identifier("$v");
            var update = Conditional(NullishTest(item), Unary(Operator.Delete, Slot(obj)), Assign(Slot(obj), item));
            return Invoke(new ArrowFunctionExpression(NodeList.From<Node>(obj, item), update, true, false), owner, args[^1]);
        }
        var member = target.IsComputed
            ? new MemberExpression(owner, args[1], computed: true, optional: false)
            : target.WellKnownSymbol is { } symbol
                ? new MemberExpression(owner, Member(Global("Symbol"), symbol), computed: true, optional: false)
                : JsIdentifier.IsIdentifierName(target.Name) ? Member(owner, target.Name)
                : new MemberExpression(owner, Literal(target.Name), computed: true, optional: false);
        return target.Operation switch
        {
            HostOperation.Read => target.Property is { Optional: true }
                ? Logical(Operator.NullishCoalescing, member, Null()) : member,
            HostOperation.Write => Assign(member, args[^1]),
            HostOperation.Invoke => Invoke(member, target.Global is null ? args[1..] : args),
            _ => throw new InvalidOperationException(),
        };
    }

    private static Expression HostPath(string name, bool optional = false)
    {
        var parts = name.Split('.');
        Expression owner = Global(optional ? HostDeclaration.GlobalObject : parts[0]);
        for (int i = optional && parts[0] != HostDeclaration.GlobalObject ? 0 : 1; i < parts.Length; i++)
            owner = new MemberExpression(owner, new Identifier(parts[i]), computed: false, optional);
        return optional ? new ChainExpression(owner) : owner;
    }

    // 仅分配数组时，宿主可能没有暴露对应的全局接口。此时与记录一样按结构化对象处理。
    private static Expression HostElementConstructor(string? path)
    {
        var structural = Global("Object");
        if (path == null) return structural;
        return Logical(Operator.NullishCoalescing, HostPath(path, optional: true), structural);
    }

    private static MemberExpression PrototypeCall(string type, string method) =>
        Member(Member(Member(new Identifier(type), "prototype"), method), "call");

    private sealed partial class StructuredExpressionLowerer
    {
        /// <summary>只建立捕获作用域，调用目标及其操作数都由验证后的 ILAst 给出。</summary>
        private Expression InvocationAdapter(BoundInvocation invocation, int arity, WebSignature? boundary = null,
            ILInstruction? checkedReceiver = null)
        {
            // 模块方法本身已是独立函数。仅当绑定层证明所有实参原样透传且返回值无须复制时，
            // 才能直接引用它。捕获与委托身份仍由构造点处理，不会向共享函数写入委托状态。
            if (invocation is { ForwardsInputs: true, Result: Instruction { Operation: BoundCall
                { Target: IrModuleCallTarget module, CloneReturn: false } } } &&
                (boundary == null && module.Web == null || boundary != null && module.IsBoundary &&
                    arity == boundary.Parameters.Length))
                return ModuleFunction(module, imports);
            var child = Child(invocation.Parameters.Concat(invocation.Prefix.Select(p => p.Name).OfType<string>())
                .Select(name => (name, name)), checkedReceiver);
            var names = invocation.Parameters.Select(p => (Node)child.Binding(p)).ToArray();
            if (invocation.HasRestParameter) names[^1] = new RestElement(names[^1]);
            var statements = CallbackInputs(names, arity, boundary);
            foreach (var (name, value) in invocation.Prefix)
            {
                var expression = child.Lower(value);
                statements.Add(name == null ? new NonSpecialExpressionStatement(expression)
                    : new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                        new VariableDeclarator(child.Binding(name), expression))));
            }
            return CallbackBody(names, statements, child.Lower(invocation.Result), boundary);
        }

        /// <summary>方法指针与恢复的 lambda 共用 Invoke 边界。已绑定首参由构造点提供，跳过其转换。</summary>
        private List<Statement> CallbackInputs(Node[] names, int arity, WebSignature? boundary)
        {
            var statements = new List<Statement>();
            if (boundary == null) return statements;
            int captured = arity - boundary.Parameters.Length;
            for (int i = 0; i < boundary.Parameters.Length; i++)
            {
                var spec = boundary.Parameters[i];
                if (!spec.NeedsInbound) continue;
                int index = captured + i;
                Expression parameter = index >= names.Length - 1 && names[^1] is RestElement rest
                    ? new MemberExpression((Identifier)rest.Argument, Integer(index - (names.Length - 1)), computed: true, optional: false)
                    : (Identifier)names[index];
                if (imports.WrapInboundExpr(parameter, spec) is { } converted)
                    statements.Add(new NonSpecialExpressionStatement(Assign(parameter, converted)));
            }
            return statements;
        }

        private ArrowFunctionExpression CallbackBody(Node[] names, List<Statement> statements, Expression result, WebSignature? boundary,
            bool async = false)
        {
            var parameters = NodeList.From<Node>(names);
            if (boundary != null) result = imports.WrapOutbound(result, boundary.Result);
            if (statements.Count == 0) return new ArrowFunctionExpression(parameters, result, true, async);
            statements.Add(new ReturnStatement(result));
            return new ArrowFunctionExpression(parameters, BodyOf(statements), false, async);
        }

        // 仅实例指针携带接收者标记。动态构造委托时必须忽略 Object.prototype 上的同名属性。
        private const string InstanceMarker = "instance";

        private Expression FunctionPointer(BoundLoadFunction method)
        {
            static ObjectProperty Property(string name, Expression value) =>
                new(PropertyKind.Init, new Identifier(name), value, computed: false, shorthand: false, method: false);

            List<Node> fields =
            [
                Property("fn", InvocationAdapter(method.Invocation, method.Arity)),
                Property("arity", Integer(method.Arity)),
                Property("key", Literal(method.MethodKey))
            ];
            if (method.Invocation.Receiver != null) fields.Add(Property(InstanceMarker, ExprBoolean(true)));
            return new ObjectExpression(NodeList.From(fields));
        }
    }
}
