using Xunit;

namespace SharpJs.Analyzer.Tests;

public sealed partial class AnalyzerTests
{
    [Theory]
    [InlineData("[Shape] public class Item")]
    [InlineData("public class Item : IShapeObject")]
    [InlineData("[Shape] public class Item : IShapeObject")]
    [InlineData("public class Item : IOptions")]
    public async Task EquivalentShapesShareKeyAndMemberRules(string declaration)
    {
        string source = $$"""
            using SharpJs.Web;
            public interface IOptions : IShapeObject { }
            {{declaration}}
            {
                [Wire("key")] public int A { get; set; }
                [Wire("key")] public int B { get; set; }
                public int State;
                public int Computed => A + B;
            }
            """;
        var errors = await RunAsync(source, new ContractAttributeAnalyzer());
        Assert.Equal(3, errors.Length);
        Assert.All(errors, d => Assert.Equal("SJS0014", d.Id));
        Assert.Contains(errors, d => d.GetMessage().Contains("key"));
        Assert.Contains(errors, d => d.GetMessage().Contains("State"));
        Assert.Contains(errors, d => d.GetMessage().Contains("Computed"));
    }

    [Fact]
    public async Task ShapeInheritanceKeepsTheBaseKeysAndChecksTheDerivedKeys()
    {
        var errors = await RunAsync("""
            using SharpJs.Web;
            public class Options(int x) : IShapeObject { [Wire("x")] public int X { get; } = x; }
            public class Derived(int x) : Options(x) { public int Y { get; set; } }
            public class Conflict(int x) : Options(x) { [Wire("x")] public int Y { get; set; } }
            [Shape] public class Outer(Options value) { [Spread] public Options Value { get; } = value; }
            public record Managed(int A);
            """, new ContractAttributeAnalyzer());
        Assert.Contains("x", Assert.Single(errors).GetMessage());
    }
}
