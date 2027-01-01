using System.Text;
using Acornima;
using Acornima.Ast;
using Microsoft.CodeAnalysis;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Emit;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Ir;
using SharpJs.Compiler.Ir.ILAst;
using static SharpJs.Compiler.Ir.MethodStructurer;
using SharpJs.Compiler.Tests.Infrastructure;
using SharpJs.NodeHost;
using Xunit;

namespace SharpJs.Compiler.Tests;

/// <summary>核对已验证的调用点、白名单实际命中、生成的表达式及传递依赖。</summary>
public sealed class WhitelistOptimizationTests : TranslationTest
{
    private const string Comparer = "System.Collections.Generic.EqualityComparer<T>";
    private const string Default = Comparer + " " + Comparer + "::get_Default()";
    private const string Equal = "instance bool " + Comparer + "::Equals(T, T)";
    private const string Hash = "instance int32 " + Comparer + "::GetHashCode(T)";
    private const string Scalars = """
        using System.Collections.Generic;
        [SharpJs.Web.Chunk("scalar.mjs")]
        public static class Scalar
        {
            public static bool Same(int a, int b) => EqualityComparer<int>.Default.Equals(a, b);
            public static int Code(int n) => EqualityComparer<int>.Default.GetHashCode(n);
        }
        """;

