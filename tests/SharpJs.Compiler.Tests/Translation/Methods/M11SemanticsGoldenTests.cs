using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>
/// Full-source golden coverage for the M11 combined semantics corpus.
/// The differential scenarios in tests/corpus/m11-semantics/case.txt execute
/// the same C# against CoreCLR and SharpJs; these assertions compare the
/// complete emitted module files.
/// </summary>
public sealed class M11SemanticsGoldenTests : TranslationTest
{
    private static readonly string DirectoryPath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory, "../../../../corpus/m11-semantics"));

    private static readonly Lazy<CompilationResult> Compiled = new(() =>
    {
        var result = Compile(File.ReadAllText(Path.Combine(DirectoryPath, "Scenarios.cs")));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result;
    });

    [Theory]
    [InlineData("m11-semantics.js")]
    [InlineData("GenericBox.js")]
    [InlineData("GenericBox$1.js")]
    [InlineData("GenericPair.js")]
    public void CompleteModuleMatchesGolden(string path)
    {
        var actual = Assert.Single(Compiled.Value.Files, file => file.RelativePath == path).Content;
        AssertScriptEqual(File.ReadAllText(Path.Combine(DirectoryPath, "golden", path)), actual);
    }

    [Fact]
    public void AsyncInterfacesMatchCompleteModuleAndTypes()
    {
        var result = Compile(File.ReadAllText(Path.Combine(DirectoryPath, "AsyncInterfaces.cs")));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var resume = Assert.Single(result.MethodTranslations, t => t.Method.Contains("Enumerate>") &&
            t.Method.Contains(" MoveNext("));
        Assert.True(resume.Structured);
        Assert.Contains("await foreach: guarded resume and disposal", resume.Decisions);
        const string name = "async-interfaces.js";
        var file = Assert.Single(result.Files, f => f.RelativePath == name);
        AssertScriptEqual(File.ReadAllText(Path.Combine(DirectoryPath, "golden", "async", name)), file.Content);
    }
}
