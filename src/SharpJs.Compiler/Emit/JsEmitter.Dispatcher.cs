using System.Reflection.Metadata;
using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Ir;

namespace SharpJs.Compiler.Emit;

public static partial class JsEmitter
{
    private static IReadOnlyList<Statement> RenderExceptionDispatcherAst(IrMethod ir, ModuleScope imports, bool isExport)
    {
        var statements = ExceptionDispatcher.Render(ir, imports, isExport);
        if (!imports.HasFilters) return statements;

        // This method owns its two-pass search. A nested native finally must
        // stop here until the dispatcher has checked its own handlers.
        var boundary = new Identifier("$boundary");
        var stop = new ArrowFunctionExpression(NodeList.Empty<Node>(), Integer(0), expression: true, async: false);
        return [
            new VariableDeclaration(VariableDeclarationKind.Const, NodeList.From(
                new VariableDeclarator(boundary, imports.RuntimeCall(RuntimeOp.HandlerEnter, stop)))),
            new TryStatement(Block([.. statements]), null,
                Block(new NonSpecialExpressionStatement(imports.RuntimeCall(RuntimeOp.HandlerLeave, boundary))))
        ];
    }

    private static NestedBlockStatement Block(params Statement[] body) => new(NodeList.From(body));

    /// <summary>
    /// Builds the try/catch dispatcher shell as Acornima nodes. Kept in its own nested class so
    /// statement-builder helpers cannot collide with the general emitter helpers.
    /// </summary>
    private static class ExceptionDispatcher
    {
        // The exception dispatcher shell is authored directly as Acornima nodes. Per-block ops and
        // terminators also enter a StatementBuilder, so no JavaScript text is spliced into this shell.
        private static Identifier Id(string name) => new(name);

        private static StringLiteral StringValue(string text) => new(text, JsQuote(text));

        private static CallExpression CallOf(Expression callee, params Expression[] arguments) =>
            new(callee, NodeList.From(arguments), optional: false);

        private static NullLiteral NullValue() => new("null");

        private static Expression Boolean(bool value) => new BooleanLiteral(value, value ? "true" : "false");

        private static ExpressionStatement ExpressionStatementOf(Expression expression) => new NonSpecialExpressionStatement(expression);

        private static VariableDeclaration Declare(VariableDeclarationKind kind, string name, Expression init) =>
            new(kind, NodeList.From(new[] { new VariableDeclarator(new Identifier(name), init) }));

        private static VariableDeclaration ConstDecl(string name, Expression init) => Declare(VariableDeclarationKind.Const, name, init);

        private static VariableDeclaration LetDecl(string name, Expression init) => Declare(VariableDeclarationKind.Let, name, init);

        private static Statement If(Expression test, Statement consequent, Statement? alternate = null) =>
            new IfStatement(test, consequent, alternate);

        private static Statement While(Expression test, Statement body) => new WhileStatement(test, body);

        private static Statement For(StatementOrExpression? init, Expression? test, Expression? update, Statement body) =>
            new ForStatement(init, test, update, body);

        private static Statement Break() => new BreakStatement(null);

        private static Statement Continue() => new ContinueStatement(null);

        private static Statement Return() => new ReturnStatement(null);

        private static Statement Return(Expression value) => new ReturnStatement(value);

        private static Statement Throw(Expression value) => new ThrowStatement(value);

        private static ArrowFunctionExpression Arrow(string[] parameters, params Statement[] body) =>
            new(NodeList.From(parameters.Select(static p => (Node)new Identifier(p)).ToArray()),
                new FunctionBody(NodeList.From(body), strict: false), expression: false, async: false);

        private static Expression Conditional(Expression test, Expression consequent, Expression alternate) =>
            new ConditionalExpression(test, consequent, alternate);

        private static Expression Indexed(Expression receiver, Expression index) =>
            new MemberExpression(receiver, index, computed: true, optional: false);

        private static Expression Record(params (string Key, Expression Value)[] properties) =>
            new ObjectExpression(NodeList.From(properties.Select(static p => (Node)new ObjectProperty(
                PropertyKind.Init, new Identifier(p.Key), p.Value, computed: false, shorthand: false, method: false)).ToArray()));

