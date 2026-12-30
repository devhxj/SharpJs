using SharpJs.Compiler.Bindings;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class SignatureTemplateTests
{
    [Theory]
    [InlineData("generic<1 void N.A::M()")]
    [InlineData("generic<1>void N.A::M()")]
    [InlineData("generic<-1> void N.A::M()")]
    [InlineData("void N.A.M()")]
    [InlineData("void N.A::M)")]
    [InlineData("void N.A::()")]
    [InlineData("N.A::M()")]
    [InlineData("void N.A::M(int32,)")]
    [InlineData("void N.A::M(,int32)")]
    [InlineData("void N.A::M(int32,,string)")]
    [InlineData("void N.A::M(N.Pair<int32,>)")]
    [InlineData("void N.A::M(N.Box<>)")]
    [InlineData("void N.A::M(int32])")]
    [InlineData("void N.A::M(N.Box>)")]
    [InlineData("void N.A::M([]&)")]
    public void IncompleteSignaturesCannotSelectAnOverload(string text)
    {
        Assert.False(SignatureTemplate.TryParse(text, true, out _));
        Assert.False(SignatureTemplate.TryParse(text, false, out _));
    }

    [Fact]
    public void SpecificityUsesConcreteNodesThenFewerVariablesThenDeclarationOrder()
    {
        static SignatureTemplate Pattern(string pair) => Parse($"generic<2> void N.Pair::Set({pair})", true);
        var candidate = Pattern("int32, int32");
        var broad = Pattern("!!0, !!1");
        var same = Pattern("T, T");
        var fixedFirst = Pattern("int32, T");
        Assert.Equal("same", SignatureTemplate.BestMatch<string>(candidate,
            [(broad, "any"), (same, "same"), (Pattern("U, U"), "later")]));
        Assert.Equal("first", SignatureTemplate.BestMatch<string>(candidate,
            [(same, "same"), (fixedFirst, "first"), (broad, "any")]));
        Assert.Null(SignatureTemplate.BestMatch<string>(Pattern("string, int32"),
            [(same, "same"), (fixedFirst, "first")]));
    }

    [Fact]
    public void TypeAndMethodParametersHaveDistinctScopesAndPreserveArrayRank()
    {
        const string element = "N.Pair<int32[,], string>[]";
        var template = Parse("generic<1> instance !0 N.Map<!0, string>::Set(!!0[]&, !0, !!0)", true);
        Assert.True(template.TypeVariables.SetEquals(["!0", "!!0"]));
        bool Matches(string owner, string value, string name = "Set") =>
            template.TryMatch(Parse($"generic<1> instance int32 N.Map<int32, {owner}>::{name}({element}[]&, int32, {value})"),
                out _, out _);
        Assert.True(Matches("string", element));
        Assert.False(Matches("int32", element));
        Assert.False(Matches("string", "N.Pair<int32[], string>[]"));
        Assert.False(Matches("string", element, "Get"));
    }

    [Fact]
    public void ATypeKeyIncludesNestedArgumentsAndOrderedModifiers()
    {
        static SignatureTemplate.TypeNode Key(string text) => Parse($"void N.A::M({text})").Parameters.Single();
        var first = Key("N.Pair<int32[,], string>[]&");
        var same = Key("N.Pair<int32[,],string>[]&");
        Assert.True(first.Equals(first));
        Assert.False(first.Equals(null));
        Assert.True(first.Equals((object)same));
        Assert.False(first.Equals((object)first.Base));
        Assert.Contains(same, new HashSet<SignatureTemplate.TypeNode> { first });
        Assert.NotEqual(first, Key("N.Pair<int32[,], int32>[]&"));
        Assert.NotEqual(first, Key("N.Pair<int32[,], string>&[]"));
        Assert.Equal("N.Buffer[fixed]", Key("N.Buffer[fixed][]").Base);
    }

    private static SignatureTemplate Parse(string text, bool infer = false)
    {
        Assert.True(SignatureTemplate.TryParse(text, infer, out var template), text);
        return template;
    }
}
