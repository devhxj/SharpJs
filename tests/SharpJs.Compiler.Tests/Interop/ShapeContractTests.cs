using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.Compiler.Metadata;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>比较相同的元数据布局经两个显式契约导出的 JS 和类型声明，并在 Node 检查真实对象。</summary>
public sealed class ShapeContractTests : TranslationTest
{
    [Theory]
    [InlineData("string", "null!", true)]
    [InlineData("int", "0", true)]
    [InlineData("long", "0L", true)]
    [InlineData("long", "1L", false)]
    [InlineData("long", "System.Environment.TickCount64", false)]
    [InlineData("double", "0d", true)]
    [InlineData("float", "0f", true)]
    [InlineData("double", "-0d", false)]
    [InlineData("float", "-0f", false)]
    [InlineData("string", "\"set\"", false)]
    [InlineData("int", "9", false)]
    public async Task DebugInitializersKeepOnlyRedundantDefaultStores(string type, string value, bool accepted)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var app = Path.Combine(directory.FullName, "DebugShapes.dll");
            var compilation = CreateCompilation("DebugShapes", [], $$"""
                public sealed class Payload : SharpJs.Web.IShapeObject
                {
                    public {{type}} Data { get; set; } = {{value}};
                }
                [SharpJs.Web.Chunk("probe.js")] public static class Entry
                {
                    public static Payload Create() => new Payload();
                }
                """);
            compilation = compilation.WithOptions(compilation.Options.WithOptimizationLevel(Microsoft.CodeAnalysis.OptimizationLevel.Debug));
            using (var output = File.Create(app))
            {
                var emit = compilation.Emit(output, cancellationToken: TestContext.Current.CancellationToken);
                Assert.True(emit.Success, string.Join("\n", emit.Diagnostics));
            }
            using var set = AssemblySet.Open(app, [TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set);
            if (!accepted)
            {
                Assert.Empty(result.Files);
                Assert.Contains(result.Diagnostics, d => d.Id == "SJS0014");
                return;
            }
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var expected = type switch { "string" => "null", "long" => "0n", _ => "0" };
            await Execute(directory, result, $$"""
                import { Create } from "./probe.js";
                import assert from "node:assert/strict";
                assert.deepEqual(Create(), { Data: {{expected}} });
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task SpreadOrderAndPlatformOptionsMatchTheActualObject()
    {
        var result = Compile("""
            #nullable enable
            using S = SharpJs.Web;
            [S.Shape] public class Price(int amount)
            {
                [S.Wire("price")] public int Amount { get; } = amount;
            }
            public class Envelope(string label, Price fields, int id) : S.IShapeObject
            {
                [S.Spread] public Price Details { get; } = fields;
                [S.Wire("price")] public string Label { get; } = label;
                [S.Wire("__proto__")] public int Id { get; } = id;
            }
            [S.Shape] public class Defaults
            {
                public char Letter { get; set; }
                public uint Mask { get; init; }
                public bool Enabled { get; set; }
                public string? Key { get; set; }
            }
            [S.Chunk("probe.js")] public static class Api
            {
                public static Envelope Read(int amount) => new("initial", new(amount), 7);
                public static Defaults Empty() => new();
                public static Defaults Setup() => new() { Letter = 'X', Mask = uint.MaxValue, Enabled = true };
                public static S.ErrorOptions Options(object cause) => new() { Cause = cause };
                public static S.PropertyDescriptorRef Config() => new() { Value = 42, Writable = true };
                public static S.HTMLElement[] Elements(int length) => new S.HTMLElement[length];
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("...value", js);
        Assert.Contains("[\"__proto__\"]: 7", js);
        Assert.DoesNotContain("globalThis?.globalThis", js);
        var functions = Functions(Parse(result, "probe.js"));
        foreach (var name in new[] { "Setup", "Config" })
            Assert.True(functions[name].Body.Body is [ReturnStatement { Argument: ObjectExpression }]);
        Assert.Empty(Nodes(functions["Options"]).OfType<SpreadElement>());
        Assert.Contains("type Envelope = Omit<Omit<{ readonly price: string }, keyof Price> & Price", dts);
        Assert.Contains("type ErrorOptions = { cause?: unknown };", dts);
        Assert.Contains("Array<globalThis.HTMLElement>", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const envelope = p.Read(9);
                assert.deepEqual(envelope, {price: 9, ["__proto__"]: 7});
                assert.equal(Object.getPrototypeOf(envelope), Object.prototype);
                assert.deepEqual(p.Empty(), {Letter: "\0", Mask: 0, Enabled: false, Key: null});
                assert.deepEqual(p.Setup(), {Letter: "X", Mask: 4294967295, Enabled: true, Key: null});
                const cause = {};
                assert.equal(new Error("failed", p.Options(cause)).cause, cause);
                assert.deepEqual(p.Options(false), { cause: false });
                assert.deepEqual(p.Options(null), {});
                const item = Object.defineProperty({}, "x", p.Config());
                assert.equal(item.x, 42);
                item.x++;
                assert.equal(item.x, 43);
                assert.equal(p.Elements(0).length, 0);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ShapeWireKeysAndHostSymbolsKeepSeparateIdentities()
    {
        const string source = """
            using SharpJs.Web;
            public class Pattern : IShapeObject
            {
                [Wire("@@replace")] public int Value { get; set; }
            }
            [Chunk("probe.js")] public static class Probe
            {
                public static Pattern Create(int n) => new() { Value = n };
                public static int Update(Pattern p)
                {
                    p.Value += 2;
                    return p.Value;
                }
                public static string Replace(IPattern pattern) => pattern.SymbolReplace("abc", "Z");
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileProgram(dir, source, runtimeAsync: false, maps: true, name: "Keys");
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var create = Functions(Parse(result, "probe.js"))["Create"];
            Assert.IsType<ObjectExpression>(Assert.Single(Nodes(create).OfType<ReturnStatement>()).Argument);
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                const pattern = p.Create(5);
                assert.deepEqual(pattern, { "@@replace": 5 });
                assert.equal(p.Update(pattern), 7);
                assert.deepEqual(pattern, { "@@replace": 7 });
                assert.equal(p.Replace(/b/), "aZc");
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task InitializersKeepKeyOrderScalarConversionsAndObservableWrites()
    {
        const string source = """
            using S = SharpJs.Web;
            [S.Shape] public class Row(int id)
            {
                public int First { get; set; }
                [S.Wire("row-id")] public int Id { get; } = id;
                public char Letter { get; set; }
                public bool Seen { get; set; }
                [S.Wire("__proto__")] public uint Mask { get; set; }
                public object Last { get; set; }
            }
            [S.Chunk("probe.js")] public static class Probe
            {
                static int trace;
                static int Record(int n) => trace = trace * 10 + n;
                public static Row Data() => new(4)
                {
                    Letter = '\uD800', Seen = true, Mask = uint.MaxValue, Last = 0x80000000u
                };
                public static Row Partial(int n) => new(n) { Letter = (char)n, Mask = (uint)n };
                public static Row Ordered()
                {
                    trace = 0;
                    return new(Record(1)) { First = Record(2), Mask = (uint)Record(3) };
                }
                public static Row Reverse()
                {
                    trace = 0;
                    return new(Record(1)) { Mask = (uint)Record(2), First = Record(3) };
                }
                public static Row Self()
                {
                    var row = new Row(4);
                    row.First = 90;
                    row.Letter = (char)row.First;
                    return row;
                }
                public static Row Fault(int n)
                {
                    var row = new Row(5);
                    try { row.First = 6; row.Letter = (char)(7 / n); }
                    catch (System.DivideByZeroException) { row.Seen = true; }
                    return row;
                }
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileProgram(dir, source, runtimeAsync: false, maps: true, name: "Rows");
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var methods = Functions(Parse(result, "probe.js"));
            var data = Assert.IsType<ObjectExpression>(Assert.IsType<ReturnStatement>(
                Assert.Single(methods["Data"].Body.Body)).Argument);
            Assert.Empty(Nodes(data).OfType<CallExpression>());
            Assert.Empty(Nodes(data).OfType<BinaryExpression>());
            foreach (var name in new[] { "Ordered", "Partial" })
                Assert.IsType<ObjectExpression>(Assert.Single(Nodes(methods[name]).OfType<ReturnStatement>()).Argument);
            Assert.Equal(3, Calls(methods["Ordered"], "Record").Count());
            await Execute(dir, result, """
                import * as p from "./probe.js";
                import assert from "node:assert/strict";
                const keys = ["row-id", "First", "Letter", "Seen", "__proto__", "Last"];
                const data = p.Data();
                assert.deepEqual(Object.keys(data), keys);
                assert.deepEqual(data, { "row-id": 4, First: 0, Letter: "\uD800", Seen: true,
                                         ["__proto__"]: 4294967295, Last: 2147483648 });
                assert.equal(Object.getPrototypeOf(data), Object.prototype);
                assert.deepEqual(p.Partial(-1), { "row-id": -1, First: 0, Letter: "\uffff", Seen: false,
                                                  ["__proto__"]: 4294967295, Last: null });
                const ordered = p.Ordered(), reverse = p.Reverse();
                assert.deepEqual(Object.keys(ordered), keys);
                assert.deepEqual(Object.keys(reverse), keys);
                assert.deepEqual([ordered["row-id"], ordered.First, ordered.__proto__], [1, 12, 123]);
                assert.deepEqual([reverse["row-id"], reverse.First, reverse.__proto__], [1, 123, 12]);
                assert.equal(p.Self().Letter, "Z");
                const failed = p.Fault(0);
                assert.deepEqual([failed.First, failed.Letter, failed.Seen], [6, "\0", true]);
                assert.equal(p.Fault(1).Letter.charCodeAt(0), 7);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task OptionalSpreadsAndInitializerAssignmentsCopyOnlyOwnEnumerableValues()
    {
        var result = Compile("""
            #nullable enable
            using S = SharpJs.Web;
            public class Fields(object id) : S.IShapeObject
            {
                [S.Wire("__proto__")] public object Id { get; } = id;
                public int Amount { get; set; }
            }
            [S.Shape] public class Overlay(string amount, Fields? fields)
            {
                public string Amount { get; } = amount;
                [S.Spread] public Fields? Details { get; } = fields;
                public bool Applied { get; set; }
            }
            public class Mutable : S.IShapeObject
            {
                public int Key { get; set; }
                [S.Spread] public Fields? Extra { get; set; }
            }
            public class Flexible(object fields) : S.IShapeObject
            {
                [S.Spread] public object Data { get; } = fields;
            }
            [S.Chunk("probe.js")] public static class Api
            {
                public static Overlay Create(Fields? item) => new("initial", item);
                public static Mutable Initialize(Fields? item) => new() { Key = 7, Extra = item };
                public static Mutable Update(Mutable value, Fields? item) { value.Extra = item; return value; }
                public static Flexible Copy(object value) => new(value);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const symbol = Symbol();
                const id = {value: 4};
                let reads = 0;
                const fields = {
                    __proto__: {inherited: true},
                    ["__proto__"]: id,
                    get Amount() { reads++; return 11; },
                    [symbol]: false
                };
                Object.defineProperty(fields, "hidden", {value: true});
                const expected = {["__proto__"]: id, Amount: 11, [symbol]: false};
                assert.deepEqual(p.Create(null), {Amount: "initial", Applied: false});
                assert.deepEqual(p.Create(fields), {...expected, Applied: false});
                assert.deepEqual(p.Copy(fields), expected);
                assert.deepEqual(p.Initialize(null), {Key: 7});
                const updated = p.Initialize(fields);
                assert.equal(Object.getPrototypeOf(updated), Object.prototype);
                assert.deepEqual(updated, {Key: 7, ...expected});
                const initial = {Key: 1};
                assert.equal(p.Update(initial, fields), initial);
                assert.deepEqual(initial, {Key: 1, ...expected});
                assert.deepEqual(p.Update(initial, null), initial);
                assert.equal(reads, 4);
                """);
        }
        finally { dir.Delete(true); }
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        var overlay = Assert.Single(dts.Split('\n'), line => line.StartsWith("type Overlay =", StringComparison.Ordinal));
        Assert.Contains("keyof Fields", overlay);
        Assert.Contains(" | ", overlay);
        Assert.Contains("Applied: boolean", overlay);
        var mutable = Assert.Single(dts.Split('\n'), line => line.StartsWith("type Mutable =", StringComparison.Ordinal));
        Assert.Contains("Fields", mutable);
        Assert.Contains(" | ", mutable);
        Assert.DoesNotContain("Extra:", mutable);
        Assert.Contains("type Flexible = object;", dts);
    }

    [Fact]
    public async Task InheritedGenericPropertiesUseClosedTypesAndNullability()
    {
        var result = Compile("""
            #nullable enable
            using S = SharpJs.Web;
            public class Box<T>(T item) : S.IShapeObject { public T Item { get; } = item; }
            public class NumberBox(int value) : Box<int>(value) { }
            public class MaybeBox<T>(T? value) : Box<T?>(value) where T : class { }
            public class PairBox<T,U>(T left,U right) : Box<U>(right)
            {
                public T Left { get; } = left;
            }
            [S.Chunk("probe.js")] public static class Api
            {
                public static NumberBox Make(int n) => new(n);
                public static MaybeBox<string> Maybe(string? key) => new(key);
                public static PairBox<int,string> Pair(int n) => new(n, "word");
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.DoesNotContain("class ", js);
        Assert.Contains("type NumberBox = { readonly Item: number };", dts);
        Assert.Contains("type MaybeBox<T> = { readonly Item: T | null };", dts);
        Assert.Contains("type PairBox<T, U> = { readonly Item: U; readonly Left: T };", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.deepEqual(p.Make(9), {Item: 9});
                assert.deepEqual(p.Maybe(null), {Item: null});
                assert.deepEqual(p.Maybe("x"), {Item: "x"});
                assert.deepEqual(p.Pair(5), {Item: "word", Left: 5});
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task MarkersProduceIdenticalValuesAndDeclarations()
    {
        const string sample = """
            using SharpJs.Web;
            public interface IOptions : IShapeObject { }
            DECLARATION
            {
                [Wire("a-b")] public int Value { get; set; }
                public Item(int n) { Value = n; }
            }
            [Shape] public class Outer(Item source, int n)
            {
                [Spread] public Item Source { get; } = source;
                [Wire("a-b")] public int Replacement { get; } = n;
            }
            [Chunk("probe.js")]
            public static class Api
            {
                public static Item Make(int n) => new(n);
                public static int Read(Item x) => x.Value;
                public static Outer Spread(int n) => new(new(n++), n++);
                public static Item[] Items(int n) => [new(n)];
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            string? first = null;
            string? declarations = null;
            foreach (var syntax in new[] { "[Shape] public class Item", "public class Item : IShapeObject",
                         "[Shape] public class Item : IShapeObject", "public class Item : IOptions" })
            {
                var result = Compile(sample.Replace("DECLARATION", syntax));
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
                var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
                Assert.Equal(first ??= js, js);
                Assert.Equal(declarations ??= dts, dts);
                Assert.Contains("type Item = { \"a-b\": number };", dts);
                Assert.Contains("export function Read(x: Item): number;", dts);
                Assert.Contains("export function Items(n: number): Array<Item>;", dts);
                var module = Parse(result, "probe.js");
                Assert.Empty(Nodes(module).OfType<ClassDeclaration>());
                Assert.Single(Nodes(Functions(module)["Make"]).OfType<ObjectExpression>());
                Assert.Single(Nodes(Functions(module)["Spread"]).OfType<SpreadElement>());
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import * as p from "./probe.js";
                    assert.deepEqual(p.Make(3), {"a-b": 3});
                    assert.equal(p.Read({"a-b": 8}), 8);
                    assert.deepEqual(p.Spread(4), {"a-b": 5});
                    assert.deepEqual(p.Items(7)[0], {"a-b": 7});
                    """);
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task InheritedKeysAreResolvedByAssignmentAndManagedRecordsKeepTheirInitializer()
    {
        var result = Compile("""
            using SharpJs.Web;
            public class Position(int x) : IShapeObject { [Wire("x")] public int X { get; } = x; }
            public sealed class Point(int first, int second) : Position(second)
            {
                [Wire("y")] public int Y { get; } = first;
            }
            public record Managed(int X) { static Managed() { Api.Hits++; } }
            [Chunk("probe.js")]
            public static class Api
            {
                public static int Hits;
                public static Point Construct(int n) => new(n++, n++);
                public static int Read(Point p) => p.X * 10 + p.Y;
                public static Managed New(int x) => new(x);
                public static bool Equal(Managed a, Managed b) => a == b;
                public static string Describe(object value) => value.ToString();
                public static int Change(int x) => (New(x) with { X = 3 }).X;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var classes = Parse(result, "probe.js").Body.OfType<ClassDeclaration>().Select(type => type.Id!.Name).ToArray();
        Assert.Contains("Managed", classes);
        Assert.DoesNotContain("Point", classes);
        Assert.DoesNotContain("Position", classes);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const point = p.Construct(5);
                assert.deepEqual(point, {x: 6, y: 5});
                assert.equal(p.Read(point), 65);
                assert.equal(p.Hits, 0);
                assert.equal(p.Equal(p.New(1), p.New(1)), true);
                assert.equal(p.Change(5), 3);
                assert.equal(p.Hits, 1);
                assert.equal(p.Describe(p.New(7)), "Managed { X = 7 }");
                assert.deepEqual(p.Construct(4), {x: 5, y: 4});
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData("[Shape] public class Item { public int State; }", "State")]
    [InlineData("public struct Item : IShapeObject { }", "普通类")]
    [InlineData("public class Item : IShapeObject { public int A => 1; }", "属性 A")]
    [InlineData("[Shape] public class Item { [Wire(\"x\")] public int A {get;set;} [Wire(\"x\")] public int B {get;set;} }", "键 x")]
    [InlineData("public class Item : IShapeObject { static Item() { } }", ".cctor")]
    [InlineData("[Shape] public class Item(int x) { public int Id {get;} = x + 1; }", ".ctor")]
    [InlineData("[Shape] public class Parent { } public class Item : Parent { }", "派生类")]
    [InlineData("public class Parent { } [Shape] public class Item : Parent { }", "基类")]
    [InlineData("public class Item { [Spread] public object Fields { get; init; } }", "[Spread]")]
    [InlineData("public class Item : IShapeObject { public System.DateTime When { get; init; } }", "When")]
    [InlineData("[String] public enum Kind { A=1 } [Shape] public class Item { public Kind K {get;set;} }", "零值")]
    [InlineData("[Shape] public class Item { public int Id {get;} public Item(int a, int b) { Id=a; Id=b; } }", "重复写入")]
    [InlineData("[Shape] public class Item { public int Id {get;} public Item(int a, int b) { Id=a; } }", ".ctor")]
    [InlineData("[Shape] public class Item { public int Id {get;} public Item(int a) { Id=a; Id=0; } }", ".ctor")]
    [InlineData("[Shape] public class Item { public Item() { System.Console.WriteLine(1); } }", ".ctor")]
    [InlineData("[Shape] public class Item { public extern Item(); }", ".ctor")]
    [InlineData("[Shape] public class Item { public int Id {get;} public Item(int a) { if(a > 0) Id=a; } }", ".ctor")]
    [InlineData("[Shape] public class Item { public Item() : this(1) {} public Item(int a) { Id=a; } public int Id {get;} }", ".ctor")]
    [InlineData("[Shape] public class A(int a) { public int Id {get;} = a; } [Shape] public class Item(int n) : A(n+1) { }", ".ctor")]
    [InlineData("[Shape] public class Item { public int X {get;} public int Y {get;} public Item(int n) { X=n; Y=n; } }", ".ctor")]
    public void InvalidDeclarationIsDiagnosedEvenIfOnlyTheSignatureIsReachable(string declaration, string expected)
    {
        var result = Compile($$"""
            using SharpJs.Web;
            {{declaration}}
            [Chunk("probe.js")]
            public static class Api { public static Item Pass(Item x) => x; }
            """);
        Assert.False(result.Success);
        var error = Assert.Single(result.Diagnostics, d => d.Id == "SJS0014");
        Assert.Contains("Item", error.Message);
        Assert.Contains(expected, error.Message);
        Assert.Empty(result.Files);
    }

    [Theory]
    [InlineData("x.GetType()", "GetType")]
    [InlineData("x.Equals(x)", "Equals")]
    [InlineData("x.ToString()", "ToString")]
    [InlineData("x.Fields", "get_Fields")]
    [InlineData("value is Item", "Isinst")]
    public void RemoteObservationsReportTheOperationAndNeverSwitchLayout(string operation, string name)
    {
        var result = Compile($$"""
            using SharpJs.Web;
            public class Item : IShapeObject { [Spread] public object Fields {get;set;} }
            public static class Helper { public static object Observe(Item x, object value) => {{operation}}; }
            [Chunk("probe.js")]
            public static class Api
            {
                public static Item Make() => new();
                public static object Inspect(Item x, object value) => Helper.Observe(x, value);
            }
            """);
        Assert.False(result.Success);
        Assert.Contains(result.Diagnostics, d => d.Id == "SJS0014" && d.Message.Contains(name));
        Assert.Empty(result.Files);
    }
}
