using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private static Statement InitializeType(string jsClass) =>
        new NonSpecialExpressionStatement(Invoke(Member(new Identifier(jsClass), "$ensureInitialized")));

    // Static accessors also cover indirect accesses. A setter runs after its
    // argument has been evaluated, as required for stsfld.
    private static void AddInitializedField(List<Node> members, string jsClass, InternalFieldPlan field)
    {
        var storage = "$storage" + field.JsName;
        var value = Member(new Identifier(jsClass), storage);
        members.Add(FieldOf(storage, field.IsStruct ? Null() : field.InitExpression, isStatic: true));
        members.Add(MethodOf(field.JsName, [], BodyOf([
            InitializeType(jsClass), new ReturnStatement(value)
        ]), true, PropertyKind.Get));
        members.Add(MethodOf(field.JsName, ["$value"], BodyOf([
            InitializeType(jsClass), new NonSpecialExpressionStatement(Assign(value, new Identifier("$value")))
        ]), true, PropertyKind.Set));
    }

    // The class owns its state, including for each closed generic type. Calls
    // back into an in-progress initializer see the fields populated so far.
    private static void AddTypeInitializer(List<Node> members, string jsClass, string displayTag,
        List<InternalFieldPlan> fields, FunctionBody body, ModuleScope imports)
    {
        var owner = new Identifier(jsClass);
        var started = Member(owner, "$initStarted");
        var failure = Member(owner, "$initError");
        var cause = new Identifier("$initCause");
        var tags = new ArrayExpression(NodeList.From<Expression?>(
            Literal("System.TypeInitializationException"), Literal("System.SystemException"),
            Literal("System.Exception"), Literal("System.Object")));
        var wrapped = imports.RuntimeCall(RuntimeOp.NewException, tags,
            Literal($"The type initializer for '{displayTag.Replace('/', '+')}' threw an exception."), cause, Null());
        // Struct defaults may require a class declared later in types.mjs.
        // Allocate them on first access, before the first user instruction.
        var defaults = fields.Where(field => field.IsStruct).Select(field =>
            new NonSpecialExpressionStatement(Assign(Member(owner, "$storage" + field.JsName), field.InitExpression)));

        members.Add(FieldOf("$initStarted", ExprBoolean(false), isStatic: true));
        members.Add(FieldOf("$initError", Null(), isStatic: true));
        members.Add(MethodOf("$ensureInitialized", [], BodyOf([
            new IfStatement(Binary(Operator.StrictInequality, failure, Null()), Block(new ThrowStatement(failure)), null),
            new IfStatement(started, Block(new ReturnStatement(null)), null),
            new NonSpecialExpressionStatement(Assign(started, ExprBoolean(true))),
            new TryStatement(Block([.. defaults, .. body.Body]), new CatchClause(cause, Block(
                new NonSpecialExpressionStatement(Assign(failure, wrapped)),
                new ThrowStatement(failure))), null)
        ]), isStatic: true));
    }
}
