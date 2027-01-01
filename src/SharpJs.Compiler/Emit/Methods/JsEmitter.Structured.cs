using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using static SharpJs.Compiler.Ir.MethodStructurer;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private sealed partial class MethodWriter
    {
        private Expression Condition(Transfer test, bool positive) =>
            Expressions.LowerCondition(test, positive);

        public void RenderFlow(StatementBuilder output, Flow flow)
        {
            switch (flow)
            {
                case FilterResult predicate:
                    output.Add(new ReturnStatement(Value(predicate.Value)));
                    break;
                case Label labeled:
                    var nested = Nested(labeled.Body);
                    output.Add(new LabeledStatement(new Identifier(labeled.Name),
                        labeled.Iteration && nested.Body is [var iteration] ? iteration : nested));
                    break;
                case Exit jump:
                    output.Add(jump.Continue ? new ContinueStatement(new Identifier(jump.Name)) :
                        new BreakStatement(new Identifier(jump.Name)));
                    break;
                case Resume nextBlock:
                    output.Add(new NonSpecialExpressionStatement(Assign(Temporary(nextBlock.State), Integer(nextBlock.Index))));
                    output.Add(new ContinueStatement(new Identifier(nextBlock.Label)));
                    break;
                case MethodStructurer.Dispatch residual:
                    var state = Temporary(residual.State);
                    output.Add(new VariableDeclaration(VariableDeclarationKind.Let,
                        NodeList.From(new VariableDeclarator(state, Integer(0)))));
                    var alternatives = residual.Arms.Select((part, index) => new SwitchCase(Integer(index),
                        NodeList.From<Statement>(Nested(part), new BreakStatement(new Identifier(residual.Label))))).ToArray();
                    output.Add(new LabeledStatement(new Identifier(residual.Label), new WhileStatement(ExprBoolean(true),
                        Block(new SwitchStatement(state, NodeList.From(alternatives))))));
                    break;
                case Protected region:
                    if (region.Register)
                    {
                        // catch 和过滤器执行时已退出本层。只有受保护的正文能挂起这一层处理器。
                        var frame = Temporary(activeHandlers.Count == 0 ? "$frame" : "$frame" + activeHandlers.Count);
                        activeHandlers.Add(frame);
                        var guarded = Nested(region.Body);
                        activeHandlers.RemoveAt(activeHandlers.Count - 1);
                        output.Add(SearchableCatch(guarded, region.Handlers, frame, this, imports, Nested));
                        break;
                    }
                    var bodyBlock = Nested(region.Body);
                    var cleanup = region.Cleanup == null ? null : Nested(region.Cleanup);
                    if (region.Fault)
                    {
                        var error = Temporary(CaughtException);
                        var actions = new List<Statement>();
                        if (region.Search)
                            actions.Add(new VariableDeclaration(VariableDeclarationKind.Const,
                                NodeList.From(new VariableDeclarator(Temporary("$unwind"), imports.RuntimeCall(RuntimeOp.UnwindSearch, error)))));
                        actions.Add(cleanup!);
                        if (region.Search)
                            actions.Add(new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.UnwindResume, Temporary("$unwind"))));
                        actions.Add(new ThrowStatement(error));
                        output.Add(new TryStatement(bodyBlock, new CatchClause(error, Block([.. actions])), null));
                        break;
                    }
                    if (region.Search && cleanup != null)
                    {
                        output.Add(SearchBeforeFinally(bodyBlock, cleanup, imports, this));
                        break;
                    }
                    CatchClause? handler = null;
                    if (region.Handlers.Length != 0)
                    {
                        Statement fallback = new ThrowStatement(Temporary(CaughtException));
                        foreach (var arm in region.Handlers.Reverse())
                        {
                            var caught = Nested(arm.Body);
                            fallback = arm.Clause.CatchTypeTag is { } tag
                                ? new IfStatement(Binary(Operator.StrictInequality,
                                    imports.RuntimeCall(RuntimeOp.IsInst, Temporary(CaughtException), Literal(tag)), Null()),
                                    caught, fallback) : caught;
                        }
                        handler = new CatchClause(Temporary(CaughtException), fallback as NestedBlockStatement ?? Block(fallback));
                    }
                    output.Add(new TryStatement(bodyBlock, handler, cleanup));
                    break;
                case MethodStructurer.Operations(var block) operations:
                    Operations(output, block);
                    if (!operations.FallThrough && block.Exit.End is MethodReturn && !block.Terminates) Return(output, block.Exit);
                    break;
                case Sequence(var first, var next):
                    RenderFlow(output, first);
                    RenderFlow(output, next);
                    break;
                case While(var guard, var whileBody):
                    output.Origin = guard.Test.Origin;
                    output.Add(new WhileStatement(Condition(guard.Test, guard.Positive), Nested(whileBody)));
                    break;
                case ForEach(var bindings, var source, var eachBody) each:
                    output.Origin = source.Origin;
                    var iterable = Value(source);
                    // entries() 的二元组由迭代器合成，源字面量自身只有一列。
                    if (!each.Entries && source is ArrayValues rows)
                        Expressions.ObserveIteration(rows, bindings);
                    if (each.Entries) iterable = Invoke(Member(iterable, "entries"));
                    var declaration = bindings is [var item] ? Declare(item, null, true) :
                        new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(new VariableDeclarator(
                            new ArrayPattern(NodeList.From<Node?>(bindings.Select(Name).ToArray())), null)));
                    output.Add(new ForOfStatement(declaration, iterable, Nested(eachBody), each.Await));
                    break;
                case LoopTransfer transfer:
                    output.Add(transfer.Continue ? new ContinueStatement(null) : new BreakStatement(null));
                    break;
                case For(var init, var guard, var step, var forBody):
                    var variable = init.Variable!;
                    output.Origin = init.Origin;
                    StatementOrExpression? initializer;
                    if (variable.LoopScoped) initializer = Declare(variable, Value(init.Value));
                    else if (variable.DeclareAtStore)
                    {
                        WriteStore(output, init);
                        initializer = null;
                    }
                    else initializer = Assign(Name(variable), Value(init.Value));
                    output.Add(new ForStatement(initializer, Condition(guard.Test, guard.Positive),
                        CounterStep(init, guard, step), Nested(forBody)));
                    break;
                case ReturnValue(var expression):
                    output.Origin = expression.Origin;
                    output.Add(new ReturnStatement(ReturnedValue(expression)));
                    break;
                case AssignValue(var store):
                    output.Origin = store.Origin;
                    WriteStore(output, store);
                    break;
                case Choice(var test, var yes, var no):
                    var condition = Condition(test, yes is not null);
                    var consequent = yes ?? no!;
                    var alternate = yes is null ? null : no;
                    // 条件已完成绑定和求值转换。仅布尔字面量可直接选臂，选中的块仍保留词法作用域。
                    // 只有 else 时 Condition 已取反，因此真分支对应原来的 else。
                    if (condition is BooleanLiteral constant)
                    {
                        var selected = constant.Value ? consequent : alternate;
                        if (selected != null) output.Add(Nested(selected));
                    }
                    else if (alternate is not null &&
                        condition is UnaryExpression { Operator: Operator.LogicalNot } invertedCondition)
                        output.Add(new IfStatement(invertedCondition.Argument, Nested(alternate), Alternate(consequent)));
                    else
                        output.Add(new IfStatement(condition, Nested(consequent), alternate is null ? null : Alternate(alternate)));
                    break;
                case Forever(var body):
                    output.Origin = null;
                    var forever = new WhileStatement(ExprBoolean(true), Nested(body));
                    output.Add(forever);
                    break;
                case DoWhile(var body, var test):
                    var loop = new StatementBuilder();
                    RenderFlow(loop, body);
                    output.Origin = loop.Origin;
                    output.Add(new DoWhileStatement(Block([.. loop.Items]), Condition(test, true)));
                    break;
                case Selection selection:
                    var cases = new List<SwitchCase>();
                    int count = selection.Arms.Length;
                    // 只有位于末尾的空分支可以自然退出。中间的空分支仍需隔开下一个有行为的分支。
                    while (count > 0 && ReturnTransform.Empty(selection.Arms[count - 1].Body)) count--;
                    for (int i = 0; i < count; i++)
                    {
                        var arm = selection.Arms[i];
                        bool last = i == count - 1;
                        var writer = new StatementBuilder();
                        if (last || !SameConstantArm(arm, selection.Arms[i + 1]))
                        {
                            RenderFlow(writer, arm.Body);
                            if (arm.Break && !last) writer.Add(new BreakStatement(null));
                        }
                        var statements = SwitchStatements(writer.Items);
                        if (arm.Text != null)
                            foreach (var key in arm.Text)
                                cases.Add(new SwitchCase(key == null ? new NullLiteral("null") : Literal(key), key == arm.Text[^1] ? statements : NodeList.Empty<Statement>()));
                        if (arm.Wide != null)
                            foreach (var key in arm.Wide)
                                cases.Add(new SwitchCase(selection.Selector.ResultType == StackType.Int64 ? BigIntegerValue(key) : FloatingPoint(key), key == arm.Wide[^1] ? statements : NodeList.Empty<Statement>()));
                        foreach (var label in arm.Labels)
                            cases.Add(new SwitchCase(label is int key ? Integer(key) : null,
                                label == arm.Labels[^1] ? statements : NodeList.Empty<Statement>()));
                    }
                    output.Origin = selection.Test.Origin;
                    output.Add(new SwitchStatement(selection.IsString ? Value(selection.Selector) :
                        selection.IsWide ? Value(selection.Selector) : Expressions.SwitchSelector(selection.Selector), NodeList.From(cases)));
                    break;
                default: throw new InvalidOperationException($"Missing statement lowering for {flow.GetType().Name}.");
            }

            Statement Alternate(Flow arm)
            {
                var block = Nested(arm);
                return block.Body is [IfStatement nested] ? nested : block;
            }

            NestedBlockStatement Nested(Flow arm)
            {
                var writer = new StatementBuilder();
                RenderFlow(writer, arm);
                return Block([.. writer.Items]);
            }
        }
    }
}
