using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>普通结构体跨 JS 边界时按值展开，内部保持托管实例、位置别名和私有状态。</summary>
public sealed class StructBoundaryTests : TranslationTest
{
    [Fact]
    public async Task FieldOnlyVectorTypesParticipateInCovariance()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            public class Parent { public int Value; }
            public sealed class Child : Parent {}
            public struct Packet { public Parent[] Items; }
            [Chunk("probe.js")]
            public static class Api
            {
                public static Child[] New() => new[] { new Child { Value=42 } };
                public static int Read(Packet packet) => packet.Items[0].Value;
                public static bool Checked(Packet packet)
                {
                    try { packet.Items[0] = new Parent(); }
                    catch (ArrayTypeMismatchException) { return true; }
                    return false;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("TagArray(CreateArray(null, 1, \"Child\", null), [\"Parent[]\"])", js);
        Assert.Contains("AdoptArray($source.Items, \"Parent[]\"", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const packet = Object.freeze({ Items:p.New() });
                assert.equal(p.Read(packet), 42);
                assert.equal(p.Checked(packet), true);
                assert.equal(p.Read(packet), 42);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task RecursiveStructArraysShareLayoutsAndClosedDeclarationNames()
    {
        var result = Compile("""
            using SharpJs.Web;
            public struct Node
            {
                [Wire("label")] public char Code;
                public Node[] Children;
                public int Read() => Code + Children.Length;
            }
            public struct Tree<T>
            {
                public T Value;
                public Tree<T>[] Next;
            }
            [Chunk("probe.js")]
            public static class Api
            {
                public static Tree<char> Text(Tree<char> root) => root;
                public static Tree<uint> Count(Tree<uint> root) => root;
                public static int First(Node root) => root.Children[0].Read();
                public static Node Copy(Node root) => root;
                public static Node[] Items(Node[] data) => data;
                public static bool Self(Node root) => ReferenceEquals(root.Children, root.Children[0].Children);
                public static Node Build()
                {
                    var nodes = new Node[1];
                    nodes[0] = new Node { Code = 'Z', Children = nodes };
                    return nodes[0];
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("($item, $arrays) => Node.$fromObject($item, $arrays)", js);
        Assert.Contains("type Node = { label: string; Children: Array<Node> };", dts);
        Assert.Contains("export function First(root: Node): number;", dts);
        Assert.Matches(@"type (Tree(?:\$\w+)?) = \{ Value: number; Next: Array<\1> \};", dts);
        Assert.Matches(@"type (Tree(?:\$\w+)?) = \{ Value: string; Next: Array<\1> \};", dts);
        Assert.DoesNotContain("unknown", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const child = Object.freeze({label:"A", Children:[]});
                const root = Object.freeze({label:"x",Children:[child]});
                assert.equal(p.First(root),65);
                const copy = p.Copy(root);
                assert.deepEqual(copy, root);
                assert.notEqual(copy.Children[0], child);
                assert.equal(p.First({label:"x",Children:[root]}),121);
                const names = { Value:"A", Next:[{Value:"Z", Next:[]}] };
                const numbers = { Value:4294967295, Next:[{Value:0, Next:[]}] };
                assert.deepEqual(p.Text(names), names);
                assert.deepEqual(p.Count(numbers), numbers);
                const children = [];
                const cycle = Object.freeze({label:"Z",Children:children});
                children.push(cycle);
                Object.freeze(children);
                assert.equal(p.Self(cycle), true);
                for (const snapshot of [p.Build(),p.Copy(cycle)]) {
                    assert.notEqual(snapshot.Children,children);
                    assert.equal(snapshot.Children[0].label,"Z");
                    assert.equal(snapshot.Children[0].Children,snapshot.Children);
                }
                const roundtrip = p.Items(children);
                assert.equal(roundtrip[0].Children,roundtrip);
                roundtrip[0].label = "W";
                const changed = p.Items(roundtrip);
                assert.notEqual(changed,roundtrip);
                assert.equal(changed[0].Children,changed);
                assert.equal(changed[0].label,"W");
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task NestedVectorsUseClosedStorageForFieldsShapesAndCallbacks()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            [String] public enum Color : uint { [Wire("red")] Red = 0xffffffff, [Wire("green")] Green = 1 }
            public struct Point { [Wire("x")] public uint X; public char Tag; }
            public struct Packet { public Point[] Points; public Color[] Colors; public uint[] Unsigned; public Point?[] Maybe; }
            [Shape]
            public class Container { public Packet Value {get;set;} public Container(Packet value) { Value=value; } }
            [Chunk("probe.js")]
            public static class Api
            {
                public static int Types(Packet p) =>
                    ((object)p.Points is Point[] ? 1 : 0) +
                    ((object)p.Colors is Color[] ? 2 : 0) +
                    ((object)p.Unsigned is uint[] ? 4 : 0) +
                    ((object)p.Maybe is Point?[] ? 8 : 0);
                public static Packet Clone(Packet p)
                {
                    var items = new Point[p.Points.Length];
                    System.Array.Copy(p.Points, items, items.Length);
                    items[0].Tag++;
                    p.Points = items;
                    return p;
                }
                public static int Shape(Container s) => Types(s.Value);
                public static Container Wrap(Packet p) => new Container(p);
                public static int Callback(Func<Packet> f) => Types(f());
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("AdoptArray($source.Points", js);
        Assert.Contains("AdoptArray($source.Unsigned", js);
        Assert.Contains("Points: Array<{ x: number; Tag: string }>", dts);
        Assert.Contains("Colors: Array<\"red\" | \"green\">", dts);
        Assert.Contains("Unsigned: Uint32Array", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const input = {
                  Points: [{ x: 4294967295, Tag: "A" }],
                  Colors: ["red", "green"],
                  Unsigned: Uint32Array.of(4294967295),
                  Maybe: [null, { x: 9, Tag: "B" }]
                };
                assert.equal(p.Types(input), 15);
                assert.equal(p.Shape({ Value: input }), 15);
                assert.equal(p.Callback(() => input), 15);
                assert.deepEqual(p.Wrap(input), { Value: input });
                const clone = p.Clone(input);
                assert.equal(clone.Points[0].Tag, "B");
                assert.equal(input.Points[0].Tag, "A");
                assert.equal(clone.Points[0].x, 4294967295);
                assert.deepEqual(clone.Maybe, input.Maybe);
                assert.deepEqual(clone.Colors, ["red", "green"]);
                assert.equal(clone.Unsigned, input.Unsigned);
                assert.throws(() => p.Types({ ...input, Unsigned: Int32Array.of(-1) }), { name: "System.InvalidCastException" });
                assert.throws(() => p.Shape({ Value: { ...input, Points: new Uint8Array() } }), { name: "System.InvalidCastException" });
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task TaskCompletionsAndGeneratorsExposeClosedValueMembers()
    {
        var result = Compile("""
            using S = SharpJs.Web;
            using System.Collections.Generic;
            using System.Threading.Tasks;
            public struct Value
            {
                [S.Wire("value")] public char C { get; set; }
                public ulong U;
                public Value(char c) { C = c; U = ulong.MaxValue; }
            }
            [S.Chunk("other.js")]
            public static class Other
            {
                public static Task<Value> Get(char ch) => Task.FromResult(new Value(ch));
            }
            [S.Chunk("probe.js")]
            public static class Api
            {
                public static Task<Value> Basic() => Other.Get('A');
                public static async Task<Value> Async()
                {
                    await Task.Yield();
                    return new Value('D');
                }
                public static async Task<bool> Same()
                {
                    Value item = await Async();
                    item.C++;
                    var b = await Other.Get('Q');
                    return item.C == 'E' && b.C == 'Q' && b.U == ulong.MaxValue;
                }
                public static Task<Value[]> All() => Task.WhenAll(Other.Get('A'), Other.Get('B'));
                public static Task<Value?> Optional(bool yes) => Task.FromResult<Value?>(yes ? new Value('O') : null);
                public static ValueTask<Value> Single() => ValueTask.FromResult(new Value('V'));
                public static IEnumerable<Value> Values() { Value v = new('X'); yield return v; v.C++; yield return v; }
                public static async IAsyncEnumerable<Value> More() { await Task.Yield(); yield return new Value('Z'); }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("yield ", js);
        Assert.Contains(".$toObject(", js);
        Assert.Contains("All(): Promise<Array<{ value: string; U: bigint }>>", dts);
        Assert.Contains("More(): AsyncIterable<{ value: string; U: bigint }>", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const v = value => ({value, U: 18446744073709551615n});
                assert.deepEqual(await p.Basic(), v("A"));
                assert.deepEqual(await p.Async(), v("D"));
                assert.equal(await p.Same(), true);
                assert.deepEqual(await p.All(), [v("A"),v("B")]);
                assert.deepEqual(await p.Optional(false), null);
                assert.deepEqual(await p.Optional(true), v("O"));
                assert.deepEqual(await p.Single(), v("V"));
                assert.deepEqual([...p.Values()], [v("X"),v("Y")]);
                const more = p.More();
                assert.deepEqual(await Array.fromAsync(more), [v("Z")]);
                assert.deepEqual(await Array.fromAsync(more), [v("Z")]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ProjectedArraySnapshotsRoundTripWithoutChangingManagedReferenceIdentity()
    {
        var result = Compile("""
            using S = SharpJs.Web;
            [S.String] public enum Code : uint { [S.Wire("hi")] High = 0x80000000u, Zero = 0 }
            [S.String] public enum Big : ulong { Top = ulong.MaxValue, Low = 1 }
            public struct Point
            {
                [S.Wire("x")] public int X;
                public char Code { get; set; }
                public void Update() { X++; Code++; }
            }
            [S.Chunk("other.js")]
            public static class Other
            {
                public static Big[] Echos(Big[] names) => names;
                public static Point[] Touch(Point value, Point[] points) { points[0] = value; return points; }
            }
            [S.Chunk("probe.js")]
            public static class Api
            {
                public static bool SameBig()
                {
                    Big[] a = [Big.Top];
                    Big[] b = Other.Echos(a);
                    return a == b && b[0] == Big.Top;
                }
                public static Big[] Bigs(Big[] array) => Other.Echos(array);
                public static int Mixed()
                {
                    Point[] a = new Point[1];
                    Point[] b = Other.Touch(new Point { X = 9 }, a);
                    return a == b ? a[0].X : -1;
                }
                public static Code[][] Words(Code[][] items) => items;
                public static bool Copy(Code[] items) {
                    var other = new Code[items.Length];
                    System.Array.Copy(items, other, items.Length);
                    return other[0] == Code.High;
                }
                public static bool Internal() {
                    Code[][] items = [[Code.High]];
                    return Copy(Words(items)[0]);
                }
                public static Point[] Change(Point[] points) { points[0].Update(); return points; }
                public static Point[]? Maybe(Point[]? points) => points;
                public static Point?[] Optional(Point?[] points) => points;
                public static int Shared() {
                    Point[] a = [new Point {X = 5}];
                    Point[] b = Change(a);
                    return (object)a == b ? b[0].X : -a[0].X;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("ArraySource(Change(", js);
        Assert.Contains("Array<Array<\"hi\" | \"Zero\">>", dts);
        Assert.Contains("Optional(points: Array<{ x: number; Code: string } | null>)", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Shared(), 6);
                assert.equal(p.Internal(), true);
                assert.equal(p.Copy(["hi"]), true);
                assert.deepEqual(p.Words([["hi", "Zero"], [], null]), [["hi", "Zero"], [], null]);
                const value = Object.freeze({x: 5, Code: "A"});
                const copy = p.Change([value]);
                assert.deepEqual(copy, [{x: 6, Code: "B"}]);
                copy[0].x = 9;
                assert.deepEqual(p.Change(copy), [{x: 10, Code: "C"}]);
                assert.deepEqual(value, {x: 5, Code: "A"});
                assert.deepEqual(p.Optional([null, {x: 2, Code: "C"}]), [null, {x: 2, Code: "C"}]);
                assert.equal(p.Maybe(null), null);
                assert.equal(p.SameBig(), true);
                assert.deepEqual(p.Bigs(["Top", "Low"]), ["Top", "Low"]);
                assert.equal(p.Mixed(), 9);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ErasedAdaptersConvertDeclaredCallbacksAndPreserveDelegatesStoredAsData()
    {
        var result = Compile("""
            using System;
            using System.Linq;
            using System.Collections.Generic;
            using S = SharpJs.Web;
            public struct Cell { public int X; }
            [S.Chunk("probe.js")] public static class Api
            {
                public static int Select(Func<Cell,Cell> op)
                {
                    var values = new[] { new Cell { X = 3 }, new Cell { X = 10 } };
                    var result = values.Select(op).ToArray();
                    return values[0].X * 1000 + result[0].X * 100 + result[1].X;
                }
                public static bool Stored(Func<Cell,Cell> op)
                {
                    var list = new List<Func<Cell,Cell>> { op };
                    return object.ReferenceEquals(list[0], op);
                }
                public static int Many(Func<Cell,Cell,Cell> op)
                {
                    var values = new[] { new Cell { X = 3 }, new Cell { X = 10 } };
                    return values.Aggregate(new Cell { X = 1 }, op).X;
                }
                public static int Compare(Predicate<Cell> match) => new List<Cell> { new Cell { X=6 } }.Find(match).X;
                public static char First(Func<char,char> op) => new[] { 'a', 'A' }.Select(op).First();
                public static bool Missing(Func<char,char> op)
                {
                    try {var result = new[] { 'A' }.Select(op); return false;}
                    catch (ArgumentNullException e) { return e.ParamName == "selector"; }
                }
                public static uint Unsigned(Func<uint,uint> op) => new[] { uint.MaxValue }.Select(op).ToArray()[0];
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("op: ((arg1: { X: number }, arg2: { X: number }) => { X: number })", dts);
        Assert.Contains("op: ((arg: string) => string)", dts);
        Assert.Contains("String.fromCharCode", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const next = v => {assert.equal(Object.getPrototypeOf(v), Object.prototype); v.X++; return v;};
                assert.equal(p.Select(next), 3411);
                assert.equal(p.Stored(next), true);
                assert.equal(p.Many((a,b) => ({X:a.X + b.X})),14);
                assert.equal(p.Compare(cell => cell.X === 6),6);
                assert.equal(p.First(c => c.toUpperCase()),'A');
                assert.equal(p.Missing(null),true);
                assert.equal(p.Unsigned(v => {assert.equal(v, 4294967295); return v - 1;}),4294967294);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task StructArgumentsCopyNestedValuesAndReadEachGetterOnce()
    {
        var result = Compile("""
            using S = SharpJs.Web;
            public struct Box { public int X; public int Add(int n) => X += n; }
            public struct Frame { public Box Box; public char Initial; public ulong Mask; public string Label {get;set;} }
            public readonly record struct Amount(decimal Money, uint Count);
            [S.Chunk("probe.js")] public static class Api
            {
                public static Box Make(int n) => new Box { X=n };
                public static Box Echo(Box b) => b;
                public static int Change(Box b) => b.Add(2);
                public static Box Increment(int i) { var b = Make(i); b.Add(3); return b; }
                public static Frame Mutate(Frame frame) { frame.Box.Add(2); frame.Mask++; frame.Initial++; return frame; }
                public static Box? Optional(Box? value) => value;
                public static Frame Keep(Frame frame) => frame;
                public static Amount Cash(Amount item) => item;
                public static int Intern(int n) => Change(Make(n));
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("Change(b: { X: number }): number;", dts);
        Assert.Contains("{ Box: { X: number }; Initial: string; Mask: bigint; Label: string }", dts);
        Assert.Contains("Optional(value: { X: number } | null): { X: number } | null;", dts);
        Assert.Contains("readonly Count: number", dts);
        Assert.Contains("String.fromCharCode", js);
        Assert.Contains("BigInt.asUintN(64, $source.Mask)", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const item = Object.freeze({X: 4});
                assert.equal(p.Change(item), 6);
                assert.deepEqual(p.Increment(10), {X:13});
                assert.equal(p.Intern(11), 13);
                assert.deepEqual(p.Echo(item), item);
                assert.notEqual(p.Echo(item), item);
                assert.equal(p.Optional(null), null);
                assert.deepEqual(p.Optional(item), item);
                const entry = Object.freeze({Box:item, Initial:"A", Mask:18446744073709551615n, Label:"ok"});
                assert.deepEqual(p.Mutate(entry), {Box:{X:6},Initial:"B",Mask:0n,Label:"ok"});
                assert.deepEqual(p.Keep(entry), entry);
                assert.notEqual(p.Keep(entry).Box, item);
                assert.equal(entry.Mask, 18446744073709551615n);
                const cash = p.Cash({Money:[100,0,0,131072], Count:4294967295});
                assert.equal(cash.Count, 4294967295);
                assert.deepEqual([...cash.Money], [100,0,0,131072]);
                assert.equal(cash.Money.toString(), "1.00");
                assert.ok(Object.isFrozen(cash.Money));
                let hits = [];
                assert.deepEqual(p.Mutate(new Proxy({...entry},{get(o,k){ hits.push(k); return o[k] }})), {Box:{X:6}, Initial:"B", Mask:0n, Label:"ok"});
                assert.deepEqual(hits, ["Box","Initial","Mask","Label"]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task HiddenStateSurvivesRoundTripsWithoutBecomingAnOwnProperty()
    {
        var result = Compile("""
            using S = SharpJs.Web;
            using System;
            public struct Ticket
            {
                private int id;
                [S.Wire("__proto__")] public int Count;
                [S.Wire("value-key")] public char Code {get;set;}
                public Ticket() => throw new Exception();
                public Ticket(int id, int count) { this.id = id; Count = count; Code = 'A'; }
                public readonly int Read() => id;
            }
            public struct Wrapper<T>(T data) { public readonly T Data = data; }
            public struct Opaque(int number) { private int id = number; public readonly int Read() => id; }
            [S.Chunk("probe.js")] public static class Api
            {
                public static Ticket Make(int id) => new(id, 3);
                public static Ticket Next(Ticket ticket) { ticket.Count++; return ticket; }
                public static int Id(Ticket ticket) => ticket.Read();
                public static Wrapper<Ticket> Wrap(Wrapper<Ticket> input) => input;
                public static Func<Ticket,Ticket> Callback() => Next;
                public static Ticket Add(Ticket ticket, int delta) { ticket.Count += delta; return ticket; }
                public static Func<Ticket,int,Ticket> Sum() => Add;
                public static Ticket Apply(Func<Ticket,Ticket> fn, Ticket ticket) => fn(ticket);
                public static Opaque Hide(int n) => new(n);
                public static int Reveal(Opaque value) => value.Read();
            }
            [S.Chunk("ledger.js")] public static class Ledger
            {
                public static int Round(int id) { var t = Api.Next(Api.Make(id)); return t.Count + Api.Id(t); }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        const string ticket = "{ __proto__: number; \"value-key\": string }";
        Assert.Contains($"Callback(): ((arg: {ticket}) => {ticket});", dts);
        Assert.Contains($"readonly Data: {ticket}", dts);
        Assert.DoesNotContain("unknown", dts);
        Assert.Contains("new WeakMap", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                import * as ledger from "./ledger.js";
                const ticket = Object.freeze(p.Make(17));
                assert.deepEqual(ticket, {["__proto__"]:3,"value-key":"A"});
                assert.equal(Object.getPrototypeOf(ticket), Object.prototype);
                assert.deepEqual(Reflect.ownKeys(ticket), ["__proto__","value-key"]);
                assert.equal(p.Id(ticket), 17);
                assert.equal(p.Id({...ticket}), 0);
                assert.equal(p.Id(p.Next(ticket)), 17);
                assert.equal(p.Next(ticket).__proto__, 4);
                assert.equal(p.Reveal(ticket), 0);
                const opaque = Object.freeze(p.Hide(9));
                assert.deepEqual(Reflect.ownKeys(opaque), []);
                assert.equal(p.Reveal(opaque), 9);
                assert.equal(p.Reveal({}), 0);
                assert.equal(p.Id(p.Wrap({Data:ticket}).Data), 17);
                assert.equal(ledger.Round(19), 23);
                assert.equal(p.Callback()(ticket).__proto__,4);
                assert.equal(p.Id(p.Apply(t => { t["value-key"]="Q"; return t }, ticket)), 17);
                assert.equal(p.Apply(p.Callback(),ticket).__proto__,4);
                assert.equal(p.Sum()(ticket, 10).__proto__, 13);
                assert.equal(p.Id(p.Sum()(ticket, 10)), 17);
                """);
        }
        finally { dir.Delete(true); }
    }
}