        private static ArrayExpression ArrayOf(params Expression[] items) =>
            new(NodeList.From<Expression?>(items.Select(static item => (Expression?)item).ToArray()));

        private static Expression SetTo(Expression target, Expression value) =>
            new AssignmentExpression(Operator.Assignment, target, value);

        private static MemberExpression LengthOf(Expression value) => Member(value, "length");

        private static Expression Last(Expression array) =>
            Indexed(array, Binary(Operator.Subtraction, LengthOf(array), Integer(1)));

        private static Expression Push(Expression array, Expression value) =>
            CallOf(Member(array, "push"), value);

        public static IReadOnlyList<Statement> Render(IrMethod ir, ModuleScope imports, bool isExport)
        {
            var blockOffsetById = new Dictionary<int, int>(ir.Blocks.Length);
            foreach (var b in ir.Blocks) blockOffsetById[b.Id] = b.StartOffset;

            return
            [
                ConstDecl("$regions", RegionsArrayOf(ir)),
                LetDecl("$pc", Integer(0)),
                LetDecl("$ex", NullValue()),
                LetDecl("$curOff", Integer(0)),
                ConstDecl("$pending", ArrayOf()),
                ConstDecl("$handlerEx", ArrayOf()),
                ConstDecl("$filterStack", ArrayOf()),
                ConstDecl("$activeFinally", ArrayOf()),
                EnterCatchHelper(),
                QueueFinallyHelper(),
                UnwindAndEnterHelper(),
                DispatchHelper(imports),
                EndFilterHelper(),
                EndFinallyHelper(),
                LeaveHelper(),
                DispatcherLoop(ir, imports, isExport, blockOffsetById),
            ];
        }

        private static ArrayExpression RegionsArrayOf(IrMethod ir)
        {
            var regions = ir.ExceptionRegions.Select(static r => (Expression)Record(
                ("idx", Integer(r.Index)),
                ("kind", StringValue(r.Kind switch
                {
                    ExceptionRegionKind.Catch => "catch",
                    ExceptionRegionKind.Filter => "filter",
                    ExceptionRegionKind.Finally => "finally",
                    _ => "fault",
                })),
                ("tryStart", Integer(r.TryOffset)),
                ("tryEnd", Integer(r.TryOffset + r.TryLength)),
                ("hStart", Integer(r.HandlerOffset)),
                ("hEnd", Integer(r.HandlerOffset + r.HandlerLength)),
                ("hPc", Integer(r.HandlerBlockId)),
                ("fStart", Integer(r.FilterOffset)),
                ("fPc", Integer(r.FilterBlockId)),
                ("catchType", r.CatchTypeTag is null ? NullValue() : StringValue(r.CatchTypeTag))));
            return ArrayOf(regions.ToArray());
        }

        private static VariableDeclaration EnterCatchHelper() =>
            ConstDecl("$enterCatch", Arrow(
                ["ex", "match"],
                ConstDecl("r", Indexed(Id("$regions"), Id("match"))),
                ExpressionStatementOf(Push(Id("$handlerEx"), Record(
                    ("ex", Id("ex")),
                    ("hStart", Member(Id("r"), "hStart")),
                    ("hEnd", Member(Id("r"), "hEnd"))))),
                ExpressionStatementOf(SetTo(Id("$ex"), Id("ex"))),
                ExpressionStatementOf(SetTo(Id("$pc"), Member(Id("r"), "hPc")))));

        private static VariableDeclaration QueueFinallyHelper()
        {
            var fins = Id("fins");
            return ConstDecl("$queueFinally", Arrow(
                ["fins", "terminalFrame"],
                ConstDecl("baseLen", LengthOf(Id("$pending"))),
                ExpressionStatementOf(Push(Id("$pending"), Id("terminalFrame"))),
                For(
                    LetDecl("k", Binary(Operator.Subtraction, LengthOf(fins), Integer(1))),
                    Binary(Operator.GreaterThanOrEqual, Id("k"), Integer(1)),
                    new UpdateExpression(Operator.Decrement, Id("k"), prefix: false),
                    ExpressionStatementOf(Push(Id("$pending"), Record(
                        ("kind", StringValue("finally")),
                        ("r", Indexed(fins, Id("k"))),
                        ("basePendingLen", Id("baseLen")))))),
                ExpressionStatementOf(Push(Id("$activeFinally"), Record(
                    ("hStart", Member(Indexed(fins, Integer(0)), "hStart")),
                    ("hEnd", Member(Indexed(fins, Integer(0)), "hEnd")),
                    ("basePendingLen", Id("baseLen"))))),
                ExpressionStatementOf(SetTo(Id("$pc"), Member(Indexed(fins, Integer(0)), "hPc")))));
        }

