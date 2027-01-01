using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>检查一份相同的公开签名在 TypeScript、ES 模块和 JS 消费方的可观察表示。</summary>
public sealed class TranslationBoundaryTests : TranslationTest
{
    [Fact]
    public async Task NullableVectorElementsUseTheScalarBoundaryAndPreserveNestedAliases()
    {
        var result = Compile("""
            #nullable enable
            using System;
            [SharpJs.Web.String] public enum Color : ushort
            {
                [SharpJs.Web.Wire("")] Empty,
                [SharpJs.Web.Wire("high")] High = ushort.MaxValue
            }
            [SharpJs.Web.Chunk("probe.js")] public static class Api
            {
                public static char?[] Buffer = new char?[] { 'a', null };
                public static Color?[] Palette = new Color?[] { Color.High, null };
                public static char?[] Letters() => new char?[] { 'A', null, '\0', '\ud800' };
                public static int Code(char?[] letters) => letters[0] ?? '!';
                public static uint?[] Masks() => new uint?[] { uint.MaxValue, null, 0 };
                public static ulong?[] Wide() => new ulong?[] { ulong.MaxValue, 0, null };
                public static bool Equal(uint?[] bits) => Nullable.Equals(bits[0], uint.MaxValue);
                public static long Sign(ulong?[] bits) => ((long)bits[0]!.Value) >> 1;
                public static Color?[] Colors(Color?[] colors) => colors;
                public static string Name(Color?[] colors) => colors[0].GetValueOrDefault().ToString();
                public static char?[]?[] Nested(char?[]?[] items) => items;
                public static bool Same(char?[][] items) => ReferenceEquals(items[0], items[1]);
                public static int Managed()
                {
                    var items = Letters();
                    var copy = Nested(new[] {items, items});
                    copy[0]![0] = 'Z';
                    return items[0]!.Value;
                }
                public static char[] Raw(char[] units) => units;
                public static uint[] Unsigned(uint[] bits) => bits;
                public static int?[] Plain(int?[] values) => values;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("Letters(): Array<string | null>;", dts);
        Assert.Contains("export let Buffer: Array<number | null>;", dts);
        Assert.Contains("export let Palette: Array<number | null>;", dts);
        Assert.Contains("Masks(): Array<number | null>;", dts);
        Assert.Contains("Wide(): Array<bigint | null>;", dts);
        Assert.Contains("Colors(colors: Array<\"\" | \"high\" | null>): Array<\"\" | \"high\" | null>;", dts);
        Assert.Contains("Nested(items: Array<Array<string | null> | null>): Array<Array<string | null> | null>;", dts);
        Assert.Contains("Raw(units: Uint16Array): Uint16Array;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.deepEqual(p.Buffer, [97, null]);
                assert.deepEqual(p.Palette, [65535, null]);
                const letters = p.Letters();
                assert.deepEqual(letters, ["A", null, "\0", "\ud800"]);
                assert.equal(p.Code(letters), 65);
                letters[0] = "B";
                assert.equal(p.Code(letters), 66);
                assert.equal(p.Code([null]), 33);
                assert.deepEqual(p.Masks(), [4294967295, null, 0]);
                assert.deepEqual(p.Wide(), [18446744073709551615n, 0n, null]);
                assert.equal(p.Equal(p.Masks()), true);
                assert.equal(p.Sign(p.Wide()), -1n);
                assert.deepEqual(p.Colors(["high", null, ""]), ["high", null, ""]);
                assert.equal(p.Name(["high"]), "High");
                const rows = p.Nested([letters, null, letters]);
                assert.deepEqual(rows, [letters, null, letters]);
                assert.equal(rows[0], rows[2]);
                assert.equal(p.Same([letters, letters]), true);
                assert.equal(p.Same([letters, [...letters]]), false);
                assert.equal(p.Managed(), 90);
                const raw = Uint16Array.of(65);
                const mask = Uint32Array.of(4294967295);
                const integers = [null, -2];
                assert.equal(p.Raw(raw), raw);
                assert.equal(p.Unsigned(mask), mask);
                assert.equal(p.Plain(integers), integers);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task BootstrapValuesDescribeTheStorageVisibleToJavaScript()
    {
        var result = Compile("""
            #nullable enable
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.String] public enum Choice { One = 1 }
            [SharpJs.Web.Chunk("probe.js")] public static class Api
            {
                public static Guid Id() => Guid.Empty;
                public static DateTime Time(DateTime input) => input;
                public static decimal Money() => -1.20m;
                public static decimal? Echo(decimal? value) => value;
                public static List<char?> Letters() => new() {'A', null};
                public static HashSet<Choice> Choices() => new() {Choice.One};
                public static Dictionary<string, Guid> Items() => new() {["id"] = Guid.Empty};
                public static KeyValuePair<string, long> Pair() => new("v", 45L);
                public static Queue<List<string?>> Queue() => new();
                public static Stack<int> Stack() => new();
                public static List<bool> Flags(bool value) => new() {true, false, value};
                public static Dictionary<bool, bool> Switches(bool value) => new() {[true] = value};
                public static Stack<bool> States() { var s = new Stack<bool>(); s.Push(true); return s; }
                public static List<Func<char, char>> Callbacks() => new() { x => (char)(x + 1) };
                public static List<uint[]> Arrays() => new() {new uint[]{uint.MaxValue}};
                public static int Count(Dictionary<string, Guid> items) => items.Count;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("Id(): string;", dts);
        Assert.Contains("Time(input: bigint): bigint;", dts);
        const string words = "readonly [lo: number, mid: number, hi: number, flags: number]";
        const string money = words + " & { equals(other: readonly number[]): boolean }";
        Assert.Contains($"Money(): {money};", dts);
        Assert.Contains($"Echo(value: {words} | null): {money} | null;", dts);
        Assert.Contains("Letters(): ReadonlyArray<number | null>;", dts);
        Assert.Contains("Choices(): Iterable<number>;", dts);
        Assert.Contains("Items(): Iterable<{ readonly $key: string; readonly $value: string }>;", dts);
        Assert.Contains("Pair(): { readonly $key: string; readonly $value: bigint };", dts);
        Assert.Contains("Queue(): Iterable<ReadonlyArray<string | null>>;", dts);
        Assert.Contains("Stack(): Iterable<number>;", dts);
        Assert.Contains("Flags(value: boolean): ReadonlyArray<boolean>;", dts);
        Assert.Contains("Switches(value: boolean): Iterable<{ readonly $key: boolean; readonly $value: boolean }>;", dts);
        Assert.Contains("States(): Iterable<boolean>;", dts);
        Assert.Contains("Callbacks(): ReadonlyArray<((arg: string) => string)>;", dts);
        Assert.Contains("Arrays(): ReadonlyArray<Uint32Array>;", dts);
        Assert.DoesNotContain("unknown", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Id(), "00000000-0000-0000-0000-000000000000");
                assert.equal(p.Time(400000000000000123n), 400000000000000123n);
                const d = p.Echo(p.Money());
                assert.deepEqual([...d], [120, 0, 0, -2147352576]);
                assert.equal(d.equals([12, 0, 0, -2147418112]), true);
                assert.equal(d.toString(), "-1.20");
                assert.equal(p.Echo(null), null);
                assert.deepEqual([...p.Letters()], [65, null]);
                assert.deepEqual([...p.Choices()], [1]);
                assert.deepEqual([...p.Items()], [{$key:"id", $value:p.Id()}]);
                assert.equal(p.Count(p.Items()), 1);
                assert.deepEqual(p.Pair(), {$key:"v", $value:45n});
                assert.deepEqual([...p.Queue(), ...p.Stack()], []);
                assert.deepEqual([...p.Flags(false)], [true, false, false]);
                assert.deepEqual([...p.Switches(false)], [{$key:true, $value:false}]);
                assert.deepEqual([...p.States()], [true]);
                assert.equal(p.Callbacks()[0]("A"), "B");
                assert.deepEqual(p.Arrays()[0], Uint32Array.of(4294967295));
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task GenericParametersDoNotShadowTypeAliasesOrBuiltInTypes()
    {
        var result = Compile("""
            using Web = SharpJs.Web;
            namespace Second { public class Model<TId>(TId id) : Web.IShapeObject { public TId Id { get; } = id; } }
            namespace First { public class Model(string key) : Web.IShapeObject { public string Key { get; } = key; } }
            public class Wrapper<Model>(Model value, First.Model nested) : Web.IShapeObject
            {
                public Model Value { get; } = value;
                public First.Model Nested { get; } = nested;
            }
            [Web.Chunk("probe.js")] public static class Api
            {
                public static Second.Model<Model> Alpha<Model>(Second.Model<Model> value) => value;
                public static Wrapper<Model> Nest<Model>(Wrapper<Model> value) => value;
                public static number Num<number>(number item) => item;
                public static Model Item<Model>(Model value) where Model : First.Model => value;
                public static HTMLElement Tag<HTMLElement>(HTMLElement item, Web.HTMLElement node) => item;
                public static string Text<@string>(@string item, string text) => text;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        var model = Assert.Single(dts.Split('\n'), line => line.Contains("readonly Id:", StringComparison.Ordinal)).Split('<')[0][5..];
        Assert.StartsWith("Model$", model);
        Assert.Contains("type Model = { readonly Key: string };", dts);
        var parameter = Assert.Single(dts.Split('\n'), line => line.StartsWith("type Wrapper<", StringComparison.Ordinal)).Split('<', '>')[1];
        Assert.StartsWith("Model$", parameter);
        Assert.NotEqual(model, parameter);
        Assert.Contains($"readonly Value: {parameter}; readonly Nested: Model", dts);
        Assert.Contains($"Alpha<{parameter}>(value: {model}<{parameter}>): {model}<{parameter}>;", dts);
        Assert.Contains($"Item<{parameter} extends Model>(value: {parameter}): {parameter};", dts);
        Assert.Contains("Num<$number>(item: $number): $number;", dts);
        Assert.Contains("Text<$string>(item: $string, text: string): string;", dts);
        Assert.Contains("Tag<HTMLElement>(item: HTMLElement, node: globalThis.HTMLElement): HTMLElement;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const model = {Key: 'ok'};
                assert.equal(p.Nest({Value:42, Nested:model}).Nested, model);
                assert.equal(p.Alpha({Id:1}).Id, 1);
                assert.equal(p.Item(model), model);
                assert.equal(p.Text(1, 'hello'), 'hello');
                assert.equal(p.Tag("id", {}), "id");
                assert.equal(p.Num(123), 123);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ErasedMethodsAndShapesKeepGenericNamesAndProjectRepresentableConstraints()
    {
        var result = Compile("""
            #nullable enable
            using SharpJs.Web;
            using System;
            public class Box<TValue>(TValue value) : IShapeObject
            {
                public TValue Value { get; } = value;
            }
            public class Message(string key) : IShapeObject { public string Key { get; } = key; }
            [Chunk("probe.js")] public static class Api
            {
                public static TItem Select<TItem>(TItem value) => value;
                public static TItem? Maybe<TItem>(TItem? value) where TItem:class => value;
                public static TItem Data<TItem>(TItem value) where TItem : Message => value;
                public static TSub Upper<T, TSub>(TSub value) where TSub:T => value;
                public static Box<TValue> Boxed<TValue>(Box<TValue> value) => value;
                public static Func<TArgument,TResult> Fn<TArgument,TResult>(Func<TArgument,TResult> f) => f;
                public static T Scalar<T>(T input) where T : struct => input;
                public static TValue Ident<TValue>(TValue v) where TValue : IShapeObject => v;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("type Box<TValue> = { readonly Value: TValue };", dts);
        Assert.Contains("type Message = { readonly Key: string };", dts);
        Assert.Contains("Boxed<TValue>(value: Box<TValue>): Box<TValue>;", dts);
        Assert.Contains("Data<TItem extends Message>(value: TItem): TItem;", dts);
        Assert.Contains("Fn<TArgument, TResult>(f: ((arg: TArgument) => TResult)): ((arg: TArgument) => TResult);", dts);
        Assert.Contains("Ident<TValue extends object>(v: TValue): TValue;", dts);
        Assert.Contains("Maybe<TItem>(value: TItem | null): TItem | null;", dts);
        Assert.Contains("Scalar<T extends {}>(input: T): T;", dts);
        Assert.Contains("Select<TItem>(value: TItem): TItem;", dts);
        Assert.Contains("Upper<T, TSub extends T>(value: TSub): TSub;", dts);
        Assert.Contains("export function Boxed(value)", js);
        Assert.DoesNotContain("extends", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const value = { Key: "api", Value: 42 };
                const size = v => v.length;
                for (const fn of [p.Select, p.Boxed, p.Data, p.Ident, p.Upper]) assert.equal(fn(value), value);
                assert.equal(p.Scalar(1n), 1n);
                assert.equal(p.Maybe(null), null);
                assert.equal(p.Fn(size)("ab"), 2);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task NestedShapesCallbacksAndHostTypesDescribeValuesSeenByJavaScript()
    {
        var result = Compile("""
            #nullable enable
            using S = SharpJs.Web;
            using System;
            [S.Shape] public class Point(int x, Point? next)
            {
                [S.Wire("x")] public int X { get; } = x;
                [S.Wire("next")] public Point? Next { get; } = next;
            }
            public class Box<T>(T value) : S.IShapeObject { public T Value { get; } = value; }
            public delegate bool Predicate(int value);
            [S.String] public enum Choice
            {
                [S.Wire("")] None,
                [S.Wire("a-b")] First,
                [S.Wire("line\"value")] Second
            }
            [S.Chunk("probe.js")] public static class Api
            {
                public static Point? Current;
                public static Point Make(int x) => new(x, null);
                public static Box<string> Wrap(string text) => new(text);
                public static Box<Point?>? Nest(Box<Point?>? value) => value;
                public static Func<int, bool> Filter() => n => n > 0;
                public static Predicate Rule() => n => n > 0;
                public static Func<string?, string>? Condition(Func<string?, string>? value) => value;
                public static string?[]? Words(string?[]? items) => items;
                public static string[]? Names(string[]? items) => items;
                public static S.Number Amount(S.Number value) => value;
                public static S.BigInt Integer(S.BigInt value) => value;
                public static S.Symbol Token(S.Symbol value) => value;
                public static S.Date PassDate(S.Date value) => value;
                public static S.Array<int> Items(S.Array<int> value) => value;
                public static S.Promise<int> Future(S.Promise<int> value) => value;
                public static S.HTMLElement Element(S.HTMLElement value) => value;
                public static Choice Echo(Choice value) => value;
                public static Choice? Pick(Choice? value) => value;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("type Point = { readonly x: number; readonly next: Point | null };", dts);
        Assert.Contains("type Box<T> = { readonly Value: T };", dts);
        Assert.Contains("export let Current: Point | null;", dts);
        Assert.Contains("export function Nest(value: Box<Point | null> | null): Box<Point | null> | null;", dts);
        Assert.Contains("export function Words(items: Array<string | null> | null): Array<string | null> | null;", dts);
        Assert.Contains("export function Names(items: Array<string> | null): Array<string> | null;", dts);
        Assert.Contains("export function Filter(): ((arg: number) => boolean);", dts);
        Assert.Contains("export function Rule(): ((value: number) => boolean);", dts);
        Assert.Contains("((arg: string | null) => string) | null", dts);
        foreach (var (method, type) in new Dictionary<string, string>
        {
            ["Amount"] = "number", ["Integer"] = "bigint", ["Token"] = "symbol", ["PassDate"] = "Date",
            ["Items"] = "Array<number>", ["Future"] = "Promise<number>", ["Element"] = "globalThis.HTMLElement",
            ["Echo"] = "\"\" | \"a-b\" | \"line\\\"value\"",
            ["Pick"] = "\"\" | \"a-b\" | \"line\\\"value\" | null"
        })
            Assert.Contains($"export function {method}(value: {type}): {type};", dts);
        Assert.DoesNotContain("unknown", dts);
        var module = Parse(result, "probe.js");
        Assert.Single(Nodes(Functions(module)["Make"]).OfType<ObjectExpression>());
        Assert.All(module.Body.OfType<ExportNamedDeclaration>(), export => Assert.Empty(export.Specifiers));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Current, null);
                assert.deepEqual(p.Make(3), { x: 3, next: null });
                assert.deepEqual(p.Wrap("hi"), { Value: "hi" });
                assert.equal(p.Nest(null), null);
                assert.equal(p.Nest({Value: null}).Value, null);
                assert.equal(p.Filter()(3), true);
                assert.equal(p.Filter()(-1), false);
                assert.equal(p.Rule()(0), false);
                assert.equal(p.Condition(s => s ?? "ok")(null), "ok");
                assert.equal(p.Condition(null), null);
                for (const value of ["", "a-b", "line\"value"]) {
                  assert.equal(p.Echo(value), value);
                  assert.equal(p.Pick(value), value);
                }
                assert.equal(p.Pick(null), null);
                for (const [echo, value] of [[p.Words, [null, "b"]], [p.Names, null], [p.Amount, 42.5],
                    [p.Integer, 1n], [p.Token, Symbol("tag")], [p.PassDate, new Date(3)], [p.Items, [1,2]],
                    [p.Future, Promise.resolve(2)], [p.Element, { nodeType: 1 }]])
                  assert.equal(echo(value), value);
                """);
        }
        finally { dir.Delete(true); }
    }
}
