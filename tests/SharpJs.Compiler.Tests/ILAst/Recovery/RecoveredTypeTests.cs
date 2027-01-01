using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>验证恢复的表达式、动态站点与类型化引用使用同一个闭合签名。</summary>
public sealed class RecoveredTypeTests : TranslationTest
{
    [Fact]
    public async Task RecoveredLambdasPreserveCapturedStorageAndCallsAcrossSuspension()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            using System.Linq.Expressions;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                static uint Add(uint x) => x + 2;
                public static async Task<long> Read(uint v)
                {
                    await Task.Yield();
                    Expression<Func<uint,long>> tree = x => Add(x);
                    return tree.Compile()(v);
                }
                public static IEnumerable<int> Stream(int v)
                {
                    Expression<Func<int,int>> tree = x => x + v;
                    yield return tree.Compile()(v);
                    v++;
                    yield return tree.Compile()(v);
                }
                public static async IAsyncEnumerable<int> Watch(int n)
                {
                    await Task.Yield();
                    Expression<Func<int,int>> tree = x => new[] { x, x + 1 }[1];
                    yield return tree.Compile(true)(n);
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("export async function Read(", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Read, Stream, Watch } from "./probe.js";
                assert.equal(await Read(0x80000000), 2147483650n);
                assert.equal(await Read(0xffffffff), 1n);
                const values = Stream(4);
                assert.deepEqual([...values], [8, 10]);
                assert.deepEqual([...values], [8, 10]);
                assert.deepEqual(await Array.fromAsync(Watch(8)), [9]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void RecoveredIteratorReportsOnlyTheOriginalProhibitionInsideTheTree()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            using System.Linq.Expressions;
            using System.Threading.Tasks;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static IEnumerable<int> Run()
                {
                    Expression<Func<Task<int>,int>> tree = x => x.Result;
                    yield return tree.Compile()(Task.FromResult(11));
                }
            }
            """);
        Assert.False(result.Success);
        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal("SJS0009", diagnostic.Id);
        Assert.Contains("get_Result", diagnostic.Message);
        Assert.Empty(result.Files);
    }

    [Fact]
    public async Task TreeConstantsRunOnceAtConstructionAndCompiledDelegatesKeepTheirIdentity()
    {
        var result = Compile("""
            using System;
            using System.Linq.Expressions;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                static int count;
                static int Next() => ++count;
                static int Fail() => throw new InvalidOperationException();
                public static int Build()
                {
                    count = 0;
                    var e = Expression.Lambda<Func<int>>(Expression.Constant(Next(), typeof(int)));
                    int created = count;
                    var f = e.Compile();
                    var g = e.Compile(true);
                    if (f == g || f.GetInvocationList().Length != 1) return -1;
                    return created * 1000 + f() * 100 + f() * 10 + g();
                }
                public static int CreateOnly()
                {
                    try
                    {
                        var e = Expression.Lambda<Func<int>>(Expression.Constant(Fail(), typeof(int)));
                        var f = e.Compile();
                        return 0;
                    }
                    catch (InvalidOperationException) { return 1; }
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Build, CreateOnly } from "./probe.js";
                assert.equal(Build(), 1111);
                assert.equal(CreateOnly(), 1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ExpressionTreeCallsUseClosedMethodsAndTheInvokeBoundary()
    {
        var result = Compile("""
            using System;
            using System.Linq.Expressions;
            [SharpJs.Web.Chunk("actions.js")]
            public static class Actions
            {
                public static int Find(int x) => x + 11;
                public static string Find(string x) => x + "!";
            }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                private sealed class Cell<T>(T value)
                {
                    public U Convert<U>(U fallback) => value is U v ? v : fallback;
                }
                private static int Calculate<T>(T value)
                {
                    Expression<Func<T,int>> tree = x => Actions.Find(new Cell<T>(x).Convert<int>(-4));
                    return tree.Compile()(value);
                }
                public static int Read(int v) => Calculate(v);
                public static int Other() => Calculate("hi");
                public static bool Compare(uint v)
                {
                    Expression<Func<uint,bool>> tree = x => x + 1u > 8u;
                    return tree.Compile()(v);
                }
                public static bool Signed(int v)
                {
                    Expression<Func<int,bool>> tree = x => x + 1 > 8;
                    return tree.Compile()(v);
                }
                static uint Echo(uint v) => v;
                public static long Widen(uint v)
                {
                    Expression<Func<uint,long>> tree = x => (long)Echo(x);
                    return tree.Compile()(v);
                }
                public static char Next(char ch)
                {
                    Expression<Func<char,char>> tree = x => (char)(x + 1);
                    return tree.Compile()(ch);
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.DoesNotContain("import { Find }", Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Read(4), 15);
                assert.equal(p.Other(), 7);
                assert.equal(p.Compare(0x80000000), true);
                assert.equal(p.Compare(0xffffffff), false);
                assert.equal(p.Signed(-2), false);
                assert.equal(p.Widen(0xffffffff), 4294967295n);
                assert.equal(p.Next("A"), "B");
                assert.equal(p.Next("\uffff"), "\u0000");
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ExpressionInvocationsOwnTemporariesAndEvaluateTheInterpreterPreferenceOnce()
    {
        var result = Compile("""
            using System;
            using System.Linq.Expressions;
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                private static int calls;
                private static bool Prefer(bool fail)
                {
                    calls++;
                    if (fail) throw new ArgumentException();
                    return true;
                }
                public static int Run(int x)
                {
                    calls = 0;
                    Func<int,int> recurse = null!;
                    Expression<Func<int,int>> e = n => new[] { n, n > 0 ? recurse(n - 1) : 0 }[0];
                    recurse = e.Compile(Prefer(x < 0));
                    return calls * 100 + recurse(x);
                }
                public static int Calls() => calls;
                public static long Widen(uint? x)
                {
                    Expression<Func<uint?, long?>> e = n => (long?)n;
                    return e.Compile()(x) ?? -1;
                }
                public static byte Narrow(int? x)
                {
                    Expression<Func<int?, byte>> e = n => checked((byte)n);
                    return e.Compile(false)(x);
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
                assert.equal(p.Run(4), 104);
                assert.throws(() => p.Run(-1), { name: "System.ArgumentException" });
                assert.equal(p.Calls(), 1);
                assert.equal(p.Widen(null), -1n);
                assert.equal(p.Widen(0), 0n);
                assert.equal(p.Widen(4294967295), 4294967295n);
                assert.equal(p.Narrow(0), 0);
                assert.equal(p.Narrow(255), 255);
                assert.throws(() => p.Narrow(null), { name: "System.InvalidOperationException" });
                assert.throws(() => p.Narrow(256), { name: "System.OverflowException" });
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ExpressionTreeBoxesAndUnsignedArithmeticUseClosedOperandTypes()
    {
        var result = Compile("""
            using System;
            using System.Linq.Expressions;
            public enum Color { Blue = 1 }
            public class Item { public uint Field = uint.MaxValue; public ulong Wide = ulong.MaxValue; }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static long FromMember() { Expression<Func<Item,long>> e = x => (long)x.Field; return e.Compile()(new Item()); }
                public static long FromNode() { Expression<Func<Item,long>> e = x => (long)(x.Field / 2); return e.Compile()(new Item()); }
                public static ulong Wide() { Expression<Func<Item,ulong>> e = x => x.Wide / 2; return e.Compile()(new Item()); }
                public static int? Nullable(int? value) { Expression<Func<int?,object?>> e = v => (object?)v; return (int?)e.Compile()(value); }
                public static int Unsigned(int x) { Expression<Func<int,int>> e = v => (int)(((uint)v + 1) >> 1); return e.Compile()(x); }
                public static bool IsAbsent(int? value) { Expression<Func<int?,object?>> e = v => (object?)v; return e.Compile()(value) == null; }
                public static int Signed(int x) { Expression<Func<int,int>> e = v => (v << 1) >> 2; return e.Compile()(x); }
                public static string? EnumName(bool value) { Expression<Func<Color?,object?>> e = v => (object?)v; return e.Compile()(value ? Color.Blue : null)?.ToString(); }
                public static bool Twice() { Expression<Func<object, int?>> e = o => (int?)o; return e.Compile()(null) == null && e.Compile()(7) == 7; }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("NullableBox(\"System.Int32\"", js);
        Assert.Contains("BoxEnum(", js);
        Assert.Contains("DivideUInt64(", js);
        Assert.Contains(">>> 1", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.FromMember(), 4294967295n);
                assert.equal(p.FromNode(), 2147483647n);
                assert.equal(p.Wide(), 9223372036854775807n);
                assert.equal(p.Unsigned(-2), 2147483647);
                assert.equal(p.Signed(-4), -2);
                assert.equal(p.Twice(), true);
                assert.equal(p.Nullable(null), null);
                assert.equal(p.Nullable(42), 42);
                assert.equal(p.IsAbsent(null), true);
                assert.equal(p.IsAbsent(0), false);
                assert.equal(p.EnumName(false), null);
                assert.equal(p.EnumName(true), "Blue");
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ExpressionFieldsAndIndirectEnumCallsReuseVerifiedLayouts()
    {
        var result = Compile("""
            using System;
            using System.Linq.Expressions;
            public class Base { public int n = 2; }
            public class Derived : Base { public new int n = 4; }
            public enum Rank : long { A=1, B=2 }
            [SharpJs.Web.Chunk("probe.js")] public static class Api
            {
                public static int Read() {
                    Expression<Func<Derived,int>> e=x=>x.n+((Base)x).n;
                    return e.Compile()(new Derived());
                }
                private static Rank GetRank(int n) => (Rank)n;
                public static unsafe int Order(int n) {
                    delegate* managed<int, Rank> f = &GetRank;
                    return f(n)>Rank.A ? (int)f(n) : 0;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Matches(@"\.n\$[0-9a-f]+\s*\+", js);
        var order = Functions(Parse(result, "probe.js"))["Order"];
        Assert.Equal(2, Calls(order, "GetRank").Count());
        Assert.DoesNotContain("ResolveFunctionPointer", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Read(), 6);
                assert.equal(p.Order(1), 0);
                assert.equal(p.Order(2), 2);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ClosedTypeParametersReachDynamicTypedReferencesAndLiftedConversions()
    {
        var result = Compile("""
            using System;
            using System.Linq.Expressions;
            [SharpJs.Web.Chunk("probe.js")] public static class Api
            {
                static T ConvertValue<T>(dynamic value) => (T)value;
                public static int Converted()=>ConvertValue<int>(42);
                public static bool Lift() { Expression<Func<object?, int?>> e = o => (int?)o; return e.Compile()(null)==null; }
                public static int Payload() { Expression<Func<object?, int?>> e = o => (int?)o; return e.Compile()(42)!.Value; }
                static bool Witness<T>(T value) { TypedReference r = __makeref(value); return __reftype(r)==typeof(T); }
                public static bool Check()=>Witness(7);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("DynamicConvert(value, \"System.Int32\"", js);
        Assert.Contains("NullableUnbox(o, \"System.Int32\")", js);
        Assert.Contains("MakeRefAny(", js);
        Assert.DoesNotContain("\"T\"", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Converted(), 42);
                assert.equal(p.Check(), true);
                assert.equal(p.Lift(), true);
                assert.equal(p.Payload(), 42);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task DynamicConstructionAndArithmeticRespectRuntimeTypes()
    {
        var result = Compile("""
            using System;
            interface IBox { int Get(); }
            class Item<T> : IBox {
                public int Value;
                public Item(int n){Value=n;}
                public int Get()=>Value+1;
                public static int Inc(int n)=>n+2;
            }
            [SharpJs.Web.Chunk("probe.js")] public static class Api
            {
                private static int Read<T>(dynamic n){ IBox item=new Item<T>(n); return item.Get(); }
                public static int Get()=>Read<int>(41);
                public static int Text()=>Read<string>(10);
                public static int Static(){ dynamic n=40; return Item<int>.Inc(n); }
                public static long Wide() {dynamic n=1L; return n+2;}
                public static bool Equal() {dynamic n=1L; return n==1;}
                public static long Wrapped() { dynamic n=long.MaxValue; return n+1; }
                public static int Low() { dynamic n=long.MaxValue; return (int)n; }
                public static double Mixed() { dynamic n=3L; dynamic f=2.0; return n/f; }
                public static long Shift() { dynamic n=1L; return n<<65; }
                public static bool Overflow() { try { dynamic n=long.MaxValue; return checked(n+1)==0; } catch (OverflowException) {return true;} }
                public static string Missing() {try { dynamic n=new Item<int>(0); return n.toString(); }catch(Microsoft.CSharp.RuntimeBinder.RuntimeBinderException){ return "missing"; }}
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("DynamicRegisterType(\"Item<System.Int32>\"", js);
        Assert.Contains("import \"./Item.js\";", js);
        var companion = Assert.Single(result.Files, f => f.RelativePath == "Item.js").Content;
        Assert.Contains("DynamicRegisterType(\"Item<System.String>\"", companion);
        Assert.DoesNotContain("DynamicRegisterType(\"Item<System.Int32>\"", companion);
        Assert.Contains("DynamicInvokeConstructor(\"Item<System.String>\", [n]", js);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Get(), 42);
                assert.equal(p.Text(), 11);
                assert.equal(p.Static(), 42);
                assert.equal(p.Missing(), "missing");
                assert.equal(p.Wide(), 3n);
                assert.equal(p.Equal(), true);
                assert.equal(p.Low(), -1);
                assert.equal(p.Mixed(), 1.5);
                assert.equal(p.Shift(), 2n);
                assert.equal(p.Overflow(), true);
                assert.equal(p.Wrapped(), -(1n << 63n));
                """);
        }
        finally { dir.Delete(true); }
    }
}
