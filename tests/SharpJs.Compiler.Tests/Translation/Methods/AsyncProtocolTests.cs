using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Methods;

/// <summary>让状态机和直接异步 CIL 使用相同的输入，分别检查实际生成的 JS 以及调用方可观察的行为。</summary>
public sealed class AsyncProtocolTests : TranslationTest
{
    [Fact]
    public Task RecoveredConstructorsPreserveOperandOrderAndCopyAtTheWrite() => CompareExports("""
        using System;
        using System.Threading.Tasks;
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            static int order;
            static int Mark(int x) { order = order * 10 + x; return x; }

            public static async Task<int> Pair(int x)
            {
                await Task.Yield();
                order = 0;
                var pair = (Left: Mark(x), Right: Mark(x + 1));
                var result = pair.Right * 10 + pair.Left + order * 100;
                await Task.Yield();
                return result;
            }

            public static async Task<int> Copy(int x)
            {
                await Task.Yield();
                var pair = (Left: x, Right: x + 1);
                var before = pair;
                pair.Left++;
                return before.Left * 10 + pair.Left + before.Right;
            }
        }
        """, [int.MinValue, -2, 0, 1, 5, int.MaxValue], module =>
        {
            var methods = Functions(module);
            var pair = methods["Pair"];
            Assert.True(pair.Async);
            Assert.Equal(2, Nodes(pair).OfType<AwaitExpression>().Count());
            Assert.Equal(2, Calls(pair, "Mark").Count());
            Assert.True(methods["Copy"].Async);
            Assert.Empty(Calls(module, "CreateAsyncBuilder"));
        });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AwaitedClosuresRetainBothResumptionsAndSynchronousCompletion(bool direct)
    {
        const string source = """
            using System;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static async Task<int> Delayed(int x)
                {
                    async Task<int> Add(int y) { await Task.Yield(); return x += y; }
                    int a = await Add(2);
                    return a * 10 + await Add(3) + x;
                }
                public static async Task<int> Ready(int x)
                {
                    async Task<int> Add(int y) => await Task.FromResult(x += y);
                    int a = await Add(2);
                    return a * 10 + await Add(3) + x;
                }
                public static async Task<int> Divide(int x, int y)
                {
                    Func<int, Task<int>> divide = async d => { await Task.Yield(); return x / d; };
                    return await divide(y);
                }
                public static async Task<int> Assign(int x)
                {
                    async Task<int> Next() { await Task.Yield(); return x++; }
                    x = await Next();
                    return x;
                }
                public static async Task<int> Before(int x)
                {
                    async Task<int> Next() { await Task.Yield(); return x++; }
                    return x + await Next();
                }
                public static async Task<int> After(int x)
                {
                    async Task<int> Next() { await Task.Yield(); return x++; }
                    return await Next() + x;
                }
                public static async Task<int> Chain(int x)
                {
                    async Task<int> Next(int y) { await Task.Yield(); return x++ + y; }
                    return await Next(await Next(x));
                }
                public static async Task<int> Keep(int x)
                {
                    async Task<int> Add(int y) { await Task.Yield(); return x += y; }
                    var task = Add(2);
                    if (task.IsCompleted) return -1;
                    int a = await task;
                    return task.IsCompletedSuccessfully ? a * 10 + await Add(3) + x : -2;
                }
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileProgram(dir, source, direct);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var module = Parse(result, "probe.js");
            var functions = Functions(module);
            Assert.True(functions["Delayed"].Async);
            Assert.Equal(3, Nodes(functions["Delayed"]).OfType<AwaitExpression>().Count());
            Assert.Empty(Nodes(functions["Ready"]).OfType<AwaitExpression>());
            foreach (var name in new[] { "Delayed", "Ready", "Divide", "Assign", "Before", "After", "Chain" })
            {
                Assert.Empty(Calls(functions[name], "GetAwaiter"));
                Assert.Empty(Nodes(functions[name]).OfType<NewExpression>());
            }
            Assert.Single(Calls(functions["Keep"], "TaskIsCompleted"));
            // 带 PDB 的闭包类可以按源文件分到独立模块。唯一保留的托管任务来自 Keep。
            Assert.Single(result.Files.Where(f => f.RelativePath.EndsWith(".js", StringComparison.Ordinal))
                .SelectMany(f => Calls(new Acornima.Parser().ParseModule(f.Content), "StartAsync")));
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Delayed, Ready, Divide, Keep, Assign, Before, After, Chain } from "./probe.js";
                const events = [];
                Delayed(1).then(value => events.push(["delayed", value]));
                Ready(1).then(value => events.push(["ready", value]));
                assert.deepEqual(events, []);
                await Promise.resolve();
                assert.deepEqual(events, [["ready", 42]]);
                for (let i = 0; i < 3; i++) await Promise.resolve();
                assert.deepEqual(events, [["ready", 42]]);
                await Promise.resolve();
                assert.deepEqual(events, [["ready", 42], ["delayed", 42]]);
                assert.deepEqual(await Promise.all([Delayed(2), Delayed(10)]), [54, 150]);
                assert.equal(await Divide(-11, 2), -5);
                await assert.rejects(Divide(4, 0));
                assert.equal(await Assign(7), 7);
                assert.equal(await Before(7), 14);
                assert.equal(await After(7), 15);
                assert.equal(await Chain(7), 22);
                assert.equal(await Keep(1), 42);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DirectAwaitRequiresPendingTaskAndUnprojectedResult(bool direct)
    {
        const string source = """
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static async Task<int> Forward(int x) => await Steps.Step(x);
                public static async Task<int> Configured(int x) => await Steps.Step(x).ConfigureAwait(false);
                public static async Task<int> Letter(int x) => 1 + await Steps.Letter(x);
                public static async Task<int> Conditional(int x) => await Steps.Maybe(x);
                public static async Task<int> Saved(int x)
                {
                    var task = Steps.Step(x);
                    await Task.Yield();
                    return await task;
                }
                public static async Task<int> Observe(int x)
                {
                    var task = Steps.Step(x);
                    if (task.IsCompleted) return -1;
                    var value = await task;
                    return task.IsCompletedSuccessfully ? value : -2;
                }
                public static async Task<int> Twice(int x)
                {
                    var task = Steps.Step(x);
                    return await task + await task;
                }
                public static async Task<int> Replaced(int x)
                {
                    var task = Steps.Step(x);
                    var first = await task;
                    if (x > 0) task = Steps.Step(first);
                    return first + await task;
                }
                public static async Task<int> RepeatedLetter(int x)
                {
                    var task = Steps.Letter(x);
                    return await task + await task;
                }
                public static int Trace;
                private static bool Mark() { Trace++; return false; }
                public static async Task<int> Effect(int x) => await Steps.Step(x).ConfigureAwait(Mark());
            }
            [SharpJs.Web.Chunk("steps.js")]
            public static class Steps
            {
                public static async Task<int> Step(int x) { await Task.Yield(); return x + 1; }
                public static async Task<char> Letter(int x) { await Task.Yield(); return (char)x; }
                public static async Task<int> Maybe(int x) { if (x < 0) await Task.Yield(); return x; }
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileProgram(dir, source, direct, maps: true);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var functions = Functions(Parse(result, "probe.js"));
            foreach (var name in new[] { "Forward", "Configured" })
            {
                var wait = Assert.Single(Nodes(functions[name]).OfType<AwaitExpression>());
                Assert.Single(Calls(wait, "Step"));
                Assert.Empty(Calls(functions[name], "GetAwaiter"));
            }
            foreach (var name in new[] { "Saved", "Letter", "Conditional" })
                Assert.Single(Calls(functions[name], "GetAwaiterResult"));
            foreach (var name in new[] { "Observe", "Twice" })
            {
                Assert.Single(Nodes(functions[name]).OfType<AwaitExpression>());
                Assert.Empty(Calls(functions[name], "GetAwaiter"));
                Assert.Single(Calls(functions[name], "Step"));
            }
            Assert.Single(Calls(functions["Observe"], "TaskIsCompleted"));
            Assert.Single(Calls(functions["Observe"], "TaskSucceeded"));
            Assert.Single(Calls(Assert.Single(Nodes(functions["Twice"]).OfType<AwaitExpression>()), "Step"));
            Assert.Single(Calls(functions["Effect"], "Mark"));
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Forward, Configured, Letter, Conditional, Saved, Effect, Trace } from "./probe.js";
                import { Observe, Twice, Replaced, RepeatedLetter } from "./probe.js";
                const events = [];
                Forward(3).then(x => events.push(x));
                Saved(6).then(x => events.push(x));
                Conditional(1).then(x => events.push(x));
                await Promise.resolve();
                assert.deepEqual(events, [1]);
                await Promise.resolve();
                assert.deepEqual(events, [1, 7]);
                await Promise.resolve();
                assert.deepEqual(events, [1, 7, 4]);
                // 第二次等待同一已完成的任务不应在 Forward 与 Twice 之间多排一个微任务。
                events.length = 0;
                Twice(4).then(x => events.push(x));
                Observe(5).then(x => events.push(x));
                Forward(6).then(x => events.push(x));
                await Promise.resolve();
                await Promise.resolve();
                assert.deepEqual(events, []);
                await Promise.resolve();
                assert.deepEqual(events, [10, 6, 7]);
                assert.equal(await Replaced(2), 7);
                assert.equal(await Replaced(-2), -2);
                assert.equal(await RepeatedLetter(65), 130);
                assert.equal(await Configured(4), 5);
                assert.equal(await Letter(65), 66);
                assert.equal(await Conditional(-1), -1);
                const pending = Effect(9);
                assert.equal(Trace, 1);
                assert.equal(await pending, 10);
                assert.equal(Trace, 1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SingleInitialYieldRetainsCompletionStatusAndReceiver(bool direct)
    {
        const string source = """
            using System;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                private sealed class Counter(int x)
                {
                    public async Task<int> Read()
                    {
                        await Task.Yield();
                        return x;
                    }
                }
                public static async Task<int> Read(int x) => await new Counter(x).Read();
                public static async Task<int> Work(int x)
                {
                    await Task.Yield();
                    if (x == 0) throw new OperationCanceledException();
                    if (x < 0) throw new InvalidOperationException();
                    return x;
                }
                public static async Task<int> State(int x)
                {
                    var task = Work(x);
                    if (task.IsCompleted) return -1;
                    try { return await task; }
                    catch (OperationCanceledException) { return task.IsCanceled ? 1 : -2; }
                    catch (InvalidOperationException) { return task.IsFaulted ? 2 : -3; }
                }
                public static int Trace;
                public static async Task<int> Twice(int x)
                {
                    await Task.Yield();
                    Trace = 1;
                    await Task.Yield();
                    return Trace = x;
                }
                public static async Task<int> Prefix(int x)
                {
                    Trace = x;
                    await Task.Yield();
                    return Trace;
                }
                public static async Task<int> Both(int x) => await Prefix(x) + await Twice(x);
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileProgram(dir, source, direct);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var functions = Functions(Parse(result, "probe.js"));
            Assert.IsType<ArrowFunctionExpression>(Assert.Single(Calls(functions["Work"], "StartAsync")).Arguments[0]);
            foreach (var name in new[] { "Twice", "Prefix" })
                Assert.True(Assert.Single(Nodes(functions[name]).OfType<FunctionExpression>()).Generator);
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Read, State, Prefix, Twice, Trace } from "./probe.js";
                assert.deepEqual(await Promise.all([Read(7), Read(12)]), [7, 12]);
                assert.deepEqual(await Promise.all([State(8), State(0), State(-1)]), [8, 1, 2]);
                const early = Prefix(3);
                assert.equal(Trace, 3);
                assert.equal(await early, 3);
                const late = Twice(4);
                assert.equal(Trace, 3);
                await Promise.resolve();
                assert.equal(Trace, 1);
                assert.equal(await late, 4);
                assert.equal(Trace, 4);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task PromiseResultsKeepTheirDeclaredRepresentation(bool direct, bool managedCaller)
    {
        const string consumer = """
            public static async Task<int> Read()
            {
                if (!await Flag(1) || await Flag(0)) return -1;
                var c = await Letter(65);
                var array = await Letters(c);
                var next = await Value(array[1]);
                return c + array[0] + next;
            }
            """;
        var source = $$"""
            using System.Threading.Tasks;

            [SharpJs.Web.Chunk("probe.js")]
            public static class Entry
            {
                public static async Task<bool> Flag(int x) { await Task.Yield(); return x != 0; }
                public static async Task<char> Letter(int x) { await Task.Yield(); return (char)x; }
                public static async Task<char[]> Letters(char c)
                {
                    await Task.Yield();
                    return new[] { c, (char)(c + 1) };
                }
                public static async ValueTask<char> Value(char c) => await ValueTask.FromResult((char)(c + 1));
                {{(managedCaller ? consumer : "")}}
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileProgram(dir, source, direct);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var declarations = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
            Assert.Contains("export function Flag(x: number): Promise<boolean>;", declarations);
            Assert.Contains("export function Letter(x: number): Promise<string>;", declarations);
            Assert.Contains("export function Letters(c: string): Promise<Uint16Array>;", declarations);
            Assert.Contains("export function Value(c: string): Promise<string>;", declarations);
            if (!managedCaller)
            {
                var module = Parse(result, "probe.js");
                Assert.All(Functions(module).Values, f => Assert.True(f.Async, f.Id!.Name));
                Assert.DoesNotContain(module.Body.OfType<ImportDeclaration>(), d => d.Source.Value == "./bcl/TaskModule.js");
            }
            await Execute(dir, result, $$"""
                import assert from "node:assert/strict";
                import * as entry from "./probe.js";
                const letter = entry.Letter(65);
                assert.ok(letter instanceof Promise);
                assert.equal(await letter, "A");
                assert.equal(await letter, "A");
                assert.equal(await entry.Flag(0), false);
                assert.equal(await entry.Flag(-1), true);
                assert.deepEqual(await entry.Letters("A"), new Uint16Array([65, 66]));
                assert.equal(await entry.Value("B"), "C");
                {{(managedCaller ? "assert.equal(await entry.Read(), 197);" : "")}}
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LoopResumesWithoutRepeatingTheLeftOperand(bool direct)
    {
        const string source = """
            using System.Threading.Tasks;

            [SharpJs.Web.Chunk("probe.js")]
            public static class Entry
            {
                private static int calls;
                private static async Task<bool> Test(int x)
                {
                    ++calls;
                    await Task.Yield();
                    return x < 3;
                }
                private static async Task<int> Count(int limit)
                {
                    int left = 0, body = 0;
                    calls = 0;
                    while (left++ < limit && await Test(left)) body++;
                    return 100 * left + 10 * calls + body;
                }
                public static async Task<int> Run(int limit) => await Count(limit);
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileProgram(dir, source, direct);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./probe.js";
                assert.equal(await Run(0), 100);
                assert.equal(await Run(1), 211);
                assert.equal(await Run(2), 322);
                assert.equal(await Run(4), 332);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CompletedFactoriesNeedNoTaskOrAwaiter(bool direct)
    {
        const string source = """
            using System.Threading.Tasks;

            [SharpJs.Web.Chunk("probe.js")]
            public static class Entry
            {
                public static async Task<int> Run(int x)
                {
                    await Task.CompletedTask;
                    await ValueTask.CompletedTask.ConfigureAwait(false);
                    var a = await new ValueTask<int>(x);
                    var b = await Task.FromResult(a + 1).ConfigureAwait(false);
                    return await ValueTask.FromResult(b + 2).ConfigureAwait(true);
                }

                public static async Task<int> Tick(int x)
                {
                    await Task.Yield();
                    return x + 1;
                }
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileProgram(dir, source, direct);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var module = Parse(result, "probe.js");
            Assert.DoesNotContain(module.Body, node => node is ImportDeclaration);
            var functions = Functions(module);
            Assert.True(functions["Run"].Async);
            Assert.DoesNotContain(Nodes(functions["Run"]), node => node is AwaitExpression or CallExpression);
            Assert.IsType<NumericLiteral>(Assert.Single(Nodes(functions["Tick"]).OfType<AwaitExpression>()).Argument);
            await Expect(dir, result, 3, """
                import { Tick } from "./probe.js";
                const events = [];
                Tick(5).then(x => events.push(x));
                Run(4).then(x => events.push(x));
                await Promise.resolve();
                assert.deepEqual(events, [7]);
                await Promise.resolve();
                assert.deepEqual(events, [7, 6]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UserAwaitersAndConfigurationKeepEvaluationOrder(bool direct)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "../../../../corpus/runtime-async/RuntimeAsync.cs");
            var result = CompileProgram(dir, File.ReadAllText(path), direct, maps: true);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Contains(result.Files, file => file.RelativePath == "runtime-async.js.map" &&
                file.Content.Contains("Example0.cs", StringComparison.Ordinal));
            if (direct)
            {
                var functions = Functions(Parse(result, "runtime-async.js"));
                Assert.Equal(4, Calls(functions["Order"], "Mark").Count());
                Assert.Empty(Calls(functions["Order"], "GetAwaiter"));
                Assert.Single(Calls(functions["ThrowingOption"], "ThrowOption"));
                Assert.Single(Calls(functions["WaitForward"], "StartAsync"));
            }
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Branch, Custom, Forwarded, Order, ThrowingOption, Nested, Identity, Copy, ResumeFault } from "./runtime-async.js";
                assert.equal(await Custom(1), 40);
                assert.equal(await ResumeFault(true), 100);
                assert.equal(await ResumeFault(false), 111);
                assert.equal(await Forwarded(7), 87);
                assert.equal(await Order(3), 3824);
                assert.equal(await ThrowingOption(3), 14);
                assert.equal(await Nested(14), 14);
                assert.equal(await Identity(4), 69);
                assert.equal(await Copy(6), 32);
                assert.equal(await Branch(-1), 339);
                assert.equal(await Branch(2), 444);
                """);
        }
        finally { dir.Delete(true); }
    }
}
