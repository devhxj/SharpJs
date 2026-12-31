using SharpJs.Tests;
using Xunit;

namespace SharpJs.Analyzer.Tests;

public sealed partial class AnalyzerTests
{
    [Theory]
    [MemberData(nameof(TaskResultCases.Reads), MemberType = typeof(TaskResultCases))]
    public async Task TaskResultRequiresCompletion(string source, bool allowed)
    {
        var errors = await RunAsync(source, new ModuleContractAnalyzer());
        if (allowed) Assert.Empty(errors);
        else
        {
            var error = Assert.Single(errors);
            Assert.Equal("SJS0009", error.Id);
            Assert.Contains("proven completed task", error.GetMessage());
            Assert.EndsWith(".Result", error.Location.SourceTree!.GetText(TestContext.Current.CancellationToken)
                .ToString(error.Location.SourceSpan));
        }
    }
}
