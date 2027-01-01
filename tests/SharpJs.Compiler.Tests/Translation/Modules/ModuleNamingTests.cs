using Acornima.Ast;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>用同一组业务声明核对公开名、本地绑定和跨模块引用，包含不参与导出的原生类型。</summary>
public sealed class ModuleNamingTests : TranslationTest
{
    [Fact]
    public void MetadataNamesStartingWithDigitsAreValidInClassAndBindingPositions()
    {
        Assert.Equal("$01AB", JsIdentifier.EncodeCharacters("01AB"));
        Assert.Equal("$01AB", JsIdentifier.Escape("01AB"));
        Assert.Equal("default", JsIdentifier.EncodeCharacters("default"));
        Assert.Equal("$default", JsIdentifier.Escape("default"));
        Assert.Equal("A01", JsIdentifier.EncodeCharacters("A01"));
        var scope = new Compiler.Emit.JsNameScope();
        var names = scope.DeclareNumbered(new[] { "01AB", "$01AB", "$01AB$1" }, JsIdentifier.EncodeCharacters)
            .ToDictionary(item => item.Member, item => item.Name);
        Assert.Equal("$01AB$2", names["$01AB"]);
        Assert.Equal("$01AB$1", names["$01AB$1"]);
        foreach (var name in names.Values) Assert.True(JsIdentifier.CanBind(name));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EncodedNamesNeverMergeClosedStorageOrDistinctGenericMethods(bool reserve)
    {
        static string Source(string? reserved = null) => $$"""
            using SharpJs.Web;
            namespace Zone { public class Offer { public static int Amount = 2; } }
            public class Zone_2EOffer { public static int Amount = 7; }
            public class A;
            public class B_C;
            public class A_B;
            public class C;
            public class Counter<T, U> { public static int Value; }
            [Chunk("probe.js")] public static class Shop
            {
                private static int Step<T, U>() => ++Counter<T, U>.Value;
                {{(reserved != null ? $"""[Wire("{reserved}")] public static int Seed() => 4;""" : "")}}
                public static int Quote() => Zone.Offer.Amount * 10 + Zone_2EOffer.Amount;
                public static int Order() => Step<A, B_C>() * 100 + Step<A_B, C>() * 10 + Step<A, B_C>();
            }
            """;
        var original = Compile(Source());
        Assert.True(original.Success, string.Join("\n", original.Diagnostics));
        var suffix = Assert.Single(Functions(Parse(original, "probe.js")).Keys, name => name.StartsWith("Step$", StringComparison.Ordinal));
        Assert.Matches(@"^Step\$[0-9a-f]{16}$", suffix);
        var result = reserve ? Compile(Source(suffix)) : original;
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "probe.js");
        var types = module.Body.OfType<ClassDeclaration>().Select(c => c.Id!.Name).ToArray();
        Assert.Equal(["Counter", "Offer", "Zone_2EOffer"], types.Order(StringComparer.Ordinal));
        Assert.Equal("Counter$1", ImportedName(module, "./Counter.js", "Counter"));
        var counter = Assert.Single(Parse(result, "Counter.js").Body.OfType<ExportNamedDeclaration>());
        Assert.Equal("Counter", Assert.IsType<ClassDeclaration>(counter.Declaration).Id!.Name);
        var functions = Functions(module);
        var second = reserve ? suffix + "$1" : suffix;
        Assert.Contains("Step", functions.Keys);
        Assert.Contains(second, functions.Keys);
        Assert.Equal(reserve ? 3 : 2, functions.Keys.Count(name => name == "Step" || name.StartsWith("Step$", StringComparison.Ordinal)));
        var order = functions["Order"];
        Assert.Equal(2, Calls(order, "Step").Count());
        Assert.Single(Calls(order, second));
        if (reserve) Assert.Empty(Calls(order, suffix));
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, $$"""
                import assert from "node:assert/strict";
                import * as shop from "./probe.js";
                assert.equal(shop.Quote(), 27);
                {{(reserve ? $"assert.equal(shop.{suffix}(), 4);" : "")}}
                assert.equal(shop.Order(), 112);
                assert.equal(shop.Order(), 324);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task OnlyAParameterVisibleAtAUseCanForceAnImportAlias()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("data.js")] public static class Data
            {
                public static int Read(int key) => key + 11;
                public static int Lookup(int key) => key + 20;
                public static int Last(int key) => key + 30;
            }
            public static class Prices { public static int Base() => 7; }
            [Chunk("probe.js")] public static class Shop
            {
                public static int Unrelated(int Read, int Prices) => Read + Prices;
                public static int Total(int key) => Data.Read(key) + Prices.Base();
                public static int Nested(int Lookup)
                {
                    static int Add(int key) => Data.Lookup(key);
                    return Add(Lookup) + 4;
                }
                public static int Both(int Last, [Wire("Last$1")] int offset) => Data.Last(Last) + offset;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "probe.js");
        var methods = Functions(module);
        Assert.Equal(["Read", "Prices"], methods["Unrelated"].Params.Cast<Identifier>().Select(p => p.Name));
        Assert.Equal("Read", ImportedName(module, "./data.js", "Read"));
        Assert.Single(Calls(methods["Total"], "Read"));
        Assert.Single(module.Body.OfType<ClassDeclaration>(), c => c.Id!.Name == "Prices");
        Assert.Equal("Lookup$1", ImportedName(module, "./data.js", "Lookup"));
        var nested = Assert.Single(methods["Nested"].Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.Single(Calls(nested, "Lookup$1"));
        Assert.Equal("Last$2", ImportedName(module, "./data.js", "Last"));
        Assert.Single(Calls(methods["Both"], "Last$2"));
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { Unrelated, Total, Nested, Both } from "./probe.js";
                assert.equal(Unrelated(2, 3), 5);
                assert.equal(Total(4), 22);
                assert.equal(Nested(5), 29);
                assert.equal(Both(6, 7), 43);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task LocalClassBindingCannotBeCapturedByAWireParameter()
    {
        var result = Compile("""
            using SharpJs.Web;
            public class Receipt { public static int Total = 13; }
            [Chunk("probe.js")] public static class Ledger
            {
                public static int Quote([Wire("Receipt")] int discount) => Receipt.Total - discount;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "probe.js");
        var parameter = Assert.IsType<Identifier>(Assert.Single(Functions(module)["Quote"].Params));
        Assert.Equal("Receipt", parameter.Name);
        Assert.Equal("Receipt$1", ImportedName(module, "./Receipt.js", "Receipt"));
        Assert.Contains("export function Quote(" + parameter.Name + ": number): number;",
            Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content);
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { Quote } from "./probe.js";
                assert.equal(Quote(9), 4);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public Task PrimaryParametersOnTwoLevelsHaveSeparateStorage() => CompareExports("""
        [SharpJs.Web.Chunk("probe.js")]
        public static class Probe
        {
            class Parent(int amount)
            {
                public int Read() => amount;
            }
            sealed class Child(int amount) : Parent(amount + 1)
            {
                public int Next() => ++amount;
            }
            public static int Run(int x)
            {
                var child = new Child(x);
                return child.Next() + child.Next() * 10 + child.Read() * 100;
            }
        }
        """, [int.MinValue, -1, 0, 27, int.MaxValue], module =>
        {
            string Field(string name)
            {
                var type = Assert.Single(module.Body.OfType<ClassDeclaration>(), c => c.Id!.Name == name);
                var field = Assert.Single(type.Body.Body.OfType<PropertyDefinition>());
                return Assert.IsType<Identifier>(field.Key).Name;
            }
            Assert.Equal("amount", Field("Parent"));
            Assert.StartsWith("amount$", Field("Child"), StringComparison.Ordinal);
        });

    [Fact]
    public async Task DistinctFieldsAndMethodsKeepTheirOwnStorageAcrossThePrototypeChain()
    {
        var result = Compile("""
            using SharpJs.Web;
            public interface IRate { int Rate(); }
            public class Parent { public int Read = 3; }
            public class Child : Parent, IRate
            {
                public new virtual int Read() => 5;
                int IRate.Rate() => 2;
                public int IRate_2ERate() => 7;
                public static int Σ = 1;
                public static int _3A3 = 9;
            }
            public sealed class Premium : Child { public override int Read() => 8; }
            [Chunk("probe.js")] public static class Shop
            {
                public static int Read(bool premium)
                {
                    Child c = premium ? new Premium() : new Child();
                    return ((Parent)c).Read * 1000 + c.Read() * 100 + ((IRate)c).Rate() * 10 + c.IRate_2ERate();
                }
                public static int Static()
                {
                    Increment(ref Child.Σ);
                    return Child.Σ * 10 + Child._3A3;
                }
                private static void Increment(ref int value) => value++;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var child = Assert.Single(Parse(result, "probe.js").Body.OfType<ClassDeclaration>(), c => c.Id!.Name == "Child");
        var keys = child.Body.Body.OfType<MethodDefinition>().Select(m => m.Key)
            .Concat(child.Body.Body.OfType<PropertyDefinition>().Select(p => p.Key))
            .Select(key => Assert.IsType<Identifier>(key).Name).ToHashSet();
        Assert.Contains("Σ", keys);
        Assert.Contains("_3A3", keys);
        Assert.Single(keys, k => k.StartsWith("Read$", StringComparison.Ordinal));
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { Read, Static } from "./probe.js";
                assert.equal(Read(false), 3527);
                assert.equal(Read(true), 3827);
                assert.equal(Static(), 29);
                assert.equal(Static(), 39);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task FieldWritesAndReferencesShareTheSetterAllocatedAfterUserDeclarations()
    {
        const string methods = """
            [Wire("__set_Total")] public static int Fee(int value) => value + 2;
            [Wire("__set_Reserved")] public static int ReservedName() => 1;
            """;
        const string field = "public static int Total = 8;";
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            string? previous = null;
            foreach (var members in new[] { methods + field, field + methods })
            {
                var result = Compile($$"""
                    using SharpJs.Web;
                    [Chunk("ledger.js")] public static class Ledger
                    {
                        {{members}}
                    }
                    [Chunk("probe.js")] public static class Sales
                    {
                        public static int Update(int amount)
                        {
                            System.Func<int, int> charge = Ledger.Fee;
                            Ledger.Total = charge(amount);
                            Adjust(ref Ledger.Total);
                            return Ledger.Total + Ledger.ReservedName();
                        }
                        static void Adjust(ref int amount) => amount *= 2;
                    }
                    """);
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                var ledger = Parse(result, "ledger.js");
                var methodsByName = Functions(ledger);
                Assert.Contains("__set_Total", methodsByName.Keys);
                Assert.Contains("__set_Reserved", methodsByName.Keys);
                var setter = Assert.Single(methodsByName.Keys, name => name.StartsWith("__set_Total$", StringComparison.Ordinal));
                Assert.Equal(previous ??= setter, setter);
                var client = Parse(result, "probe.js");
                Assert.Equal(setter, ImportedName(client, "./ledger.js", setter));
                Assert.Equal("__set_Total", ImportedName(client, "./ledger.js", "__set_Total"));
                var declarations = Assert.Single(result.Files, f => f.RelativePath == "ledger.d.ts").Content;
                Assert.Contains("export function __set_Total(value: number): number;", declarations);
                Assert.DoesNotContain(setter, declarations);
                await Execute(directory, result, """
                    import assert from "node:assert/strict";
                    import * as ledger from "./ledger.js";
                    import { Update } from "./probe.js";
                    assert.equal(ledger.__set_Total(3), 5);
                    assert.equal(ledger.Total, 8);
                    assert.equal(Update(4), 13);
                    assert.equal(ledger.Total, 12);
                    """);
            }
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task ParameterSuffixesCannotStealTheNextParameterOrCaptureReferenceSetters()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("probe.js")] public static class App
            {
                public static int Mix([Wire("x")] int a, [Wire("x")] int b, [Wire("x$1")] int c,
                    [Wire("$pc")] int state, [Wire("$v")] int value)
                {
                    Increment(ref value);
                    return a * 10000 + b * 1000 + c * 100 + state * 10 + value;
                }
                private static void Increment(ref int x) => ++x;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var method = Functions(Parse(result, "probe.js"))["Mix"];
        string[] expected = ["x", "x$2", "x$1", "$pc", "$v"];
        Assert.Equal(expected, method.Params.Select(p => Assert.IsType<Identifier>(p).Name));
        var declarations = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("export function Mix(" + string.Join(", ", expected.Select(p => p + ": number")) + "): number;",
            declarations);
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { Mix } from "./probe.js";
                assert.equal(Mix(1, 2, 3, 4, 5), 12346);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ClassBindingsAvoidUserDeclarationsInBothLocalAndSharedModules(bool shared)
    {
        const string second = """
            [Chunk("receipt.js")] public static class ReceiptApi
            {
                public static int Next() => ++Receipt.Current;
            }
            """;
        var result = Compile($$"""
            using SharpJs.Web;
            public class Receipt
            {
                public static int Current = 5;
                public int Value() => Current;
                public static int Read() => Current;
            }
            public sealed class Invoice : Receipt
            {
                public int Total() => base.Value() + Read();
            }
            [Chunk("probe.js")] public static class Checkout
            {
                [Wire("Receipt")] public static int Discount = 2;
                [Wire("Receipt$1")] public static int Shipping() => 1;
                public static int Quote()
                {
                    Add(ref Receipt.Current);
                    return new Invoice().Total() - Discount + Shipping();
                }
                private static void Add(ref int count) => ++count;
            }
            {{(shared ? second : "")}}
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "probe.js");
        var declarations = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains("export let Receipt: number;", declarations);
        Assert.Contains("export function Receipt$1(): number;", declarations);
        var invoice = Assert.Single(module.Body.OfType<ClassDeclaration>(), t => t.Id!.Name == "Invoice");
        var receiver = Assert.IsType<Identifier>(invoice.SuperClass).Name;
        Assert.Equal("Receipt$2", receiver);
        var imported = Assert.Single(module.Body.OfType<ImportDeclaration>()
            .SelectMany(d => d.Specifiers.OfType<ImportSpecifier>()), i => i.Local.Name == receiver);
        Assert.Equal("Receipt", Assert.IsType<Identifier>(imported.Imported).Name);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, $$"""
                import * as api from "./probe.js";
                import assert from "node:assert/strict";
                assert.equal(api.Quote(), 11);
                assert.equal(api.Receipt, 2);
                assert.equal(api.Receipt$1(), 1);
                assert.equal(Object.hasOwn(api, "Receipt$2"), false);
                {{(shared ? "assert.equal((await import('./receipt.js')).Next(), 7);" : "")}}
                assert.equal(api.Quote(), {{(shared ? 15 : 13)}});
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task InsertingAnotherClosureKeepsTheLocalFunctionIdentity()
    {
        const string unrelated = "public static int Extra(int n) { int Add() => n + 7; return Add(); }";
        string? before = null;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            foreach (var prefix in new[] { "", unrelated })
            {
                var result = CompileApplication($$"""
                    [SharpJs.Web.Chunk("probe.js")]
                    public static class Checkout
                    {
                        {{prefix}}
                        public static int Discount(int amount) => amount / 2;
                        public static int Quote(int amount)
                        {
                            int Discount(int cost) => cost + amount;
                            return Discount(3) + Checkout.Discount(amount);
                        }
                    }
                    """, set => SharpJsCompiler.Compile(set));
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                var quote = Functions(Parse(result, "probe.js"))["Quote"];
                var name = Assert.Single(quote.Body.ChildNodes.OfType<FunctionDeclaration>()).Id!.Name;
                Assert.StartsWith("Discount$", name);
                Assert.Equal(before ??= name, name);
                Assert.Single(Calls(quote, name));
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import { Quote } from "./probe.js";
                    assert.equal(Quote(8), 15);
                    """);
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task AnImportAliasCannotStealThePreferredNameOfAnotherImport()
    {
        var result = CompileApplication("""
            using SharpJs.Web;
            [Chunk("accounts.js")] public static class Accounts { public static int Balance() => 3; }
            [Chunk("ledger.js")] public static class Ledger { [Wire("Balance$1")] public static int Balance() => 7; }
            [Chunk("probe.js")] public static class Checkout
            {
                public static int Balance = 11;
                public static int Total() => Accounts.Balance() * 100 + Ledger.Balance() * 10 + Balance;
            }
            """, set => SharpJsCompiler.Compile(set));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var module = Parse(result, "probe.js");
        Assert.Equal("Balance$1", ImportedName(module, "./ledger.js", "Balance$1"));
        Assert.Equal("Balance$2", ImportedName(module, "./accounts.js", "Balance"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import { Total } from "./probe.js";
                import assert from "node:assert/strict";
                assert.equal(Total(), 381);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task GeneratedBindingsDoNotShadowModuleStateOrPrivateTargets()
    {
        var result = Compile("""
            using SharpJs.Web;
            using System;
            [Chunk("storage.js")]
            public static class Storage
            {
                [Wire("$v")] public static int Balance = 10;
                [Wire("$a")] private static char Adjust(char c) => (char)(c + Balance);
                [Wire("$memoryMark")] public static int Offset = 5;
                [Wire("$caught")] public static int Fallback = 6;
                public static Func<char, char> Change() => Adjust;
                public static int Move()
                {
                    Increment(ref Balance);
                    return Balance;
                }
                private static void Increment(ref int x) => ++x;
                public static unsafe int Add(int n)
                {
                    int* p = stackalloc int[1];
                    *p = n;
                    return *p + Offset;
                }
                public static int Read(int divisor)
                {
                    try { return Offset / divisor; }
                    catch (DivideByZeroException) { return Fallback; }
                }
            }
            [Chunk("probe.js")]
            public static class Client
            {
                public static int Move()
                {
                    Storage.Balance++;
                    return Storage.Balance;
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var storage = Parse(result, "storage.js");
        var methods = Functions(storage);
        Assert.NotEqual("$v", Assert.IsType<Identifier>(methods["__set_$v"].Params[0]).Name);
        Assert.Single(Calls(methods["Change"], "$a"));
        var handler = Assert.Single(Nodes(methods["Read"]).OfType<CatchClause>());
        Assert.NotEqual("$caught", Assert.IsType<Identifier>(handler.Param).Name);
        Assert.All(storage.Body.OfType<ExportNamedDeclaration>(), e => Assert.Empty(e.Specifiers));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as storage from "./storage.js";
                import * as client from "./probe.js";
                assert.equal(storage.$v, 10);
                assert.equal(storage.Move(), 11);
                assert.equal(client.Move(), 12);
                assert.equal(storage.$v, 12);
                assert.equal(storage.Change()("A"), "M");
                assert.equal(storage.Add(7), 12);
                assert.equal(storage.Read(0), 6);
                assert.equal(storage.Read(2), 2);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData("s0", "s0")]
    [InlineData("l0", "l0")]
    [InlineData("$s0", "$s0")]
    public async Task AUniqueExportUsesItsAllocatedNameDirectly(string preferred, string expected)
    {
        var result = CompileApplication($$"""
            using SharpJs.Web;
            [Chunk("ledger.js")]
            public static class Ledger
            {
                [Wire("{{preferred}}")] public static int Balance = 3;
                public static int Read(int s0)
                {
                    int l0 = s0 + 1;
                    return Balance + l0;
                }
            }
            [Chunk("orders.js")]
            public static class Orders
            {
                public static int Add(int amount)
                {
                    Ledger.Balance += amount;
                    return Ledger.Read(amount);
                }
            }
            """, set => SharpJsCompiler.Compile(set));
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "ledger.js").Content;
        var dts = Assert.Single(result.Files, f => f.RelativePath == "ledger.d.ts").Content;
        Assert.Contains($"export let {expected} = 0;", js);
        Assert.DoesNotContain(" as ", js);
        Assert.Contains($"export let {expected}: number;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, $$"""
                import assert from "node:assert/strict";
                import * as ledger from "./ledger.js";
                import { Add } from "./orders.js";
                assert.equal(ledger.{{expected}}, 3);
                assert.equal(ledger.Read(4), 8);
                assert.equal(Add(2), 8);
                assert.equal(ledger.{{expected}}, 5);
                """);
        }
        finally { dir.Delete(true); }
    }

    private const string Declarations = """
        [Wire("s0")] public static int Total = 3;
        [Wire("default")] public static int Limit { get; set; }
        [Wire("read")] public static int Snapshot() => Total;
        [Wire("read")] public static int Count(int x) => x * 2;
        public static int Lookup(int key) => Total + key;
        public static int Lookup(int key, int fallback) => key < 0 ? fallback : key;
        public static int rate = 4;
        [Wire("rate")] private static int BaseRate() => rate;
        public static int Round(int rate) => rate + BaseRate();
        """;

    private static string Source(string declarations) => $$"""
        using SharpJs.Web;
        using System;
        [Chunk("ledger.js")]
        public static class Ledger
        {
            {{declarations}}
            public static int Verify(int s0)
            {
                var balances = new Map<string, int>();
                balances["opening"] = Total;
                return balances["opening"] + s0;
            }
        }
        [Chunk("orders.js")]
        public static class Orders
        {
            public static int read = 11;
            public static int Apply(int key)
            {
                Increment(ref Ledger.Total);
                Ledger.Limit = 2;
                Func<int, int> select = Ledger.Lookup;
                return select(key) + Ledger.Lookup(key, 80) + Ledger.Snapshot() + Ledger.Count(key) + Ledger.Limit + read;
            }
            private static void Increment(ref int value) => value++;
        }
        """;

    [Fact]
    public async Task ReorderingOverloadsKeepsImportsFieldsAndDelegatesBoundToTheSameDefinitions()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            string? before = null;
            foreach (var declarations in new[] { Declarations,
                         "private static int Unrelated(int key) => key;\n" + string.Join('\n', Declarations.Split('\n').Reverse()) })
            {
                var result = Compile(Source(declarations));
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                string File(string name) => Assert.Single(result.Files, f => f.RelativePath == name).Content;
                var ledger = Parse(result, "ledger.js");
                var orders = Parse(result, "orders.js");
                var dts = File("ledger.d.ts");
                Assert.Equal(before ??= dts, dts);
                var overloads = Functions(ledger).Where(p => p.Key.StartsWith("Lookup$", StringComparison.Ordinal)).ToArray();
                Assert.IsType<RestElement>(Functions(ledger)["Lookup"].Params[1]);
                Assert.Equal(2, overloads.Length);
                Assert.Equal([1, 2], overloads.Select(p => p.Value.Params.Count).Order().ToArray());
                foreach (var (name, _) in overloads)
                {
                    Assert.Contains("export function " + name + "(", dts);
                    Assert.Contains($"export function Lookup(hash: \"{name["Lookup$".Length..]}\", ", dts);
                    Assert.Equal(name, ImportedName(orders, "./ledger.js", name));
                }
                Assert.Contains("export let s0 = 0;", File("ledger.js"));
                Assert.DoesNotContain(" as s0", File("ledger.js"));
                Assert.Contains("export let s0: number;", dts);
                Assert.Contains("export function get_default(): number;", dts);
                Assert.NotEqual("read", ImportedName(orders, "./ledger.js", "read"));
                Assert.NotEqual("rate", Assert.IsType<Identifier>(Functions(ledger)["Round"].Params[0]).Name);
                // Map 只是函数体内引用的宿主构造器。检查实际命名空间，禁止把宿主引入导出面。
                Assert.Contains(Nodes(Functions(ledger)["Verify"]).OfType<NewExpression>(),
                    node => node.Callee is Identifier { Name: "Map" });
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import * as ledger from "./ledger.js";
                    import { Apply } from "./orders.js";
                    for (const host of ["Map", "Set", "Array"]) assert.equal(Object.hasOwn(ledger, host), false);
                    assert.equal(ledger.s0, 3);
                    assert.equal(ledger.Verify(2), 5);
                    assert.equal(ledger.Round(6), 10);
                    assert.equal(Apply(0), 21);
                    assert.equal(ledger.s0, 4);
                    assert.equal(Apply(4), 39);
                    assert.equal(ledger.s0, 5);
                    assert.equal(ledger.get_default(), 2);
                    """);
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void RepeatedGenerationPreservesNamesAndAvoidsARealNameMatchingTheComputedSuffix()
    {
        var first = CompileAndEmitAll(Source(Declarations));
        Assert.Equal(first.OrderBy(p => p.Key), CompileAndEmitAll(Source(Declarations)).OrderBy(p => p.Key));
        var overload = Assert.Single(first["ledger.d.ts"].Split('\n'), line =>
            line.StartsWith("export function Lookup$", StringComparison.Ordinal) && line.Contains("fallback: number", StringComparison.Ordinal));
        var alias = overload["export function ".Length..overload.IndexOf('(')];
        var declarations = Declarations + $"\n[Wire(\"{alias}\")] public static int Another() => 5;";
        var second = CompileAndEmitAll(Source(declarations));
        var module = new Acornima.Parser().ParseModule(second["ledger.js"]);
        var methods = Functions(module);
        Assert.Empty(methods[alias].Params);
        var renamed = Assert.Single(methods, m => m.Key.StartsWith(alias + "$", StringComparison.Ordinal));
        Assert.Equal(2, renamed.Value.Params.Count);
        Assert.Contains("export function " + renamed.Key + "(", second["ledger.d.ts"]);
        Assert.Contains($"export function Lookup(hash: \"{alias["Lookup$".Length..]}\", key: number, fallback: number)", second["ledger.d.ts"]);
        Assert.Contains(Nodes(methods["Lookup"]).OfType<CallExpression>(), c =>
            c.Callee is Identifier id && id.Name == renamed.Key);
    }

    [Fact]
    public async Task ImportsFromDifferentModulesAreStableAndCannotCaptureLocals()
    {
        const string accounts = """
            [SharpJs.Web.Chunk("accounts.js")]
            public static class Accounts
            {
                public static int Read(int id) => id + 10;
            }
            """;
        const string orders = """
            [SharpJs.Web.Chunk("orders.js")]
            public static class Orders
            {
                public static int Read(int id) => id + 20;
            }
            """;
        const string app = """
            public sealed class Receipt
            {
                public int Read(int id) => Accounts.Read(id) + Orders.Read(id);
            }
            [SharpJs.Web.Chunk("probe.js")]
            public static class Ledger
            {
                public static int Read = 4;
                public static int Total(int Read)
                {
                    int Read2 = Accounts.Read(Read);
                    return Read2 + Orders.Read(Read) + new Receipt().Read(Read) + Ledger.Read;
                }
                public static int Quote(int Read2) => Accounts.Read(Read2) + Orders.Read(Read2);
            }
            """;
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            string? before = null;
            foreach (var source in new[] { accounts + orders + app, orders + app + accounts })
            {
                var result = Compile(source);
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
                Assert.Equal(before ??= js, js);
                var module = Parse(result, "probe.js");
                var first = ImportedName(module, "./accounts.js", "Read");
                var second = ImportedName(module, "./orders.js", "Read");
                Assert.NotEqual(first, second);
                Assert.NotEqual("Read", first);
                Assert.NotEqual("Read", second);
                var local = Functions(module)["Total"];
                Assert.Contains(Nodes(local).OfType<CallExpression>(), c => c.Callee is Identifier i && i.Name == first);
                Assert.Contains(Nodes(local).OfType<CallExpression>(), c => c.Callee is Identifier i && i.Name == second);
                Assert.DoesNotContain(module.Body.OfType<ExportNamedDeclaration>(), e =>
                    e.Specifiers.Any(s => s.Local != s.Exported));
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import { Total, Quote } from "./probe.js";
                    assert.equal(Total(3), 76);
                    assert.equal(Quote(2), 34);
                    """);
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task LocalFunctionsCanShareABusinessNameWithAnOuterBinding()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Ledger
            {
                public static int Discount(int amount) => amount / 2;
                public static int Quote(int amount)
                {
                    int Discount(int cost) => cost + amount;
                    return Discount(3) + Ledger.Discount(amount);
                }
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var quote = Functions(Parse(result, "probe.js"))["Quote"];
        var local = Assert.Single(quote.Body.ChildNodes.OfType<FunctionDeclaration>());
        Assert.NotEqual("Discount", local.Id!.Name);
        Assert.Single(Calls(quote, local.Id.Name));
        Assert.Single(Calls(quote, "Discount"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Quote, Discount } from "./probe.js";
                assert.equal(Quote(6), 12);
                assert.equal(Discount(6), 3);
                """);
        }
        finally { dir.Delete(true); }
    }
}
