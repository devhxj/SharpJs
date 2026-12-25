using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Emit;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class EstreeOptimizerTests
{
    private static Module Parse(string source) => new Parser().ParseModule(source);

    private static Module Optimize(string source) => EstreeOptimizer.Optimize(Parse(source));

    private static FunctionDeclaration Function(Module module, string name) =>
        module.Body.OfType<FunctionDeclaration>().Single(function => function.Id?.Name == name);

    [Fact]
    public void CollapsesNullableConditionalIntoNullishCoalescing()
    {
        var module = Optimize("""
            function f(value, fallback) {
              return value != null ? value ?? 0 : fallback;
            }
            """);
        var ret = Assert.IsType<ReturnStatement>(Assert.Single(Function(module, "f").Body.Body));
        var coalesce = Assert.IsType<LogicalExpression>(ret.Argument);
        Assert.Equal(Operator.NullishCoalescing, coalesce.Operator);
        Assert.Equal("fallback", Assert.IsType<Identifier>(coalesce.Right).Name);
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
    public void DoesNotRewriteExternalAssetSubtree()
    {
        var parsed = Parse("""
            function asset(value) {
              return (value & 7) | 0;
            }
            """);
        var asset = Assert.Single(parsed.Body);
        asset.UserData = new EstreeOptimizer.ExternalAssetMarker();
        var original = new Module(NodeList.From<Statement>(asset));
        Assert.Same(original, EstreeOptimizer.Optimize(original));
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
    [InlineData("x.value != null ? x.value : 3")]
    [InlineData("(x & y) | 0")]
    [InlineData("false && x()")]
    [InlineData("!!x")]
    [InlineData("(0, x.method)()")]
    public void PreservesObservableOperationsAndReusesUnchangedTrees(string expression)
    {
        var input = Parse($"function f(x,y) {{ return {expression}; }}");
        Assert.Same(input, EstreeOptimizer.Optimize(input));
    }

    [Fact]
    public void KeepsOuterFallbackAndOriginsWhenAnInnerDefaultIsUnreachable()
    {
        var input = Parse("function f(x) { return (x != null ? x ?? skip() : y()) ?? z(); }");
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
