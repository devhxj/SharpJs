using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class HighLevelAdoptionTests : TranslationTest
{
    private static readonly string DirectoryPath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory, "../../../../corpus/high-level"));
    private static readonly Lazy<CompilationResult> Example = new(() =>
    {
        var result = Compile(File.ReadAllText(Path.Combine(DirectoryPath, "HighLevel.cs")));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result;
    });

    [Theory]
    [InlineData("CaptureLong", "Shift")]
    [InlineData("CaptureMixed", "Scale")]
    [InlineData("SharedCapture", "Increase")]
    public void LocalFunctionsKeepTheirLexicalOwner(string owner, string local)
    {
        var module = Assert.Single(Example.Value.Files, f => f.RelativePath == "high-level.js").Content;
        var start = module.IndexOf("function " + owner + "(", StringComparison.Ordinal);
        Assert.NotEqual(-1, start);
        var end = module.IndexOf("\n}", start, StringComparison.Ordinal);
        Assert.Contains("function " + local + "(", module[start..end]);
    }

    [Fact]
    public void InitializerBlocksUseOriginalWriteSites()
    {
        var method = Assert.Single(Example.Value.MethodTranslations, t =>
            t.Assembly == "Example" && t.Method.Contains(" Initializers(", StringComparison.Ordinal));
        Assert.Contains("ILSpy block: ArrayInitializer", method.Decisions);
        Assert.Contains("ILSpy block: ObjectInitializer", method.Decisions);
        Assert.Equal(Ir.ILAstPipeline.ExecutionProfile, method.Profile);
        Assert.Contains(Example.Value.MethodTranslations, t => t.Method.Contains(" Collection(") &&
            t.Decisions.Contains("ILSpy block: CollectionInitializer"));
        Assert.Contains(Example.Value.MethodTranslations, t => t.Method.Contains(" Named(") &&
            t.Decisions.Contains("ILSpy block: CallWithNamedArgs"));
        Assert.Contains(Example.Value.MethodTranslations, t => t.Method.Contains(" Sparse(") &&
            t.Decisions.Contains("ILSpy block: ArrayInitializer"));
    }

    [Theory]
    [InlineData("Update", "NumericCompoundAssign")]
    [InlineData("Operator", "UserDefinedCompoundAssign")]
    [InlineData("Both", "UserDefinedLogicOperator")]
    [InlineData("Either", "UserDefinedLogicOperator")]
    [InlineData("Match", "MatchInstruction")]
    [InlineData("Unpack", "DeconstructInstruction")]
    [InlineData("Unpack", "DeconstructResultInstruction")]
    [InlineData("UnpackInto", "DeconstructInstruction")]
    [InlineData("UnpackInto", "DeconstructResultInstruction")]
    [InlineData("Bind", "LdVirtDelegate")]
    public void ProductionTreeConsumesTheRecoveredOperation(string method, string node)
    {
        var actual = Assert.Single(Example.Value.MethodTranslations, t =>
            t.Assembly == "Example" && t.Method.Contains(" " + method + "(", StringComparison.Ordinal));
        Assert.True(actual.Structured && actual.VisitedNodes.Contains(node),
            $"{actual.Method} {actual.Profile} {string.Join(", ", actual.VisitedNodes)} {string.Join(", ", actual.Decisions)}");
        Assert.Equal(Ir.ILAstPipeline.ExecutionProfile, actual.Profile);
        if (node == "DeconstructInstruction") Assert.Contains("RemoveDeadVariableInit", actual.CompletedStages);
        else if (method is "Bind" or "Operator") Assert.DoesNotContain("RemoveDeadVariableInit", actual.CompletedStages);
    }

    [Fact]
    public void RecoveredIteratorKeepsTypeTestsFromMoveNextAndFinally()
    {
        var result = Compile("""
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("patterns.js")]
            public static class Patterns
            {
                private sealed class Entry(int id) { public int Id => id; }
                private static object Read(int id) => id > 0 ? new Entry(id) : id;
                public static int Trace;
                public static IEnumerable<int> Matches(int id)
                {
                    try
                    {
                        if (Read(id) is Entry entry) yield return entry.Id;
                    }
                    finally
                    {
                        if (Read(-id) is int value) Trace = value;
                    }
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var method = Assert.Single(result.MethodTranslations, t =>
            t.Assembly == "Example" && t.Method.Contains(" Matches(", StringComparison.Ordinal));
        Assert.Contains("MatchInstruction", method.VisitedNodes);
        Assert.Contains("native: Iterator", method.Decisions);
        Assert.DoesNotContain(result.MethodTranslations, t => t.Assembly == "Example" && t.Method.Contains(" MoveNext("));
    }

    [Fact]
    public void HighLevelSourceMatchesCompleteReadableModules()
    {
        const string path = "high-level.js";
        var actual = Assert.Single(Example.Value.Files, file => file.RelativePath == path).Content;
        Assert.DoesNotMatch(@"\$pc\b", actual);
        Assert.All(Example.Value.MethodTranslations, t => Assert.Equal(0, t.UnresolvedStackSlots));
        AssertScriptEqual(File.ReadAllText(Path.Combine(DirectoryPath, "golden", path)), actual);
    }
}
