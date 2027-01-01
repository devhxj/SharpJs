using Acornima.Ast;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class StateMachineAdoptionTests : TranslationTest
{
    [Fact]
    public void RecoveredExportDropsItsUnreferencedBuilderAndMachine()
    {
        var result = Compile("""
            using System.Threading.Tasks;
            using SharpJs.Web;
            [Chunk("pause.mjs")]
            public static class Example
            {
                public static async Task<int> Pause(int n) { await Task.Yield(); return n; }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Assert.Single(result.Files, f => f.RelativePath == "pause.mjs").Content;
        Assert.Contains("await 0", module);
        Assert.DoesNotContain("import ", module);
        Assert.Empty(result.GeneratedModules.Paths);
        Assert.DoesNotContain("class ", module);
    }

    [Fact]
    public async Task NativeSuspensionPreservesMicrotaskOrderAndManagedCallersKeepTaskStatus()
    {
        var compiled = Compile("""
            using System.Threading.Tasks;
            using SharpJs.Web;
            [Chunk("native.mjs")]
            public static class Native
            {
                public static async Task<int> Pause(int x) { await Task.Yield(); return x + 1; }
                public static async Task<int> Called(int x) { await Task.Yield(); return x + 2; }
                public static async Task<int> Relay(int x) => await Called(x);
                public static async Task<int> Ready(int x) => await Task.FromResult(x);
            }
            """);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        var script = compiled.Files.Single(file => file.RelativePath == "native.mjs").Content;
        Assert.Contains("async function Pause(", script);
        Assert.Contains("await 0", script);
        Assert.Contains("async function Ready(", script);
        Assert.DoesNotContain("async function Called(", script);
        Assert.Contains(compiled.MethodTranslations, row => row.CompletedStages.Contains("NativeAsync"));
        Assert.Contains(compiled.MethodTranslations, row => row.JsName == "Called" &&
            row.CompletedStages.Contains("ManagedAsync"));
        var module = Parse(compiled, "native.mjs");
        Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
        Assert.Single(Calls(Functions(module)["Called"], "StartAsync"));
        await Check(compiled, """
            import { Pause, Ready, Relay } from "./native.mjs";
            const order = [];
            const result = Pause(2147483647).then(n => order.push(n));
            queueMicrotask(() => order.push("tick"));
            order.push("now");
            await result;
            order.push(await Relay(5));
            const ready = Ready(7).then(n => order.push(n));
            queueMicrotask(() => order.push("after ready"));
            await ready;
            process.stdout.write(JSON.stringify(order));
            """, """["now","tick",-2147483648,7,7,"after ready"]""");
    }

    [Fact]
    public void NativeSuspensionCannotBypassAnOverriddenYieldBinding()
    {
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        var dll = Path.Combine(directory, "Pause.dll");
        EmitAssembly(dll, """
            using System.Threading.Tasks;
            using SharpJs.Web;
            [Chunk("pause.mjs")]
            public static class Entry
            {
                public static async Task<int> Pause(int x) { await Task.Yield(); return x + 1; }
            }
            """);
        using var set = AssemblySet.Open(dll, [directory, TestRuntime.Directory]);
        var result = ProducerFixture.Compile(set, new BindingTable([
            new BindingEntry("System.Runtime.CompilerServices.YieldAwaitable System.Threading.Tasks.Task::Yield()",
                "", "Observable custom suspension", Kind: BindingKind.Inline, InlineTemplate: "globalThis.customYield()")]));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain(result.MethodTranslations, t => t.CompletedStages.Contains("NativeAsync"));
        Assert.Contains(result.Files, f => f.Content.Contains("globalThis.customYield()", StringComparison.Ordinal));
    }

    [Fact]
    public async Task IteratorExportWithNestedCleanupCannotDropDisposal()
    {
        var result = Compile("""
            using System.Collections.Generic;
            using SharpJs.Web;
            [Chunk("cleanup.mjs")]
            public static class Cleanup
            {
                public static int Trace;
                public static IEnumerator<int> Values(int x)
                {
                    try
                    {
                        try { yield return x; }
                        finally { Trace = 1; }
                        yield return x + 1;
                    }
                    finally { Trace = Trace * 10 + 2; }
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.MethodTranslations, t => t.CompletedStages.Contains("NativeIterator"));
        await Check(result, """
            import { Values, Trace } from "./cleanup.mjs";
            const first = Values(7);
            const log = [Trace, first.next().value, Trace, first.return().done, Trace];
            const second = Values(4);
            log.push(second.next().value, second.next().value, Trace, second.next().done, Trace);
            process.stdout.write(JSON.stringify(log));
            """, "[0,7,0,true,12,4,5,1,true,12]");
    }

    [Fact]
    public async Task NativeBranchesAndLoopsKeepEachSuspensionAndIteratorStep()
    {
        var result = Compile("""
            using System.Collections.Generic;
            using System.Threading.Tasks;
            using SharpJs.Web;
            [Chunk("loops.mjs")]
            public static class Loops
            {
                public static async Task<int> Sum(int n)
                {
                    int result = 0;
                    if (n < 0) { await Task.Yield(); return -1; }
                    for (int i = 0; i < n; i++) { await Task.Yield(); result += i; }
                    await Task.Yield();
                    return result;
                }

                public static IEnumerator<int> Count(int n)
                {
                    for (int i = 0; i < n; i++) yield return i * 2;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.MethodTranslations, t => t.CompletedStages.Contains("NativeIterator"));
        Assert.Contains(result.MethodTranslations, t => t.CompletedStages.Contains("NativeAsync"));
        await Check(result, """
            import { Sum, Count } from "./loops.mjs";
            const log = [];
            const done = Sum(4).then(value => log.push(value));
            queueMicrotask(() => log.push("first"));
            await done;
            log.push(await Sum(-2),await Sum(0),[...Count(4)],[...Count(0)]);
            process.stdout.write(JSON.stringify(log));
            """, """["first",6,-1,0,[0,2,4,6],[]]""");
    }

    [Fact]
    public async Task IteratorCleanupImportsItsOwnTargetAndPreservesErrors()
    {
        var result = Compile("""
            using System.Collections.Generic;
            using SharpJs.Web;
            [Chunk("effects.mjs")]
            public static class Effects
            {
                public static int Trace;
                public static void Finish(int value)
                {
                    Trace += value;
                    if (value < 0) throw new System.InvalidOperationException("cleanup");
                }
            }
            [Chunk("sequence.mjs")]
            public static class Sequence
            {
                public static IEnumerator<int> Values(int value)
                {
                    try { yield return value; }
                    finally { Effects.Finish(value); }
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Contains(result.ModuleDependencies, d => d.FromModule == "sequence.mjs" && d.ToModule == "effects.mjs");
        var program = Parse(result, "sequence.mjs");
        Assert.Empty(Nodes(program).OfType<Acornima.Ast.ClassDeclaration>());
        var cleanup = Assert.Single(Nodes(program).OfType<Acornima.Ast.TryStatement>()).Finalizer!;
        Assert.Single(Calls(cleanup, "Finish"));
        await Check(result, """
            import { Values } from "./sequence.mjs";
            import { Trace } from "./effects.mjs";
            const skipped = Values(10);
            skipped.return();
            const it = Values(7);
            const log = [Trace, it.next().value, Trace, it.return().done, Trace, it.return().done, Trace];
            const bad = Values(-1);
            bad.next();
            try { bad.return(); } catch (e) { log.push(e.message); }
            log.push(Trace);
            process.stdout.write(JSON.stringify(log));
            """, "[0,7,0,true,7,true,7,\"cleanup\",6]");
    }

    [Fact]
    public void RecoveredIteratorCleanupKeepsExplicitProhibitions()
    {
        var result = Compile("""
            using System.Collections.Generic;
            using SharpJs.Web;
            [Chunk("blocked.js")]
            public static class Entry
            {
                public static IEnumerator<int> Values(int x)
                {
                    try { yield return x; }
                    finally { _ = string.IsInterned("forbidden"); }
                }
            }
            """);
        Assert.False(result.Success);
        Assert.Empty(result.Files);
        Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("IsInterned"));
    }

    [Fact]
    public async Task IteratorExportsYieldLazilyAndRemainIndependent()
    {
        var compiled = Compile("""
            using System.Collections.Generic;
            using SharpJs.Web;
            [Chunk("native.mjs")]
            public static class Native
            {
                public static IEnumerator<int> Values(int x) { yield return x; yield return x + 1; }
            }
            """);
        Assert.True(compiled.Success, string.Join("\n", compiled.Diagnostics));
        Assert.Contains(compiled.MethodTranslations, row => row.CompletedStages.Contains("NativeIterator"));
        Assert.Contains("Values(x: number): IterableIterator<number>", compiled.Files.Single(f => f.RelativePath == "native.d.mts").Content);
        Assert.Contains("yield ", compiled.Files.Single(f => f.RelativePath == "native.mjs").Content);
        static IEnumerator<int> Values(int x) { yield return x; yield return x + 1; }
        using var first = Values(int.MaxValue);
        using var second = Values(4);
        Assert.True(first.MoveNext());
        Assert.True(second.MoveNext());
        var left = first.Current;
        var right = second.Current;
        second.Dispose();
        Assert.True(first.MoveNext());
        var next = first.Current;
        var expected = System.Text.Json.JsonSerializer.Serialize(new object[] {
            left, right, true, next, !second.MoveNext(), !first.MoveNext() });
        await Check(compiled, """
            import { Values } from "./native.mjs";
            const a = Values(2147483647), b = Values(4);
            process.stdout.write(JSON.stringify([a.next().value, b.next().value, b.return().done,
                a.next().value, b.next().done, a.next().done]));
            """, expected);
    }

    [Fact]
    public async Task ConcurrentAsyncEnumeratorsHaveIndependentParametersAndFinally()
    {
        var result = Compile("""
            using System.Collections.Generic;
            using System.Threading.Tasks;
            using SharpJs.Web;
            [Chunk("stream.mjs")]
            public static class Stream
            {
                public static int Closed;
                public static async IAsyncEnumerable<int> Items(int n)
                {
                    try
                    {
                        await Task.Yield();
                        n += 1;
                        yield return n;
                        await Task.Yield();
                        yield return n + 1;
                    }
                    finally { Closed += 1; }
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var method = Assert.Single(result.MethodTranslations, x => x.CompletedStages.Contains("NativeAsyncIterator"));
        Assert.Contains("TargetExpressions", method.CompletedStages);
        Assert.Contains("PlaceDeclarations", method.CompletedStages);
        await Check(result, """
            import { Items, Closed } from "./stream.mjs";
            const stream = Items(2147483647);
            const a = stream[Symbol.asyncIterator](), b = stream[Symbol.asyncIterator]();
            const log = [(await a.next()).value, (await b.next()).value, Closed];
            await a.return();
            log.push(Closed, (await b.next()).value, (await b.next()).done, Closed);
            await b.return();
            log.push(Closed);
            process.stdout.write(JSON.stringify(log));
            """, "[-2147483648,-2147483648,0,1,-2147483647,true,2,2]");
    }

    private static async Task Check(CompilationResult result, string code, string expected)
    {
        using var fixture = new MetadataFixture();
        var directory = Path.GetDirectoryName(fixture.WriteAssembly("Runner", _ => { }))!;
        result.WriteTo(directory);
        var path = Path.Combine(directory, "check.mjs");
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(path, code, token);
        var node = await NodeHostClient.RunFileAsync(path, cancellationToken: token);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal(expected, node.Stdout);
    }
}
