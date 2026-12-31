using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation.Methods;

/// <summary>让状态机和直接异步 CIL 使用相同的输入，分别检查实际生成的 JS 以及调用方可观察的行为。</summary>
public sealed class AsyncProtocolTests : TranslationTest
{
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
