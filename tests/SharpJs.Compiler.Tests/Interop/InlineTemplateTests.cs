using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class InlineTemplateTests
{
    [Fact]
    public void OnlySingleReadsInGlobalConversionsCanTakeEffectfulOperandsDirectly()
    {
        var read = new Parser().ParseExpression("read() >>> 0");
        foreach (var source in new[] { "BigInt(__arg1)", "Number(__arg1)", "String(__arg1)" })
        {
            var template = InlineTemplate.Required(source, 1);
            Assert.False(template.NeedsSnapshot(1, 0));
            var call = Assert.IsType<CallExpression>(template.Expand([read]));
            Assert.Same(read, Assert.Single(call.Arguments));
        }
        foreach (var source in new[] { "other.BigInt(__arg1)", "BigInt(__arg1 + __arg1)", "BigInt?.(__arg1)" })
        {
            var template = InlineTemplate.Required(source, 1);
            Assert.True(template.NeedsSnapshot(1, 0));
            Assert.IsType<ArrowFunctionExpression>(Assert.IsType<CallExpression>(template.Expand([read])).Callee);
        }
    }

    [Fact]
    public void OnlyTheFinalCoalescingFallbackGuaranteesADefinedValue()
    {
        Assert.True(Parse("__arg1?.address(__arg2) ?? null").CoalescesUndefined);
        Assert.True(Parse("__arg1 ?? false").CoalescesUndefined);
        Assert.False(Parse("__arg1?.address(__arg2)").CoalescesUndefined);
        Assert.False(Parse("(__arg1 ?? null)?.item").CoalescesUndefined);
        Assert.False(Parse("__arg1 ?? __arg2").CoalescesUndefined);
        Assert.False(Parse("__arg1 && null").CoalescesUndefined);
    }

    [Theory]
    [InlineData("Number.isNaN()")]
    [InlineData("a => Number.isNaN(a)")]
    [InlineData("a || b")]
    public void AliasMustNameACallableReference(string source)
    {
        Assert.False(InlineTemplate.TryParse(source, 1, out _, out var error, alias: true));
        Assert.Contains("别名", error);
    }

    [Fact]
    public void AliasAndDirectCallAgreeOnTheExactNaNPredicate()
    {
        Assert.True(InlineTemplate.TryParse("Number.isNaN", 1, out var alias, out var error, alias: true), error);
        Assert.True(Parse("Number.isNaN(__arg1)").SameOperation(alias));
        foreach (var source in new[]
        {
            "Number.isNaN", "isNaN(__arg1)", "globalThis.Number.isNaN(__arg1)", "Math.isNaN(__arg1)",
            "Number.isFinite(__arg1)", "Number['isNaN'](__arg1)", "Number?.isNaN(__arg1)",
            "Number.isNaN?.(__arg1)", "Number.isNaN(__arg1, __arg2)", "Number.isNaN(+__arg1)", "Number.isNaN(__arg2)"
        })
            Assert.False(Parse(source).SameOperation(alias), source);
    }

    [Fact]
    public void ProofComparisonRequiresTheSameOperatorAndArguments()
    {
        var expected = Parse("(__arg1 ?? '') + (__arg2 ?? '')");
        Assert.True(expected.SameOperation(Parse(StringExpressions.Concat)));
        foreach (var source in new[]
        {
            "(__arg1 ?? 0) + (__arg2 ?? '')", "(__arg1 ?? '') + (__arg2 ?? 'x')",
            "(__arg1 || '') + (__arg2 ?? '')", "(__arg2 ?? '') + (__arg1 ?? '')",
            "(__arg1 ?? '') - (__arg2 ?? '')", "(__arg1 ?? '') + __arg2"
        })
            Assert.False(expected.SameOperation(Parse(source)), source);
        var unsupported = Parse("x => x");
        Assert.False(unsupported.SameOperation(unsupported));
        Assert.Throws<InvalidDataException>(() => InlineTemplate.Required("__arg2", 1));
    }

    [Fact]
    public void CharacterReadRequiresBothInt32CoercionsAndTheOriginalOperands()
    {
        const string read = "__arg1.charCodeAt(__arg2 | 0)";
        Assert.True(Parse(read + " | 0").SameOperation(Parse(StringExpressions.Character)));
        foreach (var source in new[]
        {
            read, read + " & 0", read + " | x", read + " | 1", "__arg1 | 0", "charCodeAt(__arg2 | 0) | 0",
            "__arg1['charCodeAt'](__arg2 | 0) | 0", "__arg1?.charCodeAt(__arg2 | 0) | 0",
            "text.value.charCodeAt(__arg2 | 0) | 0", "__arg2.charCodeAt(__arg2 | 0) | 0",
            "__arg1.codePointAt(__arg2 | 0) | 0", "__arg1.charCodeAt(__arg2 | 0, 1) | 0",
            "__arg1.charCodeAt(__arg2) | 0", "__arg1.charCodeAt(__arg2 & 0) | 0",
            "__arg1.charCodeAt(+__arg2 | 0) | 0", "__arg1.charCodeAt(__arg1 | 0) | 0",
            "__arg1.charCodeAt(__arg2 | index) | 0", "__arg1.charCodeAt(__arg2 | 1) | 0"
        })
            Assert.False(Parse(source).SameOperation(Parse(StringExpressions.Character)), source);
    }

    [Fact]
    public void CapturedValuesAndComputedKeysAreCheckedButPropertyNamesAreLiteral()
    {
        const string declaration = "class { __arg9 = __arg1; [__arg2] = __arg; async load() { return await __arg1 } }";
        var type = Parse(declaration);
        var call = Assert.IsType<CallExpression>(type.Expand([new Identifier("read"), new Identifier("key")]));
        Assert.IsType<ArrowFunctionExpression>(call.Callee);
        Assert.False(InlineTemplate.TryParse(declaration, 1, out _, out var error));
        Assert.Contains("__arg2", error);
        Assert.False(InlineTemplate.TryParse("({[__arg2]: __arg1})", 1, out _, out error));
        Assert.Contains("__arg2", error);
        Assert.True(InlineTemplate.TryParse("({__arg2: __arg1, __argX: __arg1.__arg3})", 1, out _, out error), error);
    }

    [Fact]
    public void NullDefaultsReadBothOperandsInOrderWithoutAnInvocation()
    {
        var parser = new Parser();
        var first = parser.ParseExpression("left()");
        var second = parser.ParseExpression("right()");
        foreach (var source in new[] { StringExpressions.Concat, StringExpressions.Equal, "__arg1 + (__arg2 ?? 0)" })
        {
            var template = Parse(source);
            Assert.False(template.NeedsSnapshot(2, 0));
            Assert.False(template.NeedsSnapshot(2, 1));
            var expression = Assert.IsType<NonLogicalBinaryExpression>(template.Expand([first, second]));
            Assert.Same(first, expression.Left is LogicalExpression left ? left.Left : expression.Left);
            Assert.Same(second, Assert.IsType<LogicalExpression>(expression.Right).Left);
        }
    }

    [Theory]
    [InlineData("__arg1 && __arg2")]
    [InlineData("__arg1 ?? __arg2")]
    [InlineData("__arg1?.[__arg2]")]
    [InlineData("__arg1.value + __arg2")]
    [InlineData("(__arg1 ?? read()) + __arg2")]
    [InlineData("__arg1 ? __arg2 : null")]
    [InlineData("(__arg2 ?? '') + __arg1")]
    [InlineData("__arg1 + __arg1")]
    [InlineData("__arg1")]
    public void ConditionalOrReorderedArgumentsRemainEager(string source)
    {
        var template = Parse(source);
        Assert.True(template.NeedsSnapshot(2, 1));
        var parser = new Parser();
        var first = parser.ParseExpression("left()");
        var second = parser.ParseExpression("right()");
        var result = Assert.IsType<CallExpression>(template.Expand([first, second]));
        Assert.IsType<ArrowFunctionExpression>(result.Callee);
        Assert.Same(first, result.Arguments[0]);
        Assert.Same(second, result.Arguments[1]);
    }

    [Fact]
    public void DeferredTemplateLiteralsWithCallsAreEvaluatedOnceAtEntry()
    {
        var parser = new Parser();
        var repeated = Parse("__arg1 + __arg1");
        var simple = repeated.Expand([parser.ParseExpression("`value=${name}:${42}`")]);
        Assert.IsAssignableFrom<BinaryExpression>(simple);
        var effect = repeated.Expand([parser.ParseExpression("`value=${next()}`")]);
        var call = Assert.IsType<CallExpression>(effect);
        Assert.IsType<TemplateLiteral>(Assert.Single(call.Arguments));
        Assert.IsType<ArrowFunctionExpression>(call.Callee);
    }

    private static InlineTemplate Parse(string source)
    {
        Assert.True(InlineTemplate.TryParse(source, 2, out var template, out var error), error);
        return template;
    }
}
