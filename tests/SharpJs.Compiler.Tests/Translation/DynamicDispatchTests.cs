using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

public sealed class DynamicDispatchTests : TranslationTest
{
    [Fact]
    public Task NamedAndOptionalArgumentsKeepSourceOrderAndSelectOnlyTheirOwnSites() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public sealed class Item
        {
            public int Value;
            public Item(int a, int b = 3) { Value = a * 10 + b; }
            public int Pair(int a, int b = 4) => a * 10 + b;
            public int Mix<T>(int a, T b, char c = 'A') => a + (b is string ? c : 2);
            public int Read(int value) => value;
            public int Read(int value, int optional = 4) => value + optional;
            public int Tag(int value, bool add = true, uint high = uint.MaxValue, string suffix = null) =>
                value + (add && high == uint.MaxValue && suffix == null ? 1 : 0);
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int DifferentOrders(int x)
            {
                dynamic target = new Item(0);
                int first = target.Pair(b: x++, a: x++);
                int second = target.Pair(a: x++, b: x++);
                int third = target.Pair(x++, x++);
                return first * 1000 + second * 100 + third * 10 + x;
            }
            public static int NewItem(int x)
            {
                dynamic value = x;
                return new Item(b: value, a: 2).Value * 10 + new Item(value).Value;
            }
            public static int Optional(int x)
            {
                dynamic target = new Item(0);
                return target.Pair(x) * 100 + target.Read(x) * 10 + target.Tag(x);
            }
            public static int DifferentNames(int x)
            {
                dynamic target = new Item(0);
                try { return target.Pair(x, wrong: 3); }
                catch (RuntimeBinderException) { return target.Pair(x, b: 3); }
            }
            public static int Infer(int x)
            {
                dynamic target = new Item(0), text = "ok";
                return target.Mix(b: text, a: x);
            }
        }
        """, [-1, 0, 3, 9], module =>
    {
        var pairs = Calls(module, "DynamicRegisterMember").Where(c => c.Arguments[2] is StringLiteral { Value: "Pair" });
        Assert.Equal(5, pairs.Count());
        Assert.DoesNotContain(pairs, call => call.Arguments.Any(a => a is StringLiteral text && text.Value.Contains("wrong")));
    });

    [Fact]
    public Task ParameterArraysKeepTheirElementTypeAndPreferTheNormalForm() => CompareExports("""
        public sealed class Item
        {
            public int Pick(int x) => 1;
            public int Pick(params int[] values) => 10 + values.Length;
            public int Read(params int[] values) { values[0]++; return values[0]; }
            public int Count<T>(params T[] values) => (values is int[] ? 10 : 20) + values.Length;
            public int Prefix(int a = 7, params string[] values) => a + values.Length;
            public int Prefer(int a, params int[] values) => 10 + values.Length;
            public int Prefer(params int[] values) => values.Length;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Expanded(int x)
            {
                dynamic d = new Item();
                return d.Pick() + d.Pick(x) * 10 + d.Pick(x, x) * 100 + d.Prefer(x, x);
            }
            public static int Complete(int x)
            {
                dynamic d = new Item();
                int[] a = { x };
                int value = d.Read(a);
                return value * 100 + a[0] * 10 + d.Read(x);
            }
            public static int Generic(int x)
            {
                dynamic d = new Item();
                return d.Count(x, 1) * 100 + d.Count(new[] { x }) * 10 + d.Count("text");
            }
            public static int DefaultPrefix(int x)
            {
                dynamic d = new Item();
                return d.Prefix() * 100 + d.Prefix(x) * 10 + d.Prefix(x, "a", "b");
            }
        }
        """, [-1, 0, 3, 9], module =>
    {
        Assert.Contains(Calls(module, "DynamicRegisterMember"), c =>
            c.Arguments[2] is StringLiteral { Value: "Pick" } && c.Arguments.Any(a => a is ArrowFunctionExpression));
    });

    [Fact]
    public Task StaticCallsImportOnlyInitializationAndPreserveCallerAccess() => CompareExports("""
        using SharpJs.Web;
        [Chunk("prices.js")]
        public static class Prices
        {
            [Wire("$dynamic")] public static int Tax = 7;
            [Wire("__proto__")] private static int Read(int value) => value + Tax;
            [Wire("$arg")] public static char Read(object value) => 'A';
            internal static T Same<T>(T value) => value;
            public static int Local(int value)
            {
                dynamic arg = value;
                return Read(arg) + Same(arg);
            }
        }
        public static class Helper
        {
            public static int Apply(int value)
            {
                dynamic arg = value;
                return Prices.Same(arg);
            }
        }
        [Chunk("probe.js")]
        public static class Probe
        {
            public static int Run(int x)
            {
                dynamic arg = x;
                char letter = Prices.Read(arg);
                return letter + Prices.Same(arg) + Helper.Apply(x);
            }
        }
        """, [-1, 0, 5, 22], module =>
    {
        var import = Assert.Single(module.Body.OfType<ImportDeclaration>(), i => i.Source.Value == "./prices.js");
        Assert.Empty(import.Specifiers);
    });

    [Fact]
    public Task StaticCallsInsideAChunkCanBindPrivateClosedMethods() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            private static T Cast<T>(dynamic value) => (T)value;
            private static int Read(int n) => n + 2;
            private static int Read(string text) => text.Length;
            public static int Run(int x)
            {
                dynamic n = (uint)x;
                dynamic value = x < 0 ? (object)"abc" : x;
                uint first = Cast<uint>(n);
                int second = Read(value);
                return (int)(first >> 16) + second;
            }
        }
        """, [int.MinValue, -1, 0, 77, int.MaxValue], module =>
    {
        Assert.Equal(2, Calls(module, "DynamicInvokeMember").Count());
        Assert.DoesNotContain(module.Body.OfType<ExportNamedDeclaration>(),
            export => export.Declaration is FunctionDeclaration { Id.Name: "Read" or "Cast" });
    });

    [Fact]
    public Task ClosedCallsUseArgumentTypesAndOriginalMetadataNames() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public class Parent
        {
            public int ID = 1;
            public int Read(int x) => 2;
            public virtual int Select(string text) => 3;
        }
        public class Item : Parent
        {
            public new int ID = 2;
            public int constructor = 42;
            public int Pick(string x) => 1;
            public int Pick(int x) => 2;
            public int Pick(bool x) => 3;
            public int Pick(long x) => 4;
            public int Pick(object x) => 5;
            public int Pick(byte x) => 6;
            public int Pick(char x) => 7;
            public int Pick(int x, int y) => 8;
            public int Echo<T>(T x) => 9;
            public int Echo(int x) => 10;
            public int Select(int n) => 5;
            public override int Select(string s) => 4;
            public int Foo__Bar(int n) => 12;
            public int CallPrivate(int n) => Hidden(n);
            private int Hidden(int n) => 13;
            public bool Flag() => true;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Declared(int x)
            {
                dynamic d = new Item();
                object o = x;
                return d.Pick(x) * 10000 + d.Pick(true) * 1000 + d.Pick((byte)x) * 100 + d.Pick('A') * 10 + d.Pick(o);
            }
            public static int Boxed(int x)
            {
                dynamic d = new Item();
                dynamic i = x, l = (long)x, b = x > 0, s = "hi";
                return d.Pick(i) * 10000 + d.Pick(l) * 1000 + d.Pick(b) * 100 + d.Pick(s) * 10 + d.Pick(d.Flag());
            }
            public static int Closed(int x)
            {
                dynamic d = new Item();
                return d.Echo<int>(x) * 1000 + d.Echo(x) * 100 + d.Select(x) * 10 + d.Select("hi") + d.Read(x);
            }
            public static int Storage(int x)
            {
                var item = new Item();
                dynamic d = item;
                d.ID += x;
                return d.ID * 100 + item.ID * 10 + ((Parent)item).ID + d.constructor;
            }
            public static int Inaccessible(int x)
            {
                var item = new Item();
                dynamic d = item;
                int observed = item.Foo__Bar(x) + item.CallPrivate(x);
                try { return d.Foo(x); } catch (RuntimeBinderException) { observed += 10; }
                try { return d.Hidden(x); } catch (RuntimeBinderException) { return observed; }
            }
        }
        """, [int.MinValue, -1, 0, 1, 42, int.MaxValue], module =>
    {
        var names = Calls(module, "DynamicRegisterMember").Select(c => Assert.IsType<StringLiteral>(c.Arguments[2]).Value).ToArray();
        Assert.Equal(7, names.Count(n => n == "Pick"));
        var echo = Calls(module, "DynamicRegisterMember").Where(c => c.Arguments[2] is StringLiteral { Value: "Echo" }).ToArray();
        // 显式和推断的 Echo<int> 共用实现槽，但前者只匹配带类型实参的站点。
        Assert.Equal(3, echo.Length);
        Assert.Equal(2, echo.Select(c => Assert.IsType<StringLiteral>(c.Arguments[3]).Value).Distinct().Count());
        Assert.Single(echo, c => c.Arguments[5] is ArrayExpression);
        Assert.DoesNotContain("Foo", names);
        Assert.DoesNotContain("Foo__Bar", names);
        Assert.DoesNotContain("Hidden", names);
        Assert.DoesNotContain(Nodes(module).OfType<MethodDefinition>(), m => m.Key is Identifier { Name: "Pick__int32_int32" });
    });

    [Fact]
    public Task ConstructorsStaticTargetsAndIndexersUseDeclaredCandidates() => CompareExports("""
        using System;
        using System.Runtime.CompilerServices;
        using Microsoft.CSharp.RuntimeBinder;
        public class Parent
        {
            public static int Test(int x) => 1;
            public int Value { get; set; } = 1;
        }
        public class Counter : Parent
        {
            public new int Value { get; set; }
            public Counter(string text) { Value = 3; }
            public Counter(int x) { Value = x; }
            public static int Test(string x) => 2;
            public static int Direct<T>(T x) => x is int ? 1 : 2;
            public static int Direct(int x) => 3;
            [IndexerName("Slot")]
            public int this[string key] { get => Value + 1; set => Value = value + 2; }
            [IndexerName("Slot")]
            public int this[int key] { get => Value; set => Value = value; }
            public event Action Changed;
            public void Notify() => Changed?.Invoke();
            public int Invalid(string text) => 40;
            public int Invalid(Parent parent) => 41;
            public int Missing(int? n) => n ?? 55;
            public int TestBox(object n) => n is bool ? 1 : 2;
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Create(int x)
            {
                dynamic n = x, text = "hi";
                return new Counter(n).Value * 10 + new Counter(text).Value;
            }
            public static int Static(int x)
            {
                dynamic n = x, text = "hi";
                int a = Counter.Test(n) * 10 + Counter.Test(text);
                return a * 1000 + Counter.Direct<int>(n) * 100 + Counter.Direct<string>(text) * 10 + Counter.Direct(n);
            }
            public static int Index(int x)
            {
                var item = new Counter(x);
                dynamic d = item;
                d["key"] += 3;
                d[0]++;
                d.Value += 3;
                return d[0] * 100 + item.Value * 10 + ((Parent)item).Value;
            }
            public static int Event(int x)
            {
                dynamic d = new Counter(x);
                int n = x;
                Action f = () => n++;
                d.Changed += f;
                d.Notify();
                d.Changed -= f;
                d.Notify();
                return n;
            }
            public static int Ambiguous(int x)
            {
                dynamic d = new Counter(x);
                try { return d.Invalid(null); }
                catch (RuntimeBinderException) { return d.Missing(null) + d.Missing(x); }
            }
            public static int Box(int x)
            {
                dynamic d = new Counter(x);
                return d.TestBox(true) * 10 + d.TestBox(x);
            }
        }
        """, [int.MinValue, -2, 0, 7, int.MaxValue], module =>
    {
        var names = Calls(module, "DynamicRegisterMember").Select(c => Assert.IsType<StringLiteral>(c.Arguments[2]).Value);
        var statics = Calls(module, "DynamicRegisterMember").Where(c => c.Arguments[2] is StringLiteral { Value: "Test" }).ToArray();
        Assert.Equal(["Counter", "Parent"], statics.Select(c => Assert.IsType<Identifier>(c.Arguments[0]).Name).Order());
        Assert.All(statics, c => Assert.Equal("Test", Assert.IsType<StringLiteral>(c.Arguments[3]).Value));
        Assert.Equal(2, names.Count(n => n == ".ctor"));
        Assert.Contains("Changed", names);
        Assert.Equal(4, names.Count(n => n == ""));
        Assert.DoesNotContain("Item", names);
        Assert.Equal(2, Calls(module, "DynamicIsEvent").Count(c => c.Arguments[1] is StringLiteral { Value: "Changed" }));
    });

    [Fact]
    public Task EachArgumentMustPreferTheWinnerAndInferenceIsLocalToTheCall() => CompareExports("""
        using Microsoft.CSharp.RuntimeBinder;
        public class Base { }
        public class Derived : Base { }
        public class Test
        {
            public int Choose(long x) => 1;
            public int Choose(double x) => 2;
            public int Split(int x, object y) => 3;
            public int Split(long x, long y) => 4;
            public int Narrow(int x) => x + 5;
            public int Narrow(object x) => 6;
            public int High(long x) => (int)(x >> 32);
            public int High(double x) => 9;
            public int Tagged(Base x) => 10;
            public int Tagged(Derived x) => 11;
            public int Any<T>(T value) => 12;
            public int Any(object value) => 13;
            public int Read<T>(T x) where T : struct => 14;
            public int Read(Base o) => 15;
            public int Pair<TKey, TValue>(TKey a, TValue b) => (a is int ? 100 : 50) + (b is string ? 16 : 17);
            public int Vector<T>(T[] data) => (data is int[] ? 18 : 19);
        }
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            public static int Choose(int x) { dynamic d = new Test(); return d.Choose(x); }
            public static int Split(int x) { dynamic d = new Test(); try { return d.Split(x, 2); } catch (RuntimeBinderException) { return -1; } }
            public static int Narrow(int x) { dynamic d = new Test(); dynamic s = (short)x; return d.Narrow(s); }
            public static int High(int x) { dynamic d = new Test(); dynamic s = (uint)x; return d.High(s); }
            public static int Tagged(int x) { dynamic d = new Test(); Base b = new Derived(); return d.Tagged(b); }
            public static int Actual(int x) { dynamic d = new Test(); dynamic b = new Derived(); return d.Tagged(b); }
            public static int Null(int x) { dynamic d = new Test(); return d.Tagged(null); }
            public static int InferNull(int x) { dynamic d = new Test(); return d.Any(null); }
            public static int InferText(int x) { dynamic d = new Test(); return d.Any("hello"); }
            public static int Read(int x) { dynamic d = new Test(); try { return d.Read(new Derived()); } catch (RuntimeBinderException) { return -2; } }
            public static int Pair(int x) { dynamic d = new Test(); return d.Pair(1, "s"); }
            public static int Vector(int x) { dynamic d = new Test(); return d.Vector(new[] { 1, 2 }); }
        }
        """, [int.MinValue, -1, 0, 42, int.MaxValue], module =>
    {
        var reads = Calls(module, "DynamicRegisterMember").Where(c => c.Arguments[2] is StringLiteral { Value: "Read" });
        Assert.Equal(2, reads.Count());
        // 违反约束的候选参与重载选择，但不得编译或调用非法实例的实现。
        Assert.Single(reads, c => c.Arguments[3] is NullLiteral);
        var slot = Assert.Single(reads.Select(c => c.Arguments[3]).OfType<StringLiteral>()).Value;
        var implementations = Nodes(module).OfType<MethodDefinition>().Select(m => m.Key).OfType<Identifier>();
        Assert.Equal(slot, Assert.Single(implementations, id => id.Name == "Read" || id.Name.StartsWith("Read$", StringComparison.Ordinal)).Name);
    });
}
