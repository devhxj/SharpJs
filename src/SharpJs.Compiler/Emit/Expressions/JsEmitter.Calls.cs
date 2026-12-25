using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private static Expression RenderCall(BoundCall call, ModuleScope imports, Expression[] args)
    {
        Expression value = call.Target switch
        {
            IrBoundCallTarget b => Helper(imports.ModuleMember(b.Binding.SelfHosted is null
                ? imports.Outputs.Runtime : imports.Outputs.Bindings, b.Binding.RuntimeExport), args),
            IrInlineCallTarget i => i.Template.Expand(args),
            IrHostCallTarget host => HostCall(host.Member, args),
            IrModuleCallTarget { IsCrossModule: false } m when imports.NestedFunctions is { } nested &&
                nested.Names.TryGetValue(m.JsName, out var local) => Helper(local, args),
            IrModuleCallTarget m => Helper(imports.ModuleMember(m.FromModulePath, m.JsName), args),
            IrInternalStaticCallTarget s => Invoke(Member(new Identifier(s.TypeJsName), s.MethodJsName), args),
            _ => throw new InvalidOperationException($"Unknown call target {call.Target.GetType().Name}"),
        };
        return value;
    }

    private static Expression HostCall(HostMember target, Expression[] args)
    {
        for (var i = args.Length - target.OptionalCount; i < args.Length; i++)
            args[i] = Logical(Operator.NullishCoalescing, args[i], Unary(Operator.Void, Integer(0)));
        if (target.SpreadLast) args[^1] = new SpreadElement(args[^1]);
        var owner = target.Global is { } name ? new Identifier(name) : args[0];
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
    }

    private static MemberExpression PrototypeCall(string type, string method) =>
        Member(Member(Member(new Identifier(type), "prototype"), method), "call");

    private static ArrowFunctionExpression DelegateAdapter(BoundLoadFunction method, ModuleScope imports)
    {
        var receiver = new Identifier("$t");
        var args = new Identifier("$a");
        var spread = new SpreadElement(args);
        var name = method.MethodJsName;
        var body = method.InternalTypeJsName switch
        {
            null => Helper(imports.ModuleMember(method.FromModulePath, name), spread),
            var type when !method.IsInstance => Invoke(Member(new Identifier(type), name), spread),
            _ when method.IsVirtual => Invoke(Member(imports.RuntimeCall(RuntimeOp.NullCheck, receiver), name), spread),
            var type => Invoke(PrototypeCall(type, name), receiver, spread),
        };
        return new ArrowFunctionExpression(NodeList.From<Node>(receiver, new RestElement(args)), body, expression: true, async: false);
    }

    private static Expression FunctionPointer(BoundLoadFunction method, ModuleScope imports)
    {
        var fn = DelegateAdapter(method, imports);
        return new ObjectExpression(NodeList.From<Node>(
            new ObjectProperty(PropertyKind.Init, new Identifier("fn"), fn, computed: false, shorthand: false, method: false),
            new ObjectProperty(PropertyKind.Init, new Identifier("key"), Literal(method.MethodKey), computed: false, shorthand: false, method: false)));
    }
}
