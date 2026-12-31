using Acornima.Ast;
using Microsoft.CodeAnalysis;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Tests.Infrastructure;
using Xunit;

namespace SharpJs.Compiler.Tests.Translation;

/// <summary>独立列出可作为参数的 Jazor 类型。逐组检查 JS 入口、闭合实参和原始 CIL 实现。</summary>
public sealed class JsTypeMappingTests : TranslationTest
{
    private static readonly (string Family, string[] Types)[] Families =
    [
        ("Number", ["byte", "sbyte", "short", "ushort", "int", "uint", "float", "double", "decimal", "Half",
            "Web.Number", "Code", "long", "ulong", "nint", "nuint", "Int128", "UInt128", "LongCode"]),
        ("BigInt", ["System.Numerics.BigInteger", "Web.BigInt"]),
        ("String", ["char", "string", "Guid", "System.Text.StringBuilder", "System.Globalization.CultureInfo", "Text"]),
        ("Boolean", ["bool"]),
        ("Date", ["DateTime", "DateOnly", "Web.Date"]),
        ("Array", ["int[]", "string[,]", "Array", "Web.Array<int>", "List<int>", "List<string>", "ICollection<int>",
            "IEnumerable<int>", "IList<int>", "IReadOnlyList<string>", "IReadOnlyCollection<int>",
            "System.Collections.IList", "System.Collections.ICollection", "System.Collections.IEnumerable",
            "ReadOnlyCollection<int>", "IGrouping<int, int>", "ILookup<int, int>", "KeyValuePair<int, int>",
            "ReadOnlySpan<byte>", "Span<int>"]),
        ("Map", ["Web.Map<string, int>", "Dictionary<int, string>", "IDictionary<int, string>",
            "IReadOnlyDictionary<string, int>", "ReadOnlyDictionary<int, string>"]),
        ("Set", ["Web.Set<int>", "HashSet<int>", "ISet<int>", "IReadOnlySet<string>", "ReadOnlySet<int>"]),
        ("Promise", ["Web.Promise<int>", "Web.IPromise", "Web.IPromise<int>", "Task", "Task<int>",
            "ValueTask", "ValueTask<string>"]),
        ("Function", ["Action", "Func<int>", "Callback"]),
        ("Object", ["object", "ValueTuple", "(int, bool)", "DateTimeOffset", "TimeOnly", "TimeSpan", "Index",
            "Range", "Queue<int>", "Stack<string>", "IComparable", "IComparable<int>", "IDisposable", "IAsyncDisposable",
            "IComparer<int>", "IEqualityComparer<int>", "System.Collections.IComparer", "System.Collections.IEqualityComparer",
            "Comparer<int>", "EqualityComparer<int>", "CancellationTokenRegistration", "System.Globalization.Calendar",
            "System.Globalization.GregorianCalendar", "Options", "Web.IShapeObject"]),
        ("WeakRef", ["WeakReference", "WeakReference<Options>", "Web.WeakRef<object>"]),
        ("WeakMap", ["System.Runtime.CompilerServices.ConditionalWeakTable<Options, object>", "Web.WeakMap<object, int>"]),
        ("Error", ["Exception", "Web.Error"]),
        ("TypeError", ["ArgumentNullException", "Web.TypeError"]),
        ("globalThis.URL", ["Uri", "Web.URL"]),
        ("globalThis.AbortController", ["CancellationTokenSource", "Web.AbortController"]),
        ("globalThis.AbortSignal", ["CancellationToken", "Web.AbortSignal"])
    ];

