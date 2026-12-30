using Acornima;
using Acornima.Ast;
using SharpJs.Compiler.Metadata;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

public sealed class NativeExceptionTests
{
    private static CompilationResult Compile(string project, string name)
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "corpus",
            project, "bin", "Release", "net11.0", name + ".dll"));
        using var set = AssemblySet.Open(path, TestRuntime.SearchDirectories(path));
        var result = SharpJsCompiler.Compile(set);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        return result;
    }

    private static readonly Lazy<Acornima.Ast.Module> Exceptions = new(() =>
        new Parser().ParseModule(Compile("exceptions", "Exceptions").Files.Single(f => f.RelativePath == "exceptions.js").Content));

    [Theory]
    [InlineData("CatchAll", 1, 0)]
    [InlineData("CatchTyped", 1, 0)]
    [InlineData("ThrowNullTyped", 1, 0)]
    [InlineData("FinallyHelper", 0, 1)]
    [InlineData("CatchThrowsWhileFinallyRuns", 2, 1, 2)]
    [InlineData("InnerTryCatchInsideFinally", 2, 1, 2)]
    [InlineData("LeaveNestedLoopFinally", 0, 2)]
    [InlineData("NestedRethrowUsesOwnException", 3, 0, 1)]
    [InlineData("ThrowNullFiltered", 1, 1, 1, 1)]
    [InlineData("FilterExceptionTreatedAsFalse", 1, 1, 1, 1)]
    [InlineData("CrossFrameThrowingFilter", 1, 0, 1, 2)]
    [InlineData("CrossFrameTypedBarrier", 2, 0, 2, 1)]
    [InlineData("TwoLoopsAndCatch", 1, 0, 1)]
    public void UsesNativeScopesOnlyWhenSearchAndUnwindOrderCanBePreserved(
        string name, int catches, int cleanups, int frames = 0, int filters = 0)
    {
        var function = Exceptions.Value.Body.Select(node => node is ExportNamedDeclaration export
                ? export.Declaration : node)
            .OfType<FunctionDeclaration>().Single(f => f.Id?.Name == name);
        var pending = new Stack<Node>();
        pending.Push(function.Body);
        int handlers = 0, finalizers = 0, predicates = 0;
        var calls = new List<string>();
        while (pending.TryPop(out var node))
        {
            if (node is TryStatement { Handler.Param: not null }) handlers++;
            if (node is TryStatement { Handler: { Param: null } }) predicates++;
            if (node is TryStatement { Finalizer: not null }) finalizers++;
            if (node is CallExpression { Callee: Identifier target }) calls.Add(target.Name);
            Assert.False(node is SwitchStatement { Discriminant: Identifier { Name: "$pc" } });
            foreach (var child in node.ChildNodes) pending.Push(child);
        }
        Assert.Equal(filters, predicates);
        Assert.Equal(frames, calls.Count(n => n == "EnterHandler"));
        Assert.Equal(frames, calls.Count(n => n == "LeaveHandler"));
        Assert.Equal(frames, calls.Count(n => n == "MatchHandler"));
        Assert.Equal(cleanups, calls.Count(n => n == "BeforeUnwind"));
        Assert.Equal(cleanups, calls.Count(n => n == "ResumeUnwind"));
        Assert.Equal(catches + cleanups, handlers);
        Assert.Equal(cleanups + frames, finalizers);
    }

    [Fact]
    public void ProtocolSitesKeepSearchCleanupAndResumptionDistinct()
    {
        var result = Compile("exceptions", "Exceptions");
        var filter = Assert.Single(result.MethodTranslations, t => t.Method.Contains("FilterExceptionTreatedAsFalse(", StringComparison.Ordinal));
        var accepted = Assert.Single(filter.Protocols, p => p.Kind == "filter.accept");
        Assert.NotNull(accepted.Target);
        Assert.NotNull(accepted.Clause);
        Assert.Contains(filter.Protocols, p => p.Kind == "filter.decision");
        Assert.Contains(filter.Protocols, p => p.Kind == "filter.reject" && p.Target == null);
        var cursor = Assert.Single(result.MethodTranslations, t => t.Method.Contains("CursorLifetime(", StringComparison.Ordinal));
        Assert.Contains(cursor.Protocols, p => p.Kind == "iterator.acquire");
        Assert.Contains(cursor.Protocols, p => p.Kind == "iterator.MoveNext");
        Assert.Contains(cursor.Protocols, p => p.Kind == "iterator.get_Current");
        Assert.Single(cursor.Protocols, p => p.Kind == "resource.dispose");
        Assert.Contains(cursor.Protocols, p => p.Kind == "leave.cleanup" && p.Target.HasValue);
        Assert.Contains(cursor.Protocols, p => p.Kind == "cleanup.resume");
        Assert.Contains(cursor.Protocols, p => p.Kind == "cleanup.propagate");
        var asyncResult = Compile("async-delegates-generics", "AsyncDelegatesGenerics");
        var state = Assert.Single(asyncResult.MethodTranslations, m =>
            m.Method.Contains("LoopAwaitSum", StringComparison.Ordinal) && m.Protocols.Any(p => p.Kind == "await.suspend"));
        Assert.Contains(state.Protocols, p => p.Kind == "await.test" && p.Target.HasValue);
        Assert.Contains(state.Protocols, p => p.Kind == "await.resume" && p.Target != null && p.Target != p.Block);
        Assert.Contains(state.Protocols, p => p.Kind == "await.result");
        Assert.Contains(state.Protocols, p => p.Kind == "async.fault");
        Assert.Contains(state.Protocols, p => p.Kind == "async.complete");
        var cleanup = Assert.Single(asyncResult.MethodTranslations, m =>
            m.Method.Contains("ResumeCleanup", StringComparison.Ordinal) && m.Protocols.Any(p => p.Kind == "await.suspend"));
        var restored = cleanup.Protocols.Where(p => p.Kind == "await.restore").ToArray();
        Assert.Equal(2, restored.Length);
        Assert.NotEqual(restored[0].Target, restored[1].Target);
        foreach (var point in restored)
        {
            Assert.Contains(cleanup.Protocols, p => p.Kind == "await.test" && p.Target == point.Target);
            Assert.Contains(cleanup.Protocols, p => p.Kind == "await.result" && p.Block == point.Target);
        }
    }

    [Fact]
    public void AsyncLoopResumesWithoutDispatcherOrFilterRuntime()
    {
        var result = Compile("async-delegates-generics", "AsyncDelegatesGenerics");
        var script = result.Files.Single(f => f.RelativePath == "async-cases.js").Content;
        Assert.Contains("export async function LoopAwaitSum(n)", script);
        Assert.Contains("await 0", script);
        Assert.DoesNotContain("$LoopAwaitSum$State", script);
        Assert.Contains(result.MethodTranslations, t => t.Method.Contains(" LoopAwaitSum(") &&
            t.CompletedStages.Contains("NativeAsync") && t.VisitedNodes.Contains("Await"));
        var loop = Assert.Single(result.MethodTranslations, t => t.Method.Contains("LoopAwaitSum", StringComparison.Ordinal) &&
            t.Method.Contains("MoveNext", StringComparison.Ordinal));
        Assert.Equal("ILSpy", loop.Provider);
        Assert.Contains("ILFunction", loop.VisitedNodes);
        Assert.Contains("BlockContainer", loop.VisitedNodes);
        Assert.Contains(loop.Protocols, p => p.Kind == "await.resume");
        Assert.DoesNotContain("switch ($pc)", script);
        var runtime = string.Join('\n', result.Files.Where(f => result.GeneratedModules.Contains(f.RelativePath)).Select(f => f.Content));
        Assert.DoesNotContain("_activeHandler", runtime);
        Assert.DoesNotContain("EnterHandler", runtime);
    }

    [Fact]
    public async Task HandlerStackIsRestoredAfterNestedSearchAndUncaughtExceptions()
    {
        var result = Compile("exceptions", "Exceptions");
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        result.WriteTo(dir);
        var file = Path.Combine(dir, "filters.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, """
            import assert from "node:assert/strict";
            import * as cases from "./exceptions.js";
            import * as runtime from "./bcl/ExceptionModule.js";
            const error = Object.freeze(new Error("frozen"));
            assert.equal("_activeHandler" in runtime, false);
            assert.throws(cases.ThrowDerivedException, e => e instanceof Error &&
              e.message === "failed" && e.cause instanceof Error && e.cause.message === "cause");
            for (let i = 0; i < 3; i++) {
              assert.throws(cases.CrossFrameDecline, e => e.name === "System.ArgumentException");
              assert.equal(runtime.BeforeUnwind(error), null);
              assert.equal(cases.CrossFrameLocalCatch(), "AABBTFITWFC");
              assert.equal(cases.CrossFrameReentrantFilter(), "TTFWFC");
              assert.equal(cases.CrossFrame(2), "TW:innerW:firstFW:secondMC");
              assert.equal(runtime.BeforeUnwind(error), null);
            }
            let visits = 0;
            const frame = runtime.EnterHandler(e => {
              visits++;
              assert.equal(e, error);
              return 7;
            });
            const result = runtime.BeforeUnwind(error);
            runtime.ResumeUnwind(result);
            runtime.LeaveHandler(frame);
            assert.equal(runtime.MatchHandler(frame, error), 7);
            assert.equal(visits, 1);
            assert.equal(runtime.BeforeUnwind(error), null);
            process.stdout.write("ok");
            """, cancellation);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("ok", node.Stdout);
    }

    [Fact]
    public async Task NonGenericForeachClosesNativeIteratorOnReturnAndPropagatesCleanupFailure()
    {
        var result = Compile("bcl-interfaces", "BclInterfaces");
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        result.WriteTo(dir);
        var file = Path.Combine(dir, "non-generic.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, """
            import assert from "node:assert/strict";
            import { FirstObject } from "./interfaces.js";
            const failure = new Error("cleanup");
            let opened = 0, closed = 0;
            const source = {
              *[Symbol.iterator]() {
                opened++;
                try { yield "first"; yield "second"; }
                finally { if (++closed === 2) throw failure; }
              }
            };
            assert.equal(FirstObject(source), "first");
            assert.equal(closed, 1);
            assert.throws(() => FirstObject(source), error => error === failure);
            assert.deepEqual([opened, closed], [2, 2]);
            """, cancellation);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
    }

    [Fact]
    public async Task LinqDisposesEachIteratorExactlyOnceAndPreservesThrownObjects()
    {
        var result = Compile("bcl-bindings", "BclBindings");
        using var fixture = new MetadataFixture();
        var dir = Path.GetDirectoryName(fixture.WriteAssembly("Scratch", _ => { }))!;
        result.WriteTo(dir);
        var file = Path.Combine(dir, "iterators.mjs");
        var cancellation = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(file, """
            import assert from "node:assert/strict";
            import { Read } from "./bcl/MetadataModule.js";
            import { Count as count, Sum as sum, First as first, ToList as materialize,
                     Where as where, Select as select } from "./bcl/EnumerableModule.js";
            function list(source) {
              const type = "System.Collections.Generic.List<System.Int32>";
              const result = materialize(source, type, "System.Int32");
              assert.equal(Read(result).TypeName, type);
              assert.equal(Read(result).ElementBox, "System.Int32");
              assert.equal(Object.hasOwn(result, "$version"), false);
              return Array.from(result);
            }
            const readError = new Error("read"), closeError = new Error("close");
            function observe(action, mode, expected, error = null) {
              let closeCount = 0, reads = 0;
              const source = {
                [Symbol.iterator]() {
                  return {
                    next() {
                      if (mode === "next") throw readError;
                      if (mode === "value") return { done: false, get value() { throw readError; } };
                      return ++reads <= 2 ? { done: false, value: reads } : { done: true };
                    },
                    return() {
                      closeCount++;
                      if (mode === "close") throw closeError;
                      return { done: true };
                    }
                  };
                }
              };
              if (error) assert.throws(() => action(source), e => e === error);
              else assert.deepEqual(action(source), expected);
              assert.equal(closeCount, 1);
              if (action === first && mode === "normal") assert.equal(reads, 1);
            }
            for (const [action, value] of [[first, 1], [count, 2], [sum, 3], [list, [1, 2]]]) {
              observe(action, "normal", value);
              observe(action, "next", null, readError);
              observe(action, "close", null, closeError);
              if (action !== count) observe(action, "value", null, readError);
            }
            const query = source => select(where(source, n => n > 1), n => n * 3);
            observe(source => list(query(source)), "normal", [6]);
            observe(source => first(query(source)), "normal", 6);
            observe(source => list(query(source)), "next", null, readError);
            observe(source => list(query(source)), "close", null, closeError);
            observe(source => count(where(source, () => { throw readError; })), "normal", null, readError);
            observe(source => first(select(source, () => { throw readError; })), "close", null, closeError);
            const events = [];
            const repeated = query({
              [Symbol.iterator]() {
                events.push("open");
                let i = 0;
                return {
                  next() { events.push("next"); return { done: i === 2, value: ++i }; },
                  return() { events.push("close"); return { done: true }; }
                };
              }
            });
            assert.deepEqual(events, []);
            assert.equal(first(repeated), 6);
            assert.deepEqual(list(repeated), [6]);
            assert.deepEqual(events, ["open","next","next","close","open","next","next","next","close"]);
            process.stdout.write("ok");
            """, cancellation);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("ok", node.Stdout);
    }
}
