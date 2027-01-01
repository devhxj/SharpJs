using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>在 JS 与托管观察者之间传递相同的任务和生成器，并核对公开声明。</summary>
public sealed class SuspendedBoundaryTests : TranslationTest
{
    [Fact]
    public async Task NativeAwaitPreservesCompletedTimingPendingFailuresAndReceiverOrder()
    {
        var result = Compile("""
            using System;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static int Trace;
                static int Mark(int digit) => Trace = Trace * 10 + digit;
                static Task<int> Completed(int digit) => Task.FromResult(Mark(digit));
                static async Task<int> Later(int digit)
                {
                    Mark(digit);
                    await Task.Yield();
                    return Mark(digit + 1);
                }
                public static async Task<int> Mix()
                {
                    Trace = 0;
                    int left = Mark(1) + await Completed(2).ConfigureAwait(false);
                    int right = Mark(3) + await Later(4);
                    return left + right;
                }
                public static async Task<int> Catch(Task<int> input)
                {
                    try { return await input; }
                    catch (Exception) { return -7; }
                    finally { Mark(6); }
                }
                public static async Task<int> Guard(bool accept)
                {
                    Trace = 0;
                    return accept ? await Later(1) : await Completed(2);
                }
                static async Task<int> Observed() => await Completed(7);
                public static int CheckStatus() => Observed().IsCompleted ? 1 : 0;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("export async function Mix(", js);
        Assert.Contains("export async function Catch(", js);
        Assert.DoesNotContain("AwaiterPromise(", js);
        Assert.DoesNotContain("async function Observed(", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const pending = p.Mix();
                assert.equal(p.Trace, 1234);
                assert.equal(await pending, 1 + 12 + 123 + 12345);
                assert.equal(p.Trace, 12345);
                assert.equal(await p.Catch(Promise.resolve(42)), 42);
                assert.equal(p.Trace, 123456);
                assert.equal(await p.Catch(Promise.reject(null)), -7);
                assert.equal(p.Trace, 1234566);
                assert.equal(await p.Guard(false), 2);
                assert.equal(p.Trace, 2);
                assert.equal(await p.Guard(true), 12);
                assert.equal(p.Trace, 12);
                assert.equal(p.CheckStatus(), 1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task PrivateAsyncSequenceCanReopenWithoutACursorAdapter()
    {
        var result = Compile("""
            using System.Threading.Tasks;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                static int trace;
                static async IAsyncEnumerable<int> Values(int x)
                {
                    try { await Task.Yield(); yield return x; yield return x + 1; }
                    finally { trace++; }
                }
                public static async Task<int> Run(int x)
                {
                    trace = 0;
                    int sum = 0;
                    var values = Values(x);
                    await foreach (var item in values) { sum = item; break; }
                    await foreach (var item in values) sum += item;
                    return 10 * sum + trace;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Equal(2, js.Split("for await (").Length - 1);
        Assert.DoesNotContain("import ", js);
        Assert.DoesNotContain("__set_", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(await p.Run(4), 132);
                assert.equal(await p.Run(-1), -18);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ManagedConsumersAndThrowingCleanupKeepTheCursorProtocol()
    {
        var result = Compile("""
            using System;
            using System.Threading.Tasks;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                static async IAsyncEnumerable<int> Values(bool fail)
                {
                    try { await Task.Yield(); yield return 4; yield return 5; }
                    finally { if (fail) throw new InvalidOperationException("cleanup"); }
                }
                public static async Task<int> Sum()
                {
                    var values = Values(false);
                    int sum = 0;
                    await foreach (var item in values) sum += item;
                    return sum;
                }
                public static async Task<int> Fail(bool fail)
                {
                    var values = Values(fail);
                    try
                    {
                        await foreach (var item in values) throw new ArgumentException("body");
                    }
                    catch (InvalidOperationException) { return 1; }
                    catch (ArgumentException) { return 2; }
                    return -1;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("AsyncIterable(", js);
        Assert.Equal(1, js.Split("for await (").Length - 1);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(await p.Sum(), 9);
                assert.equal(await p.Fail(true), 1);
                assert.equal(await p.Fail(false), 2);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task AsyncIterationReusesVerifiedHandlersAndClosesExactlyOnce()
    {
        var result = Compile("""
            using System;
            using System.Threading.Tasks;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static int Trace;
                private static byte Next(byte b) => unchecked((byte)(b + 1));
                public static async IAsyncEnumerable<int> Pump(byte b, bool fail)
                {
                    try
                    {
                        await Task.Yield();
                        int first;
                        try { first = 10 / (int)b; }
                        catch (DivideByZeroException) { first = -42; }
                        yield return first;
                        b = Next(b);
                        await Task.Yield();
                        if (fail) throw new InvalidOperationException("bad");
                        yield return b;
                    }
                    finally { Trace++; }
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("await 0;", js);
        Assert.Contains("DivideInt32(", js);
        Assert.DoesNotContain("AsyncIteratorMethodBuilder", js);
        Assert.Contains("Pump(b: number, fail: boolean): AsyncIterable<number>", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const items = p.Pump(255, false);
                assert.deepEqual(await Array.fromAsync(items), [0, 0]);
                assert.equal(p.Trace, 1);
                for await (const n of items) { assert.equal(n, 0); break; }
                assert.equal(p.Trace, 2);
                assert.deepEqual(await Array.fromAsync(p.Pump(0, false)), [-42, 1]);
                assert.equal(p.Trace, 3);
                await assert.rejects(Array.fromAsync(p.Pump(2, true)), e => e.name === "System.InvalidOperationException" && e.message === "bad");
                assert.equal(p.Trace, 4);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task TasksAndIteratorsKeepManagedValuesWhileProjectingHostResults()
    {
        var result = Compile("""
            #nullable enable
            using System.Collections.Generic;
            using System.Threading.Tasks;
            using S = SharpJs.Web;
            [S.String] public enum Label { [S.Wire("A")] A, [S.Wire("B")] B }
            public enum Size : long { Tall = 1L }
            [S.Chunk("probe.js")] public static class Api
            {
                public static Label[] Tags = [Label.A, Label.B];
                public static Size[] Sizes = [Size.Tall];
                public static Size[] Values() => [Size.Tall];
                public static Label?[] Colors() => [Label.B, null];
                public static Label[][] Matrix() => [[Label.B], [Label.A]];
                public static async Task<Label?> Choose(bool flag) { await Task.Yield(); return flag ? Label.B : null; }
                public static IEnumerable<char> Letters() { yield return 'A'; yield return 'B'; }
                public static IEnumerable<uint> Words() { yield return uint.MaxValue; }
                public static IEnumerable<ulong> Wide() { yield return ulong.MaxValue; }
                public static IEnumerable<Label> Labels() { yield return Label.B; }
                public static async IAsyncEnumerable<char> Characters() { await Task.Yield(); yield return 'A'; }
                public static async Task<char> Letter() { await Task.Yield(); return 'A'; }
                public static Task<ulong> High() => Task.FromResult(ulong.MaxValue);
                public static int Sum() { int n=0; foreach (var ch in Letters()) n += ch; return n; }
                public static int Query() => System.Linq.Enumerable.First(Letters()) + 1;
                public static async Task<int> ReadAsync() { await foreach (var ch in Characters()) return ch+1; return -1; }
                public static async Task<int> Next() => await Letter() + 1;
                public static async Task<bool> Signed() => ((long)await High() >> 1) == -1;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("export let Tags: Int32Array;", dts);
        Assert.Contains("export let Sizes: BigInt64Array;", dts);
        Assert.Contains("export function Values(): BigInt64Array;", dts);
        Assert.Contains("export function Matrix(): Array<Array<\"A\" | \"B\">>;", dts);
        Assert.Contains("export function Choose(flag: boolean): Promise<\"A\" | \"B\" | null>;", dts);
        Assert.Contains("export function Letters(): Iterable<string>;", dts);
        Assert.Contains("export function Wide(): Iterable<bigint>;", dts);
        Assert.Contains("export function High(): Promise<bigint>;", dts);
        Assert.Contains("export function Characters(): AsyncIterable<string>;", dts);
        Assert.Contains("yield \"B\"", js);
        Assert.Contains("yield 18446744073709551615n", js);
        Assert.DoesNotContain(".then(", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.ok(p.Tags instanceof Int32Array);
                assert.ok(p.Sizes instanceof BigInt64Array);
                assert.ok(p.Values() instanceof BigInt64Array);
                assert.deepEqual(p.Matrix(), [["B"], ["A"]]);
                assert.deepEqual(p.Colors(), ["B", null]);
                assert.equal(await p.Choose(true), "B");
                assert.equal(await p.Choose(false), null);
                const task = p.Letter();
                assert.equal(await task, "A");
                assert.deepEqual(Object.keys(task), []);
                assert.equal(await p.Next(), 66);
                assert.equal(await p.High(), 18446744073709551615n);
                assert.equal(await p.Signed(), true);
                assert.deepEqual([...p.Letters()], ["A", "B"]);
                assert.deepEqual([...p.Words()], [4294967295]);
                assert.deepEqual([...p.Wide()], [18446744073709551615n]);
                assert.deepEqual([...p.Labels()], ["B"]);
                assert.equal(p.Sum(), 131);
                assert.equal(p.Query(), 66);
                const characters = [];
                for await (const ch of p.Characters()) characters.push(ch);
                assert.deepEqual(characters, ["A"]);
                assert.equal(await p.ReadAsync(), 66);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task NestedTaskCompletionAndReturnedArrayLayouts()
    {
        var result = Compile("""
            using System;
            using System.Threading.Tasks;
            using S = SharpJs.Web;
            [S.String] public enum Badge { Red, Blue }
            [S.Chunk("probe.js")] public static class Api
            {
                private static async Task<Task<int>> Outer(Task<int> inner) { await Task.Yield(); return inner; }
                public static async Task<int> Controlled()
                {
                    var source = new TaskCompletionSource<int>();
                    var inner = await Outer(source.Task);
                    if (inner.IsCompleted || !ReferenceEquals(inner, source.Task)) return -1;
                    source.SetResult(42);
                    return await inner;
                }
                public static Task<uint> Unsigned()
                {
                    var source = new TaskCompletionSource<uint>();
                    source.SetResult(uint.MaxValue);
                    return source.Task;
                }
                public static Task<char> Character()
                {
                    var source = new TaskCompletionSource<char>();
                    source.TrySetResult('A');
                    return source.Task;
                }
                public static async Task<int> ManagedRead() => await Character() + (int)await Unsigned();
                public static async Task<bool> Winner()
                {
                    var pending = WaitForever();
                    var received = await Outer(pending);
                    return ReferenceEquals(pending, received) && !received.IsCompleted;
                }
                private static async Task<int> WaitForever() { await Task.Delay(-1); return 7; }
                private static async Task<int> Fail() { await Task.Yield(); throw new InvalidOperationException(); }
                public static async Task<bool> Rejected()
                {
                    var inner = Fail();
                    var value = await Outer(inner);
                    try { await value; } catch(InvalidOperationException) { return ReferenceEquals(inner, value); }
                    return false;
                }
                public static async Task<int> Arrays()
                {
                    var numbers = await Task.WhenAll(new [] { Task.FromResult(42) });
                    var data = new int[1];
                    Array.Copy(numbers, data, 1);
                    var parts = "text,word".Split(',');
                    var words = new string[2];
                    Array.Copy(parts, words, 2);
                    return (object)parts is string[] && (object)numbers is int[] && words[1] == "word" ? data[0] : 0;
                }
                public static Task<int[]> Gather() => Task.WhenAll(new [] { Task.FromResult(1), Task.FromResult(2) });
                public static Task<int[]> Empty() => Task.WhenAll(new Task<int>[0]);
                public static Task<Badge[]> Badges() => Task.WhenAll(new [] { Task.FromResult(Badge.Red), Task.FromResult(Badge.Blue) });
                public static async Task<bool> Keep() => (await Badges())[1] == Badge.Blue;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("WhenAllResults(", js);
        Assert.Contains("export function Gather(): Promise<Int32Array>;", dts);
        Assert.Contains("export function Badges(): Promise<Array<\"Red\" | \"Blue\">>;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const until = (task) => Promise.race([task, new Promise((_, reject) =>
                    setTimeout(() => reject(new Error("outer task waited for inner task")), 2000).unref())]);
                assert.equal(await until(p.Winner()), true);
                assert.equal(await until(p.Controlled()), 42);
                assert.equal(await p.Unsigned(), 4294967295);
                assert.equal(await p.Character(), "A");
                assert.equal(await p.ManagedRead(), 64);
                assert.equal(await until(p.Rejected()), true);
                assert.equal(await p.Arrays(), 42);
                assert.ok(await p.Gather() instanceof Int32Array);
                assert.deepEqual([...await p.Gather()], [1, 2]);
                assert.ok(await p.Empty() instanceof Int32Array);
                assert.deepEqual(await p.Badges(), ["Red", "Blue"]);
                assert.equal(await p.Keep(), true);
                """);
        }
        finally { dir.Delete(true); }
    }
}
