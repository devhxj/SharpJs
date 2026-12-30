using SharpJs.Tests;
using Xunit;

namespace SharpJs.Analyzer.Tests;

public sealed partial class AnalyzerTests
{
    [Theory]
    [MemberData(nameof(ExternalModuleCases.Invalid), MemberType = typeof(ExternalModuleCases))]
    public async Task InvalidEsmContract(string declaration, string code)
    {
        var result = await RunAsync(ExternalModuleCases.WithEntry(declaration), new ModuleContractAnalyzer(),
            new ContractAttributeAnalyzer());
        Assert.NotEmpty(result);
        Assert.All(result, d => Assert.Equal(code, d.Id));
    }

    [Fact]
    public async Task ExternalMethodsHaveNoTypeErasedBodyOrLocalOutput()
    {
        var diagnostics = await RunAsync("""
            using SharpJs.Web;
            [Chunk(Import = "@local/plugin")] public static class Plugin
            {
                [Wire("default")] public static extern T Create<T>(T initial);
                [Wire("count")] public static extern int Count { get; }
            }
            [Chunk(Import = "@local/plugin")] public static class More
            {
                public static extern void Set(int value);
            }
            [Chunk("x.js")] public static class Api
            {
                public static int Twice() => Plugin.Create(Plugin.Count) * 2;
            }
            """, new ModuleContractAnalyzer(), new ContractAttributeAnalyzer());
        Assert.Empty(diagnostics);
    }
}
