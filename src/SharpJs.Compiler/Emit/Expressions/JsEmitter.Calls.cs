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
        Expression value = call.Target switch
        {
            IrBoundCallTarget b => Helper(imports.BindingMember(b.Binding), args),
            IrInlineCallTarget i => i.Template.Expand(args),
            IrHostCallTarget host => HostCall(host.Member, args),
            IrModuleCallTarget m => Invoke(ModuleFunction(m, imports), args),
            IrInternalStaticCallTarget s => Invoke(Member(new Identifier(s.TypeJsName), s.MethodJsName), args),
            _ => throw new InvalidOperationException($"Unknown call target {call.Target.GetType().Name}"),
        };
        return call.Target is IrBoundCallTarget { TaskType: { } task } ?
            imports.RuntimeCall(RuntimeOp.TagTask, value, Literal(task)) : value;
    }

    private static Identifier ModuleFunction(IrModuleCallTarget method, ModuleScope imports) =>
        new(!method.IsCrossModule && imports.NestedFunctions is { } nested &&
            nested.Names.TryGetValue(method.JsName, out var local)
                ? local : imports.ModuleMember(method.FromModulePath, method.JsName));

    private static Expression HostCall(HostMember target, Expression[] args)
    {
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
        var member = target.IsComputed
            ? new MemberExpression(owner, args[1], computed: true, optional: false)
            : target.Name.StartsWith("@@", StringComparison.Ordinal)
                ? new MemberExpression(owner, Member(new Identifier("Symbol"), target.Name[2..]), computed: true, optional: false)
                : Member(owner, target.Name);
        return target.Operation switch
        {
            HostOperation.Read => member,
            HostOperation.Write => Assign(member, args[^1]),
            HostOperation.Invoke => Invoke(member, target.Global is null ? args[1..] : args),
            _ => throw new InvalidOperationException(),
        };

        static Expression HostPath(string name)
        {
            var separator = name.LastIndexOf('.');
            return separator < 0 ? new Identifier(name) : Member(HostPath(name[..separator]), name[(separator + 1)..]);
        }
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