    private static string Close(string signature) => signature.Replace("T", "int32", StringComparison.Ordinal);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task VerifiedVectorBodyKeepsOperandOrderAndUserOperators(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Join(dir.FullName, "Vectors.dll");
            EmitAssembly(path, true, """
                using System.Numerics;
                [SharpJs.Web.Chunk("vectors.mjs")]
                public static class Vectors
                {
                    static int order;
                    static Vector2 Next(int i, float x)
                    {
                        order = order * 10 + i;
                        return new Vector2(x, i);
                    }
                    public static float Calculate(float a, float b)
                    {
                        order = 0;
                        var sum = Next(1, a) + Next(2, b);
                        return sum.X - a + sum.Y + order;
                    }
                    public static float Custom(float x, float y) =>
                        (new Other.Vector2(x, 1) + new Other.Vector2(y, 2)).X;
                }
                namespace Other
                {
                    public struct Vector2(float x, float y)
                    {
                        public float X = x, Y = y;
                        public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.X - b.X, a.Y - b.Y);
                    }
                }
                """);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            var before = new List<string>();
            var snapshot = new BaselineSnapshot(before);
            using var compilation = new CompilationSession(set, sourceMap: maps, observeBaseline: tree =>
            {
                if (tree.Method.DisplayName.StartsWith("System.Numerics.Vector2::System.Numerics.Vector2 op_Addition(",
                    StringComparison.Ordinal)) snapshot.ReadTree(tree);
            });
            var result = compilation.Emit();
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Equal(2, before.Count(row => row.Contains("Vector128::AsVector128Unsafe(System.Numerics.Vector2)")));
            Assert.Contains(before, row => row.Contains("Vector128<float32>::op_Addition("));
            Assert.Contains(before, row => row.Contains("Vector128::AsVector2("));
            var choices = result.MethodTranslations.SelectMany(t => t.Decisions).ToArray();
            Assert.Contains("ILAst whitelist: System.Numerics.Vector2 System.Numerics.Vector2::op_Addition(System.Numerics.Vector2, System.Numerics.Vector2)", choices);
            Assert.DoesNotContain(choices, choice => choice.Contains("Other.Vector2::op_Addition"));
            var entry = Parse(result, "vectors.mjs");
            var vector = Assert.Single(Nodes(entry).OfType<ClassDeclaration>(), node => node.Id?.Name == "Vector2");
            var method = Assert.Single(Nodes(vector).OfType<MethodDefinition>(),
                node => node.Key is Identifier { Name: "op_Addition" });
            Assert.Equal(2, MemberCalls(method, "fround").Count());
            Assert.Empty(MemberCalls(method, "AsVector128Unsafe"));
            Assert.Equal(2, Calls(Functions(entry)["Calculate"], "Next").Count());
            Assert.Equal(result.Files.ToArray(), SharpJsCompiler.Compile(set, sourceMap: maps).Files.ToArray());
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Calculate, Custom } from "./vectors.mjs";
                assert.equal(Calculate(2, 3), 18);
                assert.equal(Calculate(16777216, 1), 15);
                assert.equal(Custom(7, 2), 5);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ScalarConsumersEliminateTheLastImportAfterVerification(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Scalar.dll");
            EmitAssembly(path, true, Scalars);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            var before = new List<string>();
            using var compilation = new CompilationSession(set, sourceMap: maps,
                observeBaseline: new BaselineSnapshot(before).ReadTree);
            var result = compilation.Emit();
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Contains(before, s => s.Contains(Close(Equal)));
            Assert.Contains(before, s => s.Contains(Close(Hash)));
            Assert.Equal(2, before.Count(s => s.Contains(Close(Default))));
            Assert.Equal(new[] { Close(Equal), Close(Hash) }.Order(StringComparer.Ordinal),
                result.MethodTranslations.SelectMany(t => t.Decisions)
                    .Where(s => s.StartsWith("ILAst whitelist: ", StringComparison.Ordinal))
                    .Select(s => s["ILAst whitelist: ".Length..]).Order(StringComparer.Ordinal));
            Assert.Equal(result.Files.ToArray(), SharpJsCompiler.Compile(set, sourceMap: maps).Files.ToArray());
            Assert.Empty(result.GeneratedModules.Paths);
            Assert.Empty(result.ModuleDependencies);
            var functions = Functions(Parse(result, "scalar.mjs"));
            Assert.True(Assert.Single(Nodes(functions["Same"]).OfType<ReturnStatement>()).Argument is
                BinaryExpression { Operator: Operator.StrictEquality, Left: Identifier { Name: "a" }, Right: Identifier { Name: "b" } });
            Assert.True(Assert.Single(Nodes(functions["Code"]).OfType<ReturnStatement>()).Argument is
                BinaryExpression { Operator: Operator.BitwiseOr, Left: Identifier { Name: "n" }, Right: NumericLiteral { Value: 0 } });
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Same, Code } from "./scalar.mjs";
                for (const n of [-2147483648, -1, 0, 1, 2147483647]) {
                    assert.equal(Same(n, n), true);
                    assert.equal(Same(n, ~n), false);
                    assert.equal(Code(n), n);
                }
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task IntegerOrderEliminatesTheDefaultFactoryWithoutNarrowingTheDifference()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("order.mjs")]
            public static class Order
            {
                public static int Narrow(short x, short y) => Comparer<short>.Default.Compare(x, y);
                public static int Signed(int x, int y) => Comparer<int>.Default.Compare(x, y);
                public static int Unsigned(uint x, uint y) => Comparer<uint>.Default.Compare(x, y);
                public static int Wide(long x, long y) => Comparer<long>.Default.Compare(x, y);
                public static int High(ulong x, ulong y) => Comparer<ulong>.Default.Compare(x, y);
                public static int Large(Int128 x, Int128 y) => Comparer<Int128>.Default.Compare(x, y);
                public static int Top(UInt128 x, UInt128 y) => Comparer<UInt128>.Default.Compare(x, y);
                public static bool Same(Int128 x, Int128 y) => EqualityComparer<Int128>.Default.Equals(x, y);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Empty(result.GeneratedModules.Paths);
        Assert.Empty(result.ModuleDependencies);
        var module = Parse(result, "order.mjs");
        Assert.Empty(Calls(module, "DefaultComparer"));
        Assert.Equal(8, result.MethodTranslations.Count(t => t.CompletedStages.Contains("WhitelistOptimization")));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./order.mjs";
                assert.equal(p.Narrow(32767, -32768), 65535);
                assert.equal(p.Narrow(-32768, 32767), -65535);
                assert.equal(p.Signed(-2147483648, 2147483647), -1);
                assert.equal(p.Signed(2147483647, -2147483648), 1);
                assert.equal(p.Unsigned(4294967295, 0), 1);
                assert.equal(p.Unsigned(2147483647, 2147483648), -1);
                assert.equal(p.Signed(0, 0), 0);
                for (const [compare, high] of [[p.Wide, 1n << 60n], [p.High, 1n << 63n],
                                               [p.Large, 1n << 125n], [p.Top, 1n << 127n]]) {
                    assert.equal(compare(high, high - 1n), 1);
                    assert.equal(compare(high, high + 1n), -1);
                    assert.equal(compare(high, high), 0);
                }
                assert.equal(p.Wide(-(1n << 63n), 1n), -1);
                assert.equal(p.Large(-(1n << 127n), 1n), -1);
                assert.equal(p.Same(1n << 111n, (1n << 111n) + 1n), false);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public async Task DefaultOrderKeepsSideEffectsNullableValuesAndReceiverIdentity()
    {
        var result = Compile("""
            using System;
            using System.Collections.Generic;
            [SharpJs.Web.Chunk("order.mjs")]
            public static class Order
            {
                private static int trace;
                private static long Read(int step)
                {
                    trace = trace * 10 + step;
                    return (1L << 58) + step;
                }
                public static int Run()
                {
                    trace = 0;
                    int result = Comparer<long>.Default.Compare(Read(1), Read(2));
                    return trace * 10 + result;
                }
                public static bool Cached() => ReferenceEquals(Comparer<long>.Default, Comparer<long>.Default);
                public static int Maybe(long? a, long? b) => Comparer<long?>.Default.Compare(a, b);
                public static int Float(double a, double b) => Comparer<double>.Default.Compare(a, b);
                public static int Money(decimal a, decimal b) => Comparer<decimal>.Default.Compare(a, b);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var functions = Functions(Parse(result, "order.mjs"));
        Assert.Equal(2, Calls(functions["Run"], "Read").Count());
        Assert.Equal(2, Calls(functions["Cached"], "DefaultComparer").Count());
        foreach (var name in new[] { "Maybe", "Float", "Money" })
            Assert.Single(Calls(functions[name], "DefaultComparer"));
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./order.mjs";
                assert.equal(p.Run(), 119);
                assert.ok(p.Cached());
                assert.equal(p.Maybe(0n, null), 1);
                assert.equal(p.Maybe(null, 0n), -1);
                assert.equal(p.Maybe(null, null), 0);
                assert.equal(p.Float(NaN, -Infinity), -1);
                assert.equal(p.Float(NaN, NaN), 0);
                assert.equal(p.Money([12,0,0,65536], [120,0,0,131072]), 0);
                assert.equal(p.Money([10,0,0,0], [2,0,0,0]), 1);
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void ScalarProjectionRequiresBothResolvedDeclarationsAndExactOperandOrder()
    {
        var rules = WhiteList.CreateOptimizations();
        var equal = Assert.Single(rules.Candidates, c => c.Signature == Equal);
        var hash = Assert.Single(rules.Candidates, c => c.Signature == Hash);
        void Check(OptimizationCandidate candidate, bool expected, string? exclude = null, string? scope = null)
        {
            var entries = new OptimizationDeclarations { Candidates = { candidate } };
            if (exclude != null) entries.Exclusions.Add(new(exclude, scope, "excluded"));
            var result = CompileApplication(Scalars, set =>
            {
                using var session = new CompilationSession(set, declarations: new OptimizationIndex(entries));
                return session.Emit();
            });
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var actual = result.MethodTranslations.SelectMany(t => t.Decisions)
                .Where(s => s.StartsWith("ILAst whitelist: ", StringComparison.Ordinal));
            Assert.Equal(expected ? ["ILAst whitelist: " + Close(candidate.Signature)] : Array.Empty<string>(), actual);
            var calls = Calls(Parse(result, "scalar.mjs"), "DefaultComparer");
            Assert.Equal(expected ? 1 : 2, calls.Count());
        }
        foreach (var candidate in new[] { equal, hash })
        {
            Check(candidate, true);
            Check(candidate with { Producer = candidate.Producer with { Signature = "" } }, false);
            Check(candidate with { Producer = candidate.Producer with { Assembly = "Other" } }, false);
            Check(candidate, true, Default, "Unrelated");
            Check(candidate, false, Default);
            Check(candidate, false, Close(Default), typeof(int).Assembly.GetName().Name);
            Check(candidate, false, candidate.Signature);
            Check(candidate, false, Close(candidate.Signature));
        }
        foreach (var operation in Enum.GetValues<ScalarRewrite>())
        {
            if (operation != equal.Rewrite) Check(equal with { Rewrite = operation }, false);
            if (operation != hash.Rewrite) Check(hash with { Rewrite = operation }, false);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ConstantIntegerFormatsReuseInterpolationAndKeepEvaluationOrder(bool maps)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Text.dll");
            EmitAssembly(path, true, """
                [SharpJs.Web.Chunk("text.mjs")]
                public static class Text
                {
                    private static int count;
                    private static int Next() => ++count;
                    public static string Small(sbyte v) => v.ToString("X4");
                    public static string Wide(long v) => v.ToString("x");
                    public static string Pad(int n) => n.ToString("D4");
                    public static string Repeated() => Next().ToString("D2") + $"{Next():D3}";
                    public static string Mixed(short s, uint u, long n) => $"[{s,-8:X4}] {u:D6}/{n:B4}";
                }
                """);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            var before = new List<string>();
            using var compilation = new CompilationSession(set, sourceMap: maps,
                observeBaseline: new BaselineSnapshot(before).ReadTree);
            var result = compilation.Emit();
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            const string method = "instance string System.Int32::ToString(string)";
            Assert.Contains(before, row => row.Contains(method));
            Assert.Contains("ILAst whitelist: " + method, result.MethodTranslations.SelectMany(t => t.Decisions));
            Assert.Empty(result.GeneratedModules.Paths);
            Assert.Empty(result.ModuleDependencies);
            Assert.Empty(Parse(result, "text.mjs").Body.OfType<ImportDeclaration>());
            Assert.Equal(result.Files.ToArray(), SharpJsCompiler.Compile(set, sourceMap: maps).Files.ToArray());
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as t from "./text.mjs";
                assert.equal(t.Small(-1), "00FF");
                assert.equal(t.Wide(-1n), "ffffffffffffffff");
                assert.equal(t.Pad(-23), "-0023");
                assert.equal(t.Pad(-2147483648), "-2147483648");
                assert.equal(t.Repeated(), "01002");
                assert.equal(t.Repeated(), "03004");
                assert.equal(t.Mixed(-1, 8, 3n), "[FFFF    ] 000008/0011");
                """);
        }
        finally { dir.Delete(true); }
    }

    private const string Selection = """
        using SharpJs.Web;
        [Chunk("select.js")]
        public static class Selection
        {
            public static int Pick(int a, int b) => System.Math.Max(a, b);
        }
        """;

    [Fact]
    public async Task AddingOneDeclarationOptimizesOnlyTheProvenOverload()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "Ranking.dll");
            EmitAssembly(path, true, """
                internal static class Rank
                {
                    public static int Best(int a, int b) => a >= b ? a : b;
                    public static long Best(long a, long b) => a >= b ? a : b;
                }
                [SharpJs.Web.Chunk("scores.js")]
                public static class Scores
                {
                    public static int Pick(int a, int b) => Rank.Best(a, b);
                    public static long Wide(long a, long b) => Rank.Best(a, b);
                    public static int Min(int a, int b) => System.Math.Min(a, b);
                }
                """);
            // 模拟在编译器之外给生产模块增加一行。两个版本均使用完整的内置索引。
            var producer = Path.Combine(dir.FullName, "Rules.dll");
            ProducerFixture.Emit(producer, """
                using SharpJs.BCL.Contracts;
                internal static class RankingRules
                {
                    [Jazor(Op.Inline, "int32 Rank::Best(int32, int32)", TargetAssembly = "Ranking",
                        Optimize = ScalarRewrite.SelectGreater, DifferentialCase = "Scores.Pick")]
                    public static extern int Best(int a, int b);
                }
                """);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            var original = SharpJsCompiler.Compile(set);
            var extended = ProducerFixture.CompileWithProducer(set, producer);
            Assert.True(original.Success, string.Join("\n", original.Diagnostics));
            Assert.True(extended.Success, string.Join("\n", extended.Diagnostics));
            Assert.Equal(original.Diagnostics.ToArray(), extended.Diagnostics.ToArray());
            Assert.Equal(original.Reachability.Methods.Select(m => (m.Assembly.Name, m.DisplayName, m.Inst.Key)),
                extended.Reachability.Methods.Select(m => (m.Assembly.Name, m.DisplayName, m.Inst.Key)));
            Assert.Equal(FileOf(original, "scores.d.ts"), FileOf(extended, "scores.d.ts"));
            AssertStaticMethod(original, "scores.js", "Rank::int32 Best(int32, int32)", emitted: true);
            AssertStaticMethod(extended, "scores.js", "Rank::int32 Best(int32, int32)", emitted: false);
            Assert.Contains("return a >= b ? a : b;", FileOf(extended, "scores.js"));
            Assert.Contains("ILAst whitelist: int32 Rank::Best(int32, int32)",
                extended.MethodTranslations.SelectMany(t => t.Decisions));
            Assert.True(ScriptBytes(extended) < ScriptBytes(original));
            foreach (var result in new[] { original, extended })
            {
                AssertStaticMethod(result, "scores.js", "Rank::int64 Best(int64, int64)", emitted: true);
                Assert.Contains("return a <= b ? a : b;", FileOf(result, "scores.js"));
                Assert.Empty(result.ModuleDependencies);
                await Execute(dir, result, """
                    import assert from "node:assert/strict";
                    import { Pick, Wide, Min } from "./scores.js";
                    for (const a of [-2147483648, 0, 2147483647]) {
                        for (const b of [-2147483648, 0, 2147483647]) {
                            assert.equal(Pick(a, b), Math.max(a, b));
                            assert.equal(Wide(a, b), Math.max(a, b));
                            assert.equal(Min(a, b), Math.min(a, b));
                        }
                    }
                    """);
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void ImportCandidateMustReferToTheAttachedImageAndMethod()
    {
        const string key = "int32 System.Math::Max(int32, int32)";
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Selection.dll");
            EmitAssembly(path, Selection);
            var producer = Path.Combine(directory.FullName, "Producer.dll");
            ProducerFixture.Emit(producer, """
                using SharpJs.BCL.Contracts;
                [SharpJs.Web.Chunk("ops/selection.js")]
                internal static class Mapping
                {
                    [Jazor(Op.Import, "int32 System.Math::Max(int32, int32)",
                        Optimize = ScalarRewrite.SelectGreater, DifferentialCase = "MathOps.MinMax")]
                    public static int Pick(int a, int b) => a >= b ? a : b;
                }
                """);
            using var inputs = AssemblySet.Open(path, [TestRuntime.Directory]);
            var valid = Assert.Single(ProducerFixture.Read(inputs, inputs.LoadFile(producer)).Optimizations.Candidates,
                c => c.Signature == key);
            CompilationResult Translate(OptimizationCandidate candidate)
            {
                using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
                var image = set.LoadFile(producer);
                var table = BindingScanner.LoadBuiltIns(set, []).AttachProducer(set, image, out _);
                var index = new OptimizationIndex(new() { Candidates = { candidate } });
                using var compilation = new CompilationSession(set, declarations: index, bindings: table);
                return compilation.Emit();
            }
            Assert.Contains(Translate(valid).MethodTranslations, t => t.CompletedStages.Contains("WhitelistOptimization"));
            foreach (var stale in new[] { valid with { Producer = valid.Producer with { Type = "Other" } },
                                          valid with { Producer = valid.Producer with { Name = "Missing" } } })
            {
                var result = Translate(stale);
                Assert.True(result.Success, string.Join("\n", result.Diagnostics));
                Assert.Contains("ops/selection.js", FileOf(result, "select.js"));
                Assert.DoesNotContain(result.MethodTranslations, t => t.CompletedStages.Contains("WhitelistOptimization"));
            }
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void InlineAdapterDoesNotAuthorizeAnImplicitOptimization()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var producer = Path.Combine(directory.FullName, "Inline.dll");
            ProducerFixture.Emit(producer, """
                using SharpJs.BCL.Contracts;
                internal static class Flags
                {
                    [Jazor(Op.Inline, "bool System.Double::IsNaN(float64)", "Number.isNaN(__arg1)",
                        DifferentialCase = "MathOps.DoubleFlags")]
                    public static extern bool Test(double x);
                }
                """);
            var path = Path.Combine(directory.FullName, "Flags.dll");
            EmitAssembly(path, """
                [SharpJs.Web.Chunk("flags.js")]
                public static class Flags { public static bool Test(double x) => double.IsNaN(x); }
                """);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            var result = ProducerFixture.CompileWithProducer(set, producer);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.DoesNotContain(result.MethodTranslations, t => t.CompletedStages.Contains("WhitelistOptimization"));
            Assert.Contains("Number.isNaN(", FileOf(result, "flags.js"));
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public void ExclusionsMatchBothClosedAndOpenSignaturesWithinTheActualAssembly()
    {
        const string open = "generic<1> T System.Array::Pick(T, T)";
        const string closed = "generic<1> int32 System.Array::Pick(int32, int32)";
        const string other = "generic<1> int64 System.Array::Pick(int64, int64)";
        using var set = AssemblySet.Open(typeof(object).Assembly.Location);
        Assert.True(set.Main.TryFindType("System.Array", out var handle));
        var scope = WhiteListLookup.Scope(set, set.Main.DefinitionType(handle));
        var rules = new OptimizationDeclarations();
        var candidate = new OptimizationCandidate(open, null, ScalarRewrite.SelectGreater, "example", new("Library", "Ops", "Pick", open));
        rules.Candidates.Add(candidate);
        rules.Exclusions.Add(new(open, "Unrelated", null));
        rules.Exclusions.Add(new(closed, set.Main.Name.ToLowerInvariant(), "only int"));
        var index = new OptimizationIndex(rules);
        Assert.Null(index.Find(scope, closed));
        Assert.Same(candidate, index.Find(scope, other));
        Assert.Null(index.Find(scope, "generic<1> int64 System.Array::Pick(int64, int32)"));
        Assert.Null(index.Find(scope with { IsFramework = false }, other));

        rules.Candidates.Add(candidate with { Signature = other, TargetAssembly = set.Main.Name });
        rules.Candidates.Add(candidate with { Signature = other, TargetAssembly = "Vendor" });
        rules.Exclusions.Add(new(open, null, "all framework instances"));
        var excluded = new OptimizationIndex(rules);
        Assert.Null(excluded.Find(scope, other));
        Assert.Equal("all framework instances", excluded.Exclusion(scope, other)?.Note);
        Assert.Null(excluded.Find(scope with { IsFramework = false }, other));
        Assert.Equal(other, excluded.Find(new("Vendor", false), other)?.Signature);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VerifiedSelectionLeavesOnlyTheEntryModule(bool sourceMap)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Selection.dll");
            EmitAssembly(path, true, Selection);
            using var set = AssemblySet.Open(path, [directory.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set, sourceMap: sourceMap);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Equal(result.Files.ToArray(), SharpJsCompiler.Compile(set, sourceMap: sourceMap).Files.ToArray());
            var entry = Assert.Single(result.MethodTranslations, t => t.Assembly == "Selection");
            Assert.Equal("WhitelistOptimization", entry.CompletedStages.Last());
            Assert.Contains("ILAst whitelist: int32 System.Math::Max(int32, int32)", entry.Decisions);
            Assert.Equal(sourceMap, result.Files.Any(f => f.RelativePath == "select.js.map"));
            Assert.DoesNotContain(result.Reachability.BoundReferences, b => b.FullSignature.Contains("System.Math::Max"));
            Assert.Equal("ILSpy", Assert.Single(result.MethodTranslations, t => t.Assembly == "System.Private.CoreLib").Provider);
            Assert.Empty(result.ModuleDependencies);
            Assert.DoesNotContain("class ", FileOf(result, "select.js"));
            Assert.Empty(result.GeneratedModules.Paths);
            Assert.Contains("return a >= b ? a : b;", FileOf(result, "select.js"));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task VerifiedStringOperationsKeepOperandOrderAndGuardUnknownReceivers()
    {
        var result = Compile("""
            [SharpJs.Web.Chunk("text.mjs")]
            public static class Text
            {
                static int count;
                static string Read() => ++count == 1 ? "ab" : "c";
                public static bool Ordered() => Read() + Read() == "abc" && count == 2;
                public static bool Same(string a, string b) => a == b;
                public static int Length(string a, string b) => (a + b).Length;
                public static int Three(string a, string b, string c) => string.Concat(a, b, c).Length;
                public static string Four(string a, string b, string c, string d) => string.Concat(a, b, c, d);
                public static int Unknown(string a) => a.Length;
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var decisions = result.MethodTranslations.SelectMany(t => t.Decisions)
            .Where(d => d.StartsWith("ILAst whitelist:", StringComparison.Ordinal)).ToArray();
        Assert.Contains("ILAst whitelist: string System.String::Concat(string, string)", decisions);
        Assert.Contains("ILAst whitelist: bool System.String::op_Equality(string, string)", decisions);
        Assert.Contains("ILAst whitelist: string System.String::Concat(string, string, string)", decisions);
        Assert.Contains("ILAst whitelist: string System.String::Concat(string, string, string, string)", decisions);
        Assert.Equal(3, decisions.Count(d => d == "ILAst whitelist: instance int32 System.String::get_Length()"));
        var functions = Functions(Parse(result, "text.mjs"));
        Assert.Empty(Nodes(functions["Ordered"]).OfType<ArrowFunctionExpression>());
        Assert.Empty(Nodes(functions["Three"]).OfType<CallExpression>());
        Assert.Empty(Nodes(functions["Four"]).OfType<CallExpression>());
        Assert.Contains(Nodes(functions["Length"]), n => n is MemberExpression
            { Property: Identifier { Name: "length" }, Object: NonLogicalBinaryExpression { Operator: Operator.Addition } });
        Assert.Contains(Nodes(functions["Unknown"]), n => n is MemberExpression
            { Property: Identifier { Name: "length" }, Object: CallExpression { Callee: Identifier { Name: "EnsureNotNull" } } });
        Assert.DoesNotContain(result.Files, f => f.RelativePath == "bcl/StringModule.js");
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import { Ordered, Same, Length, Three, Four, Unknown } from "./text.mjs";
                assert.equal(Ordered(), true);
                assert.equal(Same(undefined, null), true);
                assert.equal(Same(null, ""), false);
                assert.equal(Length(null, undefined), 0);
                assert.equal(Length("a", "🌊"), 3);
                assert.equal(Three(null, "abc", "🌊"), 5);
                assert.equal(Four("a", null, undefined, "d"), "ad");
                assert.equal(Four("a", "b", "c", "d"), "abcd");
                assert.equal(Unknown(""), 0);
                assert.throws(() => Unknown(null), e => e.name === "System.NullReferenceException");
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void EachSignedOverloadTakesItsOwnProvenRewrite()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("compare.js")]
            public static class Compare
            {
                public static int Smaller(int a, int b) => System.Math.Min(a, b);
                public static int Larger(int a, int b) => System.Math.Max(a, b);
                public static long SmallerLong(long a, long b) => System.Math.Min(a, b);
                public static long LargerLong(long a, long b) => System.Math.Max(a, b);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var decisions = result.MethodTranslations.SelectMany(t => t.Decisions)
            .Where(d => d.StartsWith("ILAst whitelist:", StringComparison.Ordinal)).Order(StringComparer.Ordinal);
        Assert.Equal([
            "ILAst whitelist: int32 System.Math::Max(int32, int32)",
            "ILAst whitelist: int32 System.Math::Min(int32, int32)",
            "ILAst whitelist: int64 System.Math::Max(int64, int64)",
            "ILAst whitelist: int64 System.Math::Min(int64, int64)"
        ], decisions);
        Assert.Empty(result.ModuleDependencies);
    }

    [Fact]
    public async Task SameSignatureFromBusinessAssemblyRetainsItsOwnBody()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var library = Path.Combine(directory.FullName, "Business.dll");
            var path = Path.Combine(directory.FullName, "Entry.dll");
            EmitAssembly(library, """
                namespace System;
                public static class Math
                {
                    public static int Abs(int x) => x + 100;
                    // 同一签名、同一方法体证明，只有目标程序集不同。
                    public static int Max(int a, int b) => a >= b ? a : b;
                }
                """);
            var local = MetadataReference.CreateFromFile(library, new MetadataReferenceProperties(aliases: ["local"]));
            EmitAssembly(path, false, [local], """
                extern alias local;
                using SharpJs.Web;
                [Chunk("identity.mjs")]
                public static class Entry
                {
                    public static int Framework(int x) => System.Math.Abs(x);
                    public static int SameName(int x) => local::System.Math.Abs(x);
                    public static int Original(int a, int b) => local::System.Math.Max(a, b);
                    public static int Candidate(int a, int b) => System.Math.Max(a, b);
                }
                """);
            var cancellation = TestContext.Current.CancellationToken;
            using var set = AssemblySet.Open(path, [directory.FullName, TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Equal(2, result.MethodTranslations.Count(t => t.Assembly == "Business"));
            var rewritten = result.MethodTranslations.Where(t => t.CompletedStages.Contains("WhitelistOptimization"));
            Assert.Contains("Candidate", Assert.Single(rewritten).Method);
            var output = directory.CreateSubdirectory("output");
            result.WriteTo(output.FullName);
            var check = Path.Combine(output.FullName, "check.mjs");
            await File.WriteAllTextAsync(check, """
                import assert from "node:assert/strict";
                import * as entry from "./identity.mjs";
                assert.equal(entry.SameName(-7), 93);
                assert.equal(entry.Framework(-7), 7);
                assert.throws(() => entry.Framework(-2147483648), e => e.name === "System.OverflowException");
                assert.equal(entry.Original(3, 8), 8);
                assert.equal(entry.Candidate(3, 8), 8);
                """, cancellation);
            var node = await NodeHostClient.RunFileAsync(check, cancellationToken: cancellation);
            Assert.True(node.ExitCode == 0, node.Stderr);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void UnlistedScalarOverloadsUseCoreLibBodiesAndRequireAnImplementationAssembly()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Scalar.dll");
            EmitAssembly(path, """
                using SharpJs.Web;
                [Chunk("scalar.js")]
                public static class Scalar
                {
                    public static uint Max(uint a, uint b) => System.Math.Max(a, b);
                    public static uint Min(uint a, uint b) => System.Math.Min(a, b);
                }
                """);
            using var set = AssemblySet.Open(path, [TestRuntime.Directory]);
            var result = SharpJsCompiler.Compile(set);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            var bodies = result.MethodTranslations.Where(t => t.Assembly == "System.Private.CoreLib").ToArray();
            Assert.Equal(2, bodies.Length);
            Assert.All(bodies, t =>
            {
                Assert.True(t.Structured);
                Assert.Equal("ILSpy", t.Provider);
                Assert.DoesNotContain("WhitelistOptimization", t.CompletedStages);
            });
            var script = FileOf(result, "scalar.js");
            AssertStaticMethod(result, "scalar.js", "System.Math::uint32 Max(uint32, uint32)", emitted: true);
            AssertStaticMethod(result, "scalar.js", "System.Math::uint32 Min(uint32, uint32)", emitted: true);
            Assert.DoesNotContain("constructor(", script);
            Assert.Empty(result.GeneratedModules.Paths);

            using var unresolved = AssemblySet.Open(path);
            var missing = SharpJsCompiler.Compile(unresolved);
            Assert.Empty(missing.Files);
            Assert.Contains(missing.Diagnostics, d => d.Id == "SJS0009" &&
                d.Message.Contains("System.Math::Max(uint32, uint32)") && d.Message.Contains("IL_"));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task NativeHyperbolicFunctionsPreserveSpecialValuesAndBoundKnownRoundingDifferences()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("native.js")]
            public static class Native
            {
                public static double CoshInverse(double x) => System.Math.Acosh(x);
                public static double TanhInverse(double x) => System.Math.Atanh(x);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        Assert.Empty(result.GeneratedModules.Paths);
        var script = Assert.Single(result.Files, f => f.RelativePath == "native.js").Content;
        Assert.Contains("Math.acosh(x)", script);
        Assert.Contains("Math.atanh(x)", script);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            // 这两个输入的 V8 与 CoreCLR 结果可能只差一个可表示的 double。
            static string Adjacent(double value) => FormattableString.Invariant(
                $"[{Math.BitDecrement(value):R}, {value:R}, {Math.BitIncrement(value):R}]");
            await Execute(dir, result, $$"""
                import assert from "node:assert/strict";
                import { CoshInverse, TanhInverse } from "./native.js";
                for (const x of [-Infinity, -2, -1, -.5, -0, 0, .5, 1, 2, Infinity, NaN]) {
                    assert.equal(CoshInverse(x), Math.acosh(x));
                    assert.equal(TanhInverse(x), Math.atanh(x));
                }
                assert.ok({{Adjacent(Math.Acosh(2))}}.includes(CoshInverse(2)));
                assert.ok({{Adjacent(Math.Atanh(.5))}}.includes(TanhInverse(.5)));
                """);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void UnmappedNativeCallReportsTheActualNativeBoundary()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("native.js")]
            public static class Native
            {
                public static float Invoke(float x) => System.MathF.Acosh(x);
            }
            """);
        Assert.Empty(result.Files);
        var diagnostic = Assert.Single(result.Diagnostics, d => d.Id == "SJS0009");
        Assert.Contains("System.MathF::Acosh", diagnostic.Message);
        Assert.Contains("IL_", diagnostic.Message);
        Assert.Contains("无可读取的托管 IL 方法体", diagnostic.Message);
    }

    [Fact]
    public void EffectfulOperandsRetainOnlyTheStillReferencedFunction()
    {
        var result = Compile("""
            using SharpJs.Web;
            [Chunk("select.js")]
            public static class Selection
            {
                private static int value;
                private static int Next() => ++value;
                public static int Both(int a, int b) => System.Math.Min(a, b) + System.Math.Max(a, b);
                public static int SideEffects() => System.Math.Max(Next(), Next());
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var script = FileOf(result, "select.js");
        Assert.Contains("a >= b ? a : b", script);
        Assert.Contains("a <= b ? a : b", script);
        Assert.Contains("(Next(), Next())", script);
        AssertStaticMethod(result, "select.js", "System.Math::int32 Max(int32, int32)", emitted: true);
        AssertStaticMethod(result, "select.js", "System.Math::int32 Min(int32, int32)", emitted: false);
        Assert.Empty(result.ModuleDependencies);
    }

    [Theory]
    [InlineData("Discard", true)]
    [InlineData("Reject", false)]
    public void ExplicitPolicyDistinguishesExclusionFromRejection(string operation, bool allowed)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Selection.dll");
            var rules = Path.Combine(directory.FullName, "Rules.dll");
            EmitAssembly(path, Selection);
            ProducerFixture.Emit(rules, $$"""
                using SharpJs.BCL.Contracts;
                internal static class Rules
                {
                    [Jazor(Op.{{operation}}, "int32 System.Math::Max(int32, int32)", Note = "policy for int32 only")]
                    public static extern int Pick(int a, int b);
                    [Jazor(Op.Reject, "int64 System.Math::Max(int64, int64)", Note = "unreachable overload")]
                    public static extern long Pick(long a, long b);
                }
                """);
            using var set = AssemblySet.Open(path, [directory.FullName, TestRuntime.Directory]);
            var result = ProducerFixture.CompileWithProducer(set, rules);
            Assert.Equal(allowed, result.Success);
            Assert.DoesNotContain(result.MethodTranslations, t => t.CompletedStages.Contains("WhitelistOptimization"));
            if (allowed)
            {
                Assert.Empty(result.Diagnostics);
                AssertStaticMethod(result, "select.js", "System.Math::int32 Max(int32, int32)", emitted: true);
            }
            else
            {
                Assert.Empty(result.Files);
                var diagnostic = Assert.Single(result.Diagnostics);
                Assert.Equal("SJS0009", diagnostic.Id);
                Assert.Contains("policy for int32 only", diagnostic.Message);
                Assert.Contains("IL_", diagnostic.Message);
            }
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("SelectLesser")]
    [InlineData("Equal")]
    [InlineData("IsNaN")]
    [InlineData("HashInt32")]
    public void UnprovenCandidatePreservesTheActualImport(string candidate)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(directory.FullName, "Custom.dll");
            ProducerFixture.Emit(path, $$"""
                using SharpJs.BCL.Contracts;
                [SharpJs.Web.Chunk("ops/selection.js")]
                public static class Mapping
                {
                    [Jazor(Op.Import, "int32 System.Math::Max(int32, int32)", Optimize = ScalarRewrite.{{candidate}},
                        DifferentialCase = "MathOps.MinMax")]
                    public static int Pick(int a, int b) => a >= b ? a : b;
                }
                """);
            var result = ProducerFixture.CompileWithProducer(Selection, path);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics));
            Assert.Empty(result.Diagnostics);
            Assert.Contains("ops/selection.js", FileOf(result, "select.js"));
            Assert.DoesNotContain(result.MethodTranslations, m => m.CompletedStages.Contains("WhitelistOptimization"));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private static string FileOf(CompilationResult result, string path) =>
        Assert.Single(result.Files, f => f.RelativePath == path).Content;

    private static int ScriptBytes(CompilationResult result) => result.Files
        .Where(f => Path.GetExtension(f.RelativePath) is ".js" or ".mjs")
        .Sum(f => Encoding.UTF8.GetByteCount(f.Content));

    [Fact]
    public void NestedScalarRewritesRequireMatchingOperandAndResultRepresentations()
    {
        var result = CompileApplication("""
            [SharpJs.Web.Chunk("case.js")]
            public static class Select
            {
                public static bool Check(double value) => double.IsNaN(value);
                public static long Maximum(long a, long b) => System.Math.Max(a, b);
            }
            """, set =>
        {
            // 优化会原地改写调用。保存已验证的调用对象，避免从最终表达式反推改写前的目标。
            var inputs = new List<(StructuredMethodIr Tree, BoundCall Target)>();
            using var session = new CompilationSession(set, observeBaseline: method =>
            {
                if (!method.Method.DisplayName.StartsWith("Select::", StringComparison.Ordinal)) return;
                var instruction = Assert.IsType<Instruction>(Assert.Single(Assert.Single(method.Blocks).Exit.Children));
                inputs.Add((method, Assert.IsType<BoundCall>(instruction.Operation)));
            });
            var compilation = session.Emit();
            Assert.True(compilation.Success, string.Join("\n", compilation.Diagnostics));
            var check = Assert.Single(inputs, m => m.Tree.Parameters.Length == 1);
            var maximum = Assert.Single(inputs, m => m.Tree.Parameters.Length == 2);
            static Instruction Literal(StackType type, object value) => new(new BoundLoadConst(type, value), type, [], null);

            void Verify((StructuredMethodIr Tree, BoundCall Target) input, bool expected,
                StackType type, bool facts, params ILInstruction[] operands)
            {
                var (original, target) = input;
                var call = new Instruction(target, type, operands, null);
                var region = new ContainerValue(new ReturnValue(call), type, null);
                var tree = new StructuredMethodIr(original.Method)
                {
                    Body = new ReturnValue(region),
                    Bindings = facts ? original.Bindings : null
                };
                var pass = new WhitelistOptimization(OptimizationIndex.BuiltIns);
                pass.Run(tree);
                pass.Run(tree);
                Assert.Equal(expected ? 1 : 0, tree.Rewrites);
                if (expected) Assert.IsType<IrInlineCallTarget>(Assert.IsType<BoundCall>(call.Operation).Target);
                else Assert.Same(target, call.Operation);
            }

            var d = Literal(StackType.Float64, double.NaN);
            var n = Literal(StackType.Int64, long.MinValue);
            var other = Literal(StackType.Int64, 5L);
            Verify(check, true, StackType.Int32, true, d);
            Verify(check, false, StackType.Int32, false, d);
            Verify(check, false, StackType.Int32, true);
            Verify(check, false, StackType.Int32, true, n);
            Verify(check, false, StackType.Int64, true, d);
            Verify(maximum, true, StackType.Int64, true, n, other);
            Verify(maximum, false, StackType.Int64, true, d, other);
            Verify(maximum, false, StackType.Int64, true, n, d);
            Verify(maximum, false, StackType.Int32, true, n, other);
            Verify(maximum, false, StackType.Int64, true, n);
            return compilation;
        });
        Assert.Equal(2, result.MethodTranslations.Count(m => m.CompletedStages.Contains("WhitelistOptimization")));
    }

    [Fact]
    public async Task SelectionUsesTheVerifiedComparisonDomainForEachDeclaredWidth()
    {
        var result = Compile("""
            using System;

            [SharpJs.Web.Chunk("probe.js")]
            public static class Api
            {
                public static sbyte MaxSbyte(sbyte a, sbyte b) => Math.Max(a, b);
                public static sbyte MinSbyte(sbyte a, sbyte b) => Math.Min(a, b);
                public static byte MaxByte(byte a, byte b) => Math.Max(a, b);
                public static byte MinByte(byte a, byte b) => Math.Min(a, b);
                public static short MaxShort(short a, short b) => Math.Max(a, b);
                public static short MinShort(short a, short b) => Math.Min(a, b);
                public static ushort MaxUshort(ushort a, ushort b) => Math.Max(a, b);
                public static ushort MinUshort(ushort a, ushort b) => Math.Min(a, b);
                public static nint MaxNint(nint a, nint b) => Math.Max(a, b);
                public static nint MinNint(nint a, nint b) => Math.Min(a, b);
                public static uint MaxUint(uint a, uint b) => Math.Max(a, b);
                public static uint MinUint(uint a, uint b) => Math.Min(a, b);
                public static ulong MaxUlong(ulong a, ulong b) => Math.Max(a, b);
                public static ulong MinUlong(ulong a, ulong b) => Math.Min(a, b);
                public static nuint MaxNuint(nuint a, nuint b) => Math.Max(a, b);
                public static nuint MinNuint(nuint a, nuint b) => Math.Min(a, b);
            }
            """);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));
        var js = Assert.Single(result.Files, f => f.RelativePath == "probe.js").Content;
        var expected = new[] { "int8", "uint8", "int16", "uint16", "native int" }
            .SelectMany(type => new[] { "Max", "Min" }.Select(op => $"ILAst whitelist: {type} System.Math::{op}({type}, {type})"));
        var decisions = result.MethodTranslations.SelectMany(m => m.Decisions)
            .Where(d => d.StartsWith("ILAst whitelist:", StringComparison.Ordinal));
        Assert.Equal(expected.Order(StringComparer.Ordinal), decisions.Order(StringComparer.Ordinal));
        Assert.Equal(16, result.MethodTranslations.Count(t => t.Assembly == "System.Private.CoreLib"));
        Assert.Empty(result.ModuleDependencies);
        AssertStaticMethod(result, "probe.js", "System.Math::int16 Max(int16, int16)", emitted: false);
        Assert.Contains("return a >= b ? a : b;", js);
        Assert.Contains("return (a <= b ? a : b) >>> 0;", js);
        AssertStaticMethod(result, "probe.js", "System.Math::uint32 Max(uint32, uint32)", emitted: true);
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            await Execute(dir, result, """
                import assert from "node:assert/strict";
                import * as p from "./probe.js";
                for (const [name, values] of [
                    ["Sbyte", [-128, -1, 0, 127]],
                    ["Byte", [0, 127, 128, 255]],
                    ["Short", [-32768, -1, 0, 32767]],
                    ["Ushort", [0, 32767, 32768, 65535]],
                    ["Nint", [-(2 ** 63), -1, 0, 2 ** 63]],
                    ["Uint", [0, 1, 2147483648, 4294967295]],
                    ["Ulong", [0n, 1n, 9007199254740993n, 1n << 63n, 18446744073709551615n]],
                    ["Nuint", [0, 1, 2 ** 63, 2 ** 64]]
                ]) {
                    for (const a of values) for (const b of values) {
                        assert.equal(p["Max" + name](a, b), a >= b ? a : b);
                        assert.equal(p["Min" + name](a, b), a <= b ? a : b);
                    }
                }
                """);
        }
        finally { dir.Delete(true); }
    }
}