        private static VariableDeclaration UnwindAndEnterHelper()
        {
            var activeFinally = Id("$activeFinally");
            var handlerEx = Id("$handlerEx");
            var regions = Id("$regions");
            var match = Id("match");
            var matchRegionStart = Member(Indexed(regions, match), "hStart");
            var fins = Id("fins");

            Expression RegionContainsMatch(Expression region) => Logical(
                Operator.LogicalAnd,
                Binary(Operator.GreaterThanOrEqual, match, Integer(0)),
                Logical(
                    Operator.LogicalAnd,
                    Binary(Operator.GreaterThanOrEqual, matchRegionStart, Member(region, "hStart")),
                    Binary(Operator.LessThan, matchRegionStart, Member(region, "hEnd"))));

            return ConstDecl("$unwindAndEnter", Arrow(
                ["ex", "match", "off"],
                While(Binary(Operator.GreaterThan, LengthOf(activeFinally), Integer(0)), Block(
                    ConstDecl("af", Last(activeFinally)),
                    If(RegionContainsMatch(Id("af")), Break()),
                    ExpressionStatementOf(CallOf(Member(activeFinally, "pop"))),
                    ExpressionStatementOf(SetTo(LengthOf(Id("$pending")), Member(Id("af"), "basePendingLen"))))),
                While(Binary(Operator.GreaterThan, LengthOf(handlerEx), Integer(0)), Block(
                    ConstDecl("h", Last(handlerEx)),
                    If(RegionContainsMatch(Id("h")), Break()),
                    ExpressionStatementOf(CallOf(Member(handlerEx, "pop"))))),
                ConstDecl("fins", ArrayOf()),
                For(
                    LetDecl("i", Integer(0)),
                    Binary(Operator.LessThan, Id("i"), LengthOf(regions)),
                    new UpdateExpression(Operator.Increment, Id("i"), prefix: false),
                    Block(
                        ConstDecl("r", Indexed(regions, Id("i"))),
                        If(Logical(
                                Operator.LogicalAnd,
                                Logical(
                                    Operator.LogicalOr,
                                    Binary(Operator.StrictEquality, Member(Id("r"), "kind"), StringValue("finally")),
                                    Binary(Operator.StrictEquality, Member(Id("r"), "kind"), StringValue("fault"))),
                                Logical(
                                    Operator.LogicalAnd,
                                    Logical(
                                        Operator.LogicalAnd,
                                        Binary(Operator.GreaterThanOrEqual, Id("off"), Member(Id("r"), "tryStart")),
                                        Binary(Operator.LessThan, Id("off"), Member(Id("r"), "tryEnd"))),
                                    Logical(
                                        Operator.LogicalOr,
                                        Binary(Operator.LessThan, match, Integer(0)),
                                        Binary(Operator.LessThan, Member(Id("r"), "idx"), match)))),
                            ExpressionStatementOf(Push(fins, Id("r")))))),
                If(Binary(Operator.StrictEquality, LengthOf(fins), Integer(0)), Block(
                    If(Binary(Operator.LessThan, match, Integer(0)), Throw(Id("ex"))),
                    ExpressionStatementOf(CallOf(Id("$enterCatch"), Id("ex"), match)),
                    Return())),
                ExpressionStatementOf(CallOf(Id("$queueFinally"), fins, Record(
                    ("kind", StringValue("enter")),
                    ("ex", Id("ex")),
                    ("match", match))))));
        }

