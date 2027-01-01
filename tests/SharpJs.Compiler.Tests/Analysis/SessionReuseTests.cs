using System.Reflection.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class SessionReuseTests : TranslationTest
{
    private const string Source = """
        using System;
        using System.Threading.Tasks;
        using SharpJs.Web;

        [Chunk("reuse.mjs")]
        public static class Cases
        {
            public static int Add(int left, int right) => left + right;
            public static int Loop(int n)
            {
                int sum = 0;
                for (int i = 0; i < n; i++) sum += i;
                return sum;
            }
            public static int Select(int n)
            {
                switch (n) { case 0: return 41; case 1: return 53; default: return -1; }
            }
            public static async Task<int> Suspend(int n) { await Task.Yield(); return n + 1; }
        }
        """;

    [Fact]
    public void ProfileIsIlspyEstreeV3()
    {
        Assert.Equal("ilspy-estree-v3", ILAstPipeline.ExecutionProfile);
    }

    [Fact]
    public void SessionReusesTypeSystemTransformPlanContextFactoryAndResolver()
    {
        WithSession((set, session) =>
        {
            var first = Read(set, session, "Add");
            var pipeline = Assert.IsType<ILAstPipeline>(session.GetPipeline(set.Main));
            Assert.Equal(1, session.PipelineCount);
            Assert.Equal(1, pipeline.TransformPlanBuildCount);
            Assert.Equal(1, pipeline.ContextFactoryBuildCount);
            var opens = session.ResolverOpenCount;
            var probes = session.ResolverProbeCount;

            var second = Read(set, session, "Loop");
            var third = Read(set, session, "Select");

            Assert.Same(pipeline, session.GetPipeline(set.Main));
            Assert.Equal(1, session.PipelineCount);
            Assert.Equal(1, pipeline.TransformPlanBuildCount);
            Assert.Equal(1, pipeline.ContextFactoryBuildCount);
            Assert.Equal(opens, session.ResolverOpenCount);
            Assert.Equal(probes, session.ResolverProbeCount);
            Assert.Equal(new[] { "ILReader" }.Concat(ICSharpCode.Decompiler.CSharp.CSharpDecompiler.GetILTransforms()
                .Select(t => t is ICSharpCode.Decompiler.IL.Transforms.BlockILTransform group ? group.ToString() : t.GetType().Name)), first.CompletedStages);
            Assert.Equal(first.CompletedStages.ToArray(), second.CompletedStages.ToArray());
            Assert.Equal(second.CompletedStages.ToArray(), third.CompletedStages.ToArray());
        });
    }

    [Fact]
    public void EveryReadReturnsAFreshTreeAndLeavesEarlierResultsUntouched()
    {
        WithSession((set, session) =>
        {
            var first = Read(set, session, "Loop");
            var firstText = first.Format(ranges: true);
            var second = Read(set, session, "Loop");

            Assert.NotSame(first.Function, second.Function);
            Assert.NotSame(first.Function!.Body, second.Function!.Body);
            Assert.Equal(firstText, first.Format(ranges: true));
            Assert.Equal(firstText, second.Format(ranges: true));
            Assert.Equal(first.CompletedStages.ToArray(), second.CompletedStages.ToArray());
        });
    }

    [Fact]
    public void ExecutionAndConservativeProfilesUseSeparateCachedPlansInStableOrder()
    {
        WithSession((set, _) =>
        {
            using var session = new ILAstSession(set, execution: true);
            var normal = Read(set, session, "Select");
            var pipeline = Assert.IsType<ILAstPipeline>(session.GetPipeline(set.Main));
            var normalStages = normal.CompletedStages.ToArray();
            Assert.Equal(1, pipeline.TransformPlanBuildCount);
            Assert.Equal(0, pipeline.ContextFactoryBuildCount);
            Assert.Contains("SwitchDetection", normalStages);

            var conservative = session.Read(set.Main, Find(set, "Select"), conservative: true,
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.Null(conservative.Failure);
            Assert.NotNull(conservative.Function);
            Assert.Equal(2, pipeline.TransformPlanBuildCount);
            Assert.Equal(0, pipeline.ContextFactoryBuildCount);
            Assert.DoesNotContain("SwitchDetection", conservative.CompletedStages);

            var repeated = session.Read(set.Main, Find(set, "Select"),
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.Null(repeated.Failure);
            Assert.Equal(2, pipeline.TransformPlanBuildCount);
            Assert.Equal(normalStages, repeated.CompletedStages.ToArray());
            Assert.NotSame(normal.Function, repeated.Function);
            Assert.NotSame(normal.Function, conservative.Function);
        });
    }

    [Fact]
    public void FailedReadsKeepDiagnosticsIsolatedAndDoNotPoisonTheCachedPipeline()
    {
        using var fixture = new MetadataFixture();
        using var set = AssemblySet.Open(fixture.WriteAssembly("InvalidReuse", b =>
        {
            var signature = b.MethodSig(false, 0, r => r.Type().Int32());
            b.AddStaticClass("", "Cases", [
                new("Bad", signature, Body: e => { e.OpCode(ILOpCode.Pop); e.OpCode(ILOpCode.Ret); }),
                new("Good", signature, Body: e => { e.LoadConstantI4(7); e.OpCode(ILOpCode.Ret); })
            ]);
        }), [TestRuntime.Directory]);
        using var session = new ILAstSession(set);

        var bad = session.Read(set.Main, Find(set, "Bad"), cancellationToken: TestContext.Current.CancellationToken);
        Assert.Null(bad.Function);
        Assert.NotNull(bad.Failure);
        Assert.Equal("ILReader", bad.Failure.Stage);
        Assert.NotEmpty(bad.Failure.Reason);
        Assert.Equal(1, session.PipelineCount);

        var good = Read(set, session, "Good");
        var pipeline = Assert.IsType<ILAstPipeline>(session.GetPipeline(set.Main));
        Assert.Equal(1, session.PipelineCount);
        Assert.Equal(1, pipeline.TransformPlanBuildCount);
        Assert.Equal(1, pipeline.ContextFactoryBuildCount);
        Assert.Null(good.Failure);
        Assert.NotNull(good.Function);
        Assert.Same(pipeline, session.GetPipeline(set.Main));
    }

    [Fact]
    public void InspectionSharesOnlyMetadataAndDoesNotChangeTheExecutionPlan()
    {
        WithSession((set, _) =>
        {
            using var execution = new ILAstSession(set, execution: true);
            var before = Read(set, execution, "Suspend");
            using var inspection = execution.CreateInspectionView();
            var recovered = Read(set, inspection, "Suspend");
            Assert.Same(execution.GetPipeline(set.Main)!.TypeSystem, inspection.GetPipeline(set.Main)!.TypeSystem);
            Assert.NotSame(before.Function, recovered.Function);
            Assert.True(recovered.Function!.IsAsync);
            Assert.False(before.Function!.IsAsync);
            Assert.Equal(before.Format(true), Read(set, execution, "Suspend").Format(true));
        });
    }

    [Fact]
    public async Task ReferencedIteratorRecoversItsOwnMoveNextAndCleanup()
    {
        using var fixture = new MetadataFixture();
        var library = fixture.WriteAssembly("Sequences", _ => { });
        var entry = fixture.WriteAssembly("Consumer", _ => { });
        EmitAssembly(library, """
            using System.Collections.Generic;
            public static class Sequences
            {
                public static int Closed;
                public static IEnumerable<string> Words(string text)
                {
                    try
                    {
                        foreach (var word in text.Split(',')) yield return word;
                    }
                    finally { Closed++; }
                }
            }
            """);
        EmitAssembly(entry, false, [Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(library)], """
            [SharpJs.Web.Chunk("entry.js")]
            public static class Consumer
            {
                public static int Run()
                {
                    int total = 0;
                    foreach (var part in Sequences.Words("ab,c,de"))
                    {
                        total += part.Length;
                        if (total == 3) break;
                    }
                    return total * 10 + Sequences.Closed;
                }
            }
            """);
        using var set = AssemblySet.Open(entry, TestRuntime.SearchDirectories(entry));
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.MethodTranslations, method => method.CompletedStages.Contains("NativeIterator"));
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { Run } from "./entry.js";
                assert.equal(Run(), 31);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void ReferencePipelineResolvesEnumsFromItsOwnDependencies()
    {
        using var fixture = new MetadataFixture();
        var types = fixture.WriteAssembly("DomainTypes", _ => { });
        var service = fixture.WriteAssembly("Service", _ => { });
        var entry = fixture.WriteAssembly("Entry", _ => { });
        EmitAssembly(types, "public enum Status : byte { Empty, Open, Closed }");
        EmitAssembly(service, false, [Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(types)], """
            public static class Service
            {
                public static int Read(int id) => (int)Lookup(id);
                private static Status Lookup(int id) => id switch
                {
                    1 => Status.Open, 2 => Status.Closed, _ => Status.Empty
                };
            }
            """);
        EmitAssembly(entry, false, [Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(service)], """
            [SharpJs.Web.Chunk("entry.js")]
            public static class Entry { public static int Run(int id) => Service.Read(id); }
            """);
        using var set = AssemblySet.Open(entry, TestRuntime.SearchDirectories(entry));
        using var session = new ILAstSession(set, execution: true);
        Read(set, session, "Run");
        var image = set.LoadFile(service);
        var input = session.Read(image, Find(image, "Lookup"), cancellationToken: TestContext.Current.CancellationToken);
        Assert.Null(input.Failure);
        Assert.Equal(ICSharpCode.Decompiler.TypeSystem.TypeKind.Enum, input.Function!.Method!.ReturnType.Kind);
        Assert.DoesNotContain(input.Function.Descendants, node =>
            node is ICSharpCode.Decompiler.IL.Conv { Kind: ICSharpCode.Decompiler.IL.ConversionKind.Invalid });
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
    }

    [Fact]
    public void EachImageOwnsOnePipelineAndTypeSystem()
    {
        using var fixture = new MetadataFixture();
        var firstPath = fixture.WriteAssembly("First", _ => { });
        var secondPath = fixture.WriteAssembly("Second", _ => { });
        EmitAssembly(firstPath, Source);
        EmitAssembly(secondPath, Source);
        using var set = AssemblySet.Open(firstPath, TestRuntime.SearchDirectories(firstPath));
        var second = set.LoadFile(secondPath);
        using var session = new ILAstSession(set);

        Read(set, session, "Add");
        var secondMethod = Find(second, "Add");
        var result = session.Read(second, secondMethod, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Null(result.Failure);
        Assert.NotNull(result.Function);
        Assert.Equal(2, session.PipelineCount);
        Assert.NotSame(session.GetPipeline(set.Main), session.GetPipeline(second));
        var formatter = new TypeNameFormatter(set);
        var definition = set.Main.Metadata.GetMethodDefinition(Find(set, "Add")).GetDeclaringType();
        var firstType = formatter.GetTypeFromDefinition(set.Main.Metadata, definition, 0);
        Assert.Same(firstType, formatter.GetTypeFromDefinition(set.Main.Metadata, definition, 0));
        Assert.Same(set.Main, firstType.Owner);
        Assert.Same(second, formatter.GetTypeFromDefinition(second.Metadata, definition, 0).Owner);
        var reference = set.Main.Metadata.TypeReferences.First();
        Assert.Same(set.Main, formatter.GetTypeFromReference(set.Main.Metadata, reference, 0).Owner);
        Assert.Same(second, formatter.GetTypeFromReference(second.Metadata, reference, 0).Owner);
    }

    [Fact]
    public void CancellationDoesNotCreateAPipelineAndDisposalReleasesCachedPipelines()
    {
        WithSession((set, session) =>
        {
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();
            Assert.Throws<OperationCanceledException>(() =>
                session.Read(set.Main, Find(set, "Add"), cancellationToken: cancellation.Token));
            Assert.Equal(0, session.PipelineCount);

            Read(set, session, "Add");
            Assert.Equal(1, session.PipelineCount);
            Assert.NotNull(session.GetPipeline(set.Main));

            session.Dispose();
            Assert.Null(session.GetPipeline(set.Main));
            Assert.Throws<ObjectDisposedException>(() =>
                session.Read(set.Main, Find(set, "Add"), cancellationToken: TestContext.Current.CancellationToken));
        });
    }

    [Fact]
    public async Task ParallelSessionsEmitIdenticalModulesAfterTheirReadersAreDisposed()
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("Concurrent", _ => { });
        EmitAssembly(path, Source);
        CompilationResult CompileInput()
        {
            using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
            return SharpJsCompiler.Compile(set);
        }

        var cancellation = TestContext.Current.CancellationToken;
        var results = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(CompileInput, cancellation)));
        var reference = CompileInput();
        Assert.True(reference.Success, string.Join("\n", reference.Diagnostics));
        Assert.Contains(reference.Files, file => file.RelativePath == "reuse.mjs");
        Assert.All(results, result =>
        {
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Equal(reference.Diagnostics.ToArray(), result.Diagnostics.ToArray());
            Assert.Equal(reference.Files.ToArray(), result.Files.ToArray());
        });
    }

    [Fact]
    public void CompilationTranslationsReportTheV3ExecutionProfile()
    {
        WithSession((set, _) =>
        {
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.NotEmpty(result.MethodTranslations);
            Assert.All(result.MethodTranslations, translation =>
                Assert.StartsWith("ilspy-estree-v3", translation.Profile, StringComparison.Ordinal));
        });
    }

    private static MethodDefinitionHandle Find(AssemblySet set, string name) => Find(set.Main, name);

    private static MethodDefinitionHandle Find(LoadedAssembly assembly, string name) => assembly.Metadata.MethodDefinitions
        .Single(h => assembly.Metadata.GetString(assembly.Metadata.GetMethodDefinition(h).Name) == name);

    private static ILAstMethodResult Read(AssemblySet set, ILAstSession session, string name)
    {
        var result = session.Read(set.Main, Find(set, name), cancellationToken: TestContext.Current.CancellationToken);
        Assert.Null(result.Failure);
        Assert.NotNull(result.Function);
        return result;
    }

    private static void WithSession(Action<AssemblySet, ILAstSession> action)
    {
        using var fixture = new MetadataFixture();
        var path = fixture.WriteAssembly("Reuse", _ => { });
        EmitAssembly(path, Source);
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        using var session = new ILAstSession(set);
        action(set, session);
    }
}
