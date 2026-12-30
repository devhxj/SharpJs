using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    /// <summary>为每个构造器重载分配独立工厂，先创建对象，再以该对象为接收者调用对应的 .ctor。</summary>
    private static MethodDefinition ConstructorFactory(string jsClass, string factory, string constructor,
        IReadOnlyList<string> parameters)
    {
        var arguments = parameters.Select(static name => (Expression)new Identifier(name)).ToArray();
        var body = BodyOf([
            new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                new VariableDeclarator(new Identifier("$o"), NewExpressionOf(jsClass)))),
            new NonSpecialExpressionStatement(Invoke(Member(new Identifier("$o"), constructor), arguments)),
            new ReturnStatement(new Identifier("$o"))
        ]);
        return MethodOf(factory, parameters, body, isStatic: true);
    }

    // .cctor 可能含有 return，移到模块顶层时仍需保留函数边界。
    private static Statement InvokeInitializer(FunctionBody initializer, ModuleScope imports, string? typeName,
        bool awaitResult = false)
    {
        // ESM 求值失败由加载器缓存。这里保留 CLR 的异常外层和原始 cause，不再添加另一份重试状态。
        if (typeName != null)
        {
            var cause = new Identifier("$initCause");
            var error = InitializationError(imports, typeName, cause);
            initializer = BodyOf([new TryStatement(Block([.. initializer.Body]),
                new CatchClause(cause, Block(new ThrowStatement(error))), null)]);
        }
        var arrow = new ArrowFunctionExpression(NodeList.Empty<Node>(), initializer, expression: false, async: awaitResult);
        var call = Invoke(arrow);
        return new NonSpecialExpressionStatement(awaitResult ? new AwaitExpression(call) : call);
    }

    private static Expression InitializationError(ModuleScope imports, string displayTag, Identifier cause) =>
        imports.RuntimeCall(RuntimeOp.TypeInitializationError, Literal(displayTag.Replace('/', '+')), cause);

    private static Statement InitializeType(string jsClass) =>
        new NonSpecialExpressionStatement(Invoke(Member(new Identifier(jsClass), "$ensureInitialized")));

    // Static accessors also cover indirect accesses. A setter runs after its
    // argument has been evaluated, as required for stsfld.
    private static void AddInitializedField(List<Node> members, string jsClass, InternalFieldPlan field)
    {
        var storage = "$storage" + field.JsName;
        var value = Member(new Identifier(jsClass), storage);
        members.Add(FieldOf(storage, field.RequiresConstruction ? Null() : field.InitExpression, isStatic: true));
        members.Add(MethodOf(field.JsName, [], BodyOf([
            InitializeType(jsClass), new ReturnStatement(value)
        ]), true, PropertyKind.Get));
        members.Add(MethodOf(field.JsName, ["$value"], BodyOf([
            InitializeType(jsClass), new NonSpecialExpressionStatement(Assign(value, new Identifier("$value")))
        ]), true, PropertyKind.Set));
    }

    // 每个闭合类型拥有自己的入口。先把入口换成空操作，递归进入只看到已经写入的字段。
    // 捕获所有 JS 异常，失败时把入口换成重抛同一个包装异常的闭包，不能重试用户代码。
    private static void AddLazyInitializer(List<Node> members, string jsClass, string displayTag,
        List<InternalFieldPlan> fields, FunctionBody body, ModuleScope imports)
    {
        var owner = new Identifier(jsClass);
        var entry = Member(owner, "$ensureInitialized");
        var cause = new Identifier("$initCause");
        var error = new Identifier("$initError");
        var wrapped = InitializationError(imports, displayTag, cause);
        // Struct defaults may require a class declared later in the same module.
        // Allocate them on first access, before the first user instruction.
        var defaults = fields.Where(field => field.RequiresConstruction).Select(field =>
            new NonSpecialExpressionStatement(Assign(Member(owner, "$storage" + field.JsName), field.InitExpression)));

        members.Add(MethodOf("$ensureInitialized", [], BodyOf([
            ReplaceEntry([]),
            new TryStatement(Block([.. defaults, .. body.Body]), new CatchClause(cause, Block(
                new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(new VariableDeclarator(error, wrapped))),
                ReplaceEntry([new ThrowStatement(error)]),
                new ThrowStatement(error))), null)
        ]), isStatic: true));

        Statement ReplaceEntry(Statement[] statements) => new NonSpecialExpressionStatement(Assign(entry,
            new ArrowFunctionExpression(NodeList.Empty<Node>(), BodyOf(statements), expression: false, async: false)));
    }
}