        private static VariableDeclaration DispatchHelper(ModuleScope imports)
        {
            var filterStack = Id("$filterStack");
            var regions = Id("$regions");
            var activeF = Id("activeF");
            var i = Id("i");
            var r = Id("r");
            var inFilter = Id("inFilter");
            var fins = Id("fins");

            var activeFStart = Member(activeF, "fStart");
            var activeFEnd = Member(activeF, "fEnd");

            Expression KindIs(Expression region, string kind) =>
                Binary(Operator.StrictEquality, Member(region, "kind"), StringValue(kind));
            Expression IsFinallyOrFault(Expression region) =>
                Logical(Operator.LogicalOr, KindIs(region, "finally"), KindIs(region, "fault"));
            Expression CoversOffset(Expression region) =>
                Logical(Operator.LogicalAnd,
                    Binary(Operator.GreaterThanOrEqual, Id("off"), Member(region, "tryStart")),
                    Binary(Operator.LessThan, Id("off"), Member(region, "tryEnd")));
            Expression OutsideActiveFilter(Expression region, string start, string end) =>
                Logical(Operator.LogicalOr,
                    Binary(Operator.LessThan, Member(region, start), activeFStart),
                    Binary(Operator.GreaterThan, Member(region, end), activeFEnd));

            return ConstDecl("$dispatch", Arrow(
                ["err", "off", "startIdx"],
                ConstDecl("activeF", Conditional(
                    Binary(Operator.GreaterThan, LengthOf(filterStack), Integer(0)),
                    Last(filterStack),
                    NullValue())),
                ConstDecl("inFilter", Logical(
                    Operator.LogicalAnd,
                    Binary(Operator.StrictInequality, activeF, NullValue()),
                    Logical(
                        Operator.LogicalAnd,
                        Binary(Operator.GreaterThanOrEqual, Id("off"), activeFStart),
                        Binary(Operator.LessThan, Id("off"), activeFEnd)))),
                For(
                    LetDecl("i", Id("startIdx")),
                    Binary(Operator.LessThan, i, LengthOf(regions)),
                    new UpdateExpression(Operator.Increment, i, prefix: false),
                    Block(
                        ConstDecl("r", Indexed(regions, i)),
                        If(Logical(Operator.LogicalAnd, inFilter,
                                OutsideActiveFilter(r, "tryStart", "tryEnd")),
                            Continue()),
                        If(Logical(Operator.LogicalOr,
                                Binary(Operator.LessThan, Id("off"), Member(r, "tryStart")),
                                Binary(Operator.GreaterThanOrEqual, Id("off"), Member(r, "tryEnd"))),
                            Continue()),
                        If(KindIs(r, "catch"), Block(
                                If(Logical(
                                        Operator.LogicalOr,
                                        Binary(Operator.StrictEquality, Member(r, "catchType"), NullValue()),
                                        Binary(Operator.StrictInequality,
                                            imports.RuntimeCall(RuntimeOp.IsInst, Id("err"), Member(r, "catchType")), NullValue())),
                                    Block(
                                        ExpressionStatementOf(CallOf(Id("$unwindAndEnter"), Id("err"), i, Id("off"))),
                                        Return()))),
                            If(KindIs(r, "filter"), Block(
                                ExpressionStatementOf(Push(filterStack, Record(
                                    ("ex", Id("err")),
                                    ("off", Id("off")),
                                    ("rIdx", i),
                                    ("fStart", Member(r, "fStart")),
                                    ("fEnd", Member(r, "hStart"))))),
                                ExpressionStatementOf(SetTo(Id("$ex"), Id("err"))),
                                ExpressionStatementOf(SetTo(Id("$pc"), Member(r, "fPc"))),
                                Return()))))),
                If(inFilter, Block(
                    While(Binary(Operator.GreaterThan, LengthOf(Id("$activeFinally")), Integer(0)), Block(
                        ConstDecl("af", Last(Id("$activeFinally"))),
                        If(OutsideActiveFilter(Id("af"), "hStart", "hEnd"), Break()),
                        ExpressionStatementOf(CallOf(Member(Id("$activeFinally"), "pop"))),
                        ExpressionStatementOf(SetTo(LengthOf(Id("$pending")), Member(Id("af"), "basePendingLen"))))),
                    While(Binary(Operator.GreaterThan, LengthOf(Id("$handlerEx")), Integer(0)), Block(
                        ConstDecl("h", Last(Id("$handlerEx"))),
                        If(OutsideActiveFilter(Id("h"), "hStart", "hEnd"), Break()),
                        ExpressionStatementOf(CallOf(Member(Id("$handlerEx"), "pop"))))),
                    ConstDecl("fins", ArrayOf()),
                    For(
                        LetDecl("i", Integer(0)),
                        Binary(Operator.LessThan, i, LengthOf(regions)),
                        new UpdateExpression(Operator.Increment, i, prefix: false),
                        Block(
                            ConstDecl("r", Indexed(regions, i)),
                            If(Logical(
                                    Operator.LogicalAnd,
                                    IsFinallyOrFault(r),
                                    Logical(
                                        Operator.LogicalAnd,
                                        Logical(
                                            Operator.LogicalAnd,
                                            Binary(Operator.GreaterThanOrEqual, Member(r, "tryStart"), activeFStart),
                                            Binary(Operator.LessThanOrEqual, Member(r, "tryEnd"), activeFEnd)),
                                        CoversOffset(r))),
                                ExpressionStatementOf(Push(fins, r))))),
                    If(Binary(Operator.StrictEquality, LengthOf(fins), Integer(0)), Block(
                        ExpressionStatementOf(CallOf(Id("$endFilter"), Integer(0))),
                        Return())),
                    ExpressionStatementOf(CallOf(Id("$queueFinally"), fins, Record(("kind", StringValue("filterFail"))))),
                    Return())),
                ExpressionStatementOf(CallOf(Id("$unwindAndEnter"), Id("err"),
                    Unary(Operator.UnaryNegation, Integer(1)), Id("off")))));
        }

