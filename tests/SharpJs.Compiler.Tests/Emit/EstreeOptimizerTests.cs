using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class EstreeOptimizerTests
{
    private static Module Parse(string source) => new Parser().ParseModule(source);

    private static Module Optimize(string source) => EstreeOptimizer.Optimize(Parse(source));

    private static FunctionDeclaration Function(Module module, string name) =>
        module.Body.OfType<FunctionDeclaration>().Single(function => function.Id?.Name == name);

    [Theory]
    [InlineData("??", Operator.NullishCoalescing)]
    [InlineData("||", Operator.LogicalOr)]
    [InlineData("&&", Operator.LogicalAnd)]
    public void ShortCircuitChainsKeepOrderAndOperandLocations(string token, Operator expected)
    {
        var module = Parse($$"""
            function f() {
              return a() {{token}} (b() {{token}} (c() {{token}} d()));
            }
            """);
        var original = Assert.IsType<LogicalExpression>(
            Assert.Single(Function(module, "f").Body.Body.OfType<ReturnStatement>()).Argument);
        var source = original.Right.UserData = new object();
        var last = Assert.IsType<LogicalExpression>(
            Assert.Single(Function(EstreeOptimizer.Optimize(module), "f").Body.Body.OfType<ReturnStatement>()).Argument);
        var middle = Assert.IsType<LogicalExpression>(last.Left);
        var first = Assert.IsType<LogicalExpression>(middle.Left);
        Assert.All(new[] { first, middle, last }, item => Assert.Equal(expected, item.Operator));
        Assert.Same(source, first.Right.UserData);
        Assert.Equal(["a", "b", "c", "d"], new[] { first.Left, first.Right, middle.Right, last.Right }
            .Select(e => Assert.IsType<Identifier>(Assert.IsType<CallExpression>(e).Callee).Name));
    }

    [Fact]
    public void MixedShortCircuitTestsDoNotMoveTheFallback()
    {
        var module = Optimize("function f(a, b) { return a ?? (b && (c() || d())); }");
        Assert.True(Assert.Single(Function(module, "f").Body.Body.OfType<ReturnStatement>()).Argument is
            LogicalExpression { Operator: Operator.NullishCoalescing, Right: LogicalExpression
                { Operator: Operator.LogicalAnd, Right: LogicalExpression { Operator: Operator.LogicalOr } } });
    }

    [Theory]
    [InlineData("+", Operator.AdditionAssignment)]
    [InlineData("-", Operator.SubtractionAssignment)]
    [InlineData("*", Operator.MultiplicationAssignment)]
    [InlineData("/", Operator.DivisionAssignment)]
    [InlineData("%", Operator.RemainderAssignment)]
    [InlineData("|", Operator.BitwiseOrAssignment)]
    [InlineData("&", Operator.BitwiseAndAssignment)]
    [InlineData("^", Operator.BitwiseXorAssignment)]
    [InlineData("<<", Operator.LeftShiftAssignment)]
    [InlineData(">>", Operator.RightShiftAssignment)]
    [InlineData(">>>", Operator.UnsignedRightShiftAssignment)]
    [InlineData("**", Operator.Assignment)]
    public void CompoundAssignmentPreservesLocalIdentityAndOneRightHandCall(string token, Operator expected)
    {
        var module = Optimize($$"""
            function f(input) {
              let other, local = input;
              local = local {{token}} next();
              input = input {{token}} next();
              global = global {{token}} next();
              obj[key()] = obj[key()] {{token}} next();
            }
            """);
        var writes = Function(module, "f").Body.Body.OfType<ExpressionStatement>()
            .Select(s => Assert.IsType<AssignmentExpression>(s.Expression)).ToArray();
        Assert.Equal([expected, expected, Operator.Assignment, Operator.Assignment], writes.Select(w => w.Operator));
        foreach (var write in writes)
        {
            var right = write.Operator == Operator.Assignment
                ? Assert.IsType<NonLogicalBinaryExpression>(write.Right).Right : write.Right;
            Assert.Equal("next", Assert.IsType<Identifier>(Assert.IsType<CallExpression>(right).Callee).Name);
        }
    }

    [Fact]
    public void ABooleanAsAnIntegerCanOnlyLoseItsProjectionAtAProvenBooleanUse()
    {
        var module = Optimize("""
            function f(x) {
              return [1 === ((x > 0) | 0), 1 !== ((x > 0) | 0), 1 === (x | 0),
                x ? true : false, x ? false : true, (x > 0) ? true : false,
                !(x ? 1 : 0), 1.5 | 0, (x & 7n) | 0];
            }
            """);
        var values = Assert.IsType<ArrayExpression>(Assert.IsType<ReturnStatement>(
            Assert.Single(Function(module, "f").Body.Body)).Argument).Elements;
        Assert.Equal(Operator.GreaterThan, Assert.IsType<NonLogicalBinaryExpression>(values[0]).Operator);
        Assert.Equal(Operator.LogicalNot, Assert.IsType<NonUpdateUnaryExpression>(values[1]).Operator);
        Assert.Equal(Operator.StrictEquality, Assert.IsType<NonLogicalBinaryExpression>(values[2]).Operator);
        Assert.True(values[3] is NonUpdateUnaryExpression { Operator: Operator.LogicalNot,
            Argument: NonUpdateUnaryExpression { Operator: Operator.LogicalNot, Argument: Identifier { Name: "x" } } });
        foreach (var index in new[] { 4, 6 })
            Assert.True(values[index] is NonUpdateUnaryExpression { Operator: Operator.LogicalNot, Argument: Identifier { Name: "x" } });
        Assert.Equal(Operator.GreaterThan, Assert.IsType<NonLogicalBinaryExpression>(values[5]).Operator);
        // 浮点截断和混合 BigInt 的 TypeError 都可观察，必须保留 | 0。
        Assert.All(values.Skip(7), v => Assert.Equal(Operator.BitwiseOr, Assert.IsType<NonLogicalBinaryExpression>(v).Operator));
    }

    [Fact]
    public void LiteralGuardsPreserveLazyEffectsAndUnboundMethodCalls()
    {
        var module = Optimize("""
            function f(obj) {
              return [1 === 1 && obj.read() > 0, 1 !== 1 || obj.next() === 2,
                1 === 2 && obj.skip(), 2 !== 3 || obj.skip(), (true && obj.run)(), false && obj.skip()];
            }
            """);
        var values = Assert.IsType<ArrayExpression>(Assert.IsType<ReturnStatement>(
            Assert.Single(Function(module, "f").Body.Body)).Argument).Elements;
        Assert.Equal(Operator.GreaterThan, Assert.IsType<NonLogicalBinaryExpression>(values[0]).Operator);
        Assert.Equal(Operator.StrictEquality, Assert.IsType<NonLogicalBinaryExpression>(values[1]).Operator);
        Assert.False(Assert.IsType<BooleanLiteral>(values[2]).Value);
        Assert.True(Assert.IsType<BooleanLiteral>(values[3]).Value);
        Assert.IsType<LogicalExpression>(Assert.IsType<CallExpression>(values[4]).Callee);
        Assert.False(Assert.IsType<BooleanLiteral>(values[5]).Value);
    }

    [Fact]
    public void BigIntLiteralsOnlyReplaceOneIntegralArgumentOfTheGlobalConversion()
    {
        var module = Parse("function f() { return [BigInt(64), BigInt(-2), BigInt(0.5), BigInt(1, effect()), BigInt(3)]; }");
        static Expression?[] Results(Module module) => Assert.IsType<ArrayExpression>(Assert.IsType<ReturnStatement>(
            Assert.Single(Function(module, "f").Body.Body)).Argument).Elements.ToArray();
        foreach (var call in Results(module).Take(4).Cast<CallExpression>())
            JsGlobal.Mark(Assert.IsType<Identifier>(call.Callee));
        var values = Results(EstreeOptimizer.Optimize(module));
        Assert.Equal(64, (int)Assert.IsType<BigIntLiteral>(values[0]).Value);
        var negative = Assert.IsType<NonUpdateUnaryExpression>(values[1]);
        Assert.Equal(Operator.UnaryNegation, negative.Operator);
        Assert.Equal(2, (int)Assert.IsType<BigIntLiteral>(negative.Argument).Value);
        Assert.All(values.Skip(2), expression => Assert.IsType<CallExpression>(expression));
    }

    [Fact]
    public void OnlyTheBoundGlobalBooleanCallIsAlreadyNormalized()
    {
        var call = Assert.IsType<CallExpression>(new Parser().ParseExpression("Boolean(flag)"));
        Assert.False(JsEmitter.IsBooleanExpression(call));
        JsGlobal.Mark(Assert.IsType<Identifier>(call.Callee));
        Assert.True(JsEmitter.IsBooleanExpression(call));
        var number = Assert.IsType<CallExpression>(new Parser().ParseExpression("Number(flag)"));
        JsGlobal.Mark(Assert.IsType<Identifier>(number.Callee));
        Assert.False(JsEmitter.IsBooleanExpression(number));
    }

    [Fact]
    public void CollapsesNullableConditionalIntoNullishCoalescing()
    {
        var module = Optimize("""
            function f(value, fallback) {
              return (value ?? null) !== null ? value ?? 0 : fallback;
            }
            """);
        var ret = Assert.IsType<ReturnStatement>(Assert.Single(Function(module, "f").Body.Body));
        var coalesce = Assert.IsType<LogicalExpression>(ret.Argument);
        Assert.Equal(Operator.NullishCoalescing, coalesce.Operator);
        Assert.Equal("fallback", Assert.IsType<Identifier>(coalesce.Right).Name);
    }

    [Fact]
    public void LocalValueIsReadOnceAndCallsOnTheMissingBranchStayLazy()
    {
        var module = Optimize("""
            function f(read, missing) {
              const value = read();
              return (value ?? null) === null ? missing() : value ?? skip();
            }
            function g(read, missing) { return (read() ?? null) ?? missing(); }
            """);
        var f = Function(module, "f");
        Assert.Equal(2, f.Body.Body.Count);
        Assert.True(Assert.IsType<ReturnStatement>(f.Body.Body[1]).Argument is LogicalExpression {
            Operator: Operator.NullishCoalescing, Left: Identifier { Name: "value" },
            Right: CallExpression { Callee: Identifier { Name: "missing" } } });
        Assert.True(Assert.IsType<ReturnStatement>(Assert.Single(Function(module, "g").Body.Body)).Argument is
            LogicalExpression { Operator: Operator.NullishCoalescing, Left: CallExpression { Callee: Identifier { Name: "read" } },
                Right: CallExpression { Callee: Identifier { Name: "missing" } } });
    }

    [Fact]
    public void PreservesEvaluationWhenSimplifiedBranchDependsOnEffect()
    {
        var module = Optimize("""
            function f(test, value) {
              return test ? value : value;
            }
            """);
        var ret = Assert.IsType<ReturnStatement>(Assert.Single(Function(module, "f").Body.Body));
        var sequence = Assert.IsType<SequenceExpression>(ret.Argument);
        Assert.Equal(2, sequence.Expressions.Count);
        Assert.IsType<Identifier>(sequence.Expressions[0]);
        Assert.IsType<Identifier>(sequence.Expressions[1]);
    }

    [Fact]
    public void RemovesOnlyProvenNumericBitwiseCoercion()
    {
        var module = Optimize("""
            function f(value) {
              return (value & 7) | 0;
            }
            """);
        var function = Function(module, "f");
        Assert.Single(function.Body.Body);
        var ret = Assert.IsType<ReturnStatement>(function.Body.Body[0]);
        Assert.IsType<NonLogicalBinaryExpression>(ret.Argument);
        Assert.Equal(Operator.BitwiseAnd, ((BinaryExpression)ret.Argument!).Operator);
    }

    [Fact]
    public void BooleanLiteralConversionsRespectNonzeroValues()
    {
        var module = Optimize("function f() { return [!!0, !!1, !!2, !true, !false]; }");
        var values = Assert.IsType<ArrayExpression>(Assert.IsType<ReturnStatement>(
            Assert.Single(Function(module, "f").Body.Body)).Argument).Elements;
        Assert.Equal([false, true, true, false, true], values.Select(v => Assert.IsType<BooleanLiteral>(v).Value));
    }

    [Fact]
    public void BooleanRoundTripsKeepOneReadAndIntegerConsumersStillReceiveNumbers()
    {
        var module = Optimize("""
            function f(read) {
              return [
                ((read() === 3) | 0) !== 0,
                0 === ((read() !== 3) | 0),
                ((read() === 3 ? 1 : 0) | 0) === 1,
                !!(read() === 3 ? 1 : 0),
                read() === 3 ? true : false,
                ((read() === 3) | 0) !== 0 ? 1 : 0,
                (read() === 3 ? 1 : 0) | 0,
                !!(read() < 3)
              ];
            }
            """);
        var values = Assert.IsType<ArrayExpression>(Assert.IsType<ReturnStatement>(
            Assert.Single(Function(module, "f").Body.Body)).Argument).Elements;
        Assert.Equal(8, values.Count);
        Assert.All(values.Take(5), v => Assert.True(v is NonLogicalBinaryExpression { Operator: Operator.StrictEquality,
            Left: CallExpression { Callee: Identifier { Name: "read" } }, Right: NumericLiteral { Value: 3 } }));
        Assert.All(values.Skip(5).Take(2), v => Assert.True(v is ConditionalExpression
            { Test: NonLogicalBinaryExpression { Operator: Operator.StrictEquality, Left: CallExpression },
              Consequent: NumericLiteral { Value: 1 }, Alternate: NumericLiteral { Value: 0 } }));
        Assert.True(values[7] is NonLogicalBinaryExpression { Operator: Operator.LessThan, Left: CallExpression });
    }

    [Fact]
    public void ConvertsSelfAssignmentToCompoundAssignment()
    {
        var module = Optimize("""
            function f(value) {
              value = value + 1;
            }
            """);
        var statement = Assert.IsType<NonSpecialExpressionStatement>(
            Assert.Single(Function(module, "f").Body.Body));
        var assignment = Assert.IsType<AssignmentExpression>(statement.Expression);
        Assert.Equal(Operator.AdditionAssignment, assignment.Operator);
        Assert.IsType<NumericLiteral>(assignment.Right);
    }

    [Fact]
    public void DoesNotAssumeThisIsNonNullOrChangeCallReceiver()
    {
        var module = Optimize("""
            function f() {
              return this.EnsureNotNull().Value;
            }
            """);
        var ret = Assert.IsType<ReturnStatement>(Assert.Single(Function(module, "f").Body.Body));
        var member = Assert.IsType<MemberExpression>(ret.Argument);
        var call = Assert.IsType<CallExpression>(member.Object);
        Assert.IsType<ThisExpression>(Assert.IsType<MemberExpression>(call.Callee).Object);
    }

    [Theory]
    [InlineData("undefined === null ? 1 : 2")]
    [InlineData("x ?? null")]
    [InlineData("x !== null ? x : 3")]
    [InlineData("x != null ? x : 3")]
    [InlineData("x == null ? 3 : x")]
    [InlineData("(external ?? null) === null ? 3 : external")]
    [InlineData("(x.value ?? null) !== null ? x.value : 3")]
    [InlineData("x.value != null ? x.value : 3")]
    [InlineData("(x & y) | 0")]
    [InlineData("(x | 0) === 1")]
    [InlineData("(x | 0) !== 0")]
    [InlineData("((x < y) | 0) === 2")]
    [InlineData("((x < y) | 0) === true")]
    [InlineData("!(x < y)")]
    [InlineData("(x && y) | 0")]
    [InlineData("((x ? 1 : 2) | 0) !== 0")]
    [InlineData("x && y()")]
    [InlineData("!!x")]
    [InlineData("(0, x.method)()")]
    [InlineData("x['1key']")]
    [InlineData("x['__proto__-x']")]
    [InlineData("x['#secret']")]
    [InlineData("x[y()]")]
    [InlineData("1['toString']()")]
    [InlineData("(x ?? null) == 'test'")]
    [InlineData("(x ?? null) === null")]
    [InlineData("(x ?? null) === (y ?? null)")]
    [InlineData("(x ?? y()) === 'test'")]
    [InlineData("(x ?? y())?.value")]
    [InlineData("(x.f ?? null)?.()")]
    [InlineData("(x ?? null).value")]
    public void PreservesObservableOperationsAndReusesUnchangedTrees(string expression)
    {
        var input = Parse($"function f(x,y) {{ return {expression}; }}");
        Assert.Same(input, EstreeOptimizer.Optimize(input));
    }

    [Theory]
    [InlineData("$slot", "get()")]
    [InlineData("default", "get()")]
    [InlineData("Array", "get()")]
    [InlineData("$slot", "(get() ?? null)")]
    [InlineData("default", "(get() ?? null)")]
    [InlineData("Array", "(get() ?? null)")]
    public void LiteralKeysKeepOptionalCallsAndReceivers(string key, string receiver)
    {
        var module = Optimize($"function f(get) {{ return {receiver}?.['{key}'](); }}");
        var chain = Assert.IsType<ChainExpression>(Assert.IsType<ReturnStatement>(
            Assert.Single(Function(module, "f").Body.Body)).Argument);
        var member = Assert.IsType<MemberExpression>(Assert.IsType<CallExpression>(chain.Expression).Callee);
        Assert.True(member.Optional);
        Assert.False(member.Computed);
        Assert.Equal(key, Assert.IsType<Identifier>(member.Property).Name);
        Assert.Equal("get", Assert.IsType<Identifier>(Assert.IsType<CallExpression>(member.Object).Callee).Name);
    }

    [Fact]
    public void OptionalComputedKeyRemainsLazyAfterReceiverNormalization()
    {
        var module = Optimize("function f(read, key) { return (read() ?? null)?.[key()]; }");
        var chain = Assert.IsType<ChainExpression>(Assert.IsType<ReturnStatement>(
            Assert.Single(Function(module, "f").Body.Body)).Argument);
        var member = Assert.IsType<MemberExpression>(chain.Expression);
        Assert.True(member.Optional);
        Assert.True(member.Computed);
        Assert.Equal("read", Assert.IsType<Identifier>(Assert.IsType<CallExpression>(member.Object).Callee).Name);
        Assert.Equal("key", Assert.IsType<Identifier>(Assert.IsType<CallExpression>(member.Property).Callee).Name);
    }

    [Fact]
    public void StrictComparisonWithANonNullLiteralKeepsOneReadOnEitherSide()
    {
        var module = Optimize("""
            function f(a, b) { return (a() ?? null) === ("ok" ?? null) && 3 !== (b() ?? null); }
            """);
        var and = Assert.IsType<LogicalExpression>(Assert.IsType<ReturnStatement>(
            Assert.Single(Function(module, "f").Body.Body)).Argument);
        Assert.True(and.Left is NonLogicalBinaryExpression { Operator: Operator.StrictEquality,
            Left: CallExpression { Callee: Identifier { Name: "a" } }, Right: StringLiteral { Value: "ok" } });
        Assert.True(and.Right is NonLogicalBinaryExpression { Operator: Operator.StrictInequality,
            Left: NumericLiteral { Value: 3 }, Right: CallExpression { Callee: Identifier { Name: "b" } } });
    }

    [Fact]
    public void FallbackOnlyReplacesNullAndKeepsShadowedConversionsAndNegativeZero()
    {
        var module = Optimize("""
            function a(test, miss) { return (test() ? "ok" : null) ?? miss(); }
            function b(test, miss) { return (test() ? null : 0) ?? miss(); }
            function c(String, miss) { return String.fromCharCode(97) ?? miss(); }
            function d() { return -0 | 0; }
            function e() { return -1 | 0; }
            """);
        Expression Result(string name) => Assert.IsType<ReturnStatement>(
            Assert.Single(Function(module, name).Body.Body)).Argument!;
        Assert.True(Result("a") is ConditionalExpression { Test: CallExpression, Consequent: StringLiteral,
            Alternate: CallExpression { Callee: Identifier { Name: "miss" } } });
        Assert.True(Result("b") is ConditionalExpression { Test: CallExpression, Alternate: NumericLiteral { Value: 0 },
            Consequent: CallExpression { Callee: Identifier { Name: "miss" } } });
        Assert.IsType<LogicalExpression>(Result("c"));
        Assert.Equal(Operator.BitwiseOr, Assert.IsType<NonLogicalBinaryExpression>(Result("d")).Operator);
        Assert.Equal(Operator.UnaryNegation, Assert.IsType<NonUpdateUnaryExpression>(Result("e")).Operator);
    }

    [Fact]
    public void KeepsOuterFallbackAndOriginsWhenAnInnerDefaultIsUnreachable()
    {
        var input = Parse("function f(x) { return ((x ?? null) === null ? y() : x ?? skip()) ?? z(); }");
        var marker = new object();
        Function(input, "f").Body.Body[0].UserData = marker;
        var result = EstreeOptimizer.Optimize(input);
        var ret = Assert.IsType<ReturnStatement>(Assert.Single(Function(result, "f").Body.Body));
        Assert.Same(marker, ret.UserData);
        var outer = Assert.IsType<LogicalExpression>(ret.Argument);
        Assert.Equal("z", Assert.IsType<Identifier>(Assert.IsType<CallExpression>(outer.Right).Callee).Name);
        var inner = Assert.IsType<LogicalExpression>(outer.Left);
        Assert.Equal("y", Assert.IsType<Identifier>(Assert.IsType<CallExpression>(inner.Right).Callee).Name);
    }
}
