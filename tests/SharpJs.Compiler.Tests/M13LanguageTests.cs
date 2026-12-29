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
    private static readonly IReadOnlyDictionary<string, int[]> Inputs = LanguageCorpus.Load(Root);

    [Fact]
    public void CompleteCompositionMatchesGolden()
    {
        var corpus = Path.GetFullPath(Path.Combine(Root, "../../corpus/m13-composition"));
        var files = CompileAndEmitAll(File.ReadAllText(Path.Combine(corpus, "Composition.cs")));
        const string name = "composition.js";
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
        Assert.DoesNotContain(result.ModuleDependencies, edge => edge.ToModule == "main.js");
        Assert.Contains("$ensureInitialized()", Assert.Single(result.Files, file => file.RelativePath == "main.js").Content);
        Assert.DoesNotContain(result.Diagnostics, diagnostic => diagnostic.Id == DiagnosticIds.SyncCycleCctorTdz);
    }

    [Fact]
    public async Task StaticStorageInitializesAtTheAccessAndCachesNativeFailures()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.ESModule("main.js")]
            public static class Entry
            {
                public static int Trace;
                private static Func<int> callback;
                private static int Mark(int n) { Trace = Trace * 10 + n; return n; }
                private static int Ignore(ref int unused, int value) => value;
                private static class Cache<T> { public static int Value = Mark(2); }
                public static int Address() => Ignore(ref Cache<int>.Value, Mark(3));
                public static int Write() { Cache<string>.Value = Mark(4); return Cache<string>.Value; }
                private static class A
                {
                    public static int First = Mark(1);
                    public static int Total = B.Value + 2;
                }
                private static class B { public static int Value = A.First + A.Total + 3; }
                public static int Cycle() => A.Total;
                private static class Broken { public static int Value = callback(); }
                public static int Read(Func<int> action) { callback = action; return Broken.Value; }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Assert.Single(result.Files, f => f.RelativePath == "main.js").Content;
        Assert.DoesNotContain("$initStarted", module);
        var runtime = string.Join('\n', result.Files.Where(f => result.GeneratedModules.Contains(f.RelativePath)).Select(f => f.Content));
        Assert.DoesNotContain("function IsInstance(", runtime);
        Assert.DoesNotContain("function CreateDelegate(", runtime);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Address, Cycle, Read, Trace, Write } from "./main.js";
                assert.equal(Trace, 0);
                assert.equal(Address(), 3);
                assert.equal(Trace, 23);
                assert.equal(Write(), 4);
                assert.equal(Trace, 2342);
                assert.equal(Cycle(), 6);
                assert.equal(Cycle(), 6);
                assert.equal(Trace, 23421);
                const cause = new RangeError("native failure");
                let error;
                assert.throws(() => Read(() => { throw cause; }), ex => {
                    error = ex;
                    return ex.$type === "System.TypeInitializationException" && ex.cause === cause;
                });
                assert.throws(() => Read(() => 7), ex => ex === error);
                """);
        }
        finally { dir.Delete(true); }
    }

    public static IEnumerable<TheoryDataRow<string>> Cases() =>
        Inputs.Keys.Select(path => new TheoryDataRow<string>(path));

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
            var inputs = Inputs[relative];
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