        private static VariableDeclaration EndFilterHelper()
        {
            var ft = Id("ft");
            return ConstDecl("$endFilter", Arrow(
                ["val"],
                ConstDecl("ft", CallOf(Member(Id("$filterStack"), "pop"))),
                If(Binary(Operator.StrictInequality, Binary(Operator.BitwiseOr, Id("val"), Integer(0)), Integer(0)),
                    ExpressionStatementOf(CallOf(Id("$unwindAndEnter"), Member(ft, "ex"), Member(ft, "rIdx"), Member(ft, "off"))),
                    ExpressionStatementOf(CallOf(Id("$dispatch"), Member(ft, "ex"), Member(ft, "off"),
                        Binary(Operator.Addition, Member(ft, "rIdx"), Integer(1)))))));
        }

        private static VariableDeclaration EndFinallyHelper()
        {
            var frame = Id("frame");
            var activeFinally = Id("$activeFinally");
            return ConstDecl("$endFinally", Arrow(
                [],
                ExpressionStatementOf(CallOf(Member(activeFinally, "pop"))),
                ConstDecl("frame", CallOf(Member(Id("$pending"), "pop"))),
                If(Binary(Operator.StrictEquality, Member(frame, "kind"), StringValue("finally")), Block(
                        ExpressionStatementOf(Push(activeFinally, Record(
                            ("hStart", Member(Member(frame, "r"), "hStart")),
                            ("hEnd", Member(Member(frame, "r"), "hEnd")),
                            ("basePendingLen", Member(frame, "basePendingLen"))))),
                        ExpressionStatementOf(SetTo(Id("$pc"), Member(Member(frame, "r"), "hPc")))),
                    If(Binary(Operator.StrictEquality, Member(frame, "kind"), StringValue("leave")), Block(
                            ExpressionStatementOf(SetTo(Id("$pc"), Member(frame, "pc")))),
                        If(Binary(Operator.StrictEquality, Member(frame, "kind"), StringValue("filterFail")), Block(
                                ExpressionStatementOf(CallOf(Id("$endFilter"), Integer(0)))),
                            Block(
                                If(Binary(Operator.LessThan, Member(frame, "match"), Integer(0)), Throw(Member(frame, "ex"))),
                                ExpressionStatementOf(CallOf(Id("$enterCatch"), Member(frame, "ex"), Member(frame, "match")))))))));
        }

