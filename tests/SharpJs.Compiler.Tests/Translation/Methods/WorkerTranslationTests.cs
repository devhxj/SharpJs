using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Methods;

/// <summary>检查编译器登记的 ESM 身份和字段引用。真正的跨 Worker 差分另由 threading 项目验证。</summary>
public sealed class WorkerTranslationTests : TranslationTest
{
    private const string Program = """
        using System.Threading;
        using SharpJs.Web;

        [Chunk("peer.js")]
        public static class Peer
        {
            public static int Value = 3;
            public static int Read() => Value;
        }

        [Chunk("probe.js")]
        public static class Probe
        {
            private static int __proto__ = 10;
            [System.ThreadStatic] private static int _local;

            private struct Position { internal int X; }
            private sealed class State
            {
                internal static int Calls = 2;
                internal Position Point;
                internal int[] Numbers = new int[2];
                internal void Update() => Interlocked.Increment(ref Point.X);
            }

            private static class Data<T>
            {
                static Data() { Total = 5; }
                internal static int Total;
            }

            public static int Run(int x)
            {
                var state = new State();
                state.Update();
                _local = x;
                Peer.Value = __proto__ + State.Calls + _local;
                Interlocked.Increment(ref Peer.Value);
                return Peer.Read() + Interlocked.Increment(ref Data<int>.Total) + state.Point.X;
            }

            public static void Schedule()
            {
                static void Local() => Interlocked.Increment(ref __proto__);
                var state = new State();
                new Thread(Local).Start();
                new Thread(state.Update).Start();
                new Thread(state.Update).Start();
                ThreadPool.QueueUserWorkItem(_ => state.Numbers[0]++);
            }
        }
        """;

    [Fact]
    public async Task RegisteredCallbacksKeepModuleScopeAndLocalExecution()
    {
        var result = Compile(Program);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "probe.js");
        var register = ImportedName(module, "./bcl/WorkerModule.js", "Register");
        var call = Assert.Single(Calls(module, register));
        var callbacks = Assert.IsType<ArrayExpression>(call.Arguments[2]);
        Assert.Equal(3, callbacks.Elements.Count);
        var fields = Assert.IsType<ArrayExpression>(call.Arguments[3]);
        Assert.DoesNotContain(Nodes(fields).OfType<StringLiteral>(), item => item.Value == "_local");
        Assert.Contains(Nodes(fields).OfType<StringLiteral>(), item => item.Value == "__proto__");
        Assert.DoesNotContain(Functions(module).Where(f => f.Key != "Schedule" && f.Key != "Run"),
            function => module.Body.OfType<ExportNamedDeclaration>().Any(export => export.Declaration == function.Value));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import { Run, Schedule } from "./probe.js";
                import { Value, Read } from "./peer.js";
                import assert from "node:assert/strict";
                assert.equal(Run(1), 21);
                assert.equal(Value, 14);
                assert.equal(Read(), Value);
                assert.equal(Run(2), 23);
                assert.throws(Schedule, /Install SharpJs.Threading.Wasm/);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void WorkerBindingsAreDeterministicAcrossCompilations()
    {
        var first = CompileAndEmitAll(Program);
        var second = CompileAndEmitAll(Program);
        Assert.Equal(first.OrderBy(p => p.Key), second.OrderBy(p => p.Key));
        Assert.Contains("bcl/ThreadPoolModule.js", first.Keys);
        Assert.Contains("bcl/WorkerModule.js", first.Keys);
    }

    [Fact]
    public void LocalSynchronizationDoesNotRequestWorkerInfrastructure()
    {
        var files = CompileAndEmitAll("""
            using System.Threading;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private static readonly object Gate = new();
                private static int _value;
                public static int Run() { lock (Gate) return Interlocked.Increment(ref _value); }
            }
            """);
        Assert.DoesNotContain("bcl/WorkerModule.js", files.Keys);
        Assert.DoesNotContain("bcl/ThreadPoolModule.js", files.Keys);
        Assert.DoesNotContain("import.meta.url", files["probe.js"]);
    }
}
