using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>托管身份与宿主属性完全独立。在两种优化配置下核对生成代码、类型判断和实际写入行为。</summary>
public sealed class ManagedIdentityTests : TranslationTest
{
    [Fact]
    public async Task RegisteredIdentitySurvivesBaseConstructionAndDoesNotFollowThePrototype()
    {
        var result = Compile("""
            namespace SharpJs.BCL.Contracts { public interface IPrivateSlot { } }
            public class Parent { public virtual int Read() => 1; }
            public sealed class Child : Parent, SharpJs.BCL.Contracts.IPrivateSlot { public override int Read() => 2; }
            [SharpJs.Web.Chunk("model.js")]
            public static class Api
            {
                public static object Create(bool derived) => derived ? new Child() : new Parent();
                public static int Classify(object value) =>
                    value is Parent parent ? parent.Read() * 10 + (value is Child ? 1 : 0) : -1;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        // 同名业务接口不能把 Child 当作自举载体，私有名只在真实的槽类中声明。
        var slot = Assert.Single(result.Files, file => file.RelativePath.EndsWith(".js", StringComparison.Ordinal)
            && file.Content.Contains("#data in owner", StringComparison.Ordinal));
        Assert.Contains("this.#data = data", slot.Content);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Create, Classify } from "./model.js";
                const parent = Object.freeze(Create(false));
                const child = Object.freeze(Create(true));
                assert.deepEqual(Reflect.ownKeys(child), []);
                assert.equal(Classify(parent), 10);
                assert.equal(Classify(child), 21);
                for (const value of [undefined, null, 1, 1n, true, "Child", Symbol(), () => 1])
                  assert.equal(Classify(value), -1);
                assert.equal(Classify(Object.create(child)), -1);
                assert.equal(Classify(Object.create(Object.getPrototypeOf(child))), -1);
                const proxy = new Proxy(child, {
                  get() { assert.fail("property read"); },
                  getPrototypeOf() { assert.fail("prototype read"); },
                  has() { assert.fail("property probe"); }
                });
                assert.equal(Classify(proxy), -1);
                assert.equal(Classify(child), 21);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ArrayInputsUseIntrinsicStorageAndRetainTheMostSpecificLayout()
    {
        var result = Compile("""
            using S = SharpJs.Web;
            public class Parent { }
            public sealed class Child : Parent { }
            [S.Chunk("probe.js")]
            public static class Api
            {
                public static int[] Ints(int[] values) => values;
                public static bool IsIntArray(object values) => values is int[];
                public static uint[] Words(uint[] values) => values;
                public static bool IsWords(object values) => values is uint[];
                public static string[] Strings(string[] values) => values;
                public static object[] Objects(object[] values) => values;
                public static bool IsStrings(object values) => values is string[];
                public static Child[] Children() => new Child[2];
                public static Child[] Slice(Child[] values) => values[1..];
                public static bool IsChildren(object values) => values is Child[];
                public static Parent[] Parents(Parent[] values) => values;
                public static int[][] Jagged(int[][] values) => values;
                public static bool IsJagged(object values) => values is int[][];
                public static bool IsCovariant(object[] values)
                {
                    try { values[0] = new object(); return false; }
                    catch (System.ArrayTypeMismatchException) { return true; }
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("AdoptArray($item, \"System.Int32[]\"", js);
        var arrays = Functions(Parse(result, "bcl/ArrayModule.js"));
        Assert.Single(Calls(arrays["CreateArray"], "RegisterNew"));
        Assert.Empty(Calls(arrays["AdoptArray"], "RegisterNew"));
        Assert.Contains("Jagged(values: Array<Int32Array>): Array<Int32Array>", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                import { runInNewContext } from "node:vm";
                const ints = runInNewContext("Int32Array.of(1, -2)");
                const poison = { get() { throw new Error("read tag"); } };
                Object.defineProperty(ints, Symbol.toStringTag, poison);
                Object.defineProperty(ints, "constructor", poison);
                const own = Reflect.ownKeys(ints);
                assert.equal(p.IsIntArray(ints), false);
                assert.equal(p.Ints(ints), ints);
                assert.equal(p.IsIntArray(ints), true);
                assert.deepEqual(Reflect.ownKeys(ints), own);
                assert.throws(() => p.Words(ints));
                const bad = Uint32Array.of(0xffffffff);
                Object.defineProperty(bad, Symbol.toStringTag, { value: "Int32Array" });
                for (const invalid of [bad, [], {length: 1}, new DataView(new ArrayBuffer(8)), runInNewContext("new DataView(new ArrayBuffer(4))")]) {
                  assert.throws(() => p.Ints(invalid));
                  assert.equal(p.IsIntArray(invalid), false);
                }
                assert.equal(p.Words(bad), bad);
                assert.equal(p.IsWords(bad), true);
                const frozen = Object.freeze(["a"]);
                assert.equal(p.Strings(frozen), frozen);
                assert.equal(p.Objects(frozen), frozen);
                assert.throws(() => p.Ints(frozen));
                assert.equal(p.IsStrings(frozen), true);
                assert.equal(p.IsCovariant(frozen), true);
                const children = p.Children();
                assert.deepEqual(Reflect.ownKeys(children), ["0", "1", "length"]);
                assert.equal(p.IsChildren(new Proxy(children, {
                  get() { assert.fail("array identity read"); },
                  has() { assert.fail("array identity probe"); }
                })), false);
                const slice = p.Slice(Object.freeze(children));
                assert.equal(p.IsChildren(slice), true);
                assert.equal(p.Parents(slice), slice);
                assert.equal(p.IsCovariant(slice), true);
                assert.equal(p.Parents(children), children);
                const outer = Object.freeze([Int32Array.of(1), null]);
                assert.equal(p.Jagged(outer), outer);
                assert.equal(p.IsJagged(outer), true);
                assert.equal(p.IsIntArray(outer[0]), true);
                const invalidOuter = [bad];
                assert.throws(() => p.Jagged(invalidOuter));
                assert.equal(p.IsJagged(invalidOuter), false);
                assert.equal(p.Jagged(null), null);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task MonitorsKeepReferenceIdentityWithoutRootingKeys()
    {
        var result = Compile("""
            using System;
            using System.Threading;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static void Enter(object key) => Monitor.Enter(key);
                public static void Exit(object key) => Monitor.Exit(key);
                public static bool Released(object key)
                {
                    try { Monitor.Exit(key); }
                    catch (SynchronizationLockException) { return true; }
                    return false;
                }

                public static bool Boxes()
                {
                    object first = 3, second = 3;
                    lock (first) { if (!Released(second)) return false; }
                    return Released(first);
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var monitor = Assert.Single(result.Files, f => f.RelativePath == "bcl/MonitorModule.js").Content;
        Assert.Contains("new WeakMap", monitor);
        Assert.Contains("new Map", monitor);
        Assert.Contains(".delete(key)", monitor);
        Assert.Contains("MonitorAcquire", js);
        Assert.Contains("System.Threading.SynchronizationLockException", monitor);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                for (const key of [Object.freeze({}), () => {}, "string", 2]) {
                    p.Enter(key);
                    p.Enter(key);
                    p.Exit(key);
                    p.Exit(key);
                    assert.equal(p.Released(key), true);
                }
                assert.equal(p.Boxes(), true);
                assert.throws(() => p.Enter(null));
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task FrameworkProjectionsUseClosedInterfacesAndExactVectorShapes()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static bool Exceptions() => (object)new InvalidOperationException[1] is Exception[];
                public static bool Wrong() => (object)new Exception[1] is InvalidOperationException[];
                public static bool Primitive() => (object)42 is ValueType;
                public static bool Generic() => (object)42 is IComparable<int>;
                public static bool Narrow() => (object)42 is IComparable<long>;
                public static bool Chars() => (object)"hi" is IEnumerable<char>;
                public static bool Strings() => (object)new string[2] is IReadOnlyList<object>;
                public static bool BoxStore()
                {
                    object[] items = new IComparable<int>[1];
                    items[0] = 42;
                    try { items[0] = 42L; }
                    catch (ArrayTypeMismatchException) { return (int)items[0] == 42; }
                    return false;
                }
                public static bool Nested() => (object)new int[2][] is Array[];
                public static bool Lists() => (object)new int[2][] is IReadOnlyList<int>[];
                public static bool Identity() => (object)new int[2][] is IReadOnlyList<object>[];
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("\"System.Int32\"", js);
        Assert.Contains("\"System.Exception[]\"", js);
        Assert.Contains("\"System.Array[]\"", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Exceptions(), true);
                assert.equal(p.Wrong(), false);
                assert.equal(p.Primitive(), true);
                assert.equal(p.Generic(), true);
                assert.equal(p.Narrow(), false);
                assert.equal(p.Chars(), true);
                assert.equal(p.Strings(), true);
                assert.equal(p.BoxStore(), true);
                assert.equal(p.Nested(), true);
                assert.equal(p.Lists(), true);
                assert.equal(p.Identity(), false);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task TaskCompletionStoresManagedObjectsWithoutHostProjection()
    {
        var result = Compile("""
            using System;
            using System.Threading.Tasks;
            enum Color : uint { Top = 0x80000000 }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                private static async Task<object> Echo(object value) { await Task.Yield(); return value; }
                public static async Task<bool> Check()
                {
                    object letter = 'A', high = uint.MaxValue, color = Color.Top;
                    object a = await Task.FromResult(letter);
                    object b = await Echo(high);
                    object c = await Echo(color);
                    return ReferenceEquals(letter, a) && (char)a == 'A' &&
                        ReferenceEquals(high, b) && (uint)b == uint.MaxValue &&
                        ReferenceEquals(color, c) && (Color)c == Color.Top;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var tasks = Assert.Single(result.Files, f => f.RelativePath == "bcl/TaskModule.js").Content;
        Assert.Contains(".Result = value;", tasks);
        Assert.DoesNotContain(".Result = HostValue(", tasks);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(await p.Check(), true);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task IdentityAndMulticastCopiesIgnorePropertiesOnObjectsFunctionsAndTasks()
    {
        var result = Compile("""
            using System;
            using System.Threading.Tasks;
            public class Model { public int X; public override string ToString() => "model"; }
            public struct Counter { public int X; }
            public delegate int Update(ref Counter value);
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api {
                public static object Make() => new Model { X = 7 };
                public static bool Check(object value) => value is Model;
                public static string Name(object value) => value.ToString()!;
                public static int Read(object value) => ((Counter)value).X;
                public static object Box() => new Counter { X = 7 };
                public static Func<int> Function() => Number;
                static int Number() => 42;
                public static bool Matches(Func<int> action) => action == Number;
                public static Task<int> Work() => Task.FromResult(42);
                public static async Task<int> ReadTask(Task<int> task) => await task;
                static int Start(Counter x) => ++x.X;
                static int End(Counter x) => x.X;
                static int Increment(ref Counter x) => ++x.X;
                static int Value(ref Counter x) => x.X;
                public static int Multicast() {
                    Func<Counter, int> a = Start;
                    a += End;
                    var counter = new Counter { X = 7 };
                    return a(counter) * 10 + counter.X;
                }
                public static int Shared() {
                    Update action = Increment;
                    action += Value;
                    var counter = new Counter { X = 7 };
                    return action(ref counter) * 10 + counter.X;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("RegisterType(this", js);
        Assert.Contains("static $copy(", js);
        Assert.DoesNotContain("$clone", js);
        Assert.DoesNotContain("$type =", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const names = ["$type", "$types", "$clone", "$isRef", "$isYield", "$status", "$result", "$settled", "$hashCode", "$objectEquals", "$objectString", "ToString__", "$conversions", "key", "target"];
                function attach(value) {
                  for (const key of names)
                    Object.defineProperty(value, key, { get() { assert.fail(key); }, set() { assert.fail(key); } });
                  return Object.freeze(value);
                }
                const model = p.Make();
                assert.deepEqual(Object.keys(model), ["X"]);
                assert.equal(p.Check(attach(model)), true);
                assert.equal(p.Name(model), "model");
                assert.equal(p.Name(attach({})), "System.Object");
                assert.equal(p.Check({ $type: "Model", $types: ["Model"] }), false);
                assert.equal(p.Read(attach(p.Box())), 7);
                const action = p.Function();
                assert.deepEqual(Object.keys(action), []);
                assert.equal(p.Matches(attach(action)), true);
                assert.equal(action(), 42);
                assert.equal(await p.ReadTask(attach(p.Work())), 42);
                assert.equal(await p.ReadTask(attach(Promise.resolve(17))), 17);
                assert.equal(p.Multicast(), 77);
                assert.equal(p.Shared(), 88);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ArrayLayoutsSurviveAliasesSlicesAndBusinessKeys()
    {
        var result = Compile("""
            using System;
            using SharpJs.Web;
            [Shape]
            public sealed class Info {
                [Wire("$isRefArray")] public bool Enabled {get; set;}
                [Wire("$elemType")] public string Entry {get; set;} = null!;
                [Wire("$type")] public string Tag {get; set;} = null!;
            }
            [Chunk("probe.js")]
            public static class Api {
                public static object[] Names() => new string[] { "a","b","c" };
                public static object[] Slice(object[] a) => a[1..];
                public static bool IsNames(object a) => a is string[];
                public static bool IsNumber(object a) => a is int;
                public static bool Change(object[] a) {
                    var alias = a;
                    try { alias[0] = new object(); return false; }
                    catch (ArrayTypeMismatchException) { return true; }
                }
                public static int[] Numbers() => new int[]{1,2};
                public static int Count(int[,] a) => a.GetLength(1);
                public static int[,] Matrix() => new int[2,4];
                public static object Custom() => new Info { Enabled=true, Entry="User", Tag = "System.Int32" };
                public static bool Copy(object[] from) {
                    var to = new object[from.Length];
                    System.Array.Copy(from, to, from.Length);
                    return to[0] is string;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var runtime = Assert.Single(result.Files, f => f.RelativePath == "bcl/MetadataModule.js").Content;
        Assert.Contains("new WeakMap", runtime);
        Assert.Contains("$isRefArray", js);
        foreach (var file in result.Files.Where(f => f.RelativePath.StartsWith("bcl/")))
        {
            Assert.DoesNotContain("$isRefArray", file.Content);
            Assert.DoesNotContain("$elemType", file.Content);
        }
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                const a = p.Names();
                assert.deepEqual(Object.keys(a), ["0", "1", "2"]);
                assert.deepEqual(p.Custom(), { $isRefArray: true, $elemType: "User", $type: "System.Int32" });
                assert.equal(p.IsNumber(p.Custom()), false);
                const poison = key => ({ get() { throw new Error("read " + key); }, set() { throw new Error("write " + key); } });
                const keys = ["$elemType", "$elemHost", "$type", "$types", "$elementBox", "$elemIsStruct", "$isRefArray", "$nullableElement", "$dimensions", "$inlineArray"];
                const fake = [];
                for (const key of keys) {
                  Object.defineProperty(a, key, poison(key));
                  Object.defineProperty(fake, key, poison(key));
                }
                assert.equal(p.IsNames(a), true);
                assert.equal(p.IsNames(fake), false);
                assert.equal(p.Change(a), true);
                assert.equal(p.Copy(a), true);
                const b = p.Slice(a);
                assert.deepEqual(b, ["b", "c"]);
                assert.equal(p.IsNames(b), true);
                b.$isRefArray = false;
                b.$elemType = "System.Object";
                b.$type = "System.Object[]";
                assert.equal(p.Change(b), true);
                assert.equal(p.IsNames(b), true);
                assert.equal(b[0], "b");
                assert.deepEqual(Object.keys(p.Numbers()), ["0", "1"]);
                const matrix = p.Matrix();
                matrix.$dimensions = [1, 1];
                assert.equal(p.Count(matrix), 4);
                """);
        }
        finally { dir.Delete(true); }
    }
}
