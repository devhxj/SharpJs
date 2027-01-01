using Acornima.Ast;
using SharpJs.Compiler.Modules;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>同一组公开实现同时从 JS、CIL 直接调用和跨模块委托进入，逐个检查名称和行为。</summary>
public sealed class ExportOverloadTests : TranslationTest
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FindDispatchesOnlyAcrossDistinctJavaScriptSignatures(bool includeText)
    {
        var members = new List<string>
        {
            "public static int Find(int hash) => hash + 10;",
            "public static double Find(double hash) => hash + 0.5;"
        };
        if (includeText) members.Add("public static string Find(string args) => args + \"!\";");
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            string? previous = null;
            foreach (var order in new[] { members.ToArray(), members.AsEnumerable().Reverse().ToArray() })
            {
                var result = Compile($$"""
                    using SharpJs.Web;
                    [Chunk("catalog.js")] public static class Catalog
                    {
                        {{string.Join("\n", order)}}
                        private static bool Find(bool flag) => !flag;
                        [Wire("lookup")] public static long Find(long key) => key + 2;
                        public static bool Check() => Find(false);
                    }
                    [Chunk("probe.js")] public static class Client
                    {
                        public static double Read(int key)
                        {
                            System.Func<double, double> precise = Catalog.Find;
                            return Catalog.Find(key) + precise(key);
                        }
                    }
                    """);
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                var exports = Overloads(result, "catalog.js");
                var integer = exports["int32 Find(int32)"];
                var real = exports["float64 Find(float64)"];
                Assert.NotEqual(integer.Implementation, real.Implementation);
                var file = Parse(result, "catalog.js");
                var functions = Functions(file);
                Assert.Single(functions["lookup"].Params);
                var dts = Assert.Single(result.Files, f => f.RelativePath == "catalog.d.ts").Content;
                Assert.Equal(previous ??= dts, dts);
                foreach (var (signature, export) in exports)
                {
                    Assert.Contains($"/** CIL {signature} */\nexport function {export.Implementation}(", dts);
                    Assert.Single(functions[export.Implementation].Params);
                    if (export.Implementation != "Find")
                        Assert.Matches(@"^Find\$[0-9a-f]{16}$", export.Implementation);
                    if (export.SignatureHash == null) Assert.Equal(export.Implementation, export.Name);
                }
                var direct = Assert.Single(new[] { integer, real }, e => e.Implementation != "Find" && e.SignatureHash == null);
                var client = Parse(result, "probe.js");
                foreach (var target in new[] { integer.Implementation, real.Implementation })
                    Assert.Equal(target, ImportedName(client, "./catalog.js", target));
                string calls;
                if (includeText)
                {
                    Assert.Equal(3, exports.Count);
                    var numeric = Assert.Single(new[] { integer, real }, e => e.SignatureHash != null);
                    var text = exports["string Find(string)"];
                    Assert.NotNull(text.SignatureHash);
                    Assert.Equal("Find", text.Name);
                    Assert.Equal("Find", numeric.Name);
                    var dispatch = functions["Find"];
                    Assert.IsType<RestElement>(dispatch.Params[1]);
                    var branches = Assert.Single(Nodes(dispatch).OfType<SwitchStatement>());
                    Assert.Equal(2, branches.Cases.Count);
                    Assert.Empty(Calls(dispatch, direct.Implementation));
                    Assert.Contains($"export function Find(hash$1: \"{numeric.SignatureHash}\", hash: number)", dts);
                    Assert.Contains($"export function Find(hash: \"{text.SignatureHash}\", args: string)", dts);
                    Assert.Empty(Calls(client, "Find"));
                    calls = $$"""
                        assert.equal(api.Find("{{numeric.SignatureHash}}", 7), api.{{numeric.Implementation}}(7));
                        assert.equal(api.Find("{{text.SignatureHash}}", "ready"), "ready!");
                        assert.throws(() => api.Find("{{direct.Implementation["Find$".Length..]}}", 7), TypeError);
                        assert.throws(() => api.Find("{{text.SignatureHash}}"), TypeError);
                        assert.throws(() => api.Find("{{numeric.SignatureHash}}", 7, 9), TypeError);
                        assert.throws(() => api.Find(7), TypeError);
                        """;
                }
                else
                {
                    Assert.Equal(2, exports.Count);
                    Assert.All(exports.Values, e => Assert.Null(e.SignatureHash));
                    Assert.Single(exports.Values, e => e.Name == "Find");
                    Assert.Empty(Nodes(file).OfType<SwitchStatement>());
                    Assert.DoesNotContain("hash: \"", dts);
                    calls = "assert.equal(api.Find.length, 1);";
                }
                await Execute(directory, result, $$"""
                    import assert from "node:assert/strict";
                    import * as api from "./catalog.js";
                    import { Read } from "./probe.js";
                    assert.equal(api.{{integer.Implementation}}(7), 17);
                    assert.equal(api.{{real.Implementation}}(7.25), 7.75);
                    assert.equal(api.lookup(7n), 9n);
                    assert.equal(api.Check(), true);
                    assert.equal(Read(5), 20.5);
                    {{calls}}
                    """);
            }
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task CompatibleScalarsKeepIndependentBoundaryConversionsAndNoSelector()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")] public static class Probe
            {
                public static int NumberOf(int x) => x - 1;
                public static uint NumberOf(uint x) => x - 1;
                public static float NumberOf(float x) => x + 0.25f;
                public static double NumberOf(double x) => x + 0.5;
                public static long Wide(long x) => x - 1;
                public static ulong Wide(ulong x) => x - 1;
                public static char Text(char x) => (char)(x + 1);
                public static string Text(string x) => x + x;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Overloads(result, "probe.js");
        Assert.Equal(8, methods.Count);
        var functions = Functions(Parse(result, "probe.js"));
        Assert.Equal(8, functions.Count);
        Assert.All(methods.Values, e =>
        {
            Assert.Null(e.SignatureHash);
            Assert.Equal(e.Name, e.Implementation);
            Assert.Single(functions[e.Name].Params);
        });
        foreach (var name in new[] { "NumberOf", "Wide", "Text" }) Assert.Contains(name, functions.Keys);
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, $$"""
                import assert from "node:assert/strict";
                import * as api from "./probe.js";
                assert.equal(api.{{methods["int32 NumberOf(int32)"].Name}}(0), -1);
                assert.equal(api.{{methods["uint32 NumberOf(uint32)"].Name}}(0), 4294967295);
                assert.equal(api.{{methods["float32 NumberOf(float32)"].Name}}(1), 1.25);
                assert.equal(api.{{methods["float64 NumberOf(float64)"].Name}}(1), 1.5);
                assert.equal(api.{{methods["int64 Wide(int64)"].Name}}(0n), -1n);
                assert.equal(api.{{methods["uint64 Wide(uint64)"].Name}}(0n), 2n ** 64n - 1n);
                assert.equal(api.{{methods["char Text(char)"].Name}}("A"), "B");
                assert.equal(api.{{methods["string Text(string)"].Name}}("abc"), "abcabc");
                """);
        }
        finally { directory.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DecimalSharesNumberAndKeepsItsFourWordBoundary(bool includeArray)
    {
        var result = Compile($$"""
            [SharpJs.Web.Chunk("catalog.js")] public static class Catalog
            {
                public static decimal Find(decimal value) => value;
                public static double Find(double value) => value + .25;
                {{(includeArray ? "public static int Find(int[] value) => value[0];" : "")}}
            }
            [SharpJs.Web.Chunk("probe.js")] public static class Probe
            {
                public static decimal Large() => Catalog.Find(9007199254740993.00m);
                public static decimal Small()
                {
                    System.Func<decimal, decimal> read = Catalog.Find;
                    return read(0.0000000000000000000000000001m);
                }
                public static decimal Zero() => Catalog.Find(new decimal(0, 0, 0, true, 2));
                public static double Approximate() => Catalog.Find(1.25);
                {{(includeArray ? "public static int First() => Catalog.Find(new int[] { 123 });" : "")}}
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Overloads(result, "catalog.js");
        var money = methods["System.Decimal Find(System.Decimal)"];
        var real = methods["float64 Find(float64)"];
        Assert.Equal("Find", real.Name);
        Assert.Matches(@"^Find\$[0-9a-f]{16}$", money.Name);
        Assert.Null(money.SignatureHash);
        var dts = Assert.Single(result.Files, f => f.RelativePath == "catalog.d.ts").Content;
        const string tuple = "readonly [lo: number, mid: number, hi: number, flags: number]";
        Assert.Contains($"export function {money.Implementation}(value: {tuple}): {tuple} & {{ equals(other: readonly number[]): boolean }};", dts);
        Assert.Contains($"export function {real.Implementation}(value: number): number;", dts);
        var route = Functions(Parse(result, "catalog.js"))["Find"];
        string calls;
        if (includeArray)
        {
            var array = methods["int32 Find(int32[])"];
            Assert.Contains($"export function {array.Implementation}(value: Int32Array): number;", dts);
            Assert.NotNull(real.SignatureHash);
            Assert.NotNull(array.SignatureHash);
            Assert.Equal(2, Assert.Single(Nodes(route).OfType<SwitchStatement>()).Cases.Count);
            Assert.Empty(Calls(route, money.Implementation));
            calls = $$"""
                assert.equal(api.Find("{{real.SignatureHash}}", 1.25), 1.5);
                assert.equal(api.Find("{{array.SignatureHash}}", Int32Array.of(123)), 123);
                assert.equal(client.First(), 123);
                assert.equal(api.{{array.Implementation}}(Int32Array.of(321)), 321);
                """;
        }
        else
        {
            Assert.All(methods.Values, e => Assert.Null(e.SignatureHash));
            Assert.Equal("Find", real.Implementation);
            Assert.Empty(Nodes(route).OfType<SwitchStatement>());
            calls = "assert.equal(api.Find(1.25), 1.5);";
        }
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, $$"""
                import assert from "node:assert/strict";
                import * as api from "./catalog.js";
                import * as client from "./probe.js";
                assert.equal(client.Approximate(), 1.5);
                assert.equal(api.{{money.Implementation}}([123, 0, 0, 0]).toString(), "123");
                assert.equal(api.{{money.Implementation}}(client.Large()).toString(), "9007199254740993.00");
                assert.equal(api.{{money.Implementation}}(client.Small()).toString(), "0.0000000000000000000000000001");
                assert.equal(api.{{money.Implementation}}(client.Zero())[3], -2147352576);
                {{calls}}
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task ArrayGroupRetainsEachTypedArrayAtTheBoundary()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")] public static class Probe
            {
                public static int First(int[] values) => values[0] + 1;
                public static double First(double[] values) => values[0] + 0.5;
                public static double Both() => First(new int[] { 2 }) + First(new double[] { 3.25 });
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Overloads(result, "probe.js");
        var integers = methods["int32 First(int32[])"];
        var doubles = methods["float64 First(float64[])"];
        Assert.Single(methods.Values, m => m.Name == "First");
        Assert.All(methods.Values, m => Assert.Null(m.SignatureHash));
        Assert.Empty(Nodes(Parse(result, "probe.js")).OfType<SwitchStatement>());
        var dts = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        Assert.Contains($"export function {integers.Name}(values: Int32Array): number;", dts);
        Assert.Contains($"export function {doubles.Name}(values: Float64Array): number;", dts);
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, $$"""
                import assert from "node:assert/strict";
                import * as api from "./probe.js";
                assert.equal(api.{{integers.Name}}(Int32Array.of(2)), 3);
                assert.equal(api.{{doubles.Name}}(Float64Array.of(3.25)), 3.75);
                assert.equal(api.Both(), 6.75);
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void ParameterOrderAndArityMatterButNamesAndResultTypesDoNot()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("probe.js")] public static class Probe
            {
                public static int Read() => 0;
                public static bool Read(int x, string y) => true;
                public static string Read(double a, char b) => "same";
                public static int Read(string y, double x) => 2;
                public static int Read(double x) => 1;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Overloads(result, "probe.js");
        Assert.Equal(5, methods.Count);
        Assert.Equal(4, methods.Values.Count(m => m.SignatureHash != null));
        Assert.Single(new[] { methods["bool Read(int32, string)"], methods["string Read(float64, char)"] },
            m => m.SignatureHash == null);
        var dispatch = Functions(Parse(result, "probe.js"))["Read"];
        Assert.Equal(4, Assert.Single(Nodes(dispatch).OfType<SwitchStatement>()).Cases.Count);
    }

    [Fact]
    public void ProjectedFamiliesGroupByParameterIdentityBeforeDeclarationRendering()
    {
        var result = Compile("""
            using System;
            using System.Threading.Tasks;
            using SharpJs.Web;
            namespace Left { public class Row; }
            namespace Right { public class Row; }
            [Shape] public class Options { public int Count { get; set; } }
            public class Settings : IShapeObject { public int Key { get; set; } }
            public enum Code : short { Some = 1 }
            [SharpJs.Web.String] public enum Name { First, Second }
            [Chunk("probe.js")] public static class Probe
            {
                public static int Choose(Name value) => 1;
                public static int Choose(string value) => 2;
                public static int Choose(Code value) => 3;
                public static int Choose(double value) => 4;
                public static int At(DateTime x) => 1;
                public static int At(DateOnly x) => 2;
                public static int At(SharpJs.Web.Date x) => 3;
                public static int Rows(int[] x) => 1;
                public static int Rows(SharpJs.Web.Array<string> x) => 2;
                public static int Rows(string[] x) => 3;
                public static int Decide(Options x) => 1;
                public static int Decide(Settings x) => 2;
                public static int Invoke(Action x) => 1;
                public static int Invoke(Func<int, bool> x) => 2;
                public static int WaitFor(Task<int> x) => 1;
                public static int WaitFor(SharpJs.Web.Promise<int> x) => 2;
                public static int Maybe(int? x) => 1;
                public static int Maybe(double? x) => 2;
                public static int Maybe(double x) => 3;
                public static int View(Left.Row x) => 1;
                public static int View(Right.Row x) => 2;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var methods = Overloads(result, "probe.js");
        var file = Parse(result, "probe.js");
        var functions = Functions(file);
        Assert.Equal(21, methods.Count);
        foreach (var name in new[] { "At", "Rows", "Decide", "Invoke", "WaitFor" })
        {
            Assert.Single(functions[name].Params);
            Assert.Empty(Nodes(functions[name]).OfType<SwitchStatement>());
        }
        foreach (var name in new[] { "Maybe", "View", "Choose" })
            Assert.Equal(2, Assert.Single(Nodes(functions[name]).OfType<SwitchStatement>()).Cases.Count);
        Assert.Equal(6, methods.Values.Count(m => m.SignatureHash != null));
        var names = file.Body.OfType<ExportNamedDeclaration>().Select(e =>
            Assert.IsType<FunctionDeclaration>(e.Declaration).Id!.Name);
        Assert.Equal(methods.Values.SelectMany(m => new[] { m.Name, m.Implementation }).Distinct().Order(), names.Order());
    }

    private static Dictionary<string, ExportedMember> Overloads(CompilationResult result, string path) =>
        Assert.Single(result.Reachability.Modules, m => m.OutputPath == path).Exports.Values
            .Where(e => e.CilSignature != null).ToDictionary(e => e.CilSignature!);
}