        private static VariableDeclaration LeaveHelper()
        {
            var handlerEx = Id("$handlerEx");
            var regions = Id("$regions");
            var fins = Id("fins");
            var h = Id("h");
            var r = Id("r");
            var targetOff = Id("targetOff");
            var leaveOff = Id("leaveOff");
            return ConstDecl("$leave", Arrow(
                ["targetPc", "targetOff", "leaveOff"],
                While(Binary(Operator.GreaterThan, LengthOf(handlerEx), Integer(0)), Block(
                    ConstDecl("h", Last(handlerEx)),
                    If(Logical(
                            Operator.LogicalAnd,
                            Logical(
                                Operator.LogicalAnd,
                                Binary(Operator.GreaterThanOrEqual, leaveOff, Member(h, "hStart")),
                                Binary(Operator.LessThan, leaveOff, Member(h, "hEnd"))),
                            Logical(
                                Operator.LogicalOr,
                                Binary(Operator.LessThan, targetOff, Member(h, "hStart")),
                                Binary(Operator.GreaterThanOrEqual, targetOff, Member(h, "hEnd")))),
                        ExpressionStatementOf(CallOf(Member(handlerEx, "pop"))),
                        Break()))),
                ConstDecl("fins", ArrayOf()),
                For(
                    LetDecl("i", Integer(0)),
                    Binary(Operator.LessThan, Id("i"), LengthOf(regions)),
                    new UpdateExpression(Operator.Increment, Id("i"), prefix: false),
                    Block(
                        ConstDecl("r", Indexed(regions, Id("i"))),
                        If(Logical(
                                Operator.LogicalAnd,
                                Binary(Operator.StrictEquality, Member(r, "kind"), StringValue("finally")),
                                Logical(
                                    Operator.LogicalAnd,
                                    Logical(
                                        Operator.LogicalAnd,
                                        Binary(Operator.GreaterThanOrEqual, leaveOff, Member(r, "tryStart")),
                                        Binary(Operator.LessThan, leaveOff, Member(r, "tryEnd"))),
                                    Logical(
                                        Operator.LogicalOr,
                                        Binary(Operator.LessThan, targetOff, Member(r, "tryStart")),
                                        Binary(Operator.GreaterThanOrEqual, targetOff, Member(r, "tryEnd"))))),
                            ExpressionStatementOf(Push(fins, r))))),
                If(Binary(Operator.StrictEquality, LengthOf(fins), Integer(0)), Block(
                    ExpressionStatementOf(SetTo(Id("$pc"), Id("targetPc"))),
                    Return())),
                ExpressionStatementOf(CallOf(Id("$queueFinally"), fins, Record(
                    ("kind", StringValue("leave")),
                    ("pc", Id("targetPc")))))));
        }

        private static Statement DispatcherLoop(IrMethod ir, ModuleScope imports, bool isExport, IReadOnlyDictionary<int, int> blockOffsetById)
        {
            var cases = new List<SwitchCase>(ir.Blocks.Length);
            foreach (var block in ir.Blocks)
            {
                var w = new StatementBuilder();
                w.Add(ExpressionStatementOf(SetTo(Id("$curOff"), Integer(block.StartOffset))));
                RenderOperations(w, block, imports);
                var lastOp = block.Ops.Length > 0 ? block.Ops[^1] : null;
                if (lastOp is IrEndFinally or IrEndFilter) w.Add(Break());
                else if (lastOp is not (IrThrow or IrRethrow))
                    RenderTerminator(w, block.Terminator, ir.ReturnMarshal, isExport, inDispatcher: true, blockOffsetById);
                cases.Add(new SwitchCase(Integer(block.Id), NodeList.From<Statement>(Block([.. w.Items]))));
            }
            return While(Boolean(true), Block(new TryStatement(
                Block(new SwitchStatement(Id("$pc"), NodeList.From(cases.ToArray()))),
                new CatchClause(Id("$err"), Block(ExpressionStatementOf(CallOf(Id("$dispatch"), Id("$err"), Id("$curOff"), Integer(0))))),
                null)));
        }
    }
}
