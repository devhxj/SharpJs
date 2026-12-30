using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class SuspensionGoldenTests : TranslationTest
{
    [Fact]
    public void CompleteSuspensionModuleUsesNativeCursorAndAsyncPaths()
    {
        var directory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../corpus/suspension"));
        var compiled = Compile(File.ReadAllText(Path.Combine(directory, "Suspension.cs")));
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        var script = Assert.Single(compiled.Files, file => file.RelativePath == "suspension.js").Content;
        AssertScriptEqual(File.ReadAllText(Path.Combine(directory, "golden/suspension.js")), script);
        Assert.Equal(3, compiled.MethodTranslations.Count(t => t.CompletedStages.Contains("NativeIterator")));
        Assert.Equal(2, compiled.MethodTranslations.Count(t => t.CompletedStages.Contains("NativeAsyncIterator")));
        Assert.Contains(compiled.MethodTranslations, t => t.CompletedStages.Contains("NativeAsync"));
        Assert.DoesNotMatch(@"\$pc\d*\b", script);
        Assert.All(compiled.MethodTranslations, t => Assert.Equal(0, t.UnresolvedStackSlots));
        var declarations = Assert.Single(compiled.Files, file => file.RelativePath == "suspension.d.ts").Content;
        Assert.Contains("Values(seed: number): IterableIterator<number>", declarations);
        Assert.Contains("Reusable(seed: number): Iterable<number>", declarations);
        Assert.Contains("Pulses(seed: number): AsyncIterable<number>", declarations);
        Assert.Contains("Cursor(seed: number): AsyncIterableIterator<number>", declarations);
        Assert.Contains("Sum(count: number): Promise<number>", declarations);
    }
}