    [Fact]
    public void AllMappedParameterFamiliesSelectOneRepresentativeEach()
    {
        var rows = Families.SelectMany(f => f.Types.Select(type => (f.Family, Type: type))).ToArray();
        var declarations = rows.Select((row, i) => $"public static int Select({row.Type} value) => {i};");
        var result = CompileApplication($$"""
            using System;
            using System.Collections.Generic;
            using System.Collections.ObjectModel;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            using Web = SharpJs.Web;
            public enum Code : byte { A }
            public enum LongCode : ulong { A }
            [Web.String] public enum Text { A }
            public delegate void Callback(string text);
            public class Options : Web.IShapeObject { public int Value { get; set; } }
            [Web.Chunk("probe.js")] public static class Probe
            {
                {{string.Join("\n", declarations)}}
            }
            """, set =>
        {
            var compiled = SharpJsCompiler.Compile(set);
            var formatter = new TypeNameFormatter(set);
            Assert.True(set.Main.TryFindType("Probe", out var probe));
            var reader = set.Main.Metadata;
            var methods = reader.GetTypeDefinition(probe).GetMethods().ToArray();
            Assert.Equal(rows.Length, methods.Length);
            for (var i = 0; i < methods.Length; i++)
            {
                var method = reader.GetMethodDefinition(methods[i]).DecodeSignature(formatter, Instantiation.Empty);
                var parameter = Assert.Single(JsCallSignature.From(method, formatter).Parameters);
                Assert.True(rows[i].Family == parameter.Family,
                    $"{rows[i].Type} should map to {rows[i].Family}, got {parameter}.");
            }
            return compiled;
        });
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var exports = Assert.Single(result.Reachability.Modules, m => m.OutputPath == "probe.js").Exports.Values.ToArray();
        Assert.Equal(rows.Length, exports.Select(e => e.Implementation).Distinct().Count());
        Assert.Equal(Families.Length, exports.Count(e => e.SignatureHash != null));
        var route = Functions(Parse(result, "probe.js"))["Select"];
        var branches = Assert.Single(Nodes(route).OfType<SwitchStatement>()).Cases;
        Assert.Equal(Families.Length, branches.Count);
        var declarationsFile = Assert.Single(result.Files, f => f.RelativePath == "probe.d.ts").Content;
        foreach (var export in exports)
            Assert.Contains($"export function {export.Implementation}(", declarationsFile);
    }

    [Fact]
    public Task WideArithmeticKeepsNativeRoundingAtTheIntermediateResult() =>
        CompareExports("""
            [SharpJs.Web.Chunk("probe.js")]
            public static class Probe
            {
                public static int Within(int x) => (int)((x + (1L << 52)) - (1L << 52));
                public static int Across(int x) => (int)((x + (1L << 53)) - (1L << 53));
            }
            """, [-1, 0, 1, 2, 3], module =>
            {
                Assert.Empty(module.Body.OfType<ImportDeclaration>());
                Assert.Empty(Nodes(module).OfType<CallExpression>());
            },
            // At 2^53 the representable positive offsets are even. Ties round to the even significand.
            new Dictionary<string, Func<int, (int Clr, int Number)>>
            {
                ["Across"] = x => (x, x switch { 1 => 0, 3 => 4, _ => x })
            });

