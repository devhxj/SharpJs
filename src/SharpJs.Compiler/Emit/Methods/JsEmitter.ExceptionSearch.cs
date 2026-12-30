using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private const string CaughtException = "$caught";
    private static NestedBlockStatement Block(params Statement[] body) => new(NodeList.From(body));

    // Save the search result in this invocation, never on the thrown object. A
    // throwing finally bypasses resume, even if it throws the same object again.
    private static Statement SearchBeforeFinally(NestedBlockStatement body, NestedBlockStatement cleanup, ModuleScope imports,
        MethodWriter writer)
    {
        var pending = writer.Temporary("$unwind");
        var error = writer.Temporary(CaughtException);
        var search = new CatchClause(error, Block(
            new NonSpecialExpressionStatement(Assign(pending, imports.RuntimeCall(RuntimeOp.UnwindSearch, error))),
            new ThrowStatement(error)));
        return Block(
            new VariableDeclaration(VariableDeclarationKind.Let, NodeList.From(new VariableDeclarator(pending, Null()))),
            new TryStatement(body, search, Block(cleanup,
                new IfStatement(Binary(Operator.StrictInequality, pending, Null()),
                    Block(new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.UnwindResume, pending))), null))));
    }

    private static Statement SearchableCatch(NestedBlockStatement body, HandlerArm[] handlers, Identifier frame,
        MethodWriter writer, ModuleScope imports,
        Func<Flow, NestedBlockStatement> nested)
    {
        var error = writer.Temporary(CaughtException);
        var match = writer.Temporary("$match");
        var choices = new List<Statement>();
        // ILSpy gives the filter its own expression temporaries. Captured
        // metadata locals remain shared even during a cross-frame search.
        foreach (var (clause, _, filter) in handlers)
        {
            var accept = new ReturnStatement(Integer(clause.Index));
            if (filter is not null)
            {
                var predicate = new ArrowFunctionExpression(NodeList.Empty<Node>(),
                    BodyOf([.. nested(filter).Body]), expression: false, async: false);
                choices.Add(new TryStatement(Block(new IfStatement(Invoke(predicate), Block(accept), null)),
                    new CatchClause(null, Block()), null));
            }
            else if (clause.CatchTypeTag is { } type)
                choices.Add(new IfStatement(Binary(Operator.StrictInequality,
                    imports.RuntimeCall(RuntimeOp.IsInst, error, Literal(type)), Null()), Block(accept), null));
            else choices.Add(accept);
        }
        choices.Add(new ReturnStatement(Integer(-1)));
        var select = new ArrowFunctionExpression(NodeList.From<Node>(error),
            BodyOf(choices), expression: false, async: false);
        Statement dispatch = new ThrowStatement(error);
        for (var i = handlers.Length - 1; i >= 0; i--)
        {
            var handler = handlers[i];
            dispatch = new IfStatement(Binary(Operator.StrictEquality, match, Integer(handler.Clause.Index)),
                nested(handler.Body), dispatch);
        }

        // Pop before entering any handler. A rethrow or an exception from a catch
        // must continue with the enclosing search, never a sibling clause.
        var leave = new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.HandlerLeave, frame));
        return Block(
            Declare(frame, imports.RuntimeCall(RuntimeOp.HandlerEnter, select)),
            new TryStatement(Block(new TryStatement(body, null, Block(leave))),
                new CatchClause(error, Block(Declare(match, imports.RuntimeCall(RuntimeOp.HandlerMatch, frame, error)), dispatch)), null));

        static VariableDeclaration Declare(Identifier name, Expression value) =>
            new(VariableDeclarationKind.Const, NodeList.From(new VariableDeclarator(name, value)));
    }
}
