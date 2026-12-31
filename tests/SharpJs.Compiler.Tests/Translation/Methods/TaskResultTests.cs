using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.Tests;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Methods;

public sealed class TaskResultTests : TranslationTest
{
    [Theory]
    [MemberData(nameof(TaskResultCases.Reads), MemberType = typeof(TaskResultCases))]
    public void TaskResultRequiresCompletion(string source, bool allowed)
    {
        var result = Compile(source);
        CheckProof(result, allowed);
    }

    [Theory]
    [MemberData(nameof(TaskResultCases.Reads), MemberType = typeof(TaskResultCases))]
    public void RuntimeAsyncRequiresTheSameProof(string source, bool allowed)
    {
        var directory = Directory.CreateTempSubdirectory();
        try { CheckProof(CompileProgram(directory, source, runtimeAsync: true), allowed); }
        finally { directory.Delete(true); }
    }

    private static void CheckProof(CompilationResult result, bool allowed)
    {
        if (allowed) Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        else
        {
            Assert.Empty(result.Files);
            Assert.Contains(result.Diagnostics, error => error.Id == DiagnosticIds.UnmappedApi &&
                error.Message.Contains("proven completed task", StringComparison.Ordinal));
        }
    }

    [Theory]
    [InlineData("CompletedResult", 900, 1)]
    [InlineData("Continuations", 1001, 2)]
    [InlineData("ContinuationOverloads", 1120, 1)]
    [InlineData("WhenAllFailures", 800, 1)]
    [InlineData("AwaiterFlow", 1000, 1, true)]
    [InlineData("BrowserDispatcher", 1000, 1, true)]
    [InlineData("CompletionOptions", 1000, 1)]
    [InlineData("DispatchContext", 1000, 1, true)]
    [InlineData("ExecutionFlow", 1000, 1, true)]
    [InlineData("SourceDispatch", 1000, 1, true)]
    public async Task CompletedResultsPreserveIdentityAndExceptions(string name, int offset, int scale,
        bool usesContext = false)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            foreach (var (direct, maps) in new[] { (false, false), (false, true), (true, false), (true, true) })
            {
                var result = CompileCase(dir, name, maps, "audit/async", runtimeAsync: direct);
                Assert.Equal(usesContext, result.GeneratedModules.Paths.Contains("bcl/ContextModule.js"));
                Assert.DoesNotContain("bcl/ThreadModule.js", result.GeneratedModules.Paths);
                Assert.DoesNotContain("bcl/WorkerModule.js", result.GeneratedModules.Paths);
                Assert.DoesNotContain("bcl/ThreadPoolModule.js", result.GeneratedModules.Paths);
                await Expect(dir, result, offset, scale: scale);
            }
        }
        finally { dir.Delete(true); }
    }
}
