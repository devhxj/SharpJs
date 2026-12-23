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
        using var set = AssemblySet.Open(path, [Path.GetDirectoryName(path)!, AssemblySet.FrameworkDirectory]);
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
        Assert.Equal(frames, calls.Count(n => n == "__sjs_enterHandler"));
        Assert.Equal(frames, calls.Count(n => n == "__sjs_leaveHandler"));
        Assert.Equal(frames, calls.Count(n => n == "__sjs_matchHandler"));
        Assert.Equal(cleanups, calls.Count(n => n == "__sjs_beforeUnwind"));
        Assert.Equal(cleanups, calls.Count(n => n == "__sjs_resumeUnwind"));
        Assert.Equal(catches + cleanups, handlers);
        Assert.Equal(cleanups + frames, finalizers);
    }

    [Fact]
    public void AsyncLoopResumesWithoutDispatcherOrFilterRuntime()
    {
        var result = Compile("async-delegates-generics", "AsyncDelegatesGenerics");
        var types = result.Files.Single(f => f.RelativePath == "__types.js").Content;
        Assert.Contains("while (true)", types);
        Assert.Contains("__sjs_resume = false", types);
        Assert.DoesNotContain("switch ($pc)", types);
        var runtime = result.Files.Single(f => f.RelativePath == "runtime.mjs").Content;
        Assert.DoesNotContain("_activeHandler", runtime);
        Assert.DoesNotContain("__sjs_enterHandler", runtime);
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
            import * as runtime from "./runtime.mjs";
            const error = Object.freeze(new Error("frozen"));
            assert.equal("_activeHandler" in runtime, false);
            for (let i = 0; i < 3; i++) {
              assert.throws(cases.CrossFrameDecline, e => e.$type === "System.ArgumentException");
              assert.equal(runtime.__sjs_beforeUnwind(error), null);
              assert.equal(cases.CrossFrameLocalCatch(), "AABBTFITWFC");
              assert.equal(cases.CrossFrameReentrantFilter(), "TTFWFC");
              assert.equal(cases.CrossFrame(2), "TW:innerW:firstFW:secondMC");
              assert.equal(runtime.__sjs_beforeUnwind(error), null);
            }
            let visits = 0;
            const frame = runtime.__sjs_enterHandler(e => {
              visits++;
              assert.equal(e, error);
              return 7;
            });
            const result = runtime.__sjs_beforeUnwind(error);
            runtime.__sjs_resumeUnwind(result);
            runtime.__sjs_leaveHandler(frame);
            assert.equal(runtime.__sjs_matchHandler(frame, error), 7);
            assert.equal(visits, 1);
            assert.equal(runtime.__sjs_beforeUnwind(error), null);
            process.stdout.write("ok");
            """, cancellation);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("ok", node.Stdout);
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
            import { _8a74d26540912628 as count, _ab4af6687b953815 as sum,
                     _b1166f8aa648e20c as first, _f536c7d7b3e1ce40 as list,
                     _628092e4f4b1d083 as where, _decac836516a89d1 as select } from "./__bindings.js";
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
            process.stdout.write("ok");
            """, cancellation);
        var node = await NodeHostClient.RunFileAsync(file, cancellationToken: cancellation);
        Assert.True(node.ExitCode == 0, node.Stderr);
        Assert.Equal("ok", node.Stdout);
    }
}
