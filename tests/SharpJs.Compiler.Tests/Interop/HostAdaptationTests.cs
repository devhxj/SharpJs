using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>对照真实宿主对象验证同步脚本的参数位次、数组打包和原生等待协议。</summary>
public sealed class HostAdaptationTests : TranslationTest
{
    [Fact]
    public async Task OnlyFreshReferenceArgumentsExpandIntoNativeCalls()
    {
        var result = Compile("""
            #nullable enable
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Api
            {
                private static int count;
                private static string Next() => (++count).ToString();
                public static Array<string?> Direct(string? text) => Array<string?>.Of(Next(), text, Next());
                public static Array<string> Construct(string text) => new(text, "b", "c", "d");
                public static Array<string?> Shared(string?[] items) => Array<string?>.Of(items);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "Direct", "Construct" })
        {
            Assert.Empty(Nodes(methods[name]).OfType<SpreadElement>());
            Assert.DoesNotContain(Nodes(methods[name]).OfType<Identifier>(), id => id.Name == "CreateArray");
        }
        Assert.Single(Nodes(methods["Shared"]).OfType<SpreadElement>());
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Direct, Construct, Shared } from "./probe.js";
                assert.deepEqual(Direct(null), ["1", null, "2"]);
                assert.deepEqual(Direct("x"), ["3", "x", "4"]);
                assert.deepEqual(Construct("a"), ["a", "b", "c", "d"]);
                const items = ["left", null, "right"];
                const copy = Shared(items);
                assert.deepEqual(copy, items);
                assert.notEqual(copy, items);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ExpandedAndSharedHostArgumentsObserveOneOrderedEvaluation()
    {
        var result = Compile("""
            #nullable enable
            using System;
            using SharpJs.Web;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                private static int hits;
                private static uint Next() => uint.MaxValue - (uint)hits++;
                public static int Send(object value)
                {
                    hits = 0;
                    Console.Log();
                    Console.Log("dense", Next(), 'Q', true, Next(), value);
                    Console.Log("mixed", true, (object)"text", (object)new System.Object(), (object)new int[1]);
                    Console.Log("views", new byte[3], new object[2]);
                    Console.Log("gaps", new object?[] { null, Next(), null, null });
                    var shared = new object?[] { Next(), 'y' };
                    Console.Log(shared);
                    Console.Log("reused", shared);
                    return hits;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const messages = [], item = { id:3 };
                const previous = console.log;
                console.log = (...args) => messages.push(args);
                try { assert.equal(p.Send(item), 4); }
                finally { console.log = previous; }
                assert.equal(messages.length, 7);
                assert.deepEqual(messages[0], []);
                assert.deepEqual(messages[1], ["dense", 4294967295, "Q", true, 4294967294, item]);
                assert.equal(messages[1][5], item);
                assert.deepEqual(messages[2].slice(0, 3), ["mixed", true, "text"]);
                assert.equal(typeof messages[2][3], "object");
                assert.deepEqual(messages[2][4], new Int32Array(1));
                assert.deepEqual(messages[3], ["views", new Uint8Array(3), [null, null]]);
                assert.deepEqual(messages[4], ["gaps", null, 4294967293, null, null]);
                assert.deepEqual(messages[5], [4294967292, "y"]);
                assert.deepEqual(messages[6], ["reused", ...messages[5]]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task HostBridgesUseClosedArrayLayoutsForTargetsAndArgumentLists()
    {
        var result = Compile("""
            using SharpJs.Web;
            public struct Row
            {
                public char Code;
                public uint Read() => Code + 1u;
            }
            public sealed class View : ProxyHandler<Row[]>
            {
                public override object? Get(Row[] target, PropertyKeyRef property, object receiver) => target[0].Read();
            }
            public sealed class ApplyView : ProxyHandler<System.Func<int, int>>
            {
                public override object? Apply(System.Func<int, int> target, object? receiver, object?[] args) =>
                    (object)args is object[] ? args.Length : -1;
            }
            [Chunk("probe.js")]
            public static class Api
            {
                public static Proxy<Row[]> Wrap(Row[] data) => new Proxy<Row[]>(data, new View());
                public static Proxy<System.Func<int, int>> WrapCall() => new Proxy<System.Func<int,int>>(x => x + 1, new ApplyView());
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("AdoptArray($a0, \"Row[]\"", js);
        Assert.Contains("AdoptArray($a2, \"System.Object[]\"", js);
        Assert.Contains("$fromObject($item)", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const data = Object.freeze([Object.freeze({ Code: "A" })]);
                assert.equal(p.Wrap(data).example, 66);
                const proxy = p.WrapCall();
                assert.equal(proxy(5, 7), 2);
                assert.equal(proxy(), 0);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void ManagedSubclassCannotConstructNativeInternalSlots()
    {
        var result = Compile("""
            using SharpJs.Web;
            public class UserList : Array<int> { }
            [Chunk("probe.js")]
            public static class Api { public static object Create() => new UserList(); }
            """);
        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, d => d.Id == "SJS0009" && d.Message.Contains("[Realm]"));
        Assert.Empty(result.Files);
    }

    [Fact]
    public async Task NativeAndManagedVectorsCopyUsingTheClosedElementLayout()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Api
            {
                public static Array<int> Grow(int[] input)
                {
                    Array<int> native = input;
                    native.Push(4);
                    return native;
                }
                public static int[] Managed(Array<int> input) => input;
                public static Array<uint> Unsigned(uint[] input) => input;
                public static Array<char> Letters(char[] input) => input;
                public static int[] RoundTrip(int[] input) => (Array<int>)(System.Array)input;
                public static string[] Copy(string item)
                {
                    Array<string> native = new();
                    native.Add(item);
                    string[] values = native;
                    var dest = new string[2];
                    native.CopyTo(dest, 1);
                    System.Array.Copy(values, dest, 1);
                    object[] view = values;
                    try { view[0] = new object(); }
                    catch (System.ArrayTypeMismatchException) { return dest; }
                    return values;
                }
                public static bool Empty()
                {
                    Array<int> absent = (int[])null!;
                    return absent is null && (int[])absent! is null;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("CreateArray(Int32Array", js);
        // char[] 的逐项复制由闭合 Array<char> 提供，不能误用 int[] 的转换实现。
        var conversion = Assert.Single(result.Files, file => file.RelativePath.StartsWith("SharpJs/Web/", StringComparison.Ordinal) &&
            file.RelativePath.EndsWith(".js", StringComparison.Ordinal) &&
            file.Content.Contains("String.fromCharCode(", StringComparison.Ordinal));
        Assert.Contains("./" + conversion.RelativePath, js);
        Assert.Contains("Grow(input: Int32Array): Array<number>", dts);
        Assert.Contains("Managed(input: Array<number>): Int32Array", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const original = Int32Array.of(1, 2);
                const native = p.Grow(original);
                assert.equal(Array.isArray(native), true);
                assert.deepEqual(native, [1, 2, 4]);
                assert.deepEqual(original, Int32Array.of(1, 2));
                const copy = p.Managed(native);
                assert.deepEqual(copy, Int32Array.of(1, 2, 4));
                assert.equal(native.pop(), 4);
                assert.equal(copy.length, 3);
                assert.deepEqual(p.Unsigned(Uint32Array.of(0xffffffff)), [4294967295]);
                assert.deepEqual(p.Letters(Uint16Array.of(65, 66)), ["A", "B"]);
                assert.deepEqual(p.RoundTrip(original), original);
                assert.notEqual(p.RoundTrip(original), original);
                const refs = p.Copy("hello");
                assert.deepEqual(refs, ["hello", "hello"]);
                assert.deepEqual(Reflect.ownKeys(refs), ["0", "1", "length"]);
                assert.equal(p.Empty(), true);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task HostCallbacksFindOnlyOverriddenSlotsAndProjectTheirResults()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Shape] public class Data { [Wire("n")] public int N {get;set;} }
            public sealed class View : ProxyHandler<Data>
            {
                private int offset;
                public View(int amount) => offset = amount;
                public override object? Get(Data target, PropertyKeyRef property, object receiver) => target.N + offset;
                public override bool Has(Data target, PropertyKeyRef property) => true;
            }
            [Chunk("probe.js")]
            public static class Api
            {
                public static Proxy<Data> Wrap(Data d) => new Proxy<Data>(d,new ProxyMutationHandler<Data>{
                    Get=(target,key,receiver)=>"read",
                    Set=(target,key,value,receiver)=>false
                });
                public static Proxy<Data> Class(Data d) => new Proxy<Data>(d, new View(2));
                public static RevocableProxy<Data> Revoke(Data d) => Proxy.Revocable(d,new View(3));
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("get($a0, $a1, $a2)", js);
        Assert.Contains("has($a0, $a1)", js);
        Assert.DoesNotContain("defineProperty($a", js);
        Assert.DoesNotContain("ProxyMutationHandler", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const d = { n: 5 };
                const view = p.Class(d);
                assert.equal(view.ignored, 7);
                assert.equal("other" in view, true);
                assert.equal(Reflect.set(view, "n", 8), true);
                assert.equal(d.n, 8);
                assert.equal(view.n, 10);
                assert.deepEqual(Object.keys(view), ["n"]);
                const wrapped = p.Wrap(d);
                assert.equal(wrapped.x, "read");
                assert.equal(Reflect.set(wrapped, "n", 42), false);
                assert.equal(d.n, 8);
                const { proxy, revoke } = p.Revoke(d);
                assert.equal(proxy.x, 11);
                revoke();
                assert.throws(() => proxy.x, TypeError);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task WebIdlSequencesAndDictionariesDistinguishViewsAndBuffers()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Api
            {
                public static double[]? Vector(DOMMatrixInitValue v) => v.AsDoubleArray;
                public static uint[]? Words(CSSFontFeatureValuesMapSetValues v) => v.AsUintArray;
                public static double[]? Round(double[] values) => ((DOMMatrixInitValue)values).AsDoubleArray;
                public static uint[]? Closed() => ((CSSFontFeatureValuesMapSetValues)new uint[]{1,uint.MaxValue}).AsUintArray;
                public static RouterRule? Rule(AddRoutesRules v) => v.AsRouterRule;
                public static RouterRule[]? Rules(AddRoutesRules v) => v.AsRouterRuleArray;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("instanceof Float64Array", js);
        Assert.Contains("instanceof Uint32Array", js);
        Assert.Contains("ArrayBuffer.isView(", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const doubles = new Float64Array([0.5, 3]), words = new Uint32Array([0xffffffff]);
                assert.equal(p.Vector(doubles), doubles);
                assert.equal(p.Words(words), words);
                assert.equal(p.Round(doubles), doubles);
                assert.deepEqual(p.Closed(), new Uint32Array([1, 0xffffffff]));
                assert.equal(p.Vector(words), null);
                assert.equal(p.Words(doubles), null);
                let reads = 0;
                const source = Object.freeze([2, 0.25]);
                assert.deepEqual(p.Vector(source), new Float64Array(source));
                assert.deepEqual(p.Words([4294967295]), new Uint32Array([0xffffffff]));
                assert.deepEqual(p.Vector([Object.freeze({ valueOf() { reads++; return 3.5; } })]), Float64Array.of(3.5));
                assert.equal(reads, 1);
                assert.throws(() => p.Round(source), { name: "System.InvalidCastException" });
                const value = Object.freeze({condition: "a"});
                assert.equal(p.Rule(value), value);
                assert.deepEqual(p.Rules([value]), [value]);
                for (const other of [null, "s", [], new Uint8Array(), words, doubles, new ArrayBuffer(3), new SharedArrayBuffer(7), new DataView(new ArrayBuffer(3))])
                    assert.equal(p.Rule(other), null);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task NativeOptionsRespectOmittedLocaleAndMessageArguments()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("probe.js")]
            public static class Api
            {
                public static Number Length(DataView view) => view.ByteLength;
                public static Number Offset(DataView view) => view.ByteOffset;
                public static ArrayBuffer Buffer(DataView view) => view.Buffer;
                public static Error Create(string cause) => new Error(new ErrorOptions { Cause=cause });
                public static TypeError Type(ErrorOptions opts) => new TypeError(opts);
                public static AggregateError Aggregate(object?[] errors, ErrorOptions opts) => new AggregateError(errors,opts);
                public static string Join() => new Intl.ListFormat("en").Format("apple","pear","orange");
                public static object Parts() => new Intl.ListFormat("en").FormatToParts("apple","pear");
                public static Intl.Collator Sort() => new Intl.Collator(new Intl.CollatorOptions(Numeric:true));
                public static Number Compare(string a,string b) => a.LocaleCompare(b,new Intl.CollatorOptions(Numeric:true));
                public static string Float(Number n, Intl.NumberFormatOptions opts) => n.ToLocaleString(opts);
                public static string Integer(BigInt n, Intl.NumberFormatOptions opts) => n.ToLocaleString(opts);
                public static string LocalDate(Date d, Intl.DateTimeFormatOptions opts) => d.ToLocaleDateString(opts);
                public static string LocalTime(Date d, Intl.DateTimeFormatOptions opts) => d.ToLocaleTimeString(opts);
                public static string Local(Date d, Intl.DateTimeFormatOptions opts) => d.ToLocaleString(opts);
                public static string Values(Array<Number> n, object? opts) => n.ToLocaleString(opts);
                public static string Typed(Int32Array n, object? opts) => n.ToLocaleString(opts);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("return view.buffer;", js);
        Assert.Contains("new Error(void 0,", js);
        Assert.Contains(".localeCompare(b, void 0,", js);
        Assert.Contains(".format(array)", js);
        Assert.DoesNotContain(".format(...", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const buffer = new ArrayBuffer(16), view = new DataView(buffer, 3, 7);
                assert.equal(p.Buffer(view), buffer);
                assert.equal(p.Offset(view), 3);
                assert.equal(p.Length(view), 7);
                const error = p.Create("detail");
                assert.equal(error.message, "");
                assert.equal(error.cause, "detail");
                assert.equal(p.Type({cause:error}).cause, error);
                const aggregate = p.Aggregate([error], {cause:42});
                assert.deepEqual(aggregate.errors, [error]);
                assert.equal(aggregate.cause, 42);
                const format = new Intl.ListFormat("en");
                assert.equal(p.Join(), format.format(["apple","pear","orange"]));
                assert.deepEqual(p.Parts(), format.formatToParts(["apple","pear"]));
                assert.ok(p.Sort().compare("2", "10") < 0);
                assert.ok(p.Compare("2", "10") < 0);
                const number = {minimumFractionDigits:2};
                for (const [f,x] of [[p.Float,5], [p.Integer,5n], [p.Values,[5,9]], [p.Typed,new Int32Array([5,9])]])
                    assert.equal(f(x, number), x.toLocaleString(undefined, number));
                const d=new Date(123456789), opts={timeZone:"Asia/Tokyo",hour12:false};
                assert.equal(p.Local(d,opts), d.toLocaleString(undefined,opts));
                assert.equal(p.LocalDate(d,opts), d.toLocaleDateString(undefined,opts));
                assert.equal(p.LocalTime(d,opts), d.toLocaleTimeString(undefined,opts));
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task NativePromisesAndIteratorsUseTheManagedAwaitProtocol()
    {
        var result = Compile("""
            using System.Threading.Tasks;
            using SharpJs.Web;
            [Shape] public class ModuleData { [Wire("count")] public int Count { get; init; } }
            [Chunk("probe.js")]
            public static class Api
            {
                public static async Task<int> Read(IPromise<int> input) => await input + 2;
                public static async Task<int> Twice(IPromise<int> input) => await input + await input;
                public static async Task<int> All(IPromise a, IPromise b) { await Promise.All(a,b); return 12; }
                public static IPromise<ModuleData> Load() => Global.Import<ModuleData>("data:text/javascript,export const count=42");
                public static async Task<int> Import() => (await Load()).Count;
                public static async Task<int> Loop(AsyncIterator<int> iter) {
                    var result = await iter.MoveNextAsync() ? iter.Current : -1;
                    await iter.DisposeAsync();
                    return result;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("Read(input: Promise<number>): Promise<number>;", dts);
        Assert.Contains("All(a: Promise<unknown>, b: Promise<unknown>): Promise<number>;", dts);
        Assert.Contains("Load(): Promise<ModuleData>;", dts);
        Assert.Contains("Promise.all(", js);
        Assert.Contains("import(\"data:text/javascript,export const count=42\")", js);
        Assert.Contains("iterator.next()", js);
        Assert.Contains("iterator.return?.()", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const a = Object.freeze(Promise.resolve(40));
                assert.equal(await p.Read(a), 42);
                assert.equal(await p.Twice(a), 80);
                assert.equal(await p.All(a, Promise.resolve()), 12);
                const module = p.Load();
                assert.ok(module instanceof Promise);
                assert.equal((await module).count, 42);
                assert.equal(await p.Import(), 42);
                for (const reason of [new Error("reject"), null, undefined, "failure", 0, Object.freeze({})]) {
                    const value = await p.Read(Promise.reject(reason)).then(() => assert.fail("resolved"), e => e);
                    assert.equal(value, reason);
                }
                let done = false, calls = 0;
                const iterator = {
                    next: async () => ({value:42, done}),
                    return: async () => { await Promise.resolve(); calls++; }
                };
                assert.equal(await p.Loop({iterator}), 42);
                assert.equal(calls, 1);
                done = true;
                assert.equal(await p.Loop({iterator}), -1);
                assert.equal(calls, 1);
                """);
        }
        finally { dir.Delete(true); }
    }
}
