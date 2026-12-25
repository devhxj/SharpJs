using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using SharpJs.Compiler.Diagnostics;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

// The standalone driver checks plain output twice. Here each case gets its
// own test identity and a portable PDB, exercising the source-map path too.
public sealed class M13LanguageTests : TranslationTest
{
    private static readonly string Root = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory, "../../../../conformance/language"));

    [Fact]
    public void CompleteCompositionMatchesGolden()
    {
        var corpus = Path.GetFullPath(Path.Combine(Root, "../../corpus/m13-composition"));
        var files = CompileAndEmitAll(File.ReadAllText(Path.Combine(corpus, "Composition.cs")));
        foreach (var name in new[] { "composition.js", "types.mjs" })
            AssertScriptEqual(File.ReadAllText(Path.Combine(corpus, "golden", name)), files[name]);
    }

    [Fact]
    public void DeferredStaticReadDoesNotReportAnEagerModuleCycle()
    {
        var result = Compile("""
            [SharpJs.Web.ESModule("main.js")]
            public static class Entry
            {
                public static int Initial = 123;
                public static int Read() => Cache.Value;

                private static class Cache
                {
                    public static readonly int Value;
                    static Cache() => Value = Initial;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(new ModuleDependency("main.js", "types.mjs"), result.ModuleDependencies);
        Assert.Contains(new ModuleDependency("types.mjs", "main.js"), result.ModuleDependencies);
        Assert.DoesNotContain(result.Diagnostics, diagnostic => diagnostic.Id == DiagnosticIds.SyncCycleCctorTdz);
    }

    public static IEnumerable<TheoryDataRow<string>> Cases() =>
        File.ReadLines(Path.Combine(Root, "cases.txt"))
            .Select(path => new TheoryDataRow<string>(path));

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task MappedEntryMatchesCoreClr(string relative)
    {
        var folder = Directory.CreateTempSubdirectory("sharpjs-mapped-");
        var cancellation = TestContext.Current.CancellationToken;
        try
        {
            var name = Path.GetFileNameWithoutExtension(relative);
            var path = Path.Combine(folder.FullName, name + ".dll");
            EmitAssembly(path, true, await File.ReadAllTextAsync(Path.Combine(Root, relative), cancellation));
            var assembly = Assembly.Load(await File.ReadAllBytesAsync(path, cancellation));
            var run = assembly.GetType("Entry", throwOnError: true)!.GetMethod("Run",
                BindingFlags.Public | BindingFlags.Static, [typeof(int)])!;
            int[] inputs = relative.StartsWith("audit/", StringComparison.Ordinal)
                ? [-1, 0, 3, 1, 2, 255, 256] : [-1, 0, 3];
            var expected = new List<object>();
            foreach (int x in inputs)
            {
                expected.Add(run.Invoke(null, [x]) switch
                {
                    int n => n,
                    Task<int> task => await task,
                    ValueTask<int> task => await task,
                    IEnumerable<int> numbers => numbers.ToArray(),
                    IEnumerable<string> strings => strings.ToArray(),
                    _ => throw new InvalidDataException($"Unexpected result from {relative}")
                });
            }

            using var set = AssemblySet.Open(path, [folder.FullName, AssemblySet.FrameworkDirectory]);
            var result = SharpJsCompiler.Compile(set, sourceMap: true);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Contains(result.MethodTranslations, method => method.Assembly == name);
            Assert.All(result.MethodTranslations, method =>
            {
                Assert.True(method.Structured, method.FallbackReason);
                Assert.Equal("ilspy-estree-v3", method.Profile);
                Assert.Contains("ILFunction", method.VisitedNodes);
            });
            result.WriteTo(folder.FullName);
            var script = Path.Combine(folder.FullName, "compare.mjs");
            File.Copy(Path.Combine(Root, "compare.mjs"), script);
            await File.WriteAllTextAsync(Path.Combine(folder.FullName, "inputs.mjs"),
                $"export const inputs = {JsonSerializer.Serialize(inputs)};", cancellation);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            timeout.CancelAfter(TimeSpan.FromSeconds(30));
            var node = await NodeHostClient.RunFileAsync(script, cancellationToken: timeout.Token);
            Assert.True(node.ExitCode == 0, node.Stderr);
            var actual = JsonNode.Parse(node.Stdout)!;
            Assert.True(actual["error"] is null, node.Stdout);
            Assert.True(JsonNode.DeepEquals(JsonSerializer.SerializeToNode(expected), actual["outputs"]),
                $"{relative} CoreCLR={JsonSerializer.Serialize(expected)} JS={node.Stdout}");
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
