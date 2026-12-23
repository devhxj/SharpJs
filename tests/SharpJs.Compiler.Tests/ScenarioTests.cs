using Differential;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>
/// Expose one assertion per observation. Running the entire manifest in order preserves
/// module initialization, static fields and side effects when filtering by scenario ID.
/// </summary>
public sealed class ScenarioTests
{
    private static readonly Dictionary<string, CaseFile> Cases = LoadCases();
    private static readonly Dictionary<string, Lazy<Task<Observations>>> Results = Cases.ToDictionary(
        pair => pair.Key, pair => new Lazy<Task<Observations>>(() => Task.Run(() => Execute(pair.Value))),
        StringComparer.Ordinal);

    private sealed record Observations(IReadOnlyList<string> CoreClr, IReadOnlyList<string> SharpJs);

    private static Dictionary<string, CaseFile> LoadCases()
    {
        var corpus = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "corpus"));
        return Directory.EnumerateDirectories(corpus)
            .Where(path => File.Exists(Path.Combine(path, "case.txt")))
            .Order(StringComparer.Ordinal).Select(CaseFile.Load)
            .ToDictionary(file => file.Name, StringComparer.Ordinal);
    }

    public static IEnumerable<TheoryDataRow<string, int, string>> Scenarios()
    {
        foreach (var file in Cases.Values)
        for (var i = 0; i < file.Steps.Count; i++)
        {
            var step = file.Steps[i];
            var id = step.ScenarioId ?? throw new FormatException($"Missing ID for {file.Name}/{step.Display}.");
            yield return new TheoryDataRow<string, int, string>(file.Name, i, id)
                .WithTestDisplayName($"{id} | {step.ScenarioIntent}");
        }
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public async Task MatchesCoreClr(string project, int index, string id)
    {
        var file = Cases[project];
        Assert.Equal(id, file.Steps[index].ScenarioId);
        var lines = await Results[project].Value;
        Assert.Equal(lines.CoreClr[index], lines.SharpJs[index]);
    }

    private static Observations Execute(CaseFile file)
    {
        var temp = Directory.CreateTempSubdirectory("sharpjs-scenarios-");
        try
        {
            var (expected, bindings) = CoreClrLeg.Run(file);
            var actual = SharpJsLeg.Run(file, bindings, Path.Combine(temp.FullName, file.Name));
            Assert.Equal(file.Steps.Count, expected.Count);
            Assert.Equal(file.Steps.Count, actual.Count);
            return new Observations(expected, actual);
        }
        finally
        {
            temp.Delete(recursive: true);
        }
    }
}
