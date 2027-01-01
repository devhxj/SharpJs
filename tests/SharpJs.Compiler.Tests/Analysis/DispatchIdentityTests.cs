using Acornima.Ast;
using Microsoft.CodeAnalysis;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>直接核验生成的原型、工厂和调用点，并在 Node 中执行相同的分派场景。</summary>
public sealed class DispatchIdentityTests : TranslationTest
{
    [Fact]
    public async Task MethodIdentityIgnoresMetadataOrderAndPreservesClosedOverloads()
    {
        const string body = """
            using System;
            public static class Choice<T>
            {
                static int Pick(T n) => 1;
                static int Pick(int n) => 2;
                public static int Compare()
                {
                    var first = new Func<T, int>(Pick);
                    var second = new Func<int, int>(Pick);
                    return first.Equals(second) ? -1 : first(default!) * 10 + second(3);
                }
            }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                private static int Read(int x) => x + 2;
                public static int Run(int x)
                {
                    var read = new Func<int, int>(Read);
                    if (!read.Equals(new Func<int, int>(Read))) return -2;
                    return read(x) + Choice<int>.Compare();
                }
            }
            """;
        var moved = "public class Other { public int A() => 1; }";
        var first = Compile(body);
        var second = Compile(body.Replace("public static class Choice", moved + " public static class Choice"));
        Assert.True(first.Success, string.Join("\n", first.Diagnostics));
        Assert.True(second.Success, string.Join("\n", second.Diagnostics));
        var js = Assert.Single(first.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("[Example]Api::Read|", js);
        Assert.Equal(js, Assert.Single(second.Files, f => f.RelativePath == "probe.js").Content);
        var dir = Directory.CreateTempSubdirectory();
        try { await Execute(dir, second, """
                import { Run } from "./probe.js";
                import assert from "node:assert/strict";
                assert.equal(Run(3), 17);
                """); }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ClosedConstructorsAndStaticOverloadsUseTheOpenDefinition()
    {
        var result = Compile("""
            class Box<T>
            {
                public int V;
                public Box(T v) { V=1; }
                public Box(int v) { V=2; }
                public static int Pick(T v)=>1;
                public static int Pick(int v)=>2;
                public static int Sum(T v) => new Box<T>(v).V*1000 + new Box<T>(3).V*100 + Pick(v)*10 + Pick(3);
            }
            [SharpJs.Web.Chunk("probe.js")]public static class Api
            {
                public static int Run()=>Box<int>.Sum(2);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var box = Assert.Single(Parse(result, "probe.js").Body.OfType<ClassDeclaration>());
        Assert.Equal("Box", box.Id!.Name);
        var methods = box.Body.Body.OfType<MethodDefinition>().ToDictionary(m => Assert.IsType<Identifier>(m.Key).Name);
        var sum = methods["Sum"];
        foreach (var stem in new[] { "$new", "$ctor", "Pick" })
        {
            var slots = methods.Keys.Where(k => k == stem || k.StartsWith(stem + "$", StringComparison.Ordinal)).ToArray();
            Assert.Equal(2, slots.Length);
            foreach (var slot in slots)
            {
                Assert.Equal(stem != "$ctor", methods[slot].Static);
                if (stem == "$ctor") Assert.Single(MemberCalls(box, slot));
                else Assert.Single(MemberCalls(sum, slot));
            }
        }
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Run(), 1212);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task SameNamedTypeArgumentsKeepSeparateStaticStorageAndRuntimeIdentity()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            MetadataReference Widgets(string alias)
            {
                var library = Path.Combine(dir.FullName, alias + ".dll");
                EmitAssembly(library, "namespace Parts; public class Widget {}");
                return MetadataReference.CreateFromFile(library, new MetadataReferenceProperties(aliases: [alias]));
            }

            var path = Path.Combine(dir.FullName, "Business.dll");
            EmitAssembly(path, false, [Widgets("East"), Widgets("West")], """
                extern alias East;
                extern alias West;
                using Left = East::Parts.Widget;
                using Right = West::Parts.Widget;
                public class Box<T> { public static int Count; }
                [SharpJs.Web.Chunk("probe.js")] public static class Api
                {
                    private static int Put<T>(int n) => Box<T>.Count = n;
                    public static int Storage()
                    {
                        Put<Left[]>(1);
                        Put<Right[]>(2);
                        return Box<Left[]>.Count * 10 + Box<Right[]>.Count;
                    }
                    public static object Make() => new Left();
                    public static object Wrap() => new Box<Right>();
                    public static bool IsLeft(object x) => x is Left;
                    public static bool IsRight(object x) => x is Right;
                    public static bool IsLeftBox(object x) => x is Box<Left>;
                    public static bool IsRightBox(object x) => x is Box<Right>;
                    public static bool SameType() => typeof(Left) == typeof(Right);
                    public static string Text() => new Right().ToString()!;
                }
                """);
            using var set = AssemblySet.Open(path, [dir.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
            Assert.Contains("East", js);
            Assert.Contains("West", js);
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Storage(), 12);
                assert.equal(p.SameType(), false);
                assert.equal(p.IsLeft(p.Make()), true);
                assert.equal(p.IsRight(p.Make()), false);
                assert.equal(p.IsLeftBox(p.Wrap()), false);
                assert.equal(p.IsRightBox(p.Wrap()), true);
                assert.equal(p.Text(), "Parts.Widget");
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ConstrainedCallsUseBoxedInterfaceBridgesAndTheMostSpecificDefault()
    {
        var result = Compile("""
            interface IA { int Get()=>1; static virtual int Read()=>1; }
            interface IB:IA { int IA.Get()=>2; static int IA.Read()=>2; }
            interface IC:IB {}
            interface ID:IC { int IA.Get()=>4; static int IA.Read()=>4; }
            class Item:ID {}
            struct Value:ID {}
            class Root:IA { public static int Read()=>3; }
            class Hidden:Root { public new static int Read()=>5; }
            class Private:Root { private new static int Read()=>6; }
            class Rebound:Root,IA { public new static int Read()=>7; }
            class Unrelated:Item { public static int Read()=>8; }
            class Base { public static int Read()=>9; }
            class Inherited:Base,IA {}
            [SharpJs.Web.Chunk("probe.js")]public static class Api
            {
                static int Invoke<T>(T x) where T:IA => x.Get();
                static int Access<T>() where T:IA => T.Read();
                public static int Constrained()=>Invoke(new Value());
                public static int Instance()=>((IA)new Item()).Get();
                public static int Direct()=>Access<Item>();
                public static int[] Slots()=>[Access<Root>(), Access<Hidden>(), Access<Private>(),
                    Access<Rebound>(), Access<Unrelated>(), Access<Inherited>()];
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("Box(", js);
        var module = Parse(result, "probe.js");
        var contracts = Nodes(module).OfType<MethodDefinition>().Select(m => m.Key).OfType<Identifier>()
            .Where(i => i.Name.EndsWith("IA$Get", StringComparison.Ordinal)).Select(i => i.Name).Distinct();
        Assert.NotEmpty(MemberCalls(module, Assert.Single(contracts)));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Constrained(), 4);
                assert.equal(p.Instance(), 4);
                assert.equal(p.Direct(), 4);
                assert.deepEqual([...p.Slots()], [3,3,3,7,4,9]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task DefaultValuesUseTheVerifiedLayoutAndConstrainedCallsKeepReceiverSemantics()
    {
        var result = Compile("""
            using System;
            struct Measure { public int Data; public override string ToString()=>"val"+Data; }
            interface IPlain { int Get()=>9; }
            struct Plain:IPlain {}
            class Holder { public Measure Data; }
            [SharpJs.Web.Chunk("probe.js")] public static class Api
            {
                public static string Display()=>((Measure?)new Measure {Data=5}).ToString()!;
                private static int Get<T>(T v) where T:IPlain=>v.Get();
                public static int Constrained()=>Get(new Plain());
                public static int Snapshot() { Holder? h=new Holder(); h.Data.Data=2; var snap=h?.Data; h.Data.Data=99; return snap.Value.Data; }
                public static long Ticks()=>default(TimeSpan).Ticks;
                public static long First()=>(new TimeSpan[1])[0].Ticks;
                private static bool Eq<T>(T a,T b)where T:IEquatable<T> => a.Equals(b);
                public static bool StringReceiver(){try {return !Eq<string>(null!,null!);}catch(NullReferenceException){return true;}}
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        Assert.Contains("ValueToString(", js);
        Assert.Contains("EnsureNotNull(a)", js);
        Assert.Contains(Nodes(Functions(Parse(result, "probe.js"))["First"]).OfType<ArrowFunctionExpression>(),
            arrow => arrow.Body is NewExpression { Callee: Identifier { Name: "TimeSpan" } });
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Display(), "val5");
                assert.equal(p.Constrained(), 9);
                assert.equal(p.Ticks(), 0n);
                assert.equal(p.First(), 0n);
                assert.equal(p.Snapshot(), 2);
                assert.equal(p.StringReceiver(), true);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task OverridesAndHidingKeepTheirDeclarationSlots()
    {
        var result = Compile("""
            using System;
            class Parent { public virtual int Value()=>1; public int Read()=>3; private int x=10; public int Head()=>x; }
            class Child : Parent { public new string Value()=>"two"; public new int Read()=>7; private int x=20; public int Tail()=>x; }
            class Hidden { public new string ToString()=>"hidden"; }
            class Animal { public int Age; public Animal(int age){Age=age;} }
            class Dog(int n) : Animal(n) {}
            class A { public virtual Animal Create()=>new Animal(1); }
            class B : A { public override Dog Create()=>new Dog(2); }
            class C : B { public override Dog Create()=>new Dog(3); }
            class X : A { public new virtual Animal Create()=>new Animal(10); }
            class Y : X { public override Dog Create()=>new Dog(20); }
            class Z : Y { public override Dog Create()=>new Dog(30); }
            class Box<T> { public int Pick(T value)=>1; public int Pick(int value)=>2; public int Test(T x)=>Pick(x)*10+Pick(2); }
            [SharpJs.Web.Chunk("probe.js")]public static class Api
            {
                public static int HiddenBase()=>((Parent)new Child()).Value();
                public static string ChildValue()=>new Child().Value();
                public static string Text()=>((object)new Hidden()).ToString()!;
                public static string Explicit()=>new Hidden().ToString();
                public static int Fields(){ var item = new Child(); return item.Head()*100+item.Tail(); }
                public static int Conditional(){ Parent? p = new Child(); return p?.Read()??0; }
                public static int DerivedRead()=>new Child().Read();
                public static int Covariant()=>((A)new C()).Create().Age;
                public static int NewSlot(){ Z o=new(); return ((A)o).Create().Age * 100 + ((X)o).Create().Age; }
                public static int Generic()=>new Box<int>().Test(2);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var types = Parse(result, "probe.js").Body.OfType<ClassDeclaration>().ToDictionary(c => c.Id!.Name);
        IEnumerable<string> Slots(string type, string stem) => types[type].Body.Body.OfType<MethodDefinition>()
            .Select(m => Assert.IsType<Identifier>(m.Key).Name)
            .Where(n => n == stem || n.StartsWith(stem + "$", StringComparison.Ordinal));
        Assert.Equal("Value", Assert.Single(Slots("Parent", "Value")));
        Assert.StartsWith("Value$", Assert.Single(Slots("Child", "Value")));
        Assert.Equal(2, Slots("Box", "Pick").Distinct().Count());
        Assert.Equal("Create", Assert.Single(Slots("C", "Create")));
        var hidden = Assert.Single(Slots("Z", "Create"));
        Assert.StartsWith("Create$", hidden);
        Assert.NotEmpty(MemberCalls(Functions(Parse(result, "probe.js"))["NewSlot"], hidden));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.ChildValue(), "two");
                assert.equal(p.Conditional(), 3);
                assert.equal(p.Covariant(), 3);
                assert.equal(p.DerivedRead(), 7);
                assert.equal(p.Explicit(), "hidden");
                assert.equal(p.Fields(), 1020);
                assert.equal(p.Generic(), 12);
                assert.equal(p.HiddenBase(), 1);
                assert.equal(p.NewSlot(), 130);
                assert.equal(p.Text(), "Hidden");
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task InstanceFieldsLeaveJavaScriptPrototypeIntact()
    {
        var result = Compile("""
            class Entry { public int constructor; public int toString; public int __proto__; }
            [SharpJs.Web.Chunk("probe.js")] public static class Api
            {
                public static int Run(){var item = new Entry{constructor=1,toString=2,__proto__=3}; return item.constructor*100+item.toString*10+item.__proto__;}
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var type = Assert.Single(Parse(result, "probe.js").Body.OfType<ClassDeclaration>());
        var fields = type.Body.Body.OfType<PropertyDefinition>().ToArray();
        Assert.Equal("constructor", Assert.IsType<StringLiteral>(Assert.Single(fields, f => f.Computed).Key).Value);
        Assert.Equal(["__proto__", "toString"], fields.Where(f => !f.Computed).Select(f => Assert.IsType<Identifier>(f.Key).Name).Order());
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.equal(p.Run(), 123);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task IdenticallySpelledExternalOverloadsRespectParameterScopes()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            MetadataReference Widgets(string alias)
            {
                var library = Path.Combine(dir.FullName, alias + ".dll");
                EmitAssembly(library, "namespace Parts; public class Widget {}");
                return MetadataReference.CreateFromFile(library, new MetadataReferenceProperties(aliases: [alias]));
            }
            var east = Widgets("East");
            var west = Widgets("West");
            const string aliases = """
                extern alias East;
                extern alias West;
                using Left = East::Parts.Widget;
                using Right = West::Parts.Widget;

                """;
            var provider = Path.Combine(dir.FullName, "Provider.dll");
            EmitAssembly(provider, false, [east, west], aliases + """
                public interface IPicks
                {
                    int Pick(Left value);
                    int Pick(Right value);
                }
                public class Picks : IPicks
                {
                    public int Pick(Left value) => 1;
                    public int Pick(Right value) => 2;
                    public static int Read(ref Right value) => 3;
                    public static int Read(ref Left value) => 4;
                }
                public class Explicit : IPicks
                {
                    int IPicks.Pick(Right value) => 5;
                    int IPicks.Pick(Left value) => 6;
                }
                """);
            var path = Path.Combine(dir.FullName, "Consumer.dll");
            EmitAssembly(path, false, [east, west, MetadataReference.CreateFromFile(provider)], aliases + """
                [SharpJs.Web.Chunk("probe.js")] public static class Api
                {
                    private static int Through(IPicks p) => p.Pick(new Left()) * 10 + p.Pick(new Right());
                    public static int Implicit() => Through(new Picks());
                    public static int ExplicitMap() => Through(new Explicit());
                    public static int Direct() => new Picks().Pick(new Right()) * 10 + new Picks().Pick(new Left());
                    public static int Addresses()
                    {
                        var a = new Left();
                        var b = new Right();
                        return Picks.Read(ref a) * 10 + Picks.Read(ref b);
                    }
                }
                """);
            using var set = AssemblySet.Open(path, [dir.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                assert.deepEqual([p.Direct(), p.Addresses(), p.Implicit(), p.ExplicitMap()], [21, 43, 12, 65]);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task ClosedVirtualAndInterfaceSlotsRetainBothOpenOverloads()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var result = CompileCase(dir, "ClosedOverloadSlots", maps: true, "audit/highlevel");
            // 同一个闭合签名的两个定义都应进入可达集合，不能仅靠发射不同的 JS 名称消除冲突。
            foreach (var owner in new[] { "Last", "Final", "Leaf" })
            {
                var methods = result.Reachability.Methods.Where(m =>
                    m.DisplayName.StartsWith(owner + "`", StringComparison.Ordinal) &&
                    (m.DisplayName.Contains(" Pick(", StringComparison.Ordinal) ||
                     m.DisplayName.Contains(" Choose(", StringComparison.Ordinal))).ToList();
                Assert.Single(methods.Select(m => m.DisplayName).Distinct());
                Assert.Equal(2, methods.Select(m => m.Handle).Distinct().Count());
            }
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Run } from "./probe.js";
                let expected = 1212;
                for (const [scale, selected] of [[31,43], [37,43], [41,56], [43,43], [47,78], [53,9]])
                    expected = (Math.imul(expected, scale) + selected) | 0;
                assert.equal(Run(7), expected);
                """);
        }
        finally { dir.Delete(true); }
    }
}
