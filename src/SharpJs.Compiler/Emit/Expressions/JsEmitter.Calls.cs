using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private static Expression RenderCall(BoundCall call, ModuleScope imports, Expression[] args)
    {
        var web = call.Target.Web;
        if (web != null)
        {
            for (int i = 0; i < web.Parameters.Length && i + web.Offset < args.Length; i++)
            {
                var spec = web.Parameters[i];
                if (spec.ProjectsEnum)
                    args[i + web.Offset] = ProjectEnum(args[i + web.Offset], spec, inbound: false);
            }
        }
        if (call.Target is IrBoundCallTarget { ArrayFactory: { } layout })
            args = [.. args, Literal(layout.ElemTypeTag + "[]"), imports.ArrayFactory(layout)];
        Expression value = call.Target switch
        {
            IrBoundCallTarget b => Helper(imports.BindingMember(b.Binding), args),
            IrInlineCallTarget i => i.Template.Expand(args),
            IrHostCallTarget host => HostCall(host.Member, args),
            IrModuleCallTarget m => Invoke(ModuleFunction(m, imports), args),
            IrInternalStaticCallTarget s => Invoke(Member(new Identifier(s.TypeJsName), s.MethodJsName), args),
            _ => throw new InvalidOperationException($"Unknown call target {call.Target.GetType().Name}"),
        };
        if (web?.Result is { ProjectsEnum: true } result)
            return ProjectEnum(value, result, inbound: true);
        return call.Target is IrBoundCallTarget { TaskType: { } task } ?
            imports.RuntimeCall(RuntimeOp.TagTask, value, Literal(task)) : value;
    }

    private static Identifier ModuleFunction(IrModuleCallTarget method, ModuleScope imports) =>
        new(!method.IsCrossModule && imports.NestedFunctions is { } nested &&
            nested.Names.TryGetValue(method.JsName, out var local)
                ? local : imports.ModuleMember(method.FromModulePath, method.JsName));

    private static Expression HostCall(HostMember target, Expression[] args)
    {
        if (target.Entries is { } entries)
        {
            var members = new List<Node>();
            for (int i = 0; i < entries.Count; i++)
            {
                var (key, spread, optional, initial) = entries[i];
                var value = initial == null ? args[i] : DefaultValue(initial);
                if (spread) members.Add(new SpreadElement(value));
                else
                {
                    if (optional && value is NullLiteral) continue;
                    Expression nameNode = key != "__proto__" && JsIdentifier.Escape(key) == key ? new Identifier(key) : Literal(key);
                    ObjectProperty Property(Expression item) => new(PropertyKind.Init, nameNode, item,
                        computed: key == "__proto__", shorthand: false, method: false);
                    if (!optional || value is StringLiteral or BooleanLiteral or NumericLiteral)
                        members.Add(Property(value));
                    else
                    {
                        // { key: undefined } 在展开时仍会覆盖已有的 key。动态实参只求值一次，
                        // 为 null 时展开空值，保留 false、0 和空字符串。
                        var input = new Identifier("$v");
                        var present = new ObjectExpression(NodeList.From<Node>(Property(input)));
                        var body = Conditional(NullishTest(input), Null(), present);
                        members.Add(new SpreadElement(Invoke(
                            new ArrowFunctionExpression(NodeList.From<Node>(input), body, true, false), value)));
                    }
                }
            }
            return new ObjectExpression(NodeList.From(members));
        }
        if (target.Operation == HostOperation.Copy)
            return new ObjectExpression(NodeList.From<Node>(new SpreadElement(args[0])));
        if (target.Operation == HostOperation.Spread)
            return Invoke(Member(new Identifier("Object"), "assign"), args);
        var firstOptional = args.Length - target.OptionalCount;
        var count = args.Length;
        while (count > firstOptional && args[count - 1] is NullLiteral) count--;
        if (count < args.Length) args = args[..count];
        for (var i = firstOptional; i < args.Length; i++)
            if (args[i] is not (StringLiteral or BooleanLiteral or NumericLiteral or TemplateLiteral))
                args[i] = Logical(Operator.NullishCoalescing, args[i], Unary(Operator.Void, Integer(0)));
        if (target.SpreadLast) args[^1] = new SpreadElement(args[^1]);
        var owner = target.Global is { } name ? HostPath(name) : args[0];
        if (target.Operation == HostOperation.Construct)
            return new NewExpression(owner, NodeList.From(args));
        if (target.Operation == HostOperation.WriteOptional)
        {
            // with 已经完成浅复制。重置某个选项只删除副本的键，动态的接收者和值各求值一次。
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
            : target.Name.StartsWith("@@", StringComparison.Ordinal)
                ? new MemberExpression(owner, Member(new Identifier("Symbol"), target.Name[2..]), computed: true, optional: false)
                : JsIdentifier.ModuleMember(target.Name) == target.Name ? Member(owner, target.Name)
                : new MemberExpression(owner, Literal(target.Name), computed: true, optional: false);
        return target.Operation switch
        {
            HostOperation.Read => member,
            HostOperation.ReadOptional => Logical(Operator.NullishCoalescing, member, Null()),
            HostOperation.Write => Assign(member, args[^1]),
            HostOperation.Invoke => Invoke(member, target.Global is null ? args[1..] : args),
            _ => throw new InvalidOperationException(),
        };
    }

    private static Expression HostPath(string name, bool optional = false)
    {
        var parts = name.Split('.');
        Expression owner = new Identifier(optional ? "globalThis" : parts[0]);
        for (int i = optional ? 0 : 1; i < parts.Length; i++)
            owner = new MemberExpression(owner, new Identifier(parts[i]), computed: false, optional);
        return optional ? new ChainExpression(owner) : owner;
    }

    // 仅分配数组时，宿主可能没有暴露对应的全局接口。此时与记录一样按结构化对象处理。
    private static Expression HostElementConstructor(string? path)
    {
        var structural = new Identifier("Object");
        if (path == null) return structural;
        return Logical(Operator.NullishCoalescing, HostPath(path, optional: true), structural);
    }

    private static MemberExpression PrototypeCall(string type, string method) =>
        Member(Member(Member(new Identifier(type), "prototype"), method), "call");

    private sealed partial class StructuredExpressionLowerer
    {
        /// <summary>只建立捕获作用域，调用目标及其操作数都由验证后的 ILAst 给出。</summary>
        private Expression InvocationAdapter(BoundLoadFunction method)
        {
            var invocation = method.Invocation;
            // 模块方法本身已是独立函数。仅当绑定层证明所有实参原样透传且返回值无须复制时，
            // 才能直接引用它。捕获与委托身份仍由构造点处理，不会向共享函数写入委托状态。
            if (invocation is { Prefix.Length: 0, Result: Instruction { Operation: BoundCall
                { Target: IrModuleCallTarget module, SpreadLast: true, CloneReturn: false, DispatchSlot: null } } })
                return ModuleFunction(module, imports);
            var names = invocation.Parameters.Select(p => (Node)new Identifier(p)).ToArray();
            if (invocation.HasRestParameter) names[^1] = new RestElement(names[^1]);
            var parameters = NodeList.From<Node>(names);
            if (invocation.Prefix.Length == 0)
                return new ArrowFunctionExpression(parameters, Lower(invocation.Result), true, false);
            var statements = new List<Statement>();
            foreach (var (name, value) in invocation.Prefix)
            {
                var expression = Lower(value);
                statements.Add(name == null ? new NonSpecialExpressionStatement(expression)
                    : new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                        new VariableDeclarator(new Identifier(name), expression))));
            }
            statements.Add(new ReturnStatement(Lower(invocation.Result)));
            return new ArrowFunctionExpression(parameters, BodyOf(statements), false, false);
        }

        private Expression FunctionPointer(BoundLoadFunction method) =>
            new ObjectExpression(NodeList.From<Node>(
                new ObjectProperty(PropertyKind.Init, new Identifier("fn"), InvocationAdapter(method), computed: false, shorthand: false, method: false),
                new ObjectProperty(PropertyKind.Init, new Identifier("arity"), Integer(method.Arity), computed: false, shorthand: false, method: false),
                new ObjectProperty(PropertyKind.Init, new Identifier("key"), Literal(method.MethodKey), computed: false, shorthand: false, method: false)));
    }
}
