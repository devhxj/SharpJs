using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class LocalFunctionTests : TranslationTest
{
    [Fact]
    public Task CapturesPreserveUpdatesAndSiblingCalls() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int WriteThrough(int value)
            {
                int Read() => value;
                void Add(int delta) => value += delta;
                int before = Read();
                Add(3);
                return before * 10 + Read();
            }
            public static int OwnerWrite(int value)
            {
                int Read() => value;
                int before = Read();
                value += 4;
                return before * 10 + Read();
            }
            public static int Siblings(int value)
            {
                static int Double(int n) => n * 2;
                int Offset(int n) => Double(n) + value;
                int Forward(int n) => Offset(n + 1);
                return Forward(3) + Offset(5);
            }
            public static int Scoped(int value)
            {
                if (value < 0)
                {
                    int delta = -value;
                    int Add(int n) => n + delta;
                    return Add(value + 3);
                }
                else
                {
                    int delta = value + 2;
                    int Add(int n) => n * delta;
                    return Add(value + 1);
                }
            }
        }
        """, [-3, -1, 0, 4], module =>
    {
        var functions = Functions(module);
        foreach (var name in new[] { "WriteThrough", "OwnerWrite" })
            Assert.NotEmpty(Calls(functions[name], "CreateReference"));
        var siblings = functions["Siblings"];
        var local = siblings.Body.ChildNodes.OfType<FunctionDeclaration>().ToDictionary(d => d.Id!.Name);
        Assert.Equal(3, local.Count);
        Assert.All(local.Values, declaration => Assert.Single(declaration.Params));
        Assert.Single(Calls(local["Forward"], "Offset"));
        Assert.Single(Calls(local["Offset"], "Double"));
        Assert.Empty(Calls(siblings, "CreateReference"));
        Assert.NotEmpty(Calls(functions["Scoped"], "CreateReference"));
    });

    [Fact]
    public Task CapturedScalarsRetainTheirRepresentationAcrossRecursion() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static long Integral(long value)
            {
                long Add(int depth) => depth == 0 ? value : Add(depth - 1) + 3L;
                return Add(2);
            }
            private static double Floating(double wide, float narrow)
            {
                double Subtract() => -wide + narrow;
                return Subtract();
            }
            private static int Conditional(bool flag, string label)
            {
                int Choose() => flag ? (label == null ? -1 : 2) : 3;
                return Choose();
            }
            public static int Run(int value) =>
                (int)Integral(value) + (int)Floating(value * 2.5, value * 0.5f) +
                Conditional(value < 1, value == 0 ? null : "nonempty");
        }
        """, [-4, 0, 2, 5], module =>
    {
        var functions = Functions(module);
        var add = Assert.Single(functions["Integral"].Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Single(add.Params);
        Assert.Single(Calls(add, "Add"));
        var subtract = Assert.Single(functions["Floating"].Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Empty(subtract.Params);
        Assert.Empty(Calls(functions["Floating"], "CreateReference"));
        Assert.NotEmpty(Nodes(functions["Conditional"]).OfType<ConditionalExpression>());
    });
}
