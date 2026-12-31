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
        // 宿主已将缺失的共享地址归一化为 null，分支不应对同一局部再次补 ?? null。
        var add = Functions(Parse(result, "bcl/InterlockedModule.js"))["Add"];
        Assert.DoesNotContain("CreateStorageReference", Functions(Parse(result, "bcl/RuntimeModule.js")).Keys);
        Assert.DoesNotContain(Nodes(add).OfType<VariableDeclarator>(), node => node.Init is Identifier);
        Assert.Single(MemberCalls(add, "get"));
        Assert.Single(MemberCalls(add, "set"));
        Assert.DoesNotContain(Nodes(add).OfType<LogicalExpression>(), node =>
            node.Operator == Acornima.Operator.NullishCoalescing && node.Left is Identifier && node.Right is NullLiteral);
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
    public async Task FieldReferencesUseStorageConversionsAndPreserveReceiverEvaluation()
    {
        var result = Compile("""
            using System;
            using System.Threading;
            using SharpJs.Web;

            [Chunk("peer.js")]
            public static class Peer { public static uint Bits = uint.MaxValue; }

            [Chunk("probe.js")]
            public static class Probe
            {
                [Wire("$ref$Int32")] public static int Reads;
                private sealed class State
                {
                    internal int Signed;
                    internal uint Unsigned;
                    internal bool Flag;
                    internal void Step()
                    {
                        Interlocked.Increment(ref Signed);
                        Interlocked.Decrement(ref Unsigned);
                        Volatile.Write(ref Flag, true);
                    }
                }

                private static State Pick(State input) { Reads++; return input; }
                public static void Schedule() => new Thread(new State().Step).Start();
                public static int Run([Wire("$ref$Boolean")] int seed)
                {
                    var state = new State();
                    state.Step();
                    ref int first = ref Pick(state).Signed;
                    first += seed;
                    if (!state.Flag || state.Unsigned != uint.MaxValue) return -1;
                    Interlocked.Exchange(ref Peer.Bits, uint.MaxValue);
                    if (Interlocked.CompareExchange(ref Peer.Bits, 9u, uint.MaxValue) != uint.MaxValue) return -2;
                    try { Interlocked.Increment(ref Pick(null).Signed); }
                    catch (NullReferenceException) { return state.Signed; }
                    return -3;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "probe.js");
        var address = ImportedName(module, "./bcl/WorkerModule.js", "FieldAddress");
        var calls = Calls(module, address).ToArray();
        string Factory(CallExpression call) => Assert.IsType<Identifier>(call.Arguments[2]).Name;
        string FactoryFor(string name) => Assert.Single(calls
            .Where(call => call.Arguments[1] is StringLiteral key && key.Value == name)
            .Select(Factory).Distinct());

        Assert.Equal(FactoryFor("Signed"), FactoryFor("Unsigned"));
        Assert.NotEqual(FactoryFor("Signed"), FactoryFor("Flag"));
        Assert.NotEqual("$ref$Int32", FactoryFor("Signed"));
        Assert.NotEqual("$ref$Boolean", FactoryFor("Flag"));
        Assert.NotEqual(FactoryFor("Unsigned"), FactoryFor("Bits"));
        Assert.All(calls, call => Assert.Contains(Factory(call), Functions(module).Keys));
        var step = Assert.Single(Nodes(module).OfType<MethodDefinition>(),
            method => method.Key is Identifier { Name: "Step" });
        Assert.Equal(3, Calls(step, address).Count());
        Assert.All(Calls(step, address), call => Assert.IsType<ThisExpression>(call.Arguments[0]));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import { Run, $ref$Int32 as reads } from "./probe.js";
                import { Bits } from "./peer.js";
                import assert from "node:assert/strict";
                assert.equal(Run(41), 42);
                assert.equal(reads, 2);
                assert.equal(Bits, 9);
                assert.equal(Run(13), 14);
                assert.equal(reads, 4);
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