    [Fact]
    public async Task BigIntegerAndDateTimeKeepExactCarriersWhileTicksReturnANumber()
    {
        var result = Compile("""
            using System;
            using System.Numerics;
            [SharpJs.Web.Chunk("exact.js")]
            public static class Entry
            {
                public static BigInteger Increment(BigInteger n) => n + BigInteger.One;
                public static BigInteger Difference(BigInteger x, BigInteger offset) => (x + offset) - offset;
                public static BigInteger Zero() => default;
                public static DateTime Maximum() => DateTime.MaxValue;
                public static long Ticks(DateTime date) => date.Ticks;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "exact.d.ts").Content;
        Assert.Contains("function Increment(n: bigint): bigint;", dts);
        Assert.Contains("function Zero(): bigint;", dts);
        Assert.Contains("function Maximum(): bigint;", dts);
        Assert.Contains("function Ticks(date: bigint): number;", dts);
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(directory, result, """
                import assert from "node:assert/strict";
                import { Increment, Difference, Zero, Maximum, Ticks } from "./exact.js";
                assert.equal(Increment(2n ** 160n), 2n ** 160n + 1n);
                assert.equal(Difference(1n, 2n ** 53n), 1n);
                assert.equal(Zero(), 0n);
                assert.equal(Maximum(), 3155378975999999999n);
                assert.equal(Ticks(Maximum()), Number(3155378975999999999n));
                """);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task WideIntegerOverloadsAreNumbersAndExplicitBigIntKeepsAllBits()
    {
        var result = Compile("""
            using System;
            [SharpJs.Web.Chunk("wide.js")]
            public static class Api
            {
                public static long Pick(long x) => x + 1;
                public static ulong Pick(ulong x) => x + 2;
                public static nint Pick(nint x) => x + 3;
                public static nuint Pick(nuint x) => x + 4;
                public static Int128 Pick(Int128 x) => x + 5;
                public static UInt128 Pick(UInt128 x) => x + 6;
                public static Int128[] Pair(Int128 x) => [x, default];
                public static long[] Values(long x) => [x, x + 1];
                public static SharpJs.Web.BigInt Exact(SharpJs.Web.BigInt bits) => bits;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var exports = Assert.Single(result.Reachability.Modules, m => m.OutputPath == "wide.js").Exports.Values
            .Where(item => item.Implementation.StartsWith("Pick", StringComparison.Ordinal)).ToArray();
        Assert.Equal(6, exports.Length);
        Assert.Single(exports, e => e.Implementation == "Pick");
        Assert.All(exports, e => Assert.Null(e.SignatureHash));
        var dts = Assert.Single(result.Files, f => f.RelativePath == "wide.d.ts").Content;
        foreach (var item in exports)
            Assert.Contains($"function {item.Implementation}(x: number): number;", dts);
        Assert.Contains("function Values(x: number): Float64Array;", dts);
        Assert.Contains("function Exact(bits: bigint): bigint;", dts);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as api from "./wide.js";
                const functions = Object.keys(api).filter(k => k.startsWith("Pick")).map(k => api[k]);
                for (const f of functions) assert.equal(f.length, 1);
                assert.deepEqual(functions.map(f => f(10)).sort(), [11, 12, 13, 14, 15, 16]);
                assert.deepEqual(api.Pair(42), [42, 0]);
                assert.deepEqual(api.Values(2 ** 53), Float64Array.of(2 ** 53, 2 ** 53));
                assert.equal(api.Exact(2n ** 110n + 1n), 2n ** 110n + 1n);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData("Microsoft.AspNetCore.Components", true)]
    [InlineData("Microsoft.AspNetCore.Components", false)]
    [InlineData("Ordinary", true)]
    public void SameSpellingCannotClaimAComponentAlias(string assembly, bool loadDefinition)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var library = Path.Combine(directory.FullName, assembly + ".dll");
            EmitAssembly(library, "namespace Microsoft.AspNetCore.Components; public class ChangeEventArgs;");
            var app = Path.Combine(directory.FullName, "Example.dll");
            EmitAssembly(app, false, [MetadataReference.CreateFromFile(library)], """
                public static class Probe {
                    public static void Route(Microsoft.AspNetCore.Components.ChangeEventArgs value) {}
                    public static void Route(SharpJs.Web.EventRef value) {}
                }
                """);
            if (!loadDefinition) File.Delete(library);
            using var set = AssemblySet.Open(app, [directory.FullName, TestRuntime.Directory]);
            set.LoadFile(typeof(Web.ChunkAttribute).Assembly.Location);
            var formatter = new TypeNameFormatter(set);
            Assert.True(set.Main.TryFindType("Probe", out var probe));
            var signatures = set.Main.Metadata.GetTypeDefinition(probe).GetMethods().Select(handle =>
                JsCallSignature.From(set.Main.Metadata.GetMethodDefinition(handle).DecodeSignature(formatter, Instantiation.Empty), formatter)).ToArray();
            Assert.NotEqual(signatures[0], signatures[1]);
            Assert.Null(Assert.Single(signatures[0].Parameters).Family);
            Assert.Equal("globalThis.Event", Assert.Single(signatures[1].Parameters).Family);
        }
        finally { directory.Delete(true); }
    }
}
